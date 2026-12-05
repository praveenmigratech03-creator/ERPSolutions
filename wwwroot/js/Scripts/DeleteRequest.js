// ============================================================
// Shared deletion-request UI (Registration + Admission).
//
// A record is never deleted directly: the user types a reason, the request
// waits for an Admin's permission, and only an approval soft-deletes the
// record. Everything is recorded in the deletion log with who asked, who
// allowed it and why.
// ============================================================

var deleteRequestModule = '';
var deleteRequestRows = [];

function deleteReqEscape(value) {
    return $('<div>').text(value == null ? '' : value).html();
}

function openDeleteReqModal(id) {
    var el = document.getElementById(id);
    if (!el) { return; }
    if (window.bootstrap && window.bootstrap.Modal) {
        window.bootstrap.Modal.getOrCreateInstance(el).show();
        return;
    }
    $('#' + id).modal('show');
}

function closeDeleteReqModal(id) {
    var el = document.getElementById(id);
    if (!el) { return; }
    if (window.bootstrap && window.bootstrap.Modal) {
        window.bootstrap.Modal.getOrCreateInstance(el).hide();
        return;
    }
    $('#' + id).modal('hide');
}

// Reload whichever listing is on the page.
function refreshAfterDeleteRequest() {
    if (typeof loadRegistration === 'function') { loadRegistration(); return; }
    if (typeof loadAdmissionData === 'function') { loadAdmissionData(); return; }
}

function deleteReqNotify(title, text, icon) {
    if (typeof swal === 'function') { swal(title, text, icon); }
    else { alert(text); }
}

// Trash icon click - collect the mandatory reason first.
function RequestRecordDelete(module, recordId) {
    if (!recordId) { return; }

    deleteRequestModule = module;

    $('#RecordDeleteID').val(recordId);
    $('#RecordDeleteModule').text(module);
    $('#RecordDeleteNo').text('#' + recordId);
    $('#RecordDeleteStudent').text('-');
    $('#RecordDeleteReason').val('');
    $('#RecordDeleteError').hide().text('');
    $('#SubmitRecordDelete').prop('disabled', false).text('Send Request');

    openDeleteReqModal('RecordDeleteRequestModal');

    $.ajax({
        type: 'GET',
        url: '/DeleteRequest/Info',
        data: { module: module, id: recordId },
        success: function (res) {
            var data = (res && typeof res === 'object') ? res : {};
            if (!data.success) { return; }
            $('#RecordDeleteNo').text(data.recordNo || ('#' + recordId));
            $('#RecordDeleteStudent').text(data.studentName || '-');
            if (data.hasPendingRequest) {
                $('#RecordDeleteError').text('A delete request for this record is already pending with the admin.').show();
                $('#SubmitRecordDelete').prop('disabled', true);
            }
        }
    });
}

function SubmitRecordDeleteRequest() {
    var id = $('#RecordDeleteID').val();
    var module = deleteRequestModule;
    var reason = $.trim($('#RecordDeleteReason').val() || '');

    if (!id || !module) { return; }
    if (reason.length < 10) {
        $('#RecordDeleteError').text('Please enter a specific reason (at least 10 characters).').show();
        $('#RecordDeleteReason').focus();
        return;
    }

    var $btn = $('#SubmitRecordDelete');
    var original = $btn.text();
    $btn.prop('disabled', true).text('Sending...');
    $('#RecordDeleteError').hide().text('');

    $.ajax({
        type: 'POST',
        url: '/DeleteRequest/Request',
        data: { module: module, id: id, reason: reason },
        success: function (res) {
            var data = (res && typeof res === 'object') ? res : {};
            $btn.prop('disabled', false).text(original);
            if (data.success) {
                closeDeleteReqModal('RecordDeleteRequestModal');
                deleteReqNotify('Request sent', data.message || 'Delete request sent to the admin for permission.', 'success');
                refreshAfterDeleteRequest();
                RefreshRecordDeleteBadge(module);
            } else {
                $('#RecordDeleteError').text(data.message || 'Unable to send the delete request.').show();
            }
        },
        error: function () {
            $btn.prop('disabled', false).text(original);
            $('#RecordDeleteError').text('Something went wrong while sending the delete request.').show();
        }
    });
}

// "Delete Requests" button: admins give permission, everyone sees his requests.
function OpenRecordDeleteRequests(module) {
    deleteRequestModule = module;
    var admin = isRecordDeleteAdmin();
    $('#RecordDeleteListTitle').text(admin ? 'Delete Requests (Admin Permission)' : 'My Delete Requests');
    $('#RecordDeleteActionHead').toggle(admin);
    $('#RecordDeleteBody').html('<tr><td colspan="8" class="text-center">Loading...</td></tr>');
    $('#RecordDeleteEmpty').hide();
    openDeleteReqModal('RecordDeleteListModal');
    LoadRecordDeleteRequests();
}

function isRecordDeleteAdmin() {
    var flag = $('#btnRecordDeleteRequests').data('admin');
    return flag === true || flag === 'true';
}

function LoadRecordDeleteRequests() {
    $.ajax({
        type: 'GET',
        url: '/DeleteRequest/List',
        data: { module: deleteRequestModule },
        success: function (res) {
            var data = (res && typeof res === 'object') ? res : {};
            var rows = data.requests || [];
            var admin = data.isAdmin === true || isRecordDeleteAdmin();
            RenderRecordDeleteRequests(rows, admin);
            UpdateRecordDeleteBadge(rows);
        },
        error: function () {
            $('#RecordDeleteBody').html('<tr><td colspan="8" class="text-center text-danger">Unable to load delete requests.</td></tr>');
        }
    });
}

function RenderRecordDeleteRequests(rows, admin) {
    var body = '';

    $.each(rows || [], function (i, r) {
        var status = (r.Status || '').toString();
        var statusLower = status.toLowerCase();
        var statusClass = statusLower === 'pending' ? 'bg-warning text-dark'
            : (statusLower === 'approved' ? 'bg-success' : 'bg-danger');

        var action = '<span class="text-muted">-</span>';
        if (admin && statusLower === 'pending') {
            action = '<button type="button" class="btn btn-xs btn-success me-1" onclick="ReviewRecordDeleteRequest(' + r.RequestID + ', true)">' +
                     '<i class="fa fa-check"></i> Allow</button>' +
                     '<button type="button" class="btn btn-xs btn-danger" onclick="ReviewRecordDeleteRequest(' + r.RequestID + ', false)">' +
                     '<i class="fa fa-times"></i> Deny</button>';
        }

        body += '<tr>' +
            '<td>' + deleteReqEscape(r.RecordNo || ('#' + r.RecordID)) + '</td>' +
            '<td>' + deleteReqEscape(r.StudentName) + '</td>' +
            '<td>' + deleteReqEscape(r.ClassName) + '</td>' +
            '<td>' + deleteReqEscape(r.RequestedByEmail) + '</td>' +
            '<td>' + deleteReqEscape(r.Reason) + '</td>' +
            '<td>' + deleteReqEscape(r.RequestedOn) + '</td>' +
            '<td><span class="badge ' + statusClass + '">' + deleteReqEscape(status) + '</span>' +
                (r.ReviewRemarks ? '<br/><small class="text-muted">' + deleteReqEscape(r.ReviewRemarks) + '</small>' : '') +
                (r.ReviewedByEmail ? '<br/><small class="text-muted">by ' + deleteReqEscape(r.ReviewedByEmail) + '</small>' : '') +
            '</td>';
        if (admin) { body += '<td>' + action + '</td>'; }
        body += '</tr>';
    });

    if (!body) {
        $('#RecordDeleteBody').empty();
        $('#RecordDeleteEmpty').show();
    } else {
        $('#RecordDeleteEmpty').hide();
        $('#RecordDeleteBody').html(body);
    }
}

// Admin permission step: approve removes the record from the active list.
function ReviewRecordDeleteRequest(requestId, approve) {
    var remarks = window.prompt(approve
        ? 'Give permission to delete this record? Remarks (optional):'
        : 'Please enter the reason for denying this delete request:');

    if (remarks === null) { return; }
    remarks = $.trim(remarks || '');
    if (!approve && !remarks) { alert('A rejection reason is required.'); return; }
    if (approve && !window.confirm('The record will be removed from the active list (it stays in the deletion log). Continue?')) { return; }

    $.ajax({
        type: 'POST',
        url: '/DeleteRequest/Review',
        data: { requestId: requestId, approve: approve, remarks: remarks },
        success: function (res) {
            var data = (res && typeof res === 'object') ? res : {};
            if (data.success) {
                deleteReqNotify(approve ? 'Permission granted' : 'Rejected', data.message || '', 'success');
                LoadRecordDeleteRequests();
                refreshAfterDeleteRequest();
            } else {
                alert(data.message || 'Unable to process the delete request.');
            }
        },
        error: function (xhr) {
            var msg = 'Unable to process the delete request.';
            try { if (xhr.responseJSON && xhr.responseJSON.message) { msg = xhr.responseJSON.message; } } catch (e) { }
            alert(msg);
        }
    });
}

function UpdateRecordDeleteBadge(rows) {
    var $badge = $('#recordDeleteBadge');
    if (!$badge.length) { return; }

    var pending = 0;
    $.each(rows || [], function (i, r) {
        if ((r.Status || '').toString().toLowerCase() === 'pending') { pending++; }
    });

    if (pending > 0) { $badge.text(pending).show(); } else { $badge.hide(); }
}

function RefreshRecordDeleteBadge(module) {
    if (!$('#btnRecordDeleteRequests').length) { return; }
    $.ajax({
        type: 'GET',
        url: '/DeleteRequest/List',
        data: { module: module },
        success: function (res) {
            var data = (res && typeof res === 'object') ? res : {};
            UpdateRecordDeleteBadge(data.requests || []);
        }
    });
}

$(document).ready(function () {
    if (!$('#btnRecordDeleteRequests').length) { return; }

    var module = $('#btnRecordDeleteRequests').data('module');
    deleteRequestModule = module;

    RefreshRecordDeleteBadge(module);
    $('#btnRecordDeleteRequests').on('click', function () { OpenRecordDeleteRequests(module); });
    $('#SubmitRecordDelete').on('click', SubmitRecordDeleteRequest);
});
