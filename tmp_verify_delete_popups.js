// Temporary verification: on Class Master (reference), Stream Master, Role
// Master and Route - open the delete confirmation, then prove
//   * "No, keep it"  -> no delete request is fired
//   * "Yes, delete it" -> the delete endpoint is called ($.ajax is stubbed, so
//     no real record is deleted)
const { spawn } = require('child_process');
const os = require('os');
const CHROME = 'C:/Program Files/Google/Chrome/Application/chrome.exe';
const BASE = 'https://localhost:5001';
const PORT = 9338;
const EMAIL = 'buffytest@example.com';
const PASSWORD = 'BuffTest@12345';

const PAGES = [
    { name: 'Class Master (reference)', url: '/SetUp/ClassMaster', endpoint: '/SetUp/deleteClassData' },
    { name: 'Stream Master', url: '/SetUp/StreamMaster', endpoint: '/SetUp/deleteStreameData' },
    { name: 'Role Master', url: '/Common/RoleMaster', endpoint: '/SetUp/deleteRoleData' },
    { name: 'Route', url: '/Transport/Route', endpoint: '/Transport/DeleteRoute' },
];

const sleep = ms => new Promise(r => setTimeout(r, ms));

class Session {
    constructor(ws) { this.ws = ws; this.id = 0; this.pending = new Map(); }
    static async connect(url) {
        const ws = new WebSocket(url);
        await new Promise((res, rej) => { ws.onopen = res; ws.onerror = rej; });
        const s = new Session(ws);
        ws.onmessage = ev => {
            const msg = JSON.parse(ev.data);
            if (msg.id && s.pending.has(msg.id)) {
                const { resolve, reject } = s.pending.get(msg.id);
                s.pending.delete(msg.id);
                msg.error ? reject(new Error(JSON.stringify(msg.error))) : resolve(msg.result);
            }
        };
        return s;
    }
    send(method, params = {}) {
        const id = ++this.id;
        return new Promise((resolve, reject) => {
            this.pending.set(id, { resolve, reject });
            this.ws.send(JSON.stringify({ id, method, params }));
        });
    }
    async evaluate(expression) {
        const r = await this.send('Runtime.evaluate', { expression, returnByValue: true, awaitPromise: true });
        if (r.exceptionDetails) return { __evalError: JSON.stringify(r.exceptionDetails.exception || r.exceptionDetails) };
        return r.result.value;
    }
    async go(url) {
        // Page.navigate can reject with "target navigated" when the response
        // races the navigation - that is harmless, so swallow and retry.
        for (let attempt = 0; attempt < 4; attempt++) {
            try { await this.send('Page.navigate', { url }); } catch (e) { /* raced */ }
            await sleep(5000);
            let at;
            try { at = await this.evaluate('location.pathname'); } catch (e) { continue; }
            if (at && at !== '/Identity/Account/Login') return at;
            if (at === '/Identity/Account/Login') await this.login();
        }
        try { return await this.evaluate('location.pathname'); } catch (e) { return null; }
    }
    async login() {
        try { await this.send('Page.navigate', { url: BASE + '/Identity/Account/Login' }); } catch (e) { /* raced */ }
        await sleep(3000);
        await this.evaluate(`(function () {
            var f = document.getElementById('account');
            if (!f) return 'no form';
            document.getElementById('email').value = ${JSON.stringify(EMAIL)};
            document.getElementById('password').value = ${JSON.stringify(PASSWORD)};
            setTimeout(function () { if (f.requestSubmit) f.requestSubmit(); else f.submit(); }, 50);
            return 'submitted';
        })()`);
        await sleep(8000);
    }
}

(async () => {
    const watchdog = setTimeout(() => { console.log('WATCHDOG: timed out'); process.exit(2); }, 260000);
    watchdog.unref();
    const chrome = spawn(CHROME, ['--headless=new', `--remote-debugging-port=${PORT}`,
        '--user-data-dir=' + os.tmpdir() + '/cdp-erp-verify4', '--ignore-certificate-errors',
        '--no-first-run', '--disable-gpu', 'about:blank'], { stdio: 'ignore' });
    let targets;
    for (let i = 0; i < 40; i++) {
        try { targets = await (await fetch(`http://127.0.0.1:${PORT}/json/list`)).json(); if (targets.length) break; } catch (e) { }
        await sleep(500);
    }
    const s = await Session.connect(targets.find(t => t.type === 'page').webSocketDebuggerUrl);
    await s.send('Page.enable'); await s.send('Runtime.enable');

    await s.login();
    const where = await s.evaluate('location.pathname');
    console.log('logged in, at:', where);

    const results = [];
    for (const p of PAGES) {
        const landed = await s.go(BASE + p.url);
        if (landed === '/Identity/Account/Login') {
            results.push({ page: p.name, error: 'could not stay logged in' });
            console.log('  -> bounced to login');
            continue;
        }
        let r;
        try { r = await s.evaluate(`(function () {
            function byText(sel, txt) {
                return Array.prototype.filter.call(document.querySelectorAll(sel), function (b) {
                    return b.textContent.trim() === txt;
                })[0];
            }
            function trash() { return document.querySelector('#tbData i.fa-trash'); }
            function popup() { return document.querySelector('.swal-modal'); }

            return new Promise(function (resolve) {
                var waited = 0;
                var iv = setInterval(function () {
                    if (trash()) { clearInterval(iv); start(); }
                    else if ((waited += 300) > 15000) {
                        clearInterval(iv);
                        resolve({ error: 'grid never rendered a delete icon', rows: document.querySelectorAll('#tbData tr').length });
                    }
                }, 300);
            });

            function start() {
                window.__calls = [];
                $.ajax = function (opts) {
                    window.__calls.push(typeof opts === 'string' ? opts : (opts && opts.url) || '');
                    return { done: function () { return this; }, fail: function () { return this; }, always: function () { return this; } };
                };

                var rowsBefore = document.querySelectorAll('#tbData tr').length;
                trash().click();

                setTimeout(function () {
                    if (!popup()) { resolve({ error: 'no popup appeared' }); return; }
                    var info = {
                        title: (popup().querySelector('.swal-title') || {}).textContent || '',
                        text: (popup().querySelector('.swal-text') || {}).textContent || '',
                        buttons: Array.prototype.map.call(popup().querySelectorAll('.swal-button'), function (b) { return b.textContent.trim(); }),
                        warningIcon: !!popup().querySelector('.swal-icon--warning')
                    };

                    var cancelBtn = byText('.swal-button', 'No, keep it');
                    if (!cancelBtn) { resolve({ error: 'cancel button missing', ...info }); return; }
                    cancelBtn.click();

                    setTimeout(function () {
                        info.callsAfterCancel = window.__calls.slice();
                        info.popupClosedAfterCancel = !popup();

                        window.__calls = [];
                        var t2 = trash();
                        if (!t2) { resolve({ error: 'delete icon gone', ...info }); return; }
                        t2.click();

                        setTimeout(function () {
                            var confirmBtn = byText('.swal-button', 'Yes, delete it');
                            if (!confirmBtn) { resolve({ error: 'confirm button missing', ...info }); return; }
                            confirmBtn.click();
                            setTimeout(function () {
                                info.callsAfterConfirm = window.__calls.slice();
                                info.rowsBefore = rowsBefore;
                                resolve(info);
                            }, 1200);
                        }, 900);
                    }, 1000);
                }, 1000);
            }
        })()`); } catch (e) { r = { error: e.message }; }
        results.push({ page: p.name, expectedEndpoint: p.endpoint, ...r });
        console.log('  ' + p.name + ' -> ' + JSON.stringify(r));
    }

    console.log('\n===== SUMMARY =====');
    for (const r of results) {
        if (r.error) { console.log('FAIL  ' + r.page + ' : ' + r.error); continue; }
        const cancelOk = r.callsAfterCancel.length === 0 && r.popupClosedAfterCancel;
        const confirmOk = r.callsAfterConfirm.length === 1 && r.callsAfterConfirm[0].toLowerCase() === r.expectedEndpoint.toLowerCase();
        const looksRight = r.title === 'Are you sure?' && r.buttons.join('|') === 'No, keep it|Yes, delete it' && r.warningIcon;
        console.log((looksRight && cancelOk && confirmOk ? 'PASS  ' : 'FAIL  ') + r.page +
            ' | popupMatchesClassMaster=' + looksRight +
            ' | cancelDeletesNothing=' + cancelOk +
            ' | confirmCallsEndpoint=' + confirmOk + ' (' + r.callsAfterConfirm.join(',') + ')');
    }

    chrome.kill(); process.exit(0);
})().catch(e => { console.log('ERROR: ' + e.message); process.exit(1); });
