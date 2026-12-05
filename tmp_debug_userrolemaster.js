// Temporary diagnostic: why is the User dropdown empty on /SetUp/UserRoleMaster?
const { spawn } = require('child_process');
const os = require('os');
const CHROME = 'C:/Program Files/Google/Chrome/Application/chrome.exe';
const BASE = 'https://localhost:5001';
const PORT = 9337;
const EMAIL = 'buffytest@example.com';
const PASSWORD = 'BuffTest@12345';
const sleep = ms => new Promise(r => setTimeout(r, ms));

class Session {
    constructor(ws) {
        this.ws = ws; this.id = 0; this.pending = new Map();
        this.console = []; this.exceptions = [];
        ws.onmessage = ev => {
            const msg = JSON.parse(ev.data);
            if (msg.id && this.pending.has(msg.id)) {
                const { resolve, reject } = this.pending.get(msg.id);
                this.pending.delete(msg.id);
                msg.error ? reject(new Error(JSON.stringify(msg.error))) : resolve(msg.result);
            }
            if (msg.method === 'Runtime.consoleAPICalled') {
                this.console.push(msg.params.type + ': ' + msg.params.args.map(a => a.value !== undefined ? a.value : (a.description || '')).join(' '));
            }
            if (msg.method === 'Runtime.exceptionThrown') {
                const d = msg.params.exceptionDetails;
                this.exceptions.push((d.exception && (d.exception.description || d.exception.value)) || d.text || 'exception');
            }
        };
    }
    static async connect(url) {
        const ws = new WebSocket(url);
        await new Promise((res, rej) => { ws.onopen = res; ws.onerror = rej; });
        return new Session(ws);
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
}

(async () => {
    const watchdog = setTimeout(() => { console.log('WATCHDOG'); process.exit(2); }, 180000);
    watchdog.unref();
    const chrome = spawn(CHROME, ['--headless=new', `--remote-debugging-port=${PORT}`,
        '--user-data-dir=' + os.tmpdir() + '/cdp-erp-dbg2', '--ignore-certificate-errors',
        '--no-first-run', '--disable-gpu', 'about:blank'], { stdio: 'ignore' });
    let targets;
    for (let i = 0; i < 40; i++) {
        try { targets = await (await fetch(`http://127.0.0.1:${PORT}/json/list`)).json(); if (targets.length) break; } catch (e) { }
        await sleep(500);
    }
    const s = await Session.connect(targets.find(t => t.type === 'page').webSocketDebuggerUrl);
    await s.send('Page.enable'); await s.send('Runtime.enable');
    // collect failed requests
    await s.send('Network.enable');
    s.networkErrors = [];
    const rawOnMessage = s.ws.onmessage;

    const go = async (url) => { await s.send('Page.navigate', { url }); await sleep(3000); };
    await go(BASE + '/Identity/Account/Login');
    await s.evaluate(`(function () {
        var f = document.getElementById('account');
        if (!f) return 'no form';
        document.getElementById('email').value = ${JSON.stringify(EMAIL)};
        document.getElementById('password').value = ${JSON.stringify(PASSWORD)};
        setTimeout(function () { if (f.requestSubmit) f.requestSubmit(); else f.submit(); }, 50);
        return 'submitted';
    })()`);
    await sleep(8000);
    console.log('after login:', JSON.stringify(await s.evaluate('({href: location.href})')));

    s.console.length = 0; s.exceptions.length = 0;
    await s.send('Page.navigate', { url: BASE + '/SetUp/UserRoleMaster' });
    await sleep(7000);

    const state = await s.evaluate(`({
        href: location.href,
        title: document.title,
        jquery: (typeof jQuery === 'undefined') ? 'MISSING' : jQuery.fn.jquery,
        dollarIsJQuery: (typeof window.$ === 'function' && !!window.$.fn),
        LoadUsersDefined: (typeof window.LoadUsers === 'function'),
        AllRoleListUserDefined: (typeof window.AllRoleListUser === 'function'),
        loadUserRoleMasterDefined: (typeof window.loadUserRoleMaster === 'function'),
        swalDefined: (typeof window.swal),
        select2Defined: (typeof jQuery === 'undefined' ? 'jquery missing' : !!jQuery.fn.select2),
        userDropdownOptions: Array.prototype.map.call(document.querySelectorAll('#UserDropdown option'), function (o) { return o.text; }),
        roleDropdownOptions: document.querySelectorAll('#ddlRoleID option').length,
        tableRows: document.querySelectorAll('#tbData tr').length,
        scripts: Array.prototype.map.call(document.querySelectorAll('script[src]'), function (x) { return x.getAttribute('src'); }).filter(function (x) { return x.indexOf('SetUp.js') > -1 || x.indexOf('jquery') > -1 || x.indexOf('sweetalert') > -1 || x.indexOf('select2') > -1; })
    })`);
    console.log('page state:', JSON.stringify(state, null, 2));
    console.log('console messages:', JSON.stringify(s.console, null, 2));
    console.log('exceptions:', JSON.stringify(s.exceptions, null, 2));

    chrome.kill(); process.exit(0);
})().catch(e => { console.log('ERROR: ' + e.message); process.exit(1); });
