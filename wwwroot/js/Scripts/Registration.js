$(document).ready(function () {
    loadPaymentMode();

    loadRegStatus();
    loadRegistration();
    //initRegistrationTable();
    //loadPaymentMode();
    loadFollowUpFRegistration();
    loadRegReceipt($('#RegID').val());
    loadRegAdvReceipt($('#RegID').val());

    // Add a close (X) button to every SweetAlert popup (this lib has no built-in one)
    (function () {
        if (typeof window.swal !== 'function') return;
        var baseSwal = window.swal;
        var injectCloseBtn = function () {
            var $modal = $('.swal-modal').first();
            if ($modal.length && $modal.find('.swal-close-btn').length === 0) {
                $('<button type="button" class="swal-close-btn" title="Close" aria-label="Close">&times;</button>')
                    .on('click', function () { window.swal.close(); })
                    .appendTo($modal);
            }
        };
        var swalWrapper = function () {
            var out = baseSwal.apply(this, arguments);
            setTimeout(injectCloseBtn, 0);
            setTimeout(injectCloseBtn, 150); // safety net for modal animation
            return out;
        };
        Object.keys(baseSwal).forEach(function (k) { swalWrapper[k] = baseSwal[k]; });
        window.swal = swalWrapper;
    })();
    $(function () {
        setTimeout(function () {
            $('.TEXTMESAGE').fadeOut('fast');
        }, 5000); // <-- time in milliseconds

    });
    $("#ShowRTEDetails").hide();
    $("input[name$='RTEStudent']").click(function () {
        var test = $(this).val();
        if (test == "1" || test == "true") {
            $("#ShowRTEDetails").show();
            $("#RTEStudentYes").val("true");

        }
        //$("#ShowRTEDetails" + test).show();
        if (test == "0" || test == "false") {
            $("#ShowRTEDetails").hide();
            $("#RTEStudentNo").val("false");

            $('#RTEBaseOn').val("");
            $('#RCertificate').val("");

        }
    });




    $("input[name$='Transport']").click(function () {
        var test = $(this).val();
        if (test == "1" || test == "true") {
            $("#TransportYes").val("true");

        }
        if (test == "0" || test == "false") {
            $("#TransportNo").val("false");

        }

    });
    function loadRegStatus() {
        $.ajax({
            type: "GET",
            url: "/Registration/loadRegStatus",
            contentType: "application/json",
            datatype: "json",
            success: function (data) {
                var data = JSON.parse(data);
                var s = '<option value="-1">Please Select a Status</option>';
                for (var i = 0; i < data.length; i++) {
                    s += '<option value="' + data[i].ID + '">' + data[i].Status + '</option>';
                }
                $("#Reg_status").html("");
                $("#Reg_status").append(s)
            },
            error: function (e) {
                console.log(' fail');
            }
        });
    }


    function removeTR(e) {
        e.parentElement.parentElement.remove()
    }
  
    $("#CSVDownloadReg").on("click", function () {
        downloadTableAsCSV("RegistrationData", "RegistrationData.csv");
    });

    $("#ExcelDownloadReg").on("click", function () {
        downloadTableAsExcel("RegistrationData", "RegistrationData.xlsx");
    });

    $("#PDFDownloadReg").on("click", function () {
        downloadTableAsPDF("RegistrationData", "RegistrationData.pdf");
    });


    if (typeof $.fn.select2 === 'undefined') {
        $.getScript('/plugins/select2/dist/js/select2.min.js', function () {
            $('#ddlDynamicColumns').select2({
                dropdownParent: $('#filterModal'), // 👈 This is required
                width: '100%',
                placeholder: 'Select columns',
                allowClear: true
            });
        });
    } else {
        $(".multiple-select2").select2({
            placeholder: "Select a Column"
        });
    }

   
    $('#applyFilterRegBtn').click(function () {
        loadRegistration();
        // Close modal
        $('#filterModal').modal('hide');
    });

})


//function loadRegistration() {
//    var selectedIds = $("#ddlDynamicColumns").val();
//    var columnIds = (selectedIds && selectedIds.length > 0) ? selectedIds.join(',') : null;
//    $.ajax({
//        type: "GET",
//        url: "/Registration/loadRegistration",
//        data: { selectedColumns: columnIds },
//        contentType: "application/json",
//        datatype: "json",
//        success: function (data) {
//            var response = JSON.parse(data);
//            var columns = response.Table;  // dataset1
//            var columnsName = response.Table1;
//            var data = response.Table2;

//            // ----- Destroy old DataTable -----
//            if ($.fn.DataTable.isDataTable('#RegistrationData')) {
//                $('#RegistrationData').DataTable().clear().destroy();
//            }

//            // --- Build Dropdown ---
//            var ddl = $("#ddlDynamicColumns");
//            ddl.empty();
//            if (columns && columns.length > 0) {
//                // Populate dropdown dynamically
//                $.each(columns, function (i, col) {
//                    ddl.append($("<option>", {
//                        value: col.ColumnID,
//                        text: col.DisplayName
//                    }));
//                });

//                // Preselect all column IDs from dataset1
//                var selectedIds = columnsName.map(c => c.ColumnID);
//                ddl.val(selectedIds).trigger("change");
//            } else {
//                // If no columns, show placeholder in dropdown
//                ddl.append($("<option>", {
//                    value: "",
//                    text: "Please select column",
//                    disabled: true,
//                    selected: true
//                }));
//            }

//            // --- Build Table Header ---
//            var header = "";
//            header += "<th>Action</th>";

//            $.each(columnsName, function (i, col) {
//                header += "<th>" + col.DisplayName + "</th>";
//            });
//            $("#DynamicGridHeaderReg").html(header);

//            // --- Build Table Body ---
//            var body = "";
//            $.each(data, function (i, row) {
//                body += "<tr>";

//                body += `
//    <td>
//        <i class="fa fa-pencil"
//           onclick="loadRegistrationData('${data[i].ID}')"
//           title="Edit"
//           style="cursor:pointer;"></i>&nbsp;

//        <i class="fa fa-print"
//           onclick="getRegData('${data[i].ID}')"
//           data-bs-toggle="modal"
//           data-bs-target="#DownloadReg"
//           title="Print Registration Form"
//           style="cursor:pointer;"></i><br/>

//        <i class="fa fa-money-check"
//           onclick="RegReceipt('${data[i].ID}')"
//           title="Registration Fees"
//           style="cursor:pointer;"></i>&nbsp;

//        <i class="fa fa-credit-card"
//           onclick="RegAdvReceipt('${data[i].ID}')"
//           title="Advanced Registration Fees"
//           style="cursor:pointer;"></i><br/>

//        <i class="fa fa-plus"
//           onclick="getRegStatusData('${data[i].ID}')"
//           data-bs-toggle="modal"
//           data-bs-target="#AddRegStatus"
//           title="Status"
//           style="cursor:pointer;"></i>&nbsp;

//        <i class="fa fa-tasks"
//           onclick="RegFollowUp('${data[i].ID}')"
//           title="Follow Up"
//           style="cursor:pointer;"></i><br/>

//        <i class="fa fa-check"
//           onclick="loadRegistrationConfirm('${data[i].ID}')"
//           data-bs-toggle="modal"
//           data-bs-target="#RegConfirm"
//           title="Admission Confirm"
//           style="cursor:pointer;"></i>&nbsp;

//        <i class="fa fa-upload"
//           onclick="RegDocumentUpload('${data[i].ID}')"
//           data-bs-toggle="modal"
//           data-bs-target="#DocumentUpload"
//           title="Document Upload"
//           style="cursor:pointer;"></i> &nbsp;


//             <i class="fa fa-eye"
//           onclick="RegDocumentShow('${data[i].ID}')"
//           title="Show Document"
//           style="cursor:pointer;"></i>&nbsp;
//           `;


//                if (data[i].EnqID != null && data[i].EnqID != 0) {
//                    body += `
//                        <br/>
//                        <i class="fa fa-undo"
//                            onclick="RevertRegistrationtoenquiry('${data[i].ID}')"
//                            data-bs-toggle="modal"
//                            data-bs-target="#AddAction"
//                            title="Revert to Enquiry"
//                            style="cursor:pointer;"></i> &nbsp;`;
//                }


//                body += "</td>";
//                // action column (static icons)
//                $.each(columnsName, function (j, col) {
//                    body += "<td>" + (row[col.ColumnName] || '') + "</td>";
//                });
//                body += "</tr>";
//            });
//            $("#DynamicGridBodyReg").html(body);
//            $('#RegistrationData').DataTable({
//                scrollY: "400px",        // 👈 Only table data scrolls
//                scrollX: true,
//                scrollCollapse: true,    // collapse empty space if few rows
//                paging: true,            // keep pagination working
//                searching: true,         // (optional)
//                info: true,              // show "Showing 1 to 10 of X entries"
//                lengthChange: true,      // "Show N entries" dropdown
//                fixedHeader: false  // IMPORTANT! Header must not be fixed

//            });
//        },
//        error: function (e) {
//            console.log(' fail');
//        }
//    });
//}


//$('#FilterReg').click(function () {
//    var FSession = $('#FSession').val()
//    var FStream = $('#FStream').val()
//    var Fclass = $('#Fclass').val()
//    var FAdmissionCategory = $('#FAdmissionCategory').val()
//    var startDate = $('#startDate').val()
//    var endDate = $('#endDate').val()
//    var FRegType = $('#FRegType').val()
//    var selectedIds = $("#ddlDynamicColumns").val();
//    var columnIds = (selectedIds && selectedIds.length > 0) ? selectedIds.join(',') : null;
//    if (FSession == -1) {
//        swal("Error", "Please select academic session", 'error');


//    }
//    else {
//        $.ajax({
//            type: "POST",
//            data: {
//                "FSession": FSession, "FStream": FStream, "Fclass": Fclass, "FAdmissionCategory": FAdmissionCategory, "startDate": startDate, "endDate": endDate, "FRegType": FRegType, "selectedColumns": columnIds
//            },
//            url: "/Registration/RegFilter",
//            success: function (data) {

//                var response = JSON.parse(data);
//                var columns = response.Table;  // dataset1
//                var columnsName = response.Table1;
//                var data = response.Table2;

//                // --- Build Dropdown ---
//                var ddl = $("#ddlDynamicColumns");
//                ddl.empty();
//                if (columns && columns.length > 0) {
//                    // Populate dropdown dynamically
//                    $.each(columns, function (i, col) {
//                        ddl.append($("<option>", {
//                            value: col.ColumnID,
//                            text: col.DisplayName
//                        }));
//                    });

//                    // Preselect all column IDs from dataset1
//                    var selectedIds = columnsName.map(c => c.ColumnID);
//                    ddl.val(selectedIds).trigger("change");
//                } else {
//                    // If no columns, show placeholder in dropdown
//                    ddl.append($("<option>", {
//                        value: "",
//                        text: "Please select column",
//                        disabled: true,
//                        selected: true
//                    }));
//                }

//                // --- Build Table Header ---
//                var header = "";
//                header += "<th>Action</th>";
//                $.each(columnsName, function (i, col) {
//                    header += "<th>" + col.DisplayName + "</th>";
//                });
//                $("#DynamicGridHeaderReg").html(header);

//                // --- Build Table Body ---
//                var body = "";
//                $.each(data, function (i, row) {
//                    body += "<tr>";

//                    body += `
//    <td>
//        <i class="fa fa-pencil"
//           onclick="loadRegistrationData('${data[i].ID}')"
//           title="Edit"
//           style="cursor:pointer;"></i>&nbsp;

//        <i class="fa fa-print"
//           onclick="getRegData('${data[i].ID}')"
//           data-bs-toggle="modal"
//           data-bs-target="#DownloadReg"
//           title="Print Registration Form"
//           style="cursor:pointer;"></i><br/>

//        <i class="fa fa-money-check"
//           onclick="RegReceipt('${data[i].ID}')"
//           title="Registration Fees"
//           style="cursor:pointer;"></i>&nbsp;

//        <i class="fa fa-credit-card"
//           onclick="RegAdvReceipt('${data[i].ID}')"
//           title="Advanced Registration Fees"
//           style="cursor:pointer;"></i><br/>

//        <i class="fa fa-plus"
//           onclick="getRegStatusData('${data[i].ID}')"
//           data-bs-toggle="modal"
//           data-bs-target="#AddRegStatus"
//           title="Status"
//           style="cursor:pointer;"></i>&nbsp;

//        <i class="fa fa-tasks"
//           onclick="RegFollowUp('${data[i].ID}')"
//           title="Follow Up"
//           style="cursor:pointer;"></i><br/>

//        <i class="fa fa-check"
//           onclick="loadRegistrationConfirm('${data[i].ID}')"
//           data-bs-toggle="modal"
//           data-bs-target="#RegConfirm"
//           title="Admission Confirm"
//           style="cursor:pointer;"></i>&nbsp;

//         <i class="fa fa-upload"
//           onclick="RegDocumentUpload('${data[i].ID}')"
//           data-bs-toggle="modal"
//           data-bs-target="#DocumentUpload"
//           title="Document Upload"
//           style="cursor:pointer;"></i>&nbsp;


//             <i class="fa fa-eye"
//           onclick="RegDocumentShow('${data[i].ID}')"
//           title="Show Document"
//           style="cursor:pointer;"></i>&nbsp;

//           `;




//                    if (data[i].EnqID != null && data[i].EnqID != 0) {
//                        body += `
//                        <br/>
//                        <i class="fa fa-undo"
//                            onclick="RevertRegistrationtoenquiry('${data[i].ID}')"
//                            data-bs-toggle="modal"
//                            data-bs-target="#AddAction"
//                            title="Revert to Enquiry"
//                            style="cursor:pointer;"></i> &nbsp;`;
//                    }


//                    body += "</td>";
//                    // action column (static icons)


//                    $.each(columnsName, function (j, col) {
//                        body += "<td>" + (row[col.ColumnName] || '') + "</td>";
//                    });
//                    body += "</tr>";
//                });
//                $("#DynamicGridBodyReg").html(body);
//                $('#RegistrationData').DataTable({
//                    scrollY: "400px",        // 👈 Only table data scrolls
//                    scrollCollapse: true,    // collapse empty space if few rows
//                    paging: true,            // keep pagination working
//                    searching: true,         // (optional)
//                    info: true,              // show "Showing 1 to 10 of X entries"
//                    lengthChange: true       // "Show N entries" dropdown
//                });
//                $('#RegFilterForm')[0].reset();


//                //var data = JSON.parse(data);
//                //var tr = "";
//                //if (data.length > 0) {
//                //    for (var i = 0; i < data.length; i++) {
//                //        tr = tr + "<tr>";
//                //        tr = tr + "<td>" + data[i].RegistrationNumber + "</td>";
//                //        tr = tr + "<td>" + data[i].DateOfReg + "</td>";
//                //        tr = tr + "<td>" + data[i].SessionName + "</td>";
//                //        tr = tr + "<td>" + data[i].StudentName + "</td>";
//                //        tr = tr + "<td>" + data[i].ClassName + "</td>";
//                //        tr = tr + "<td>" + data[i].FatherName + "</td>";
//                //        tr = tr + "<td>" + data[i].MotherName + "</td>";
//                //        tr = tr + "<td>" + data[i].Stu_Mobile + "</td>";
//                //        tr = tr + "<td>" + data[i].Status + "</td>";
//                //        tr = tr + '<td><i class="fa fa-pencil" onclick="loadRegistrationData(\'' + data[i].ID + '\')" aria-hidden="true" title="Edit"   style="cursor:pointer;"></i>&nbsp;&nbsp;&nbsp;&nbsp;<i data-bs-toggle="modal" data-bs-target="#DownloadReg" class="fa fa-print" onclick="getRegData(\'' + data[i].ID + '\')"  style="cursor:pointer;" aria-hidden="true" title="Print Registration Form"></i><br/><i class="fa fa-money-check" onclick="RegReceipt(\'' + data[i].ID + '\')" aria-hidden="true" title="Registration Fees"  style="cursor:pointer;"></i>&nbsp;&nbsp;&nbsp;&nbsp;<i class="fa fa-credit-card" onclick="RegAdvReceipt(\'' + data[i].ID + '\')" aria-hidden="true" title="Advanced Registration Fees"  style="cursor:pointer;"></i><br/><i data-bs-toggle="modal" data-bs-target="#AddRegStatus" class="fa fa-plus" onclick="getRegStatusData(\'' + data[i].ID + '\')" style="cursor:pointer;"  aria-hidden="true" title="Status"></i>&nbsp;&nbsp;&nbsp;&nbsp;<i class="fa fa-tasks" onclick="RegFollowUp(\'' + data[i].ID + '\')" aria-hidden="true" title="Follow Up"  style="cursor:pointer;"></i><br/><i data-bs-toggle="modal" data-bs-target="#RegConfirm" class="fa fa-check" onclick="loadRegistrationConfirm(\'' + data[i].ID + '\')"  style="cursor:pointer;" aria-hidden="true" title="Admission Confirm"></i> &nbsp;&nbsp;&nbsp;&nbsp; <i data-bs-toggle="modal" data-bs-target="" class="fa fa-file" onclick="" style="cursor:pointer;" aria-hidden="true" title="Document Upload"></i></td > ';

//                //        tr = tr + "</tr>";
//                //    }
//                //}
//                //else {
//                //    tr = tr + "<tr style='text-align: center;'><td colspan='5'>No data found</td ></tr >";
//                //}
//                //$('#RtbData').html(tr);
//                //$('#RegistrationData').DataTable();
//            }
//        })
//    }

//})


var regTable = null;
function initRegistrationTable() {

    if ($.fn.DataTable.isDataTable('#RegistrationData')) {
        $('#RegistrationData').DataTable().clear().destroy();
    }

    regTable = $('#RegistrationData').DataTable({
        processing: true,
        paging: true,
        searching: true,
        info: true,
        lengthChange: true,
        scrollY: "400px",
        scrollCollapse: true,
        scrollX: true,
        fixedHeader: true,
        autoWidth: false
    });
}
// ----- Offline save support: renderer for locally-saved (pending) registrations -----
if (window.OfflineSync) {
    OfflineSync.registerRowRenderer('#RegistrationData', function (rec, p) {
        var name = [p.FirstName, p.LastName].filter(Boolean).join(' ');
        return {
            cells: [
                '<span class="badge bg-warning text-dark">Pending Sync</span>',
                OfflineSync.escapeHtml(name || 'New Registration'),
                OfflineSync.escapeHtml(p.FatherName || ''),
                OfflineSync.escapeHtml(p.F_ContactNo || '')
            ],
            info: 'Registration saved OFFLINE on ' + OfflineSync.formatDate(rec.SavedAt) + ' — will be synced to the server database automatically when internet is restored.'
        };
    });
}

function buildRegistrationTable(response) {

    var columnsName = response.Table1;
    var data = response.Table2;

    // Filter data by selected session (topbar)
    // SP returns session NAME (e.g. '2018-2020'), so compare against SelectedSessionName cookie
    var filterSessionName = getCookie('SelectedSessionName') || '';
    if (filterSessionName && filterSessionName !== '-1') {
        data = data.filter(function (row) {
            var rowSession = String(row.Session || '').trim();
            return rowSession === filterSessionName.trim();
        });
    }

    if ($.fn.DataTable.isDataTable('#RegistrationData')) {
        $('#RegistrationData').DataTable().clear().destroy();
    }

    $('#DynamicGridHeaderReg').empty();
    $('#DynamicGridBodyReg').empty();

    // Fetch fees status for all registrations
    $.ajax({
        type: 'GET',
        url: '/Registration/GetRegFeesStatus',
        dataType: 'json',
        success: function (feesData) {
            var feesStatus = {};
            try {
                var parsed = typeof feesData === 'string' ? JSON.parse(feesData) : feesData;
                if (Array.isArray(parsed)) {
                    for (var i = 0; i < parsed.length; i++) {
                        feesStatus[parsed[i].RegistrationID] = {
                            paid: parsed[i].FeesPaid,
                            amount: parsed[i].FeesAmount
                        };
                    }
                }
            } catch (e) { console.log('Fees parse error:', e); }
            renderRegTable(columnsName, data, feesStatus);
        },
        error: function (e) { console.log('Fees API error:', e); renderRegTable(columnsName, data, {}); }
    });
}

function renderRegTable(columnsName, data, feesStatus) {

    let headerHtml = '<th>Action</th>';
    columnsName.forEach(col => {
        headerHtml += `<th>${col.DisplayName}</th>`;
    });
    headerHtml += '<th>Fees Paid</th>';
    $('#DynamicGridHeaderReg').html(headerHtml);

    let bodyHtml = '';
    data.forEach(row => {

        bodyHtml += '<tr>';

        bodyHtml += `<td>
    <i class="fa fa-pencil" 
       onclick="loadRegistrationData('${row.ID}')" 
       title="Edit" 
       style="cursor:pointer;"></i>&nbsp;

    <i class="fa fa-trash" 
       onclick="RequestRecordDelete('Registration', '${row.ID}')" 
       title="Delete (needs reason + admin permission)" 
       style="cursor:pointer;color:red;"></i>&nbsp;

    <i class="fa fa-check" 
       onclick="loadRegistrationConfirm('${row.ID}')" 
       data-bs-toggle="modal" 
       data-bs-target="#RegConfirm" 
       title="Admission Confirm" 
       style="cursor:pointer;"></i>`;

        if (row.EnqID) {
            bodyHtml += `&nbsp;<i class="fa fa-undo" 
           onclick="RevertRegistrationtoenquiry('${row.ID}')" 
           data-bs-toggle="modal" 
           data-bs-target="#AddAction" 
           title="Revert to Enquiry" 
           style="cursor:pointer;"></i>`;
        }

        bodyHtml += `</td>`;


        columnsName.forEach(col => {
            bodyHtml += `<td>${row[col.ColumnName] ?? ''}</td>`;
        });

        // Fees Paid column
        var feeInfo = feesStatus[row.ID];
        var fp = feeInfo ? feeInfo.paid : 'No';
        var fpAmt = feeInfo ? feeInfo.amount : 0;
        var fpBadge = '';
        if (fp === 'Yes') {
            fpBadge = '<span class="badge bg-success">Yes &nbsp; \u20B9' + fpAmt + '</span>';
        } else {
            fpBadge = '<span class="badge bg-secondary">No</span>';
        }
        bodyHtml += `<td>${fpBadge}</td>`;

        bodyHtml += '</tr>';
    });

    $('#DynamicGridBodyReg').html(bodyHtml);

    if ($.fn.DataTable.isDataTable('#RegistrationData')) {
        $('#RegistrationData').DataTable().clear().destroy();
    }
    regTable = $('#RegistrationData').DataTable({
        processing: true,
        paging: true,
        searching: true,
        info: true,
        lengthChange: true,
        scrollY: "400px",
        scrollCollapse: true,
        scrollX: true,
        fixedHeader: true,
        autoWidth: false
    });

    // Show locally-saved offline registrations in the listing (Pending Sync)
    if (window.OfflineSync) OfflineSync.injectPendingRows('#RegistrationData', 'StudentRegistration');
}

function getRegActionHtml(row) {

    let html = `
        <i class="fa fa-pencil" onclick="loadRegistrationData('${row.ID}')"></i>&nbsp;
        <i class="fa fa-print" onclick="getRegData('${row.ID}')"></i><br/>
        <i class="fa fa-money-check" onclick="RegReceipt('${row.ID}')"></i>&nbsp;
        <i class="fa fa-credit-card" onclick="RegAdvReceipt('${row.ID}')"></i><br/>
        <i class="fa fa-plus" onclick="getRegStatusData('${row.ID}')"></i>&nbsp;
        <i class="fa fa-tasks" onclick="RegFollowUp('${row.ID}')"></i><br/>
        <i class="fa fa-check" onclick="loadRegistrationConfirm('${row.ID}')"></i>&nbsp;
        <i class="fa fa-upload" onclick="RegDocumentUpload('${row.ID}')"></i>&nbsp;
        <i class="fa fa-eye" onclick="RegDocumentShow('${row.ID}')"></i>
    `;

    if (row.EnqID) {
        html += `<br/>
            <i class="fa fa-undo" onclick="RevertRegistrationtoenquiry('${row.ID}')"></i>
        `;
    }

    return html;
}

function loadRegistration() {

            var selectedIds = $("#ddlDynamicColumns").val();
    var columnIds = (selectedIds && selectedIds.length > 0) ? selectedIds.join(',') : null;
    showLoader();
            $.ajax({
                type: "GET",
                url: "/Registration/loadRegistration",
                data: { selectedColumns: columnIds },
                contentType: "application/json",
               datatype: "json",
        success: function (data) {

            var response = JSON.parse(data);

            buildRegistrationTable(response);
            hideLoader();
                },
                error: function (e) {
                    hideLoader();
}
    });
}
$('#FilterReg').click(function () {

        // Session is now from topbar dropdown (cookie)
        var FSession = getCookie('SelectedSessionId') || '0';
        var FStream = $('#FStream').val()
        var Fclass = $('#Fclass').val()
        var FAdmissionCategory = $('#FAdmissionCategory').val()
        var startDate = $('#startDate').val()
        var endDate = $('#endDate').val()
        var FRegType = $('#FRegType').val()
        var selectedIds = $("#ddlDynamicColumns").val();
        var columnIds = (selectedIds && selectedIds.length > 0) ? selectedIds.join(',') : null;

        showLoader();
        $.ajax({
            type: "POST",
            data: {
                "FSession": FSession, "FStream": FStream, "Fclass": Fclass, "FAdmissionCategory": FAdmissionCategory, "startDate": startDate, "endDate": endDate, "FRegType": FRegType, "selectedColumns": columnIds
            },
            url: "/Registration/RegFilter",
            success: function (data) {

                var response = JSON.parse(data);
                buildRegistrationTable(response);
                hideLoader();
            },
            error: function (e) {
                hideLoader();
            }
        });
    });


//$('#RegistrationData').DataTable({
//    serverSide: true,
//    processing: true,
//    ajax: {
//        url: "/Registration/GetRegServerSide",
//        type: "POST",
//        data: function (d) {
//            d.FSession = $('#FSession').val();
//            d.Fclass = $('#Fclass').val();
//        }
//    }
//});


function loadRegReceipt(id) {
    showLoader();
    $.ajax({
        type: "GET",
        url: "/Registration/loadRegReceipt",
        contentType: "application/json",
        datatype: "json",
        data: { id: id },
        success: function (data) {
            var data = JSON.parse(data);
            var tr = "";
            if (data.length > 0) {
                for (var i = 0; i < data.length; i++) {
                    tr = tr + "<tr>";
                    tr = tr + '<td><i data-bs-toggle="modal" data-bs-target="#DownloadRegReceipt" class="fa fa-print" onclick="getRegData(\'' + data[i].ID + '\')"  style="cursor:pointer;" aria-hidden="true" title="Download Reports"></i><i class="fa fa-trash" onclick="CancelRegReceipt(\'' + data[i].ID + '\')" aria-hidden="true" title="Cancel Receipt"   style="cursor:pointer;"></i><input type="hidden" id="RegistrationID" value="' + data[i].Reg_Id + '" /></td>';
                    tr = tr + "<td>" + data[i].ReceiptNo + "</td>";
                    tr = tr + "<td>" + data[i].date + "</td>";
                    tr = tr + "<td>" + data[i].AmountRecived + "</td>";
                    tr = tr + "<td>" + data[i].PaymentType + "</td>";
                    tr = tr + "<td>" + data[i].TranxID + "</td>";
                    tr = tr + "<td>" + data[i].Status + "</td>";
                    tr = tr + "</tr>";
                }
            }
            else {
                tr = tr + "<tr style='text-align: center;'><td colspan='5'>No data found</td ></tr >";
            }
            $('#tbDataR').html(tr);
            $('#RegReceipt').DataTable();
            hideLoader();
        },
        error: function (e) {
            hideLoader();
            console.log(' fail');
        }
    });
}

function loadRegAdvReceipt(id) {
    showLoader();
    $.ajax({
        type: "GET",
        url: "/Registration/loadRegAdvReceipt",
        contentType: "application/json",
        datatype: "json",
        data: { id: id },
        success: function (data) {
            var data = JSON.parse(data);
            var tr = "";
            if (data.length > 0) {
                for (var i = 0; i < data.length; i++) {
                    tr = tr + "<tr>";
                    tr = tr + '<td><i data-bs-toggle="modal" data-bs-target="#DownloadRegReceipt" class="fa fa-print" onclick="getRegData(\'' + data[i].ID + '\')"  style="cursor:pointer;" aria-hidden="true" title="Download Reports"></i><i class="fa fa-trash" onclick="CancelRegAdvancedReceipt(\'' + data[i].ID + '\')" aria-hidden="true" title="Cancel Receipt"   style="cursor:pointer;"></i><input type="hidden" id="RegistrationID" value="' + data[i].Reg_Id + '" /></td>';
                    tr = tr + "<td>" + data[i].ReceiptNo + "</td>";
                    tr = tr + "<td>" + data[i].date + "</td>";
                    tr = tr + "<td>" + data[i].AmountRecived + "</td>";
                    tr = tr + "<td>" + data[i].PaymentType + "</td>";
                    tr = tr + "<td>" + data[i].TranxID + "</td>";
                    tr = tr + "<td>" + data[i].Status + "</td>";
                    tr = tr + "</tr>";
                }
            }
            else {
                tr = tr + "<tr style='text-align: center;'><td colspan='5'>No data found</td ></tr >";
            }
            $('#tbDataRAdv').html(tr);
            $('#RegAdvFeesReceipt').DataTable();
            hideLoader();
        },
        error: function (e) {
            console.log(' fail');
            hideLoader();
        }
    });
}


function CancelRegReceipt(id) {
    $.ajax({
        type: "GET",
        url: "/Registration/CancelRegReceipt",
        data: { id: id },
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            if (data > 0) {
                $("#showp").show();
                $('#ptag').html("Receipt Cancel successfully.");
                setTimeout(function () {
                    $("#showp").hide();
                }, 2000);
            }
            else {
                $("#showp").show();
                $('#ptag').html("Error!Receipt is not canceled.");
                setTimeout(function () {
                    $("#showp").hide();
                }, 2000);
            }
            var id = $("#RegistrationID").val();
            loadRegReceipt(id);

        },
        error: function (e) {
            console.log(' fail');
        }
    });
}


function CancelRegAdvancedReceipt(id) {
    $.ajax({
        type: "GET",
        url: "/Registration/CancelRegAdvancedReceipt",
        data: { id: id },
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            if (data > 0) {
                $("#showp").show();
                $('#ptag').html("Receipt Cancel successfully.");
                setTimeout(function () {
                    $("#showp").hide();
                }, 2000);
            }
            else {
                $("#showp").show();
                $('#ptag').html("Error!Receipt is not canceled.");
                setTimeout(function () {
                    $("#showp").hide();
                }, 2000);
            }
            var id = $("#RegistrationID").val();
            loadRegAdvReceipt(id);

        },
        error: function (e) {
            console.log(' fail');
        }
    });
}

function RegFollowUp(id) {
    window.location.href = window.location.origin + "/Registration/RegFollowUp?Id=" + id;
}

function RegDocumentShow(id) {
    window.location.href = window.location.origin + "/Registration/RegDocumentShow?Id=" + id;
}

function RegReceipt(id) {
    window.location.href = window.location.origin + "/Registration/RegReceipt?Id=" + id;
}
function RegAdvReceipt(id) {
    window.location.href = window.location.origin + "/Registration/RegAdvancedReceipt?Id=" + id;
}

function loadRegistrationData(id) {
    // Loads a saved registration into the (simplified) form for editing
    showLoader();
    $.ajax({
        type: "GET",
        url: "/Registration/loadRegistrationData",
        contentType: "application/json",
        datatype: "json",
        data: { id: id },
        success: function (data) {
            var data = JSON.parse(data);
            var rec = data.Table[0];
            var lastSchool = (data.Table1 && data.Table1.length > 0) ? data.Table1[0] : null;

            $('#form1').show();
            $('#grid').hide();
            $('#addSchool').hide();
            $('#filterReg').hide();
            $('#ShowFilterReg').hide();
            $('#ExcelEnquiry').hide();
            $('#EnquirySheet').hide();
            $('#ExcelDownloadReg').hide();
            $('#CSVDownloadReg').hide();
            $('#PDFDownloadReg').hide();
            $('#btnSave').text("Update");

            $('#EnquiryID').val(rec.ID);
            $('#RegistrationNo').val(rec.RegistrationNo);
            $('#Fname').val(rec.FirstName);
            $('#Mname').val(rec.MiddleName);
            $('#Lname').val(rec.LastName);
            $('#SDOB').val(rec.DOB);
            $('#Saadhar').val(rec.AadharNo);
            $('#Aclass').val(rec.Class);
            $('#Fathername').val(rec.FatherName);
            $('#F_ContactNo').val(rec.F_ContactNo);
            $('#F_Email').val(rec.F_Email);
            $('#MotherName').val(rec.MotherName);
            $('#M_ContactNo').val(rec.M_ContactNo);
            $('#M_Email').val(rec.M_Email);
            $('#PrevSchoolName').val(lastSchool ? lastSchool.LSchoolName : '');
            $('#PrevClass').val(lastSchool ? lastSchool.LastClassName : '');
            // Fee fields record NEW payments only; leave empty on edit
            $('#RegFeeAmount').val('');
            $('#RegPaymentMode').val('-1');
            $('#RegFeeRemarks').val('');

            loadPaymentHistory(rec.ID);
            // Class fee + enquiry discount for this registration. The amount box is
            // filled only while nothing has been paid yet (new registration still
            // waiting for its registration fee).
            refreshRegFeeQuote(rec.Class, rec.ID, 'unpaid');
            hideLoader();
        },
        error: function (e) {
            hideLoader();
            swal("Error", "Could not load registration data.", "error");
        }    });
}

function loadPaymentHistory(id) {
    // Loads the fee receipts (registration + advanced) for a registration into #PaymentHistory
    var rows = [];
    $.when(
        $.getJSON('/Registration/loadRegReceipt', { id: id }),
        $.getJSON('/Registration/loadRegAdvReceipt', { id: id })
    ).done(function (regData, advData) {
        var reg = JSON.parse(regData[0]);
        var adv = JSON.parse(advData[0]);
        for (var i = 0; i < reg.length; i++) {
            rows.push({ r: reg[i], type: 'Registration Fee' });
        }
        for (var j = 0; j < adv.length; j++) {
            rows.push({ r: adv[j], type: 'Advanced Fee' });
        }
        renderPaymentHistory(rows);
    }).fail(function () {
        renderPaymentHistory([]);
    });
}

function renderPaymentHistory(rows) {
    var tbody = $('#PaymentHistory tbody');
    tbody.html('');
    if (!rows || rows.length === 0) {
        $('#paymentHistoryCard').show();
        $('#paymentHistoryEmpty').show();
        return;
    }
    $('#paymentHistoryEmpty').hide();
    for (var i = 0; i < rows.length; i++) {
        var r = rows[i].r;
        tbody.append(
            '<tr>' +
            '<td>' + (r.ReceiptNo || '') + '</td>' +
            '<td>' + (r.date || '') + '</td>' +
            '<td>' + rows[i].type + '</td>' +
            '<td>' + (r.AmountRecived || '') + '</td>' +
            '<td>' + (r.PaymentType || '') + '</td>' +
            '<td>' + (r.TranxID || '') + '</td>' +
            '<td>' + (r.Status || '') + '</td>' +
            '</tr>'
        );
    }
    $('#paymentHistoryCard').show();
}

function getRegStatusData(id) {
    $.ajax({
        type: "GET",
        url: "/Registration/getRegStatusData",
        contentType: "application/json",
        datatype: "json",
        data: { id: id },
        success: function (data) {
            var data = JSON.parse(data);
            $('#RegID').val(data[0].ID);
            $('#Reg_status').val(data[0].Status);
            $('#Reg_Remarks').val(data[0].Remark);
        },
        error: function (e) {
            console.log(' fail');
        }
    });
}

function RegDocumentUpload(id) {
    $.ajax({
        type: "GET",
        url: "/Registration/getRegDocumentUpload",
        contentType: "application/json",
        datatype: "json",
        data: { id: id },
        success: function (data) {
            var data = JSON.parse(data);
            $('#RegistrationID').val(data[0].RegistrationID);
            $('#StudentID').val(data[0].studentID);
            $('#AdmissionID').val(data[0].AdmissionID);

            var tbody = '';
            for (var i = 0; i < data.length; i++) {
                tbody += `<tr>
                    <td>${data[i].DocumentName}</td>
                    <td>${data[i].IsRequired ? "Yes" : "No"}</td>
                    <td>
                        <input type="file" class="form-control document-file" accept=".jpg,.jpeg,.png,.gif,.pdf" data-docid="${data[i].DocumentID}" onchange="previewFile(this)" data-docname="${data[i].DocumentName}" data-required="${data[i].IsRequired}" />
                         </td>
                    <td class="preview-cell"></td>
                </tr>`;
            }
            $('#RegDocumentsTable tbody').html(tbody);

        },
        error: function (e) {
            console.log(' fail');
        }
    });
}






function SaveDocuments() {

    var formData = new FormData();
    var registrationId = $("#RegistrationID").val();
    var AdmissionID = $("#AdmissionID").val();
    var studentID = $("#StudentID").val();

    var isValid = true;

    formData.append("RegistrationId", registrationId);
    formData.append("StudentId", studentID);
    formData.append("AdmissionID", AdmissionID);

    $(".document-file").each(function () {
        var isRequired = $(this).data("required");   
        var documentId = $(this).data("docid");
        var documentName = $(this).data("docname");
        var file = this.files[0];

        if (isRequired === true && !file) {
            $(this).siblings(".validation-msg").removeClass("d-none");
            isValid = false;
        } else {
            $(this).siblings(".validation-msg").addClass("d-none");
        }

        if (file) {
            formData.append("Files", file);
            formData.append("DocumentIds", documentId);
            formData.append("DocumentNames", documentName);
        }
    });
    if (!isValid) {
        alert("Please upload all required documents.");
        return;
    }
    $.ajax({
        url: "/Registration/UploadDocuments",
        type: "POST",
        data: formData,
        contentType: false,
        processData: false,
        success: function (res) {
            alert(res.message);
            $("#DocumentUpload").modal('hide');
        },
        error: function () {
            alert("Upload failed");
        }
    });
}


function RegDocumentDownload(id) {
    $.ajax({
        type: "GET",
        url: "/Registration/RegDocumentDownload",
        data: { id: id },
        success: function (response) {

            var data = JSON.parse(response);
            var tbody = "";

            for (var i = 0; i < data.length; i++) {

                if (!data[i].FolderFilePath) continue;

                var FolderFilePath = data[i].FolderFilePath;

                tbody += `<tr data-path="${FolderFilePath}">
                             <td>${data[i].DocumentName}</td>
                             <td class="preview-cell"> ${getExistingPreview(FolderFilePath)} </td>
                             <td>  <a href="${FolderFilePath}"  class="btn btn-sm btn-success" download> Download </a> </td>
                          </tr>`;
            }

            $("#RegDocumentsTable tbody").html(tbody);
        },
        error: function () {
            console.log("Failed to load documents");
        }
    });
}


function downloadAllDocuments() {

    var files = [];

    $("#RegDocumentsTable tbody tr").each(function () {
        var path = $(this).attr("data-path");
        if (path) {
            files.push(path);
        }
    });

    if (files.length === 0) {
        alert("No documents available to download.");
        return;
    }

    $.ajax({
        type: "POST",
        url: "/Registration/DownloadAll",
        contentType: "application/json",
        data: JSON.stringify(files),
        xhrFields: {
            responseType: 'blob'
        },
        success: function (blob) {

            var link = document.createElement('a');
            link.href = window.URL.createObjectURL(blob);
            link.download = "Documents.zip";
            link.click();
        },
        error: function () {
            alert("Failed to download documents.");
        }
    });
}




function getRegData(id) {
    $('#RegID').val(id);
    //$.ajax({
    //    type: "GET",
    //    url: "/Enquiry/getRegData",
    //    contentType: "application/json",
    //    datatype: "json",
    //    data: { id: id },
    //    success: function (data) {
    //        var data = JSON.parse(data);
    //        $('#RegID').val(data[0].ID);
    //    },
    //    error: function (e) {
    //        console.log(' fail');
    //    }
    //});
}

$('#SaveRegStatus').click(function () {
    var Reg_status = $('#Reg_status').val()
    var Reg_Remarks = $('#Reg_Remarks').val()
    var ID = $('#RegID').val()
    $.ajax({
        type: "POST",
        data: {
            "Reg_status": Reg_status, "ID": ID, "Reg_Remarks": Reg_Remarks
        },
        url: "/Registration/SaveRegStatus",
        success: function (data) {
            swal({
                title: "Status Updated",
                text: "Status Updated",
                icon: "success",
                button: "Okk",
            });
            $('#AddRegStatus').modal('hide');
        }
    })
})



function RevertRegistrationtoenquiry(id) {
    var AddActionId = $('#AddActionId').val(id)
    ids = AddActionId.val();
    swal({
        title: 'Are you sure?',
        text: 'Are you sure you want to move this registration back to enquiry?',
        icon: 'info',
        buttons: {
            confirm: {
                text: 'Yes',
                value: true,
                visible: true,
                className: 'btn btn-primary',
                closeModal: true,
                timer: 10000

            },
            cancel: {
                text: 'No',
                value: null,
                visible: true,
                className: 'btn btn-default',
                closeModal: true,
            }

        }
    }).then(function (result) {
        if (result) {
            $.ajax({
                url: "/Registration/RevertRegistrationtoenquiry",
                type: "POST",
                data: { "ids": AddActionId.val() },
                success: function (data) {
                    if (data > 0) {
                        swal({
                            icon: 'success',

                        });
                        loadRegistration()
                    }
                    else {
                        swal("Error", "Something went Wrong", 'error');
                    }

                }
            });
        }
    },
        function (dismiss) {
            if (dismiss == 'cancel') {
                swal(
                    'Cancelled',
                    'Your imaginary file is safe :)',
                    'error')
            }
        });
}


$('#DownloadRegPDFform').click(function () {
    var report = $('#DownloadRegPDFform').val()

    var url = window.location.origin + "/Registration/DownloadRegPDFform?report=" + report
    var windowName = "popUp";//$(this).attr("name");
    var windowSize = ["10", "500"]

    window.open(url, windowName, windowSize);

    event.preventDefault();
});


$('#DownloadregPDF').click(function () {
    var ID = $('#RegID').val()

    var report = $('#DownloadregPDF').val()

    var url = window.location.origin + "/Registration/RegistrationDownload?Id=" + ID + "&report=" + report
    var windowName = "popUp";//$(this).attr("name");
    var windowSize = ["10", "500"]

    window.open(url, windowName, windowSize);

    event.preventDefault();
});

$('#DownloadregDOC').click(function () {
    var ID = $('#RegID').val()
    var report = $('#DownloadregDOC').val()
    var url = window.location.origin + "/Registration/RegistrationDownload?Id=" + ID + "&report=" + report
    var windowName = "popUp";
    var windowSize = ["10", "500"]
    window.open(url, windowName, windowSize);
    event.preventDefault();
});


function loadRegFollowUpGrid(id) {
    showLoader();
    $.ajax({
        type: "GET",
        url: "/Registration/loadRegFollowUpGrid",
        contentType: "application/json",
        datatype: "json",
        data: { id: id },
        success: function (data) {
            var data = JSON.parse(data);
            var tr = "";
            if (data.length > 0) {
                for (var i = 0; i < data.length; i++) {
                    tr = tr + "<tr>";
                    tr = tr + "<td>" + data[i].CommunicationType + "</td>";
                    tr = tr + "<td>" + data[i].Comments + "</td>";
                    tr = tr + "<td>" + data[i].FollowDate + "</td>";
                    tr = tr + "<td>" + data[i].CommunicatedBy + "</td>";
                    if (data[i].ScheduleNC == true) {
                        tr = tr + "<td>" + "Yes" + "</td>";
                    }
                    else {
                        tr = tr + "<td>" + "No" + "</td>";
                    }
                    tr = tr + "<td>" + data[i].Purpose + "</td>";
                    tr = tr + "<td>" + data[i].AssignTo + "</td>";
                    tr = tr + "<td>" + data[i].DateAndTime + "</td>";
                    tr = tr + "</tr>";
                }
            }
            else {
                tr = tr + "<tr style='text-align: center;'><td colspan='5'>No data found</td ></tr >";
            }
            $('#RegFData').html(tr);
            $('#RegFollowup').DataTable();
            hideLoader();

        },
        error: function (e) {
            hideLoader();
            console.log(' fail');
        }
    });
}

function loadRegistrationConfirm(id) {
    $.ajax({
        type: "GET",
        url: "/Registration/loadRegistrationConfirm",
        contentType: "application/json",
        datatype: "json",
        data: { id: id },
        success: function (data) {
            var data = JSON.parse(data);
            $('#RegID').val(data[0].ID);
            $('#RLastAdmNo').text(data[0].AdmissionNo);
            $('#RAdmissionNo').val(data[0].GenAdmissionNo);
            $('#RegistrationNumber').text(data[0].RegistrationNumber);
            $('#RegConStream').text(data[0].StreamName);
            $('#StudentName').text(data[0].StudentName);
            $('#RAdmissionClass').text(data[0].ClassName);
            $('#RAdmissionCategory').text(data[0].CategoryName);
            // Fetch actual fees from RegistrationFees table
            $.ajax({
                type: 'GET',
                url: '/Registration/GetRegFeesStatus',
                dataType: 'json',
                success: function (feesData) {
                    try {
                        var parsed = typeof feesData === 'string' ? JSON.parse(feesData) : feesData;
                        var feeInfo = null;
                        if (Array.isArray(parsed)) {
                            feeInfo = parsed.find(function (f) { return f.RegistrationID == data[0].ID; });
                        }
                        if (feeInfo && feeInfo.FeesPaid === 'Yes') {
                            $('#RegFeesPaid').html('<span class="badge bg-success">Yes &nbsp; \u20B9' + feeInfo.FeesAmount + '</span>');
                        } else {
                            $('#RegFeesPaid').html('<span class="badge bg-secondary">No</span>');
                        }
                    } catch (e) {
                        $('#RegFeesPaid').html('<span class="badge bg-secondary">No</span>');
                    }
                },
                error: function () {
                    $('#RegFeesPaid').html('<span class="badge bg-secondary">No</span>');
                }
            });
        },
        error: function (e) {
            console.log(' fail');
        }
    });
}

$('#RegConfirmData').click(function () {

    var ID = $('#RegID').val()
    var RAdmissionNo = $('#RAdmissionNo').val()
    var RAdmissionRemark = $('#RAdmissionRemark').val()
    $.ajax({
        type: "POST",
        data: {
            "ID": ID, "RAdmissionNo": RAdmissionNo, "RAdmissionRemark": RAdmissionRemark
        },
        url: "/Registration/RegConfirmData",
        success: function (data) {
            if (data > 0) {
                swal({
                    title: "Record Saved",
                    text: "Record Saved successfully",
                    icon: "success",
                    button: "Okk",
                });
            }
            else {
                swal("Error", "Something went Wrong", 'error');
            }
            loadRegistration();
            $('#RegConfirm').modal('hide');
        }
    })

})







function loadFollowUpFRegistration() {
    showLoader();
    $.ajax({
        type: "GET",
        url: "/Registration/loadFollowUpFRegistration",
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);

            // Show only the session selected in the topbar (SP returns session NAME)
            var fuSessionName = getCookie('SelectedSessionName') || '';
            if (fuSessionName && fuSessionName !== '-1') {
                data = data.filter(function (row) {
                    return String(row.SessionName || '').trim() === fuSessionName.trim();
                });
            }

            var tr = "";

            var now = new Date();
            var day = ('0' + now.getDate()).slice(-2);
            var month = ('0' + (now.getMonth() + 1)).slice(-2);
            var today = now.getFullYear() + '-' + month + '-' + day;

            if (data.length > 0) {
                for (var i = 0; i < data.length; i++) {
                    var status = '';
                    var followDate = data[i].SNCDate ? data[i].SNCDate.substring(0, 10) : '';
                    if (followDate) {
                        if (followDate < today) {
                            status = 'Overdue';
                        } else if (followDate > today) {
                            status = 'Future';
                        } else {
                            status = 'Today';
                        }
                    }

                    tr += '<tr data-status="' + status + '">';
                    tr += '<td>' + (data[i].RegistrationNo || '') + '</td>';
                    tr += '<td>' + (data[i].StudentName || '') + '</td>';
                    tr += '<td>' + (data[i].Stu_Mobile || '') + '</td>';
                    tr += '<td>' + (data[i].ClassName || '') + '</td>';
                    tr += '<td>' + (data[i].FollowDate || '') + '</td>';
                    tr += '<td>' + (data[i].Purpose || '') + '</td>';
                    tr += '<td>' + (data[i].SNCDate || '') + '</td>';
                    tr += '<td><i class="fa fa-pencil" onclick="RegFollowUp(\'' + data[i].ID + '\')" title="Follow Up" style="cursor:pointer;"></i></td>';
                    tr += '</tr>';
                }
            }

            $('#tbRegFFollowUPR').html(tr);
            $('#FollowUPFilterR').DataTable({
                destroy: true,
                language: {
                    emptyTable: 'No data found'
                }
            });
            hideLoader();
        },
        error: function (e) {
            hideLoader();
            console.log(' fail');
        }
    });
}

var activeFollowUpFilter = null;
var followUpFilterRegistered = false;

function registerFollowUpFilter() {
    if (followUpFilterRegistered) return;
    if (typeof $.fn.dataTable === 'undefined') return;

    $.fn.dataTable.ext.search.push(function (settings, data, dataIndex) {
        if (settings.nTable.id !== 'FollowUPFilterR') return true;
        if (!activeFollowUpFilter) return true;
        var row = settings.aoData[dataIndex].nTr;
        var rowStatus = $(row).attr('data-status');
        return rowStatus === activeFollowUpFilter;
    });

    followUpFilterRegistered = true;
}

$('#badgeOverdue').click(function () {
    registerFollowUpFilter();
    activeFollowUpFilter = (activeFollowUpFilter === 'Overdue') ? null : 'Overdue';
    $('#FollowUPFilterR').DataTable().draw();
    updateBadgeActiveState();
});

$('#badgeToday').click(function () {
    registerFollowUpFilter();
    activeFollowUpFilter = (activeFollowUpFilter === 'Today') ? null : 'Today';
    $('#FollowUPFilterR').DataTable().draw();
    updateBadgeActiveState();
});

$('#badgeFuture').click(function () {
    registerFollowUpFilter();
    activeFollowUpFilter = (activeFollowUpFilter === 'Future') ? null : 'Future';
    $('#FollowUPFilterR').DataTable().draw();
    updateBadgeActiveState();
});

function updateBadgeActiveState() {
    $('#badgeOverdue, #badgeToday, #badgeFuture').removeClass('badge-active');
    if (activeFollowUpFilter === 'Overdue') $('#badgeOverdue').addClass('badge-active');
    if (activeFollowUpFilter === 'Today') $('#badgeToday').addClass('badge-active');
    if (activeFollowUpFilter === 'Future') $('#badgeFuture').addClass('badge-active');
}

function parseDateDDMMYYYY(str) {
    if (!str) return null;
    var parts = str.split(/[\/\-]/);
    if (parts.length < 3) return null;
    var day = parseInt(parts[0], 10);
    var month = parseInt(parts[1], 10) - 1;
    var year = parseInt(parts[2], 10);
    if (isNaN(day) || isNaN(month) || isNaN(year)) return null;
    var d = new Date(year, month, day);
    d.setHours(0, 0, 0, 0);
    return d;
}
$('#saveRegSibling').click(function () {

    $("#showRegSibling").show();

    var SName = $('#SName').val()

    if ($('#Sclass').val() == -1) {
        var Sclass = ''
    }
    else {
        var Sclass = $('select#Sclass option:selected').text()
    }
    if ($('#SRelation').val() == -1) {
        var SRelation = ''
    }
    else {
        var SRelation = $('select#SRelation option:selected').text()
    }


    var tr = "";
    tr = tr + "<tr><td>" + SName + "</td>";
    /*    tr = tr + "<td>" + Sclass + "<input type='hidden' id='abc' value='" + $('#Sclass').val() +"/>'</td>";*/
    tr = tr + "<td>" + Sclass + "</td>";
    tr = tr + "<td>" + SRelation + "</td>";


    tr = tr + '<td><i class="fa fa-trash"  aria-hidden="true" title="Delete" onclick="removeTR(this)"  style="cursor:pointer;"></i></td></tr>';

    tr = tr + "</tr>";

    $('#tbRegsibdata').append(tr);
    $('#SName').val('')
    $('#Sclass').val(-1)
    $('#SRelation').val(-1)
    /*    $('#RSiblingtbData').DataTable();*/

})


$('#saveRegLastSchool').click(function () {

    $("#showRegLastSchool").show();

    var LSchoolName = $('#LSchoolName').val()
    var LAddress = $('#LAddress').val()
    if ($('#Lclass').val() == -1) {
        var Lclass = ''
    }
    else {
        var Lclass = $('select#Lclass option:selected').text()
    }
    var LYear = $('#LYear').val()
    var MMarks = $('#MMarks').val()
    var PMarks = $('#PMarks').val()
    var Percentage = $('#Percentage').val()
    if ($('#Board').val() == -1) {
        var Board = ''
    }
    else {
        var Board = $('select#Board option:selected').text()
    }

    var tr = "";
    tr = tr + "<tr><td>" + LSchoolName + "</td>";
    tr = tr + "<td>" + LAddress + "</td>";
    tr = tr + "<td>" + Lclass + "</td>";
    tr = tr + "<td>" + LYear + "</td>";
    tr = tr + "<td>" + MMarks + "</td>";
    tr = tr + "<td>" + PMarks + "</td>";
    tr = tr + "<td>" + Percentage + "</td>";
    tr = tr + "<td>" + Board + "</td>";


    tr = tr + '<td><i class="fa fa-trash"  aria-hidden="true" title="Delete" onclick="removeTR(this)"  style="cursor:pointer;"></i></td></tr>';

    tr = tr + "</tr>";

    $('#tbRegLastSchooldata').append(tr);
    $('#LSchoolName').val('')
    $('#LAddress').val('')
    $('#Lclass').val('-1')
    $('#LYear').val('')
    $('#MMarks').val('')
    $('#PMarks').val('')
    $('#Percentage').val('')
    $('#Board').val('-1')
    /*    $('#RSiblingtbData').DataTable();*/

})


$("#btnSave").click(function () {
    // Class dropdown check: a Class must be selected before saving
    // (Parsley's required can't catch this because the placeholder option has value "-1", not empty)
    var classVal = $('#Aclass').val();
    if (!classVal || classVal == '-1' || classVal == '0') {
        swal("Error", "Please select a Class before saving.", "error");
        return;
    }
    // Fee and Payment Mode are optional — saved if provided, skipped if empty
    $("#ddlCountry").removeAttr("disabled");
    $("#ddlState").removeAttr("disabled");
    $("#ddlCity").removeAttr("disabled");

    var array1 = [];
    var array2 = [];
    var table1 = $("#tbRegsibdata");
    var table2 = $("#tbRegLastSchooldata");

    var rowLength1 = $("#tbRegsibdata tr").length;
    var rowLength2 = $("#tbRegLastSchooldata tr").length;
    var rowNumber1 = 0;
    var rowNumber = 0;
    if (rowLength1 > 0) {
        for (var i = 0; i < rowLength1; i++) {
            // var a = table[0].rows[rowNumber].cells[columnNumber].innerHTML;

            var row = table1[0].rows[rowNumber1].cells[0].innerHTML + '##' + table1[0].rows[rowNumber1].cells[1].innerHTML + '##' + table1[0].rows[rowNumber1].cells[2].innerHTML

            array1.push(row)
            rowNumber1++;

        }
        $('#RegSibling').val(array1);
    }
    if (rowLength2 > 0) {
        for (var i = 0; i < rowLength2; i++) {
            // var a = table[0].rows[rowNumber].cells[columnNumber].innerHTML;

            var row = table2[0].rows[rowNumber].cells[0].innerHTML + '##' + table2[0].rows[rowNumber].cells[1].innerHTML + '##' + table2[0].rows[rowNumber].cells[2].innerHTML + '##' + table2[0].rows[rowNumber].cells[3].innerHTML + '##' + table2[0].rows[rowNumber].cells[4].innerHTML + '##' + table2[0].rows[rowNumber].cells[5].innerHTML + '##' + table2[0].rows[rowNumber].cells[6].innerHTML + '##' + table2[0].rows[rowNumber].cells[7].innerHTML

            array2.push(row)
            rowNumber++;
        }
        $('#RegLastSchool').val(array2);
    }

    $("#enqForm").submit();

});

// Legacy direct delete (no longer used by the grid: deletion now goes through
// RequestRecordDelete in DeleteRequest.js so a reason and an admin permission
// are always required).
function DeleteRegistration(id) {
    swal({
        title: 'Are you sure?',
        text: 'This registration will be removed from the active list and kept in the Deleted Records archive.',
        icon: 'warning',
        closeOnClickOutside: true,
        closeOnEsc: true,
        buttons: {
            cancel: { text: 'Cancel', value: null, visible: true, className: 'btn btn-default', closeModal: true },
            confirm: { text: 'Yes, delete', value: true, visible: true, className: 'btn btn-danger', closeModal: true }
        }
    }).then(function (result) {
        if (result) {
            $.ajax({
                type: 'POST',
                url: '/Registration/DeleteRegistration',
                data: { id: id },
                success: function (data) {
                    if (data > 0) {
                        swal({ title: 'Deleted', text: 'Registration deleted successfully.', icon: 'success', button: 'OK' });
                        loadRegistration();
                    } else {
                        swal('Error', 'Could not delete registration.', 'error');
                    }
                },
                error: function () {
                    swal('Error', 'Something went wrong.', 'error');
                }
            });
        }
    }).catch(function () { /* popup dismissed (Esc / outside click / close X) — do nothing */ });
}

function regFeeMoney(value) {
    return '\u20B9' + (parseFloat(value) || 0).toFixed(2);
}

// Shows the class registration fee, the enquiry discount (amount + status) and
// the amount payable. When applyToAmount is true the fee box is filled with
// the payable amount (class fee minus an approved discount).
function refreshRegFeeQuote(classId, regId, applyToAmount) {
    if (!classId || classId === '-1') {
        $('#RegFeeQuoteRow, #RegFeeQuoteGap').hide();
        if (applyToAmount) $('#RegFeeAmount').val('');
        return;
    }
    $.ajax({
        type: 'GET',
        url: '/Registration/GetRegistrationFeeQuote',
        data: { classId: classId, regId: regId || 0 },
        dataType: 'json',
        success: function (data) {
            var q = null;
            try { q = typeof data === 'string' ? JSON.parse(data) : data; } catch (e) { q = null; }
            if (!q) {
                $('#RegFeeQuoteRow, #RegFeeQuoteGap').hide();
                if (applyToAmount) $('#RegFeeAmount').val('');
                return;
            }
            var payable = parseFloat(q.payable) || 0;
            var fillAmount = applyToAmount === true
                || (applyToAmount === 'unpaid' && (parseFloat(q.paid) || 0) <= 0 && !q.admissionCreated);
            if (fillAmount) {
                $('#RegFeeAmount').val(payable > 0 ? payable : '');
            }
            $('#RegFeeBase').text(regFeeMoney(q.fee));
            $('#RegFeePayable').text(regFeeMoney(q.payable));

            var status = q.discountStatus || 'None';
            if ((parseFloat(q.discountRequested) || 0) > 0 || status !== 'None') {
                $('#RegFeeDiscountWrap').show();
                $('#RegFeeDiscount').text(regFeeMoney(q.discountRequested));
                var badge = $('#RegFeeDiscountStatus');
                badge.text(status);
                badge.removeClass('bg-secondary bg-warning text-dark bg-success');
                if (status === 'Approved') {
                    badge.addClass('bg-success');
                    $('#RegFeeDiscountNote').text('deducted from the payable fee');
                } else if (status === 'Pending') {
                    badge.addClass('bg-warning text-dark');
                    $('#RegFeeDiscountNote').text('waiting for admin approval \u2014 not deducted yet');
                } else {
                    badge.addClass('bg-secondary');
                    $('#RegFeeDiscountNote').text('not deducted');
                }
            } else {
                $('#RegFeeDiscountWrap').hide();
            }

            if ((parseFloat(q.paid) || 0) > 0) {
                $('#RegFeePaidWrap').show();
                $('#RegFeePaid').text(regFeeMoney(q.paid));
            } else {
                $('#RegFeePaidWrap').hide();
            }
            if (q.admissionCreated) $('#RegFeeAdmissionWrap').show(); else $('#RegFeeAdmissionWrap').hide();

            $('#RegFeeQuoteRow, #RegFeeQuoteGap').show();
        },
        error: function () {
            $('#RegFeeQuoteRow, #RegFeeQuoteGap').hide();
            if (applyToAmount) $('#RegFeeAmount').val('');
        }
    });
}

// Auto-fetch the class-wise registration fee when a class is selected
$(document).on('change', '#Aclass', function () {
    var classId = $(this).val();
    var regId = $('#EnquiryID').val() || 0;
    refreshRegFeeQuote(classId, regId, true);
});

