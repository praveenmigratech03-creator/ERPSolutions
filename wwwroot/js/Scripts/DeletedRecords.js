/*
 * Deleted records viewer.
 *
 * Nothing is lost when a record is deleted:
 *  - Enquiry / Registration / Admission / Leave / Gate Pass / Template rows
 *    carry an IsDeleted flag with who deleted them, when and why.
 *  - Setup, master and transport rows are copied to RecordArchive by a DELETE
 *    trigger before they leave the live table.
 *
 * Only Admin / SuperAdmin can read this view. Any page can open it with:
 *
 *   <button data-deleted-records="Admission">Deleted records</button>
 *   <button data-deleted-records="">All deleted records</button>
 */
(function ($) {
    'use strict';

    var modalId = 'DeletedRecordsModal';
    var detailModalId = 'DeletedRecordDetailModal';

    var markup =
        '<div class="modal fade" id="' + modalId + '" tabindex="-1" aria-hidden="true">' +
        '  <div class="modal-dialog modal-xl modal-dialog-centered">' +
        '    <div class="modal-content">' +
        '      <div class="modal-header">' +
        '        <h4 class="modal-title"><i class="fa fa-trash-alt me-2"></i>Deleted Records</h4>' +
        '        <button type="button" class="btn-close" data-bs-dismiss="modal" aria-hidden="true"></button>' +
        '      </div>' +
        '      <div class="modal-body">' +
        '        <p class="text-muted mb-3">Deleted records are <strong>never erased</strong>. They are kept with who deleted them, when, and the complete record detail.</p>' +
        '        <div class="row g-2 align-items-end mb-3">' +
        '          <div class="col-md-3">' +
        '            <label class="form-label" for="DeletedModule">Module</label>' +
        '            <select id="DeletedModule" class="form-select">' +
        '              <option value="">All Modules</option>' +
        '              <option value="Admission">Admission</option>' +
        '              <option value="Registration">Registration</option>' +
        '              <option value="Enquiry">Enquiry</option>' +
        '            </select>' +
        '          </div>' +
        '          <div class="col-md-5">' +
        '            <label class="form-label" for="DeletedSearch">Search</label>' +
        '            <input type="text" id="DeletedSearch" class="form-control" placeholder="Record no, name, reason or deleted by" />' +
        '          </div>' +
        '          <div class="col-md-4 d-flex gap-2">' +
        '            <button type="button" class="btn btn-primary" id="DeletedApply"><i class="fa fa-search"></i> Search</button>' +
        '            <button type="button" class="btn btn-default" id="DeletedReset">Reset</button>' +
        '          </div>' +
        '        </div>' +
        '        <div class="table-responsive" style="max-height: 60vh; overflow:auto;">' +
        '          <table class="table table-bordered table-hover align-middle" style="font-size:0.82rem;">' +
        '            <thead>' +
        '              <tr>' +
        '                <th>Module</th><th>Record No</th><th>Name / Label</th><th>Class</th><th>Session</th>' +
        '                <th>Deleted By</th><th>Deleted On</th><th>Reason</th><th>Permission By</th><th>Permission On</th><th>Details</th>' +
        '              </tr>' +
        '            </thead>' +
        '            <tbody id="DeletedRecordsBody">' +
        '              <tr><td colspan="11" class="text-center text-muted">Loading...</td></tr>' +
        '            </tbody>' +
        '          </table>' +
        '        </div>' +
        '        <div id="DeletedRecordsMessage" class="text-danger small mt-2" style="display:none;"></div>' +
        '      </div>' +
        '      <div class="modal-footer">' +
        '        <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Close</button>' +
        '      </div>' +
        '    </div>' +
        '  </div>' +
        '</div>' +
        '<div class="modal fade" id="' + detailModalId + '" tabindex="-1" aria-hidden="true">' +
        '  <div class="modal-dialog modal-lg modal-dialog-centered">' +
        '    <div class="modal-content">' +
        '      <div class="modal-header">' +
        '        <h5 class="modal-title"><i class="fa fa-file-alt me-2"></i>Deleted Record Detail</h5>' +
        '        <button type="button" class="btn-close" data-bs-dismiss="modal" aria-hidden="true"></button>' +
        '      </div>' +
        '      <div class="modal-body" id="DeletedRecordDetailBody"></div>' +
        '      <div class="modal-footer">' +
        '        <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Close</button>' +
        '      </div>' +
        '    </div>' +
        '  </div>' +
        '</div>';

    function esc(value) {
        return $('<div/>').text(value === null || value === undefined ? '' : value).html();
    }

    function showModal(id) {
        var el = document.getElementById(id);
        if (el && window.bootstrap && bootstrap.Modal) {
            bootstrap.Modal.getOrCreateInstance(el).show();
        } else {
            $('#' + id).modal('show');
        }
    }

    function loadModules() {
        $.ajax({
            url: '/DeleteRequest/Modules',
            type: 'GET',
            dataType: 'json',
            success: function (res) {
                if (!res || !res.success) { return; }
                var $sel = $('#DeletedModule');
                var existing = {};
                $sel.find('option').each(function () { existing[$(this).val()] = true; });
                $.each(res.modules || [], function (i, m) {
                    if (m && !existing[m]) {
                        $sel.append($('<option>').val(m).text(m));
                    }
                });
            }
        });
    }

    function load(module, search) {
        search = search || '';
        $('#DeletedRecordsBody').html('<tr><td colspan="11" class="text-center text-muted">Loading...</td></tr>');
        $('#DeletedRecordsMessage').hide();

        $.ajax({
            url: '/DeleteRequest/Deleted',
            type: 'GET',
            data: { module: module, search: search },
            dataType: 'json',
            success: function (res) {
                if (!res || !res.success) {
                    $('#DeletedRecordsBody').html('<tr><td colspan="11" class="text-center text-muted">Unable to load deleted records.</td></tr>');
                    $('#DeletedRecordsMessage').text((res && res.message) || '').show();
                    return;
                }

                var rows = res.records || [];
                if (!rows.length) {
                    $('#DeletedRecordsBody').html('<tr><td colspan="11" class="text-center text-muted">No deleted records found.</td></tr>');
                    return;
                }

                var html = '';
                for (var i = 0; i < rows.length; i++) {
                    var r = rows[i];
                    var detailBtn = '<button type="button" class="btn btn-sm btn-outline-secondary deleted-record-view"' +
                        ' data-module="' + esc(r.Module) + '" data-id="' + esc(r.RecordID) + '">' +
                        '<i class="fa fa-eye"></i> View</button>';

                    html += '<tr>' +
                        '<td>' + esc(r.Module) + '</td>' +
                        '<td>' + esc(r.RecordNo) + '</td>' +
                        '<td>' + esc(r.StudentName) + '</td>' +
                        '<td>' + esc(r.ClassName) + '</td>' +
                        '<td>' + esc(r.SessionName) + '</td>' +
                        '<td>' + esc(r.DeletedBy) + '</td>' +
                        '<td>' + esc(r.DeletedOn) + '</td>' +
                        '<td style="max-width:240px;white-space:pre-wrap;">' + esc(r.DeleteReason) + '</td>' +
                        '<td>' + esc(r.PermissionGivenBy) + '</td>' +
                        '<td>' + esc(r.PermissionGivenOn) + '</td>' +
                        '<td>' + detailBtn + '</td>' +
                        '</tr>';
                }
                $('#DeletedRecordsBody').html(html);
            },
            error: function () {
                $('#DeletedRecordsBody').html('<tr><td colspan="11" class="text-center text-muted">Unable to load deleted records.</td></tr>');
            }
        });
    }

    function renderDetail(detail) {
        var json = detail.RecordJson;
        if (json) {
            try { detail = JSON.parse(json); } catch (e) { /* keep the wrapper */ }
        }

        var skip = { RecordJson: true };
        var html = '<div class="table-responsive"><table class="table table-sm table-bordered mb-0">';
        html += '<thead><tr><th style="width:35%;">Field</th><th>Value</th></tr></thead><tbody>';
        $.each(detail || {}, function (key, value) {
            if (skip[key]) { return; }
            html += '<tr><td class="text-muted">' + esc(key) + '</td><td>' + esc(value) + '</td></tr>';
        });
        html += '</tbody></table></div>';
        $('#DeletedRecordDetailBody').html(html);
        showModal(detailModalId);
    }

    $(function () {
        if (!$('#' + modalId).length) {
            $('body').append(markup);
        }
        loadModules();

        $(document).on('click', '[data-deleted-records]', function (e) {
            e.preventDefault();
            var module = $(this).attr('data-deleted-records') || '';
            $('#DeletedModule').val(module);
            $('#DeletedSearch').val('');
            $('#DeletedModule').prop('disabled', module !== '');
            loadModules();
            load(module, '');
            showModal(modalId);
        });

        $(document).on('click', '.deleted-record-view', function () {
            var module = $(this).attr('data-module') || '';
            var id = $(this).attr('data-id') || '0';
            $('#DeletedRecordDetailBody').html('<div class="text-muted">Loading...</div>');
            showModal(detailModalId);

            $.ajax({
                url: '/DeleteRequest/Archived',
                type: 'GET',
                data: { module: module, id: id },
                dataType: 'json',
                success: function (res) {
                    if (!res || !res.success) {
                        $('#DeletedRecordDetailBody').html('<div class="text-danger">' + esc((res && res.message) || 'Unable to load the record.') + '</div>');
                        return;
                    }
                    renderDetail(res.detail || {});
                },
                error: function () {
                    $('#DeletedRecordDetailBody').html('<div class="text-danger">Unable to load the record.</div>');
                }
            });
        });

        $('#DeletedApply').on('click', function () {
            load($('#DeletedModule').val() || '', $('#DeletedSearch').val() || '');
        });

        $('#DeletedSearch').on('keydown', function (e) {
            if (e.key === 'Enter') {
                e.preventDefault();
                load($('#DeletedModule').val() || '', $('#DeletedSearch').val() || '');
            }
        });

        $('#DeletedReset').on('click', function () {
            if ($('#DeletedModule').prop('disabled')) {
                $('#DeletedSearch').val('');
                load($('#DeletedModule').val() || '', '');
            } else {
                $('#DeletedModule').val('');
                $('#DeletedSearch').val('');
                load('', '');
            }
        });
    });
})(jQuery);
