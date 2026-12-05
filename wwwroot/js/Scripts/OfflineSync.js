// =====================================================================
// OfflineSync.js — global offline save / sync UX layer
// =====================================================================
// Works together with the server-side offline pipeline:
//   OfflineSubmissionFilter (saves form POSTs into local SQLite when the
//   device has no internet) + OfflineSyncService (background service that
//   replays them into SQL Server once connectivity is restored).
//
// What this script does:
//   1. Shows an OFFLINE banner while there is no internet, so the user
//      knows submissions are stored on this device.
//   2. Injects the locally-saved (pending) records into the relevant
//      listing table so they "appear in the list" immediately, clearly
//      marked as "Pending Sync" — they are NOT in the server database yet.
//   3. Polls the server; when the background service has synced everything
//      (pending count drops to 0), it informs the user that the records
//      are now saved in the central database and refreshes the listing.
//
// Listing pages register a row renderer:
//   OfflineSync.registerRowRenderer('#EnquiryData', function (rec, p) {
//       return { cells: [...], info: '...' };
//   });
//   OfflineSync.injectPendingRows('#EnquiryData', 'StudentEnquiry');
// =====================================================================
(function () {
    "use strict";

    var POLL_INTERVAL_MS = 15000;

    var rowRenderers = {};        // tableId -> renderer function
    var lastPendingCount = null;  // for sync-complete detection
    var hadPendingRowsRendered = false;

    // ---------- helpers ----------

    function esc(s) {
        if (s === null || s === undefined) return '';
        return String(s)
            .replace(/&/g, '&amp;')
            .replace(/</g, '&lt;')
            .replace(/>/g, '&gt;')
            .replace(/"/g, '&quot;');
    }

    function parsePayload(rec) {
        if (rec.__payload) return rec.__payload;
        var obj = {};
        try { obj = JSON.parse(rec.Payload || '{}'); } catch (e) { obj = {}; }
        rec.__payload = obj;
        return obj;
    }

    function fmtDate(v) {
        if (!v) return '';
        try {
            var d = new Date(v);
            if (isNaN(d.getTime())) return String(v);
            return d.toLocaleString();
        } catch (e) { return String(v); }
    }

    // ---------- banner ----------

    function ensureBanner() {
        if (document.getElementById('offlineSyncBanner')) return;
        // Prefer the app content area: inserting into the first .container-fluid
        // of the page used to land the banner INSIDE the footer on pages without
        // their own container, making it slide underneath the fixed sidebar.
        var host = document.getElementById('content') || document.querySelector('.app-content') || document.body;
        var div = document.createElement('div');
        div.id = 'offlineSyncBanner';
        div.className = 'alert alert-warning d-flex align-items-center gap-2 mb-2';
        div.style.display = 'none';
        div.innerHTML = '<i class="fa fa-plug"></i>&nbsp;<span id="offlineSyncBannerText"></span>';
        host.insertBefore(div, host.firstChild);
    }

    function setBanner(state, pendingCount) {
        ensureBanner();
        var b = document.getElementById('offlineSyncBanner');
        var t = document.getElementById('offlineSyncBannerText');
        if (!b || !t) return;

        if (state === 'offline') {
            b.className = 'alert alert-warning d-flex align-items-center gap-2 mb-2';
            b.style.display = '';
            t.textContent = 'You are OFFLINE — form submissions are saved on this device only and will be synced to the server automatically when the internet is restored.' +
                (pendingCount > 0 ? ' Pending record(s) on this device: ' + pendingCount + '.' : '');
        } else if (state === 'pending') {
            b.className = 'alert alert-info d-flex align-items-center gap-2 mb-2';
            b.style.display = '';
            t.textContent = 'Back online — ' + pendingCount + ' locally saved record(s) will be synced to the server automatically. Please do not fill those forms again.';
        } else {
            b.style.display = 'none';
        }
    }

    // ---------- pending row injection ----------

    // Renders one pending row. The renderer returns { cells: [...], info: '...' };
    // the library pads/trims the row to exactly match the table's header column
    // count so DataTables never complains about column mismatches.
    function buildPendingRowHtml(rec) {
        var tableId = rec.__tableId;
        var payload = parsePayload(rec);

        var thCount = 0;
        try { thCount = $(tableId + ' thead th').length; } catch (e) { thCount = 0; }
        if (!thCount) thCount = 12;

        var spec = null;
        var renderer = rowRenderers[tableId];
        if (renderer) {
            try { spec = renderer(rec, payload) || null; } catch (e) { spec = null; }
        }

        var cells, info;
        if (spec && spec.cells && spec.cells.length) {
            cells = spec.cells;
            info = spec.info || 'Saved offline ' + fmtDate(rec.SavedAt) + ' — will sync automatically.';
        } else {
            cells = [
                '<span class="badge bg-warning text-dark">Pending Sync</span>',
                esc(rec.DataType || 'Record')
            ];
            info = 'Saved offline ' + fmtDate(rec.SavedAt) + ' — will sync automatically when internet is restored.';
        }

        var html = '<tr style="background:#fff8e1;">';
        var used = 0;
        for (var i = 0; i < cells.length && i < thCount - 1; i++) {
            html += '<td>' + cells[i] + '</td>';
            used++;
        }
        var remaining = thCount - used;
        if (remaining > 0) {
            html += '<td colspan="' + remaining + '" class="text-muted small">' + info + '</td>';
        }
        html += '</tr>';
        return html;
    }

    function injectPendingRows(tableId, dataType) {
        var table = document.querySelector(tableId);
        if (!table || !window.jQuery) return;

        $.ajax({
            url: '/OfflineStatus/GetPendingRecords',
            type: 'GET',
            dataType: 'json',
            success: function (records) {
                var list = records || [];
                var mine = [];
                for (var i = 0; i < list.length; i++) {
                    var dt = String(list[i].DataType || '').toLowerCase();
                    if (!dataType || dt === String(dataType).toLowerCase() || dt === 'general') {
                        mine.push(list[i]);
                    }
                }

                // Remove previously injected rows (filter clicks re-render the table)
                $(tableId).find('tr[data-offline-row="1"]').remove();
                if (!mine.length) return;

                // Newest first. Use the DataTables API when the table has been
                // initialised - with scrollY DataTables moves the body rows into a
                // separate scroll table, so raw DOM insertion into the original
                // tbody would be invisible to the user. row.add()/draw() puts the
                // pending rows into the actual rendered table.
                var rowsToAdd = [];
                for (var j = mine.length - 1; j >= 0; j--) {
                    mine[j].__tableId = tableId;
                    rowsToAdd.push($(buildPendingRowHtml(mine[j]).replace('<tr ', '<tr data-offline-row="1" ')));
                }

                if ($.fn.DataTable.isDataTable(tableId)) {
                    try {
                        var dt = $(tableId).DataTable();
                        // rows.add() expects raw DOM nodes (or 2D data arrays) -
                        // passing jQuery objects silently stringifies them to
                        // "[object HTMLTableRowElement]".
                        dt.rows.add(rowsToAdd.map(function ($r) { return $r[0]; })).draw(false);
                        hadPendingRowsRendered = true;
                        return;
                    } catch (e) { /* fall through to DOM insertion */ }
                }

                var tbody = table.querySelector('tbody');
                if (!tbody) return;
                for (var k = rowsToAdd.length - 1; k >= 0; k--) {
                    tbody.insertBefore(rowsToAdd[k][0], tbody.firstChild);
                }
                hadPendingRowsRendered = true;
            },
            error: function () { /* status endpoint unreachable — ignore */ }
        });
    }

    // ---------- polling / sync-complete detection ----------

    function checkStatus() {
        if (!window.jQuery) return;
        $.ajax({
            url: '/OfflineStatus/GetStatus',
            type: 'GET',
            dataType: 'json',
            success: function (s) {
                if (!s) return;
                var pending = s.pendingCount || 0;

                if (!s.isConnected) {
                    setBanner('offline', pending);
                } else if (pending > 0) {
                    setBanner('pending', pending);
                } else {
                    setBanner('none', 0);
                }

                // Sync complete: we saw pending records before, now none remain
                if (lastPendingCount !== null && lastPendingCount > 0 && pending === 0 && s.isConnected) {
                    onSyncComplete(lastPendingCount);
                }
                lastPendingCount = pending;
            },
            error: function () { /* server unreachable — banner stays as-is */ }
        });
    }

    function onSyncComplete(syncedCount) {
        setBanner('none', 0);
        try {
            swal({
                title: 'Synced!',
                text: syncedCount + ' offline saved record(s) have been added to the central database. They are now marked as Synced and will not be inserted again.',
                type: 'success',
                confirmButtonClass: 'btn btn-success',
                confirmButtonText: 'OK'
            });
        } catch (e) { /* swal not available on this page */ }

        // Refresh the listing(s) that displayed pending rows so the real
        // server-side data becomes visible.
        if (hadPendingRowsRendered) {
            setTimeout(function () { window.location.reload(); }, 1800);
        }
    }

    // ---------- public API ----------

    window.OfflineSync = {
        registerRowRenderer: function (tableId, fn) { rowRenderers[tableId] = fn; },
        injectPendingRows: function (tableId, dataType) { injectPendingRows(tableId, dataType); },
        refreshStatus: function () { checkStatus(); },
        escapeHtml: esc,
        formatDate: fmtDate
    };

    // ---------- init ----------

    $(function () {
        ensureBanner();
        checkStatus();
        setInterval(checkStatus, POLL_INTERVAL_MS);

        window.addEventListener('online', function () { setTimeout(checkStatus, 500); });
        window.addEventListener('offline', function () { setBanner('offline', lastPendingCount || 0); });
    });
})();
