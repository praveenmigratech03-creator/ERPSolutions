/////////////////////******** FeeHead Section REMOVED ********///////////////
// NOTE: Fee Head grid, edit, and delete logic now lives ONLY inside
// FeeHead.cshtml (LoadFeeHeadList / EditFeeHead / DeleteFeeHeadRow).
// This duplicate block (loadFeeHeadGrid / getHeadData / DeleteFeeHeadData)
// was removed because it targeted the SAME table (#FeeHeadDetails /
// #tbFeeHeadData) without destroying the DataTable instance first,
// causing a cache conflict: deleted rows appeared to vanish entirely,
// and adding a new record brought back a stale cached listing.
// If you need this logic again, use the version inside FeeHead.cshtml
// (it already does the correct isDataTable() -> clear().destroy() check).

// function htmlEncode(value) {
//     if (!value) return '';
//     return $('<div/>').text(value).html();
// }
// function Clear() {
//     $('#btnSave').show();
//     $('#btnUpdate').hide();
//     $('#divInstalldetail').hide();
//     $('#reviewSection').hide();
// }
// /////////////////////******** FeeType Start ********///////////////
// function loadFeeType() {

//     $.ajax({
//         type: "GET",
//         url: "/FeesManagement/GetFeeType",
//         contentType: "application/json",
//         dataType: "json",   // fixed: was "datatype" (typo, jQuery ignores unknown keys and used to force a manual JSON.parse below)
//         success: function (data) {

//             // Server may already return parsed JSON (ASP.NET Json() result) or a JSON string.
//             // Handle both safely instead of blindly calling JSON.parse (which used to crash
//             // if the server response was already an object).
//             if (typeof data === "string") {
//                 try { data = JSON.parse(data); } catch (e) { data = []; }
//             }

//             var monthKeys = ["APR", "MAY", "JUN", "JUL", "AUG", "SEP", "OCT", "NOV", "DEC", "JAN", "FEB", "MAR"];

//             // Helper: safely read a field regardless of case differences from the server
//             // (e.g. server sends "APR" but code expects "Apr", etc.)
//             function getVal(row, key) {
//                 if (row[key] !== undefined && row[key] !== null) return row[key];
//                 var foundKey = Object.keys(row).find(function (k) {
//                     return k.toLowerCase() === key.toLowerCase();
//                 });
//                 return foundKey ? row[foundKey] : null;
//             }

//             // Helper: format an amount safely — never prints the literal string "null"/"undefined"
//             function fmtAmount(val) {
//                 if (val === null || val === undefined || val === "" || val === "null" || val === "undefined") return "—";
//                 var num = parseFloat(val);
//                 if (isNaN(num)) return "—";
//                 return "₹" + num.toLocaleString("en-IN");
//             }

//             var tbody = $('#tblFeeTypeDetail');
//             tbody.empty();

//             if (!data || data.length === 0) {
//                 tbody.html("<tr style='text-align:center;'><td colspan='" + (monthKeys.length + 3) + "'>No data found</td></tr>");
//                 if (typeof Pace !== 'undefined') Pace.stop();
//                 return;
//             }

//             // Group rows by ClassName so the class-header row + monthly-total row (which
//             // FeeType.cshtml's filter/search JS relies on via the "data-class" attribute)
//             // render exactly like the original static sample markup did.
//             var groups = {};
//             var groupOrder = [];

//             $.each(data, function (i, row) {
//                 var className = getVal(row, "ClassName") || "Unassigned";
//                 if (!groups[className]) {
//                     groups[className] = [];
//                     groupOrder.push(className);
//                 }
//                 groups[className].push(row);
//             });

//             var html = "";

//             $.each(groupOrder, function (gi, className) {
//                 var rows = groups[className];

//                 // Class group header row
//                 html += '<tr class="table-secondary fw-bold classGroupRow" data-class="' + String(className).toLowerCase() + '">' +
//                     '<td colspan="' + (monthKeys.length + 2) + '" style="text-align:left;">' +
//                     '<span class="badge bg-primary me-2">' + className + '</span>' +
//                     rows.length + ' fee type(s)</td></tr>';

//                 // Track monthly totals for this class
//                 var monthTotals = monthKeys.map(function () { return 0; });

//                 $.each(rows, function (ri, row) {
//                     var feeTypeId = getVal(row, "FeeTypeId");
//                     var feeTypeName = getVal(row, "FeeTypeName") || "";
//                     // Needed so Edit/Delete act on the correct FeeType+Class row —
//                     // a fee type can exist for multiple classes with different amounts.
//                     var classId = getVal(row, "ClassId");

//                     html += '<tr class="feeRowItem" data-class="' + String(className).toLowerCase() + '" data-feetype="' + String(feeTypeName).toLowerCase() + '">';
//                     html += '<td style="text-align:left;">' + feeTypeName + '</td>';

//                     $.each(monthKeys, function (mi, mKey) {
//                         var raw = getVal(row, mKey);
//                         var num = parseFloat(raw);
//                         if (!isNaN(num)) monthTotals[mi] += num;
//                         html += '<td>' + fmtAmount(raw) + '</td>';
//                     });

//                     var annual = getVal(row, "Annual");
//                     html += '<td class="fw-bold">' + fmtAmount(annual) + '</td>';

//                     // View icon removed — Edit/Delete now carry both FeeTypeId and ClassId
//                     // so the correct row (this class's amount for this fee type) is targeted.
//                     html += '<td>' +
//                         '<i class="fa fa-pencil text-warning" onclick="editFeeType(' + feeTypeId + ',' + classId + ')" title="Edit" style="cursor:pointer; margin-right:10px;"></i>' +
//                         '<i class="fa fa-trash text-danger" onclick="deleteFeeTypeRow(' + feeTypeId + ',' + classId + ')" title="Delete" style="cursor:pointer;"></i>' +
//                         '</td>';
//                     html += '</tr>';
//                 });

//                 // Monthly total row for this class
//                 var annualTotal = 0;
//                 html += '<tr class="table-dark text-white fw-bold monthlyTotalRow" data-class="' + String(className).toLowerCase() + '">';
//                 html += '<td style="text-align:left;"><i class="fa fa-book"></i> Monthly Total</td>';
//                 $.each(monthTotals, function (mi, total) {
//                     annualTotal += total;
//                     html += '<td>' + (total > 0 ? "₹" + total.toLocaleString("en-IN") : "—") + '</td>';
//                 });
//                 html += '<td>' + (annualTotal > 0 ? "₹" + annualTotal.toLocaleString("en-IN") : "—") + '</td>';
//                 html += '<td></td></tr>';
//             });

//             tbody.html(html);

//             // NOTE: this grid is rendered manually (grouped rows + totals), so it is NOT
//             // wrapped in $.fn.DataTable() here — doing so would break the custom
//             // classGroupRow / monthlyTotalRow layout that FeeType.cshtml's own
//             // filter/search/export functions depend on. If you need DataTable's paging
//             // features on this grid later, that grouping logic needs to move into
//             // DataTable's rowGroup extension instead of plain <tr> injection.
//             if (typeof Pace !== 'undefined') Pace.stop();
//         },
//         error: function (e) {
//             console.log('loadFeeType fail', e);
//             if (typeof Pace !== 'undefined') Pace.stop();
//         }
//     });

//     var $selType = $('#InstallmentTypeId');
//     var $tb = $('#tbInstallments');
//     var $label = $('#installmentTypeLabel');

//     function buildRows(items) {
//         $tb.empty();

//         for (var i = 0; i < items.length; i++) {
//             var idx = i;

//             var name = items[i].InstallName || ('Inst ' + (i + 1));
//             var number = items[i].Installid || (i + 1);

//             var DueDate = items[i].DueDate
//                 ? items[i].DueDate.split('T')[0]
//                 : '';
//             var InvoiceDate = items[i].InvoiceDate
//                 ? items[i].InvoiceDate.split('T')[0]
//                 : '';

//             var row =
//                 '<tr>' +
//                 '<td>' +
//                 '<input type="hidden" name="Installments[' + idx + '].Installid" value="' + number + '" />' +
//                 '<input type="hidden" name="Installments[' + idx + '].InstallName" value="' + name + '" />' +
//                 '<span>' + name + '</span>' +
//                 '</td>' +
//                 '<td>' +
//                 '<input type="date" class="form-control" name="Installments[' + idx + '].DueDate" value="' + DueDate + '"  />' +
//                 '</td>' +
//                 '<td>' +
//                 '<input type="date" class="form-control" name="Installments[' + idx + '].InvoiceDate"  value="' + InvoiceDate + '" />' +
//                 '</td>' +
//                 '</tr>';

//             $tb.append(row);
//         }
//     }



//     $selType.on('change', function () {

//         $("#divInstalldetail").show();
//         var val = $(this).val();
//         if (!val) {
//             $label.text('Select');
//             $tb.empty();
//             return;
//         }

//         // Update label text
//         var selText = $('#selInstallmentType option:selected').text();
//         $label.text(selText);
//         var FeeTypeId = $('#FeeTypeId').val();


//         $.ajax({
//             url: '/FeesManagement/GetInstallmentsForType',
//             data: { installmentTypeId: val, FeeTypeId: FeeTypeId },
//             method: 'GET',
//             success: function (data) {
//                 if (typeof data === 'string' && data.length) {
//                     try { data = JSON.parse(data); } catch (e) { data = []; }
//                 }
//                 if (data && data.length) {
//                     buildRows(data);
//                 } else {
//                     buildRows([{ InstallmentNumber: 1, InstallmentName: 'Inst 1' }]);
//                 }
//             },
//             error: function () {
//                 buildRows([{ InstallmentNumber: 1, InstallmentName: 'Inst 1' }]);
//             }
//         });
//     });


//     if ($selType.val()) {
//         $selType.trigger('change');
//     }

// }

// // ===================================================
// // Wizard-aware Edit — loads the FeeType+Class row via
// // /FeesManagement/GetFeeTypeWizardById and pre-fills the
// // Step 1/2/3 wizard form (same form used for Save).
// // ===================================================
// function editFeeType(feeTypeId, classId) {
//     $.ajax({
//         type: "GET",
//         url: "/FeesManagement/GetFeeTypeWizardById",
//         data: { feeTypeId: feeTypeId, classId: classId },
//         dataType: "json",
//         success: function (res) {
//             if (!res || !res.success) {
//                 alert(res && res.message ? res.message : "Record not found");
//                 return;
//             }
//             var data = res.data;

//             $('#feeTypeListSection').addClass('d-none');
//             $('#feeTypeSetupSection').removeClass('d-none');

//             // Hidden FeeTypeId (used by controller to know this is an Update)
//             $('input[name=FeeTypeId]').val(data.feeTypeId);

//             // Reset extra fee-type rows, keep only the first row, and fill it
//             $('#feeTypeRows .feeTypeRow').not(':first').remove();
//             feeRowIndex = 1;
//             $('#feeTypeRows .feeTypeRow:first select').val(data.feeTypeId);
//             $('#feeTypeRows .feeTypeRow:first input[type=number]').val(data.amount);

//             // Highlight months that have a value
//             $('.month-btn').removeClass('active btn-primary').addClass('btn-outline-secondary');
//             (data.months || []).forEach(function (m) {
//                 $('.month-btn[data-month="' + m + '"]').addClass('active btn-primary').removeClass('btn-outline-secondary');
//             });
//             if (typeof syncMonthHiddenInputs === 'function') syncMonthHiddenInputs();

//             // Only this row's class checked (edit = single class at a time)
//             $('.classCheckbox').prop('checked', false);
//             $('#cls_' + data.classId).prop('checked', true);
//             $('#chkAllClasses').prop('checked', false);

//             $('#btnSave').hide();
//             $('#btnUpdate').show();

//             $('html,body').animate({ scrollTop: $('#feeTypeSetupSection').offset().top - 20 }, 300);
//         },
//         error: function () {
//             alert('Failed to load record for edit');
//         }
//     });
// }

// // ===================================================
// // Wizard-aware Delete — removes ONE FeeType+Class row
// // via /FeesManagement/DeleteFeeTypeWizard, then reloads
// // the grid so the row disappears without a full reload.
// // ===================================================
// function deleteFeeTypeRow(feeTypeId, classId) {
//     if (!confirm('Are you sure you want to delete this fee type row?')) return;

//     $.ajax({
//         url: '/FeesManagement/DeleteFeeTypeWizard',
//         type: 'POST',
//         data: { feeTypeId: feeTypeId, classId: classId },
//         success: function (resp) {
//             if (resp && resp.success) {
//                 $('#showp').show();
//                 $('#ptag').html('Record Deleted Successfully');
//                 loadFeeType();
//             } else {
//                 $('#showp').show();
//                 $('#ptag').html((resp && resp.message) ? resp.message : 'Delete failed');
//             }
//             setTimeout(function () { $('#showp').hide(); }, 2000);
//         },
//         error: function () {
//             $('#showp').show();
//             $('#ptag').html('Delete failed');
//             setTimeout(function () { $('#showp').hide(); }, 2000);
//         }
//     });
// }


// /////////////////////******** FeeType End ********///////////////

// /////////////////////******** FeeType Structure ********///////////////
// function loadFeeStructure() {
//     $.ajax({
//         type: "GET",
//         url: "/FeesManagement/GetFeeStructure",
//         contentType: "application/json",
//         datatype: "json",
//         success: function (data) {
//             var data = JSON.parse(data);
//             var tr = "";

//             if (data.length > 0) {
//                 for (var i = 0; i < data.length; i++) {
//                     tr += "<tr>";
//                     tr += '<td>' +
//                         '<i class="fa fa-eye text-info" ' +
//                         'onclick="viewFeeStructure(\'' + data[i].structureid + '\')" ' +
//                         'title="View" style="cursor:pointer; margin-right:10px;"></i>' +

//                         '<i class="fa fa-pencil text-warning" ' +
//                         'onclick="getFeeStructureData(\'' + data[i].structureid + '\')" ' +
//                         'title="Edit" style="cursor:pointer; margin-right:10px;"></i>' +

//                         '<i class="fa fa-trash text-danger" ' +
//                         'onclick="DeleteStructure(\'' + data[i].structureid + '\')" ' +
//                         'title="Delete" style="cursor:pointer;"></i>' +
//                         '</td>';
//                     tr += "<td>" + (data[i].SessionName || '') + "</td>";
//                     tr += "<td>" + (data[i].SchoolName || '') + "</td>";
//                     tr += "<td>" + (data[i].StructureName || '') + "</td>";
//                     tr += "<td>" + (data[i].FeeTypeName || '') + "</td>";
//                     tr += "</tr>";
//                 }
//             } else {
//                 tr = "<tr style='text-align: center;'><td colspan='4'>No data found</td></tr>";
//             }

//             $('#tblFeeStructureDetail').html(tr);

           
//             if ($('#FeeStructureDetails').length) {
//                 var hasDataTable = (typeof $.fn.dataTable !== 'undefined' && typeof $.fn.dataTable.isDataTable === 'function')
//                     || (typeof $.fn.DataTable !== 'undefined' && typeof $.fn.DataTable.isDataTable === 'function');

//                 if (hasDataTable) {
                   
//                     var alreadyInit = false;
//                     if (typeof $.fn.dataTable !== 'undefined' && typeof $.fn.dataTable.isDataTable === 'function') {
//                         alreadyInit = $.fn.dataTable.isDataTable('#FeeStructureDetails');
//                     } else if (typeof $.fn.DataTable !== 'undefined' && typeof $.fn.DataTable.isDataTable === 'function') {
//                         alreadyInit = $.fn.DataTable.isDataTable('#FeeStructureDetails');
//                     }

//                     if (alreadyInit) {
//                         try {
//                             $('#FeeStructureDetails').DataTable().clear().destroy();
//                         } catch (err) {
//                             console.warn('DataTable destroy error:', err);
//                         }
//                     }
//                 }
//             }


//             if (typeof $.fn.DataTable !== 'undefined' || typeof $.fn.dataTable !== 'undefined') {
//                 $('#FeeStructureDetails').DataTable({
//                     pageLength: 10,
//                     responsive: true
//                 });
//             }
//             Pace.stop();
//         },
//         error: function (e) {
//             console.log('Error loading fee structure:', e);
//             Pace.stop();
//         }
//     });



  
//     $(document).on('click', '.deleteRow', function () {
//         $(this).closest('tr').remove();
        
//         reindexReviewRows();
//         $('#btnAdd').prop('disabled', false);
//     });


//     $("#chkInAll").change(function () {
//         $("#IsAllInstallments").val(this.checked);
//     });




//     $("#chkInAll").change(function () {
//         if ($(this).is(":checked")) {
//             $("#divInstalldetail").show();
//             $("#chkInParticular").prop("checked", false); // uncheck the other
            
//         }
//     });

//     $("#chkInParticular").change(function () {
//         if ($(this).is(":checked")) {
//             $("#divInstalldetail").hide();
//             $("#chkInAll").prop("checked", false); // uncheck the other
           
//         }
//     });
    
   
//     $('#btnSave').click(function (e) {
//         e.preventDefault();
//         var feeItems = getFeeDataFromReview();
       
//         if (typeof reindexReviewRows === 'function') reindexReviewRows();

//         var buttonText = $(this).text().trim();
//         var formCommand = buttonText;
//         var formData = new FormData($('#frmFeeStructure')[0]);
//         formData.append('FormCommand', formCommand);
//         if (formCommand === 'Update') formData.append('FeeStructureId', $('#FeeStructureId').val());

//         if (feeItems.length) {
//             formData.append('FeeInstallAmountJson', JSON.stringify(feeItems));
//         }
//         $.ajax({
//             url: '/FeesManagement/SaveFeeStructure',
//             type: 'POST',
//             data: formData,
//             processData: false,
//             contentType: false,
//             beforeSend: function () {
//                 // Show loading
//                 $('#btnSave').prop('disabled', true).html('<i class="fa fa-spinner fa-spin"></i> ' + buttonText + 'ing...');
//             },
//             success: function (response) {
//                 alert(buttonText + ' successful!');
//                 location.reload();
//             },
//             error: function (xhr, status, error) {
//                 alert(buttonText + ' failed: ' + error);
//                 $('#btnSave').prop('disabled', false).text(buttonText);
//             }
//         });
//     })
// }

// function reindexReviewRows() {
//     $('#reviewBody tr').each(function (index) {
//         $(this).find('input[name^="FeeInstallAmount["]').each(function () {
//             var oldName = $(this).attr('name');
//             var newName = oldName.replace(/\[(\d+)\]/, '[' + index + ']');
//             $(this).attr('name', newName);
//         });
//     });
// }


// function viewFeeStructure(structureId) {

//     $.ajax({
//         url: '/FeesManagement/GetFeeStructureDetails',
//         type: 'GET',
//         data: { structureId: structureId },
//         success: function (res) {

//             // Populate header information
//             $('#viewSession').text(res.session || 'N/A');
//             $('#viewSchool').text(res.school || 'N/A');
//             $('#viewStructureName').text(res.structureName || 'N/A');
//             $('#viewFeeType').text(res.feeType || 'N/A');
//             $('#viewPurpose').text(res.purpose || 'N/A');

//             // Populate fee heads table
//             var tbody = $('#tblViewFeeHeads');
//             tbody.empty();

//             var totalAmount = 0;

//             if (res.feeInstallAmount && res.feeInstallAmount.length > 0) {
//                 $.each(res.feeInstallAmount, function (i, head) {
//                     var row = '<tr>' +
//                         '<td>' + (res.head || 'N/A') + '</td>' +

//                         '<td>' + (head.installmentName || 'N/A') + '</td>' +
//                         '<td>' + (head.amount || '0') + '</td>' +
//                         '</tr>';
//                     tbody.append(row);

//                     // Calculate total
//                     totalAmount += parseFloat(head.amount || 0);
//                 });
//             } else {
//                 tbody.append('<tr><td colspan="3" class="text-center">No fee heads found</td></tr>');
//             }

//             // Display total amount
//             $('#viewTotalAmount').text(totalAmount.toFixed(2));

//             // Show the modal
//             $('#viewFeeStructureModal').modal('show');
//         },
//         error: function (xhr, status, error) {
//             console.log('Error loading fee structure details:', error);
//             alert('Failed to load fee structure details. Please try again.');
//         }
//     });
// }

// function getFeeStructureData(structureId) {
//     $.ajax({
//         url: '/FeesManagement/GetFeeStructureById',
//         type: 'GET',
//         data: { structureId: structureId },
//         dataType: 'json',
//         contentType: 'application/json',
//         success: function (response) { // Changed parameter name to 'response'

//             var response = JSON.parse(response);
//             if (response) {
                
//                 var structure = response; 
//                 // Hide list, show form
//                 $('#FeeStructureListSection').addClass('d-none');
//                 $('#feeStructureSetupSection').removeClass('d-none');

               
//                 $('[name="FeeStructureId"]').val(structure[0].structureid || '');
//                 $('[name="AcademicSessionId"]').val(structure[0].AcademicSessionId || '').trigger('change');
//                 $('[name="SchoolId"]').val(structure[0].schoolid || '').trigger('change');
//                 $('[name="StructureName"]').val(structure[0].StructureName || '');
//                 $('[name="FeeTypeId"]').val(structure[0].feetypeid || '').trigger('change');
//                 $('[name="FeeHeadId"]').val(structure[0].FeeHeadId || '').trigger('change');
//                 //
//                 // Set purpose radio button
//                 $('[name="Purpose"][value="' + (structure[0].PurposeType || 1) + '"]').prop('checked', true);

//                 // Show update button, hide save
//                 $('#btnSave').text('Update');
//                 // $('#btnAdd').hide();
               
//                 $('#btnSave').show();
//                 $('#divInstalldetail').hide();
//                 $('#chkInParticular').prop('checked', true);
//                 if (structure.length > 0) {
//                     if (structure.length > 1) {
//                         //$('#chkInAll').prop('checked', true);
//                         //$('#chkInParticular').prop('checked', false);
//                        // $('#divInstalldetail').show();
//                         $('#divParticularInstallment').show();

//                         loadAllInstallments(true);
                       
//                     } else {
//                         //$('#chkInParticular').prop('checked', true);
//                        // $('#chkInAll').prop('checked', false);
//                         $('#divParticularInstallment').show();
//                         $('#divInstalldetail').hide();

//                         // Load particular installment
//                         loadParticularInstallments();
//                     }
//                     $('#chkInAll').prop('disabled', true);
//                     //$('#btnAdd').prop('disabled', false);
//                     $('[name="AcademicSessionId"]').prop('disabled', true);
//                     $('[name="SchoolId"]').prop('disabled', true);
//                     $('[name="FeeTypeId"]').prop('disabled', true);
//                     // $('[name="FeeHeadId"]').prop('disabled', true);
//                    // $('#chkInAll').prop('disabled', true);
//                     //$('#chkInParticular').prop('disabled', true);
//                     $('[name="StructureName"]').prop('disabled', true);
//                     // Also disable purpose radio buttons
//                     $('[name="Purpose"]').prop('disabled', true);
//                     $('#reviewBody tr').last().find('button.remove-head').trigger('click');
//                     addDetail();
//                     BindInstallments();
//                 }


//                 // Scroll to form
//                 //   $('html,body').animate({ scrollTop: $('.widget-body').offset().top - 20 }, 300);
//             } else {
//                 console.error('Empty response received');
//                 $('#showp').show();
//                 $('#ptag').html('No data received from server');
//                 setTimeout(function () { $('#showp').hide(); }, 2000);
//             }

//         },
//         error: function (xhr, status, error) {
//             console.log('Error loading fee structure data:', error);
//             console.log('Status:', status);
//             console.log('Response:', xhr.responseText);

//             $('#showp').show();
//             $('#ptag').html('Failed to load fee structure data');
//             setTimeout(function () { $('#showp').hide(); }, 2000);
//         }
//     });
// }

// $('#FeeHeadId').on('change', function () {
//     var has = $(this).val() && $(this).val() !== '';
//     //$('#btnAdd').prop('disabled', !has);
//     BindInstallments();
// }).trigger('change');
// var rowHtml;
// $('#btnAdd').off('click').on('click', function () {
//     if ($('#AcademicSessionId').val() == "") {
//         $('#valAcademicSessionId').text("Please select session");
//         return false;
//     }
//     if ($('#SchoolId').val() == "") {
//         $('#valSchoolId').text("Please select school");
//         return false;
//     }
//     if ($('#FeeTypeId').val() == "") {
//         $('#valFeeTypeId').text("Please select FeeType");
//         return false;
//     }
//     if ($('#StructureName').val() == "") {
//         $('#valStructureName').text("Please enter Structure Name");
//         return false;
//     }
//     if ($('#FeeHeadId').val() == "") {
//         $('#valFeeHeadId').text("Please enter Structure Name");
//         return false;
//     }
    
//     addDetail();
// });

// function addDetail() {
//     var headId = $('#FeeHeadId').val();
//     var headText = $('#FeeHeadId option:selected').text() || 'Unknown';

//     var isAll = $('#chkInAll').is(':checked');
//     var installments = [];
    
//     if (isAll) {
//         $('#tbInstallmentsAmt tr').each(function (i) {
//             var headName; 
//             var headNameId;
//             var $tr = $(this);
//             var instId = $tr.find('.installment-amount').data('installment-id') || $tr.data('installid') || '';
//             var instName = $tr.find('td').first().text().trim();
//             var amount = $tr.find('.installment-amount').val();
//             var feeStructureDetailId = $tr.find('.fee-structure-detail-id').val();
//             if (feeStructureDetailId > 0) {
//                  headName = $tr.find('td').eq(1).text().trim(); // HeadName is second column
//                  headNameId = $tr.find('.head-id').val();
//             }
//             else {
//                  headName = headText; // HeadName is second column
//                  headNameId = headId;
//             }
//             if ((amount !== undefined && amount !== '') && (instId || instName)) {
//                 installments.push({
//                     id: instId,
//                     name: instName,
//                     amount: amount,
//                     feestructuredetailid: feeStructureDetailId,
//                     headName: headName,
//                     headNameId: headNameId
//                 });
//             }
//         });
//     } else {
//         var pid = $('#ddlInstallment').val();
//         var pamt = $('input[name="ParticularAmount"]').val();
//         var pname = $('#ddlInstallment option:selected').text();
//         //if (!pid || !pamt) {
//         //    alert('Please select an installment and enter amount.');
//         //    return;
//         //}
       
//         installments.push({ id: pid, name: pname, amount: pamt, headNameId: headId });
//     }

   
//     if (!installments.length) {
//         alert('Please enter amount(s) for installments before adding.');
//         return;
//     }
    
    
//     if (!isAll) {
//         var pid = installments[0].id;
//         var hid = installments[0].headNameId;
        
//         if (pid !== undefined && pid !== null && pid !== '') {
            
//             var $rowsToCheck = $('#reviewBody').find('tr[data-head-id="' + headId + '"]');
//             var updated = false;

//             $rowsToCheck.each(function () {
//                 var $r = $(this);
//                 var hidInst = $r.find('.installment-hidden-row[data-prop="InstallmentId"]').val();
//                 var hidHead = $r.find('.installment-hidden-row[data-prop="FeeHeadId"]').val();
               
//                 if ((typeof hidInst === 'undefined' || hidInst === '') && typeof $r.find('td').eq(1).data('installment-id') !== 'undefined') {
//                     hidInst = $r.find('td').eq(1).data('installment-id');
//                 }

                
//                 if (String(hidInst) === String(pid) && String(hidHead) === String(hid)) {
                  
//                     $r.find('.installment-hidden-row[data-prop="Amount"]').val(installments[0].amount);
//                     $r.find('td').eq(2).text(installments[0].amount);

                   
//                     var $detail = $r.find('.installment-hidden-row[data-prop="feestructuredetailid"]');
//                     if ($detail.length && installments[0].feestructuredetailid !== undefined) {
//                         $detail.val(installments[0].feestructuredetailid || '');
//                     }
//                     var $fh = $r.find('.installment-hidden-row[data-prop="FeeHeadId"]');
//                     if ($fh.length) {
                        
//                         $fh.val(installments[0].headNameId || headId);
//                     }

//                     updated = true;
//                     return false; 
//                 }
//             });

//             if (updated) {
//                 reindexReviewRows();
//                 $('#reviewSection').show();
//                 $('#btnSave').show();
//                 $('.installment-amount').val('');
//                 return; 
//             }
//         }

        
//         rowHtml = buildReviewRowHtml(headId, headText, installments, false);
//         $('#reviewBody').append(rowHtml);
//         reindexReviewRows();
//         $('#reviewSection').show();
//         $('#btnSave').show();
//         $('.installment-amount').val('');
//         return;
//     }


    
//     function normalizeList(list) {
//         return list.map(function (it) {
//             return {
//                 id: (it.id === '' ? '' : Number(it.id).toString()),
//                 amount: (it.amount === '' ? '' : parseFloat(it.amount).toFixed(2))
//             };
//         });
//     }

//     var newNorm = normalizeList(installments);

    
//     var $existing = $('#reviewBody').find('tr[data-head-id="' + headId + '"]');
//     if ($existing.length) {
  
//         var existingInst = [];
//         $existing.each(function () {
//             var $r = $(this);
//             var hidInst = $r.find('.installment-hidden-row[data-prop="InstallmentId"]').val();
//             var hidAmt = $r.find('.installment-hidden-row[data-prop="Amount"]').val();

//             // fallbacks
//             if ((typeof hidInst === 'undefined' || hidInst === '') && typeof $r.find('td').eq(1).data('installment-id') !== 'undefined') {
//                 hidInst = $r.find('td').eq(1).data('installment-id');
//             }
//             if ((typeof hidAmt === 'undefined' || hidAmt === '') && $r.find('td').eq(2).text().trim()) {
//                 hidAmt = $r.find('td').eq(2).text().trim();
//             }

//             existingInst.push({
//                 id: (hidInst === '' ? '' : Number(hidInst).toString()),
//                 amount: (hidAmt === '' ? '' : parseFloat(hidAmt).toFixed(2))
//             });
//         });

        
//         var identical = (existingInst.length === newNorm.length) &&
//             existingInst.every(function (e, idx) {
//                 var n = newNorm[idx];
//                 return e.id === n.id && e.amount === n.amount;
//             });

        

        
//     }

   
//     rowHtml = buildReviewRowHtml(headId, headText, installments, isAll);
    
 

//     $('#reviewBody').append(rowHtml);

   
//     reindexReviewRows();

   
//     $('#reviewSection').show();
//     $('#btnSave').show();
    
//     $('.installment-amount').val("");
// }


// function buildReviewRowHtml(headId, headText, installments, isAll) {
//     var rows = '';
    
//     installments = installments || [];
//     var n = installments.length || 1;
//     var headName;
//     // Hidden header info in first row only (keeps head-level flags)
//     var headerHidden = '<input type="hidden" class="installment-hidden-fields" data-prop="FeeHeadId" value="' + htmlEncode(headId) + '" />';
//     headerHidden += '<input type="hidden" class="installment-hidden-fields" data-prop="IsAllInstallments" value="' + (isAll ? 'true' : 'false') + '" />';

//     for (var i = 0; i < n; i++) {
//         var it = installments[i] || { id: '', name: '', amount: '' };
//         var instName = htmlEncode(it.name || '');
//         var instAmount = htmlEncode(it.amount || '');
//         var instId = htmlEncode(it.id || '');
//         var feestructuredetailid = htmlEncode(it.feestructuredetailid || ''); 
//         var FeeHeadId = htmlEncode(it.headNameId || '')
//         headName = htmlEncode(it.headName || ''); 
//         if (headName == "") {
//             headName = headText;
//             FeeHeadId = headId;
//         }

//         rows += '<tr data-head-id="' + htmlEncode(FeeHeadId) + '">';

        
//         if (i === 0) {
//             rows += '<td class="text-start ps-3"><strong>' + htmlEncode(headName) + '</strong>' + headerHidden + '</td>';
//         } else {
//             rows += '<td class="text-start ps-3"><strong>' + htmlEncode(headName) + '</strong></td>';
//         }

     
//         rows += '<td>' + instName + '</td>';
//         rows += '<td>' + instAmount + '</td>';

        
//         rows += '<td style="display:none">';
//         rows += '<input type="hidden" class="installment-hidden-row" data-prop="InstallmentId" value="' + instId + '" />';
//         rows += '<input type="hidden" class="installment-hidden-row" data-prop="Amount" value="' + instAmount + '" />';
//         rows += '<input type="hidden" class="installment-hidden-row" data-prop="feestructuredetailid" value="' + feestructuredetailid + '" />';
//         rows += '<input type="hidden" class="installment-hidden-row" data-prop="FeeHeadId" value="' + FeeHeadId + '" />';

//         rows += '</td>';

        
//         rows += '<td><button type="button" class="btn btn-sm btn-danger remove-head">Remove</button></td>';

//         rows += '</tr>';
//     }

//     return rows;
// }

// function getFeeDataFromReview() {
//     if (typeof reindexReviewRows === 'function') reindexReviewRows();

//     var feeItems = [];
//     var processedHeads = {};

    
//     $('#reviewBody tr').each(function () {
//         var $row = $(this);
//         var headId = $row.data('head-id') || $row.attr('data-head-id');
//         if (!headId) return;

//         if (!processedHeads[headId]) {
//             processedHeads[headId] = {
//                 FeeHeadId: [],               
//                 InstallmentIds: [],
//                 Amounts: [],
//                 FeeStructureDetailIds: [],
//                 IsAllInstallments: false
//             };

            
//             var $first = $('#reviewBody tr[data-head-id="' + headId + '"]').first();
//             var isAllVal = $first.find('input[data-prop="IsAllInstallments"]').val();
//             if (typeof isAllVal !== 'undefined') {
//                 processedHeads[headId].IsAllInstallments = (isAllVal === 'true' || isAllVal === 'True' || isAllVal === '1');
//             }

            
//             var feeHeadIdHidden = $first.find('input[data-prop="FeeHeadId"]').val();
//             if (typeof feeHeadIdHidden !== 'undefined' && feeHeadIdHidden !== null && feeHeadIdHidden !== '') {
//                 var parsed = parseInt(feeHeadIdHidden, 10);
//                 processedHeads[headId].FeeHeadId.push(isNaN(parsed) ? feeHeadIdHidden : parsed);
//             }
//         }

        
//         var hidInst = $row.find('.installment-hidden-row[data-prop="InstallmentId"]').val();
//         var hidAmt = $row.find('.installment-hidden-row[data-prop="Amount"]').val();
//         var hidDetailId = $row.find('.installment-hidden-row[data-prop="feestructuredetailid"]').val();
//         var hidheadIdRaw = $row.find('.installment-hidden-row[data-prop="FeeHeadId"]').val() || $row.find('.head-id').val();

      
//         if ((typeof hidInst === 'undefined' || hidInst === '') && typeof $row.find('td').eq(1).data('installment-id') !== 'undefined') {
//             hidInst = $row.find('td').eq(1).data('installment-id');
//         }
//         if ((typeof hidAmt === 'undefined' || hidAmt === '') && $row.find('td').eq(2).text().trim()) {
//             hidAmt = $row.find('td').eq(2).text().trim();
//         }

//         if (typeof hidInst !== 'undefined' && hidInst !== '') processedHeads[headId].InstallmentIds.push(Number(hidInst));
//         if (typeof hidAmt !== 'undefined' && hidAmt !== '') processedHeads[headId].Amounts.push(Number(hidAmt));

        
//         if (typeof hidDetailId !== 'undefined') {
//             processedHeads[headId].FeeStructureDetailIds.push(hidDetailId === '' ? null : Number(hidDetailId));
//         } else {
//             processedHeads[headId].FeeStructureDetailIds.push(null);
//         }

        
//         if (typeof hidheadIdRaw !== 'undefined' && hidheadIdRaw !== null && hidheadIdRaw !== '') {
//             var parsedHeadId = parseInt(hidheadIdRaw, 10);
//             processedHeads[headId].FeeHeadId.push(isNaN(parsedHeadId) ? hidheadIdRaw : parsedHeadId);
//         } else {
//             processedHeads[headId].FeeHeadId.push(null);
//         }
//     });

    
//     for (var k in processedHeads) {
//         if (Object.prototype.hasOwnProperty.call(processedHeads, k)) {
//             var itm = processedHeads[k];
//             if ((itm.InstallmentIds && itm.InstallmentIds.length) || (itm.Amounts && itm.Amounts.length)) {
//                 feeItems.push(itm);
//             }
//         }
//     }

//     return feeItems;
// }
// function reindexReviewRows() {
//     $('#reviewBody tr').each(function (index) {
//         $(this).find('input,select,textarea').each(function () {
//             var name = $(this).attr('name');
//             if (!name) return;
            
//             var newName = name.replace(/^FeeInstallAmount\[(?:__IDX__|\d+)\]/, 'FeeInstallAmount[' + index + ']');
//             $(this).attr('name', newName);
//         });
//     });
// }


// $(document).on('click', '.remove-head', function (e) {
//     e.preventDefault();

//     var $clickedRow = $(this).closest('tr');
//     var headId = $clickedRow.data('head-id');

//     // remove only the clicked row
//     $clickedRow.remove();

//     // remove ALL rows with same FeeHeadId
//     $('#reviewBody tr[data-head-id="' + headId + '"]').remove();
//     // reindex inputs for model binding
//     if (typeof reindexReviewRows === 'function') reindexReviewRows();

//     // if no rows left hide review and Save
//     if ($('#reviewBody tr').length === 0) {
//         $('#reviewSection').hide();
//         $('#btnSave').hide();
//     }

//     // re-enable Add button so user can add again
   
// });
// $(document).on('change', '#FeeTypeId', function () {
   
//     $('#reviewBody').empty();
//     if (typeof reindexReviewRows === 'function') reindexReviewRows();

    
//     $('.installment-hidden-fields').remove();

//     $('#reviewSection').hide();
//     $('#btnSave').hide();
   

//     $('#tbInstallmentsAmt').empty();

//     $('#FeeHeadId').val('').trigger('change');

//     if (typeof BindInstallments === 'function') BindInstallments();
// });
//  function loadAllInstallments(autoAddReview = false) {
//     var FeeTypeId = $('#FeeTypeId').val();
//     var tbody = $("#tbInstallmentsAmt");
//     var structureId = $('#FeeStructureId').val();

//     tbody.empty();
//     $('.installment-hidden-fields').remove();

//     $.ajax({
//         url: '/FeesManagement/GetInstallmentsForAll',
//         type: 'GET',
//         data: {
//             feeTypeId: FeeTypeId,
//             structureId: structureId
//         },
//         success: function (data) {
//             var data = JSON.parse(data);
//             var form = $('#frmFeeStructure');

//             $.each(data, function (index, item) {
//                 var row = `
//                 <tr>
//                     <td>
//                         ${item.InstallName}
//                     </td>
                    
//                     <td>
//                         ${item.HeadName}
//                     </td>

//                     <td>
//                         ${item.DueDate}
//                     </td>

//                     <td>
//                         ${item.InvoiceDate}
//                     </td>
//                     <td>
//                         <input type="text" 
//                                class="form-control installment-amount" 
//                                 value="${item.Amount > 0 ? item.Amount : ''}"
//                                data-index="${index}" 
//                                data-installment-id="${item.Installid}" />
//                                 <input type="hidden"
//                class="fee-structure-detail-id"
//                name="FeeStructureDetailIds[${index}]"
//                value="${item.FeeStructureDetailId || ''}" />
//                <input type="hidden"
//                class="head-id"
//                name="FeeHeadId[${index}]"
//                value="${item.FeeHeadId || ''}" />
   
//                     </td>
//                 </tr>`;
//                 tbody.append(row);

//                 form.append(`
//                     <input type="hidden" 
//                            class="installment-hidden-fields"
//                            name="FeeInstallAmount[0].InstallmentIds[${index}]" 
//                            value="${item.Installid}" />
//                     <input type="hidden" 
//                            class="installment-hidden-fields"
//                            name="FeeInstallAmount[0].Amounts[${index}]" 
//                            value="${item.Amount || 0}" />
//                 `);
//             });

//             form.append(`
//                 <input type="hidden" 
//                        class="installment-hidden-fields"
//                        name="FeeInstallAmount[0].IsAllInstallments" 
//                        value="true" />
//             `);

//             // Add event listener
//             $('.installment-amount').off('input').on('input', function () {
//                 var index = $(this).data('index');
//                 var amount = $(this).val();
//                 $(`input[name="FeeInstallAmount[0].Amounts[${index}]"]`).val(amount);
//             });

//             if (autoAddReview) {
//                 var headId = $('#FeeHeadId').val();
//                 var headText = $('#FeeHeadId option:selected').text() || '';
//                 var installments = [];

//                 tbody.find('tr').each(function () {
//                     var $tr = $(this);
//                     var instId = $tr.find('.installment-amount').data('installment-id') || $tr.data('installid') || '';
//                     var instName = $tr.find('td').first().text().trim();
//                     var amount = $tr.find('.installment-amount').val();
//                     var feeStructureDetailId = $tr.find('.fee-structure-detail-id').val();
//                     var headName = $tr.find('td').eq(1).text().trim();      // HeadName is second column
//                     var headNameId = $tr.find('.head-id').val();

//                     if ((amount !== undefined && amount !== '') && (instId || instName)) {
//                         installments.push({ id: instId, name: instName, amount: amount, feestructuredetailid: feeStructureDetailId, headName: headName, headNameId: headNameId });
//                     }
//                 });

//                 if (installments.length) {
//                     $('#reviewBody').find('tr[data-head-id="' + headId + '"]').remove();
//                     var rowHtml = buildReviewRowHtml(headId, headText, installments, true);
//                     $('#reviewBody').append(rowHtml);
//                     reindexReviewRows();
//                     $('#reviewSection').show();
//                     $('#btnSave').show();
//                     //$('#btnAdd').prop('disabled', true);
//                 }
//             }
//         }
//     });
// }
// function BindInstallments(installmentData = null) {

//     var FeeTypeId = $('#FeeTypeId').val();
//     var structureId = $('#FeeStructureId').val();
//     $.ajax({
//         url: '/FeesManagement/GetInstallments',
//         type: 'GET',
//         data: {
//             feeTypeId: FeeTypeId,
//             structureId: structureId
//         },
//         success: function (data) {
//             var data = JSON.parse(data);
//             var ddl = $("#ddlInstallment");
//             ddl.empty().append('<option value="">Select Installment</option>');

//             var selectedInstallmentId = null;
//             var installmentAmount = 0;

//             $.each(data, function (i, item) {
//                 ddl.append(`<option value="${item.Installid}">${item.InstallName}</option>`);

//             })
//         },
//     })
// }

// function loadParticularInstallments(installmentData = null) {

//     var FeeTypeId = $('#FeeTypeId').val();
//     var structureId = $('#FeeStructureId').val();
//     $.ajax({
//         url: '/FeesManagement/GetInstallmentsForAll',
//         type: 'GET',
//         data: {
//             feeTypeId: FeeTypeId,
//             structureId: structureId
//         },
//         success: function (data) {
//             var data = JSON.parse(data);
//             var ddl = $("#ddlInstallment");
//             ddl.empty().append('<option value="">Select Installment</option>');

//             // Variables to track installment with amount
//             var selectedInstallmentId = null;
//             var installmentAmount = 0;

//             $.each(data, function (i, item) {
//                 ddl.append(`<option value="${item.Installid}">${item.InstallName}</option>`);

//                 // Check if this is the installment with amount > 0
//                 if (item.Amount && parseFloat(item.Amount) > 0) {
//                     selectedInstallmentId = item.Installid;
//                     installmentAmount = item.Amount;
//                 }
//             });

//             // If we have installmentData from edit mode
//             if (installmentData && installmentData.InstallmentName) {
//                 // Find matching installment by name
//                 var selectedOption = ddl.find('option').filter(function () {
//                     return $(this).text() === installmentData.InstallmentName;
//                 });

//                 if (selectedOption.length > 0) {
//                     ddl.val(selectedOption.val());
//                     selectedInstallmentId = selectedOption.val();

//                     // Set amount from installmentData
//                     if (installmentData.Amount && parseFloat(installmentData.Amount) > 0) {
//                         $('input[name="ParticularAmount"]').val(installmentData.Amount || 0);
//                     }
//                 }
//             }
//             // If we found an installment with amount > 0 from data
//             else if (selectedInstallmentId) {
//                 ddl.val(selectedInstallmentId);
//                 $('input[name="ParticularAmount"]').val(installmentAmount);
//             }

//             // Get reference to the form
//             var form = $('#frmFeeStructure');

//             // Clear previous hidden fields
//             $('.installment-hidden-fields').remove();

//             // Add hidden fields for selected installment (if any)
//             if (ddl.val()) {
//                 form.append(`
//                     <input type="hidden" 
//                            class="installment-hidden-fields"
//                            name="FeeInstallAmount[0].ParticularInstallmentId" 
//                            value="${ddl.val()}" />
//                     <input type="hidden" 
//                            class="installment-hidden-fields"
//                            name="FeeInstallAmount[0].ParticularAmount" 
//                            value="${$('input[name="ParticularAmount"]').val() || 0}" />
//                 `);
//             }

//             // Add IsAllInstallments flag (false for particular)
//             form.append(`
//                 <input type="hidden" 
//                        class="installment-hidden-fields"
//                        name="FeeInstallAmount[0].IsAllInstallments" 
//                        value="false" />
//             `);

//             // Add on change event to update hidden field
//             ddl.off('change').on('change', function () {
//                 $('input[name="FeeInstallAmount[0].ParticularInstallmentId"]').remove();
//                 if ($(this).val()) {
//                     form.append(`
//                         <input type="hidden" 
//                                class="installment-hidden-fields"
//                                name="FeeInstallAmount[0].ParticularInstallmentId" 
//                                value="${$(this).val()}" />
//                     `);
//                 }
//             });

//             // Add on input event for amount
//             $('input[name="ParticularAmount"]').off('input').on('input', function () {
//                 $('input[name="FeeInstallAmount[0].ParticularAmount"]').remove();
//                 if ($(this).val()) {
//                     form.append(`
//                         <input type="hidden" 
//                                class="installment-hidden-fields"
//                                name="FeeInstallAmount[0].ParticularAmount" 
//                                value="${$(this).val()}" />
//                     `);
//                 }
//             });

//             //if (structureId > 0) {
//             //    $('#ddlInstallment').prop('disabled', true);
//             //}
//         }
//     });
// }
// function DeleteStructure(id) {
//     $.ajax({
//         url: '/FeesManagement/DeleteStructure',
//         type: 'Get',
//         data: { id: id },
//         success: function (resp) {
//             if (resp > 0) {
//                 $('#showp').show();
//                 $('#ptag').html('Record Deleted Successfully');
//                 loadFeeStructure();
//                 setTimeout(function () { $('#showp').hide(); }, 2000);


//             } else {
//                 $('#showp').show();
//                 $('#ptag').html('Error!The record has a reference');
//                 setTimeout(function () { $('#showp').hide(); }, 2000);
//             }
//             $('#btnSave').show();
//             $('#btnUpdate').hide();

//         },
//         error: function () {
//             $('#ptag').html('Delete failed');
//         }
//     });

// }


// ///////////////***** Start Mapping****** */
// function viewAssignment(assignmentId) {
//     if (!assignmentId) return;

//     // Show form and hide list
//     $("#feeStructureMSection").slideDown();
//     $("#FeeStructureMListSection").slideUp();

//     // Optional: Reset form first
//     $("#frmFeeStructureM")[0].reset();

//     // Load data via AJAX
//     $.ajax({
//         url: '/FeesManagement/GetAssignmentById', // Controller method to get assignment data
//         type: 'GET',
//         data: { id: assignmentId },
//         success: function (res) {
//             $('#feeStructureSection').removeClass('d-none');
//             $('#classGridSection').removeClass('d-none');

//             // res should be JSON object with assignment details
//             $("#AssignmentId").val(res.assignmentId);
//             $("#SchoolId").val(res.schoolId);
//             $("#AcademicSessionId").val(res.academicSessionId);
//             $("#AdmissionCategoryId").val(res.admissionCategoryId);
//             $("#StreamId").val(res.streamId);
//             $("#WingId").val(res.wingId);
//             $("#FeeStructureId").val(res.feeStructureId);

//             // Show classes checkboxes
//             if (res.classList && res.classList.length > 0) {
//                 res.classList.forEach(function (c) {
//                     $("#ClassList_" + c.classId + "_IsForNewStudents").prop("checked", c.isForNewStudents);
//                     $("#ClassList_" + c.classId + "_IsForOldStudents").prop("checked", c.isForOldStudents);
//                 });
//             }
//             $('#btnAssign').text('Update');
//             $('#BtnClearM').hide();
//             $('#frmFeeStructureM select').prop('disabled', true);
//         },
//         error: function (err) {
//             alert("Failed to load assignment details.");
//         }
//     });
// }

// function DeleteAssignment(assignmentId) {
//     if (!assignmentId) return;

//     // 🔴 Confirmation
//     if (!confirm("Are you sure you want to delete this assignment?")) {
//         return;
//     }

//     $.ajax({
//         url: '/FeesManagement/DeleteAssignment',
//         type: 'POST', // 🔐 POST recommended
//         data: { id: assignmentId },
//         success: function (resp) {

//             if (resp > 0) {
//                 $('#showp').show();
//                 $('#ptag').html('Assignment deleted successfully');

//                 // Reload page OR remove row
//                 setTimeout(function () {
//                     location.reload();
//                 }, 1000);

//             } else if (resp === -1) {
//                 $('#showp').show();
//                 $('#ptag').html('❌ Cannot delete. Assignment is already in use.');
//             } else {
//                 $('#showp').show();
//                 $('#ptag').html('❌ Delete failed.');
//             }

//             setTimeout(function () {
//                 $('#showp').hide();
//             }, 3000);
//         },
//         error: function () {
//             $('#showp').show();
//             $('#ptag').html('❌ Server error while deleting.');
//         }
//     });
// }


// //////////////*****End Mapping */

// ////////***** Start ConcessionPolicy******/
// function EditPolicyList(policyId) {
//     $.ajax({
//         url: '/FeesManagement/GetConcessionPolicyById', // new controller action
//         type: 'GET',
//         data: { id: policyId },
//         success: function (res) {
            
//             if (!res.success) {
//                 alert(res.message);
//                 return;
//             }
            
//             let data = res.data;

//             // Show creation section and hide list
//             $('#ConcessionPolicyListSection').hide();
//             $('#ConcessionPolicyCreationSection').removeClass('d-none').show();

//             // Fill form fields
//             $('#ConcessionPolicyId').val(data[0].concessionPolicyId);
//             $('#CSessionId').val(data[0].sessionId);
//             $('#CSchoolId').val(data[0].schoolId);
//             $('#CPolicyTypeid').val(data[0].policyTypeid);
//             $('#PolicyName').val(data[0].policyName);
//             $('#Fdate').val(formatDateDMY(data[0].fromDate));
//             $('#Tdate').val(formatDateDMY(data[0].toDate));
//             $('#ConbtnSave').text("Update");
            
//             $('#CPolicyTypeid').val(data[0].policyTypeid).trigger('change');

//         },
//         error: function (err) {
//             console.error(err);
//             alert('Something went wrong while fetching policy details.');
//         }
//     });
// }
// function formatDateDMY(dateStr) {
//     if (!dateStr) return '';

//     dateStr = dateStr.split('T')[0].split(' ')[0];

//     let day, month, year;


//     if (dateStr.includes('-')) {
//         let parts = dateStr.split('-');

//         if (parts[0].length === 4) {
//             // yyyy-MM-dd
//             year = parts[0];
//             month = parts[1];
//             day = parts[2];
//         } else {
//             // dd-MM-yyyy
//             day = parts[0];
//             month = parts[1];
//             year = parts[2];
//         }
//     }
//     // dd/MM/yyyy
//     else if (dateStr.includes('/')) {
//         let parts = dateStr.split('/');
//         day = parts[0];
//         month = parts[1];
//         year = parts[2];
//     }
//     else {
//         return '';
//     }

//     return `${month.padStart(2, '0')}/${day.padStart(2, '0')}/${year}`;
// }


// function DeletePolicyList(ConcessionPolicyId) {
//     if (!ConcessionPolicyId) return;

//     // 🔴 Confirmation
//     if (!confirm("Are you sure you want to delete this Concession Policy?")) {
//         return;
//     }

//     $.ajax({
//         url: '/FeesManagement/DeletePolicy',
//         type: 'POST', // 
//         data: { id: ConcessionPolicyId },
//         success: function (resp) {

//            // if (resp > 0) {
//                 $('#showp').show();
//                 $('#ptag').html('Policy deleted successfully');

//                 // Reload page OR remove row
//                 setTimeout(function () {
//                     location.reload();
//                 }, 1000);

//            // }
//             //else if (resp === -1) {
//             //    $('#showp').show();
//             //    $('#ptag').html('❌ Cannot delete. Assignment is already in use.');
//             //} else {
//             //    $('#showp').show();
//             //    $('#ptag').html('❌ Delete failed.');
//             //}

//             setTimeout(function () {
//                 $('#showp').hide();
//             }, 3000);
//         },
//         error: function () {
//             $('#showp').show();
//             $('#ptag').html('❌ Server error while deleting.');
//         }
//     });
// }
// $('#btnFilter').on('click', function () {

//     let sessionId = $('#SessionId').val() || null;
//     let schoolId = $('#SchoolId').val() || null;
//     let policyTypeId = $('#PolicyTypeid').val() || null;
//     let searchText = $('#SearchText').val();
    
//     $.ajax({
//         url: '/FeesManagement/FilterConcessionPolicy',
//         type: 'GET',
//         dataType: 'json', 
//         data: {
//             sessionId: sessionId,
//             schoolId: schoolId,
//             policyTypeId: policyTypeId,
//             searchText: searchText
//         },
//         success: function (res) {
//             ;
//             console.log(res);
//             if (res.success === true) {
//                 bindPolicyTable(res.data);
//             }
//         },
//         error: function (xhr, status, error) {
            
//             console.log("AJAX ERROR", xhr.responseText);
//         }
//     });
// });
// function bindPolicyTable(data) {
    
//     let tbody = '';

//     if (data.length === 0) {
//         tbody = `<tr>
//                     <td colspan="7" class="text-muted text-center">
//                         No policies found
//                     </td>
//                  </tr>`;
//     } else {
//         $.each(data, function (i, item) {
//             tbody += `<tr>
//                 <td>
//                     <i class="fa fa-pencil" onclick="EditPolicyList(${item.concessionPolicyId})"></i>
//                     <i class="fa fa-trash" onclick="DeletePolicyList(${item.concessionPolicyId})"></i>
//                 </td>
//                 <td>${item.sessionName}</td>
//                 <td>${item.schoolName}</td>
//                 <td>${item.policyType}</td>
//                 <td class="text-start ps-3">${item.policyName}</td>
//                 <td>${item.fromDate}</td>
//                 <td>${item.toDate}</td>
//             </tr>`;
//         });
//     }

//     $('table tbody').html(tbody);
// }


// ////////***** End ConcessionPolicy******/

// ////////***** Start FeeReceipt******/

// $('#txtStudentSearch').on('blur', function () {
//     var searchText = $(this).val();

//     if (searchText === '') return;

//     $.ajax({
//         url: '/FeesManagement/GetStudentDetails',
//         type: 'GET',
//         data: { searchText: searchText },
//         success: function (res) {
//             if (res != null) {
//                 $('#stName').text(res.studentName);
//                 $('#admissionNo').text(res.admissionNo);
//                 $('#classSection').text(res.classSection);
//                 $('#fatherName').text(res.fatherName);
//                 $('#category').text(res.category);
//                 $('#status').text(res.status);
//             } else {
//                 clearStudentDetails();
//             }
//         }
//     });
// });
// function SearchText() {
    
  
// }

// function clearStudentDetails() {
//     $('#stName,#admissionNo,#classSection,#fatherName,#category,#status').text('-');
// }



// /////////////////////******** Fees Collection Start ********///////////////
// function loadFeesCollectionList() {
//     var classId = $('#ddlFeesCollectionClass').val() || '';
//     var sectionId = $('#ddlFeesCollectionSection').val() || '';
//     var searchText = $('#txtFeesCollectionSearch').val() || '';

//     $.ajax({
//         type: "GET",
//         url: "/FeesManagement/GetFeesCollectionList",
//         data: { classId: classId, sectionId: sectionId, searchText: searchText },
//         success: function (res) {
//             var tbody = $('#tbFeesCollectionBody');
//             tbody.empty();

//             if (!res.success) {
//                 tbody.append('<tr><td colspan="6" class="text-center text-danger">' + (res.message || 'Error loading data') + '</td></tr>');
//                 return;
//             }

//             var data = res.data || [];

//             if (data.length === 0) {
//                 tbody.append('<tr><td colspan="6" class="text-center text-muted">No students found</td></tr>');
//                 return;
//             }

//             $.each(data, function (i, row) {
//                 var badgeClass = 'bg-secondary';
//                 if (row.statusType === 'success') badgeClass = 'bg-success';
//                 else if (row.statusType === 'warning') badgeClass = 'bg-warning text-dark';
//                 else if (row.statusType === 'danger') badgeClass = 'bg-danger';

//                 var tr = '<tr>' +
//                     '<td>' + (row.admissionNo || '') + '</td>' +
//                     '<td class="text-start ps-3">' + (row.studentName || '') + '</td>' +
//                     '<td>' + (row.className || '') + '</td>' +
//                     '<td>' + (row.sectionName || '') + '</td>' +
//                     '<td><span class="badge rounded-pill ' + badgeClass + '">' + (row.statusText || '') + '</span></td>' +
//                     '<td><button class="btn btn-outline-primary btn-sm rounded-pill" onclick="collectFees(' + row.studentId + ')">Collect</button></td>' +
//                     '</tr>';

//                 tbody.append(tr);
//             });
//         },
//         error: function () {
//             $('#tbFeesCollectionBody').html('<tr><td colspan="6" class="text-center text-danger">Failed to load list</td></tr>');
//         }
//     });
// }

// function collectFees(studentId) {
//     // Navigates to the FeeReceipt page; studentId preload there is a separate follow-up
//     window.location.href = '/FeesManagement/FeeReceipt?studentId=' + studentId;
// }



/////////////////////******** FeeHead Section REMOVED ********///////////////
// NOTE: Fee Head grid, edit, and delete logic now lives ONLY inside
// FeeHead.cshtml (LoadFeeHeadList / EditFeeHead / DeleteFeeHeadRow).
// This duplicate block (loadFeeHeadGrid / getHeadData / DeleteFeeHeadData)
// was removed because it targeted the SAME table (#FeeHeadDetails /
// #tbFeeHeadData) without destroying the DataTable instance first,
// causing a cache conflict: deleted rows appeared to vanish entirely,
// and adding a new record brought back a stale cached listing.
// If you need this logic again, use the version inside FeeHead.cshtml
// (it already does the correct isDataTable() -> clear().destroy() check).

function htmlEncode(value) {
    if (!value) return '';
    return $('<div/>').text(value).html();
}
function Clear() {
    $('#btnSave').show();
    $('#btnUpdate').hide();
    $('#divInstalldetail').hide();
    $('#reviewSection').hide();
}
/////////////////////******** FeeType Start ********///////////////
function loadFeeType() {

    $.ajax({
        type: "GET",
        url: "/FeesManagement/GetFeeType",
        contentType: "application/json",
        dataType: "json",   // fixed: was "datatype" (typo, jQuery ignores unknown keys and used to force a manual JSON.parse below)
        success: function (data) {

            // Server may already return parsed JSON (ASP.NET Json() result) or a JSON string.
            // Handle both safely instead of blindly calling JSON.parse (which used to crash
            // if the server response was already an object).
            if (typeof data === "string") {
                try { data = JSON.parse(data); } catch (e) { data = []; }
            }

            var monthKeys = ["APR", "MAY", "JUN", "JUL", "AUG", "SEP", "OCT", "NOV", "DEC", "JAN", "FEB", "MAR"];

            // Helper: safely read a field regardless of case differences from the server
            // (e.g. server sends "APR" but code expects "Apr", etc.)
            function getVal(row, key) {
                if (row[key] !== undefined && row[key] !== null) return row[key];
                var foundKey = Object.keys(row).find(function (k) {
                    return k.toLowerCase() === key.toLowerCase();
                });
                return foundKey ? row[foundKey] : null;
            }

            // Helper: format an amount safely — never prints the literal string "null"/"undefined"
            function fmtAmount(val) {
                if (val === null || val === undefined || val === "" || val === "null" || val === "undefined") return "—";
                var num = parseFloat(val);
                if (isNaN(num)) return "—";
                return "₹" + num.toLocaleString("en-IN");
            }

            var tbody = $('#tblFeeTypeDetail');
            tbody.empty();

            if (!data || data.length === 0) {
                tbody.html("<tr style='text-align:center;'><td colspan='" + (monthKeys.length + 3) + "'>No data found</td></tr>");
                if (typeof Pace !== 'undefined') Pace.stop();
                return;
            }

            // Group rows by ClassName so the class-header row + monthly-total row (which
            // FeeType.cshtml's filter/search JS relies on via the "data-class" attribute)
            // render exactly like the original static sample markup did.
            var groups = {};
            var groupOrder = [];

            $.each(data, function (i, row) {
                var className = getVal(row, "ClassName") || "Unassigned";
                if (!groups[className]) {
                    groups[className] = [];
                    groupOrder.push(className);
                }
                groups[className].push(row);
            });

            var html = "";

            $.each(groupOrder, function (gi, className) {
                var rows = groups[className];

                // Class group header row
                html += '<tr class="table-secondary fw-bold classGroupRow" data-class="' + String(className).toLowerCase() + '">' +
                    '<td colspan="' + (monthKeys.length + 2) + '" style="text-align:left;">' +
                    '<span class="badge bg-primary me-2">' + className + '</span>' +
                    rows.length + ' fee type(s)</td></tr>';

                // Track monthly totals for this class
                var monthTotals = monthKeys.map(function () { return 0; });

                $.each(rows, function (ri, row) {
                    var feeTypeId = getVal(row, "FeeTypeId");
                    var feeTypeName = getVal(row, "FeeTypeName") || "";
                    // Needed so Edit/Delete act on the correct FeeType+Class row —
                    // a fee type can exist for multiple classes with different amounts.
                    var classId = getVal(row, "ClassId");

                    html += '<tr class="feeRowItem" data-class="' + String(className).toLowerCase() + '" data-feetype="' + String(feeTypeName).toLowerCase() + '">';
                    html += '<td style="text-align:left;">' + feeTypeName + '</td>';

                    $.each(monthKeys, function (mi, mKey) {
                        var raw = getVal(row, mKey);
                        var num = parseFloat(raw);
                        if (!isNaN(num)) monthTotals[mi] += num;
                        html += '<td>' + fmtAmount(raw) + '</td>';
                    });

                    var annual = getVal(row, "Annual");
                    html += '<td class="fw-bold">' + fmtAmount(annual) + '</td>';

                    // View icon removed — Edit/Delete now carry both FeeTypeId and ClassId
                    // so the correct row (this class's amount for this fee type) is targeted.
                    html += '<td>' +
                        '<i class="fa fa-pencil text-warning" onclick="editFeeType(' + feeTypeId + ',' + classId + ')" title="Edit" style="cursor:pointer; margin-right:10px;"></i>' +
                        '<i class="fa fa-trash text-danger" onclick="deleteFeeTypeRow(' + feeTypeId + ',' + classId + ')" title="Delete" style="cursor:pointer;"></i>' +
                        '</td>';
                    html += '</tr>';
                });

                // Monthly total row for this class
                var annualTotal = 0;
                html += '<tr class="table-dark text-white fw-bold monthlyTotalRow" data-class="' + String(className).toLowerCase() + '">';
                html += '<td style="text-align:left;"><i class="fa fa-book"></i> Monthly Total</td>';
                $.each(monthTotals, function (mi, total) {
                    annualTotal += total;
                    html += '<td>' + (total > 0 ? "₹" + total.toLocaleString("en-IN") : "—") + '</td>';
                });
                html += '<td>' + (annualTotal > 0 ? "₹" + annualTotal.toLocaleString("en-IN") : "—") + '</td>';
                html += '<td></td></tr>';
            });

            tbody.html(html);

            // NOTE: this grid is rendered manually (grouped rows + totals), so it is NOT
            // wrapped in $.fn.DataTable() here — doing so would break the custom
            // classGroupRow / monthlyTotalRow layout that FeeType.cshtml's own
            // filter/search/export functions depend on. If you need DataTable's paging
            // features on this grid later, that grouping logic needs to move into
            // DataTable's rowGroup extension instead of plain <tr> injection.
            if (typeof Pace !== 'undefined') Pace.stop();
        },
        error: function (e) {
            console.log('loadFeeType fail', e);
            if (typeof Pace !== 'undefined') Pace.stop();
        }
    });

    var $selType = $('#InstallmentTypeId');
    var $tb = $('#tbInstallments');
    var $label = $('#installmentTypeLabel');

    function buildRows(items) {
        $tb.empty();

        for (var i = 0; i < items.length; i++) {
            var idx = i;

            var name = items[i].InstallName || ('Inst ' + (i + 1));
            var number = items[i].Installid || (i + 1);

            var DueDate = items[i].DueDate
                ? items[i].DueDate.split('T')[0]
                : '';
            var InvoiceDate = items[i].InvoiceDate
                ? items[i].InvoiceDate.split('T')[0]
                : '';

            var row =
                '<tr>' +
                '<td>' +
                '<input type="hidden" name="Installments[' + idx + '].Installid" value="' + number + '" />' +
                '<input type="hidden" name="Installments[' + idx + '].InstallName" value="' + name + '" />' +
                '<span>' + name + '</span>' +
                '</td>' +
                '<td>' +
                '<input type="date" class="form-control" name="Installments[' + idx + '].DueDate" value="' + DueDate + '"  />' +
                '</td>' +
                '<td>' +
                '<input type="date" class="form-control" name="Installments[' + idx + '].InvoiceDate"  value="' + InvoiceDate + '" />' +
                '</td>' +
                '</tr>';

            $tb.append(row);
        }
    }



    $selType.on('change', function () {

        $("#divInstalldetail").show();
        var val = $(this).val();
        if (!val) {
            $label.text('Select');
            $tb.empty();
            return;
        }

        // Update label text
        var selText = $('#selInstallmentType option:selected').text();
        $label.text(selText);
        var FeeTypeId = $('#FeeTypeId').val();


        $.ajax({
            url: '/FeesManagement/GetInstallmentsForType',
            data: { installmentTypeId: val, FeeTypeId: FeeTypeId },
            method: 'GET',
            success: function (data) {
                if (typeof data === 'string' && data.length) {
                    try { data = JSON.parse(data); } catch (e) { data = []; }
                }
                if (data && data.length) {
                    buildRows(data);
                } else {
                    buildRows([{ InstallmentNumber: 1, InstallmentName: 'Inst 1' }]);
                }
            },
            error: function () {
                buildRows([{ InstallmentNumber: 1, InstallmentName: 'Inst 1' }]);
            }
        });
    });


    if ($selType.val()) {
        $selType.trigger('change');
    }

}

// ===================================================
// Wizard-aware Edit — loads the FeeType+Class row via
// /FeesManagement/GetFeeTypeWizardById and pre-fills the
// Step 1/2/3 wizard form (same form used for Save).
// ===================================================
function editFeeType(feeTypeId, classId) {
    $.ajax({
        type: "GET",
        url: "/FeesManagement/GetFeeTypeWizardById",
        data: { feeTypeId: feeTypeId, classId: classId },
        dataType: "json",
        success: function (res) {
            if (!res || !res.success) {
                alert(res && res.message ? res.message : "Record not found");
                return;
            }
            var data = res.data;

            $('#feeTypeListSection').addClass('d-none');
            $('#feeTypeSetupSection').removeClass('d-none');

            // Hidden FeeTypeId (used by controller to know this is an Update)
            $('input[name=FeeTypeId]').val(data.feeTypeId);

            // Reset extra fee-type rows, keep only the first row, and fill it
            $('#feeTypeRows .feeTypeRow').not(':first').remove();
            feeRowIndex = 1;
            $('#feeTypeRows .feeTypeRow:first select').val(data.feeTypeId);
            $('#feeTypeRows .feeTypeRow:first input[type=number]').val(data.amount);

            // Highlight months that have a value
            $('.month-btn').removeClass('active btn-primary').addClass('btn-outline-secondary');
            (data.months || []).forEach(function (m) {
                $('.month-btn[data-month="' + m + '"]').addClass('active btn-primary').removeClass('btn-outline-secondary');
            });
            if (typeof syncMonthHiddenInputs === 'function') syncMonthHiddenInputs();

            // Only this row's class checked (edit = single class at a time)
            $('.classCheckbox').prop('checked', false);
            $('#cls_' + data.classId).prop('checked', true);
            $('#chkAllClasses').prop('checked', false);

            $('#btnSave').hide();
            $('#btnUpdate').show();

            $('html,body').animate({ scrollTop: $('#feeTypeSetupSection').offset().top - 20 }, 300);
        },
        error: function () {
            alert('Failed to load record for edit');
        }
    });
}

// ===================================================
// Wizard-aware Delete — removes ONE FeeType+Class row
// via /FeesManagement/DeleteFeeTypeWizard, then reloads
// the grid so the row disappears without a full reload.
// ===================================================
function deleteFeeTypeRow(feeTypeId, classId) {
    if (!confirm('Are you sure you want to delete this fee type row?')) return;

    $.ajax({
        url: '/FeesManagement/DeleteFeeTypeWizard',
        type: 'POST',
        data: { feeTypeId: feeTypeId, classId: classId },
        success: function (resp) {
            if (resp && resp.success) {
                $('#showp').show();
                $('#ptag').html('Record Deleted Successfully');
                loadFeeType();
            } else {
                $('#showp').show();
                $('#ptag').html((resp && resp.message) ? resp.message : 'Delete failed');
            }
            setTimeout(function () { $('#showp').hide(); }, 2000);
        },
        error: function () {
            $('#showp').show();
            $('#ptag').html('Delete failed');
            setTimeout(function () { $('#showp').hide(); }, 2000);
        }
    });
}


/////////////////////******** FeeType End ********///////////////

/////////////////////******** FeeType Structure ********///////////////
function loadFeeStructure() {
    $.ajax({
        type: "GET",
        url: "/FeesManagement/GetFeeStructure",
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);
            var tr = "";

            if (data.length > 0) {
                for (var i = 0; i < data.length; i++) {
                    tr += "<tr>";
                    tr += '<td>' +
                        '<i class="fa fa-eye text-info" ' +
                        'onclick="viewFeeStructure(\'' + data[i].structureid + '\')" ' +
                        'title="View" style="cursor:pointer; margin-right:10px;"></i>' +

                        '<i class="fa fa-pencil text-warning" ' +
                        'onclick="getFeeStructureData(\'' + data[i].structureid + '\')" ' +
                        'title="Edit" style="cursor:pointer; margin-right:10px;"></i>' +

                        '<i class="fa fa-trash text-danger" ' +
                        'onclick="DeleteStructure(\'' + data[i].structureid + '\')" ' +
                        'title="Delete" style="cursor:pointer;"></i>' +
                        '</td>';
                    tr += "<td>" + (data[i].SchoolName || '') + "</td>";
                    tr += "<td>" + (data[i].StructureName || '') + "</td>";
                    tr += "<td>" + (data[i].FeeTypeName || '') + "</td>";
                    tr += "</tr>";
                }
            } else {
                tr = "<tr style='text-align: center;'><td colspan='4'>No data found</td></tr>";
            }

            $('#tblFeeStructureDetail').html(tr);

           
            if ($('#FeeStructureDetails').length) {
                var hasDataTable = (typeof $.fn.dataTable !== 'undefined' && typeof $.fn.dataTable.isDataTable === 'function')
                    || (typeof $.fn.DataTable !== 'undefined' && typeof $.fn.DataTable.isDataTable === 'function');

                if (hasDataTable) {
                   
                    var alreadyInit = false;
                    if (typeof $.fn.dataTable !== 'undefined' && typeof $.fn.dataTable.isDataTable === 'function') {
                        alreadyInit = $.fn.dataTable.isDataTable('#FeeStructureDetails');
                    } else if (typeof $.fn.DataTable !== 'undefined' && typeof $.fn.DataTable.isDataTable === 'function') {
                        alreadyInit = $.fn.DataTable.isDataTable('#FeeStructureDetails');
                    }

                    if (alreadyInit) {
                        try {
                            $('#FeeStructureDetails').DataTable().clear().destroy();
                        } catch (err) {
                            console.warn('DataTable destroy error:', err);
                        }
                    }
                }
            }


            if (typeof $.fn.DataTable !== 'undefined' || typeof $.fn.dataTable !== 'undefined') {
                $('#FeeStructureDetails').DataTable({
                    pageLength: 10,
                    responsive: true
                });
            }
            Pace.stop();
        },
        error: function (e) {
            console.log('Error loading fee structure:', e);
            Pace.stop();
        }
    });



  
    $(document).on('click', '.deleteRow', function () {
        $(this).closest('tr').remove();
        
        reindexReviewRows();
        $('#btnAdd').prop('disabled', false);
    });


    $("#chkInAll").change(function () {
        $("#IsAllInstallments").val(this.checked);
    });




    $("#chkInAll").change(function () {
        if ($(this).is(":checked")) {
            $("#divInstalldetail").show();
            $("#chkInParticular").prop("checked", false); // uncheck the other
            
        }
    });

    $("#chkInParticular").change(function () {
        if ($(this).is(":checked")) {
            $("#divInstalldetail").hide();
            $("#chkInAll").prop("checked", false); // uncheck the other
           
        }
    });
    
   
    $('#btnSave').click(function (e) {
        e.preventDefault();
        var feeItems = getFeeDataFromReview();
       
        if (typeof reindexReviewRows === 'function') reindexReviewRows();

        var buttonText = $(this).text().trim();
        var formCommand = buttonText;
        var formData = new FormData($('#frmFeeStructure')[0]);
        formData.append('FormCommand', formCommand);
        if (formCommand === 'Update') formData.append('FeeStructureId', $('#FeeStructureId').val());

        if (feeItems.length) {
            formData.append('FeeInstallAmountJson', JSON.stringify(feeItems));
        }
        $.ajax({
            url: '/FeesManagement/SaveFeeStructure',
            type: 'POST',
            data: formData,
            processData: false,
            contentType: false,
            beforeSend: function () {
                // Show loading
                $('#btnSave').prop('disabled', true).html('<i class="fa fa-spinner fa-spin"></i> ' + buttonText + 'ing...');
            },
            success: function (response) {
                alert(buttonText + ' successful!');
                location.reload();
            },
            error: function (xhr, status, error) {
                alert(buttonText + ' failed: ' + error);
                $('#btnSave').prop('disabled', false).text(buttonText);
            }
        });
    })
}

function reindexReviewRows() {
    $('#reviewBody tr').each(function (index) {
        $(this).find('input[name^="FeeInstallAmount["]').each(function () {
            var oldName = $(this).attr('name');
            var newName = oldName.replace(/\[(\d+)\]/, '[' + index + ']');
            $(this).attr('name', newName);
        });
    });
}


function viewFeeStructure(structureId) {

    $.ajax({
        url: '/FeesManagement/GetFeeStructureDetails',
        type: 'GET',
        data: { structureId: structureId },
        success: function (res) {

            // Populate header information
            $('#viewSession').text(res.session || 'N/A');
            $('#viewSchool').text(res.school || 'N/A');
            $('#viewStructureName').text(res.structureName || 'N/A');
            $('#viewFeeType').text(res.feeType || 'N/A');
            $('#viewPurpose').text(res.purpose || 'N/A');

            // Populate fee heads table
            var tbody = $('#tblViewFeeHeads');
            tbody.empty();

            var totalAmount = 0;

            if (res.feeInstallAmount && res.feeInstallAmount.length > 0) {
                $.each(res.feeInstallAmount, function (i, head) {
                    var row = '<tr>' +
                        '<td>' + (res.head || 'N/A') + '</td>' +

                        '<td>' + (head.installmentName || 'N/A') + '</td>' +
                        '<td>' + (head.amount || '0') + '</td>' +
                        '</tr>';
                    tbody.append(row);

                    // Calculate total
                    totalAmount += parseFloat(head.amount || 0);
                });
            } else {
                tbody.append('<tr><td colspan="3" class="text-center">No fee heads found</td></tr>');
            }

            // Display total amount
            $('#viewTotalAmount').text(totalAmount.toFixed(2));

            // Show the modal
            $('#viewFeeStructureModal').modal('show');
        },
        error: function (xhr, status, error) {
            console.log('Error loading fee structure details:', error);
            alert('Failed to load fee structure details. Please try again.');
        }
    });
}

function getFeeStructureData(structureId) {
    $.ajax({
        url: '/FeesManagement/GetFeeStructureById',
        type: 'GET',
        data: { structureId: structureId },
        dataType: 'json',
        contentType: 'application/json',
        success: function (response) { // Changed parameter name to 'response'

            var response = JSON.parse(response);
            if (response) {
                
                var structure = response; 
                // Hide list, show form
                $('#FeeStructureListSection').addClass('d-none');
                $('#feeStructureSetupSection').removeClass('d-none');

               
                $('[name="FeeStructureId"]').val(structure[0].structureid || '');
                $('[name="AcademicSessionId"]').val(structure[0].AcademicSessionId || '').trigger('change');
                $('[name="SchoolId"]').val(structure[0].schoolid || '').trigger('change');
                $('[name="StructureName"]').val(structure[0].StructureName || '');
                $('[name="FeeTypeId"]').val(structure[0].feetypeid || '').trigger('change');
                $('[name="FeeHeadId"]').val(structure[0].FeeHeadId || '').trigger('change');
                //
                // Set purpose radio button
                $('[name="Purpose"][value="' + (structure[0].PurposeType || 1) + '"]').prop('checked', true);

                // Show update button, hide save
                $('#btnSave').text('Update');
                // $('#btnAdd').hide();
               
                $('#btnSave').show();
                $('#divInstalldetail').hide();
                $('#chkInParticular').prop('checked', true);
                if (structure.length > 0) {
                    if (structure.length > 1) {
                        //$('#chkInAll').prop('checked', true);
                        //$('#chkInParticular').prop('checked', false);
                       // $('#divInstalldetail').show();
                        $('#divParticularInstallment').show();

                        loadAllInstallments(true);
                       
                    } else {
                        //$('#chkInParticular').prop('checked', true);
                       // $('#chkInAll').prop('checked', false);
                        $('#divParticularInstallment').show();
                        $('#divInstalldetail').hide();

                        // Load particular installment
                        loadParticularInstallments();
                    }
                    $('#chkInAll').prop('disabled', true);
                    //$('#btnAdd').prop('disabled', false);
                    $('[name="AcademicSessionId"]').prop('disabled', true);
                    $('[name="SchoolId"]').prop('disabled', true);
                    $('[name="FeeTypeId"]').prop('disabled', true);
                    // $('[name="FeeHeadId"]').prop('disabled', true);
                   // $('#chkInAll').prop('disabled', true);
                    //$('#chkInParticular').prop('disabled', true);
                    $('[name="StructureName"]').prop('disabled', true);
                    // Also disable purpose radio buttons
                    $('[name="Purpose"]').prop('disabled', true);
                    $('#reviewBody tr').last().find('button.remove-head').trigger('click');
                    addDetail();
                    BindInstallments();
                }


                // Scroll to form
                //   $('html,body').animate({ scrollTop: $('.widget-body').offset().top - 20 }, 300);
            } else {
                console.error('Empty response received');
                $('#showp').show();
                $('#ptag').html('No data received from server');
                setTimeout(function () { $('#showp').hide(); }, 2000);
            }

        },
        error: function (xhr, status, error) {
            console.log('Error loading fee structure data:', error);
            console.log('Status:', status);
            console.log('Response:', xhr.responseText);

            $('#showp').show();
            $('#ptag').html('Failed to load fee structure data');
            setTimeout(function () { $('#showp').hide(); }, 2000);
        }
    });
}

$('#FeeHeadId').on('change', function () {
    var has = $(this).val() && $(this).val() !== '';
    //$('#btnAdd').prop('disabled', !has);
    BindInstallments();
}).trigger('change');
var rowHtml;
$('#btnAdd').off('click').on('click', function () {
    if ($('#AcademicSessionId').val() == "") {
        $('#valAcademicSessionId').text("Please select session");
        return false;
    }
    if ($('#SchoolId').val() == "") {
        $('#valSchoolId').text("Please select school");
        return false;
    }
    if ($('#FeeTypeId').val() == "") {
        $('#valFeeTypeId').text("Please select FeeType");
        return false;
    }
    if ($('#StructureName').val() == "") {
        $('#valStructureName').text("Please enter Structure Name");
        return false;
    }
    if ($('#FeeHeadId').val() == "") {
        $('#valFeeHeadId').text("Please enter Structure Name");
        return false;
    }
    
    addDetail();
});

function addDetail() {
    var headId = $('#FeeHeadId').val();
    var headText = $('#FeeHeadId option:selected').text() || 'Unknown';

    var isAll = $('#chkInAll').is(':checked');
    var installments = [];
    
    if (isAll) {
        $('#tbInstallmentsAmt tr').each(function (i) {
            var headName; 
            var headNameId;
            var $tr = $(this);
            var instId = $tr.find('.installment-amount').data('installment-id') || $tr.data('installid') || '';
            var instName = $tr.find('td').first().text().trim();
            var amount = $tr.find('.installment-amount').val();
            var feeStructureDetailId = $tr.find('.fee-structure-detail-id').val();
            if (feeStructureDetailId > 0) {
                 headName = $tr.find('td').eq(1).text().trim(); // HeadName is second column
                 headNameId = $tr.find('.head-id').val();
            }
            else {
                 headName = headText; // HeadName is second column
                 headNameId = headId;
            }
            if ((amount !== undefined && amount !== '') && (instId || instName)) {
                installments.push({
                    id: instId,
                    name: instName,
                    amount: amount,
                    feestructuredetailid: feeStructureDetailId,
                    headName: headName,
                    headNameId: headNameId
                });
            }
        });
    } else {
        var pid = $('#ddlInstallment').val();
        var pamt = $('input[name="ParticularAmount"]').val();
        var pname = $('#ddlInstallment option:selected').text();
        //if (!pid || !pamt) {
        //    alert('Please select an installment and enter amount.');
        //    return;
        //}
       
        installments.push({ id: pid, name: pname, amount: pamt, headNameId: headId });
    }

   
    if (!installments.length) {
        alert('Please enter amount(s) for installments before adding.');
        return;
    }
    
    
    if (!isAll) {
        var pid = installments[0].id;
        var hid = installments[0].headNameId;
        
        if (pid !== undefined && pid !== null && pid !== '') {
            
            var $rowsToCheck = $('#reviewBody').find('tr[data-head-id="' + headId + '"]');
            var updated = false;

            $rowsToCheck.each(function () {
                var $r = $(this);
                var hidInst = $r.find('.installment-hidden-row[data-prop="InstallmentId"]').val();
                var hidHead = $r.find('.installment-hidden-row[data-prop="FeeHeadId"]').val();
               
                if ((typeof hidInst === 'undefined' || hidInst === '') && typeof $r.find('td').eq(1).data('installment-id') !== 'undefined') {
                    hidInst = $r.find('td').eq(1).data('installment-id');
                }

                
                if (String(hidInst) === String(pid) && String(hidHead) === String(hid)) {
                  
                    $r.find('.installment-hidden-row[data-prop="Amount"]').val(installments[0].amount);
                    $r.find('td').eq(2).text(installments[0].amount);

                   
                    var $detail = $r.find('.installment-hidden-row[data-prop="feestructuredetailid"]');
                    if ($detail.length && installments[0].feestructuredetailid !== undefined) {
                        $detail.val(installments[0].feestructuredetailid || '');
                    }
                    var $fh = $r.find('.installment-hidden-row[data-prop="FeeHeadId"]');
                    if ($fh.length) {
                        
                        $fh.val(installments[0].headNameId || headId);
                    }

                    updated = true;
                    return false; 
                }
            });

            if (updated) {
                reindexReviewRows();
                $('#reviewSection').show();
                $('#btnSave').show();
                $('.installment-amount').val('');
                return; 
            }
        }

        
        rowHtml = buildReviewRowHtml(headId, headText, installments, false);
        $('#reviewBody').append(rowHtml);
        reindexReviewRows();
        $('#reviewSection').show();
        $('#btnSave').show();
        $('.installment-amount').val('');
        return;
    }


    
    function normalizeList(list) {
        return list.map(function (it) {
            return {
                id: (it.id === '' ? '' : Number(it.id).toString()),
                amount: (it.amount === '' ? '' : parseFloat(it.amount).toFixed(2))
            };
        });
    }

    var newNorm = normalizeList(installments);

    
    var $existing = $('#reviewBody').find('tr[data-head-id="' + headId + '"]');
    if ($existing.length) {
  
        var existingInst = [];
        $existing.each(function () {
            var $r = $(this);
            var hidInst = $r.find('.installment-hidden-row[data-prop="InstallmentId"]').val();
            var hidAmt = $r.find('.installment-hidden-row[data-prop="Amount"]').val();

            // fallbacks
            if ((typeof hidInst === 'undefined' || hidInst === '') && typeof $r.find('td').eq(1).data('installment-id') !== 'undefined') {
                hidInst = $r.find('td').eq(1).data('installment-id');
            }
            if ((typeof hidAmt === 'undefined' || hidAmt === '') && $r.find('td').eq(2).text().trim()) {
                hidAmt = $r.find('td').eq(2).text().trim();
            }

            existingInst.push({
                id: (hidInst === '' ? '' : Number(hidInst).toString()),
                amount: (hidAmt === '' ? '' : parseFloat(hidAmt).toFixed(2))
            });
        });

        
        var identical = (existingInst.length === newNorm.length) &&
            existingInst.every(function (e, idx) {
                var n = newNorm[idx];
                return e.id === n.id && e.amount === n.amount;
            });

        

        
    }

   
    rowHtml = buildReviewRowHtml(headId, headText, installments, isAll);
    
 

    $('#reviewBody').append(rowHtml);

   
    reindexReviewRows();

   
    $('#reviewSection').show();
    $('#btnSave').show();
    
    $('.installment-amount').val("");
}


function buildReviewRowHtml(headId, headText, installments, isAll) {
    var rows = '';
    
    installments = installments || [];
    var n = installments.length || 1;
    var headName;
    // Hidden header info in first row only (keeps head-level flags)
    var headerHidden = '<input type="hidden" class="installment-hidden-fields" data-prop="FeeHeadId" value="' + htmlEncode(headId) + '" />';
    headerHidden += '<input type="hidden" class="installment-hidden-fields" data-prop="IsAllInstallments" value="' + (isAll ? 'true' : 'false') + '" />';

    for (var i = 0; i < n; i++) {
        var it = installments[i] || { id: '', name: '', amount: '' };
        var instName = htmlEncode(it.name || '');
        var instAmount = htmlEncode(it.amount || '');
        var instId = htmlEncode(it.id || '');
        var feestructuredetailid = htmlEncode(it.feestructuredetailid || ''); 
        var FeeHeadId = htmlEncode(it.headNameId || '')
        headName = htmlEncode(it.headName || ''); 
        if (headName == "") {
            headName = headText;
            FeeHeadId = headId;
        }

        rows += '<tr data-head-id="' + htmlEncode(FeeHeadId) + '">';

        
        if (i === 0) {
            rows += '<td class="text-start ps-3"><strong>' + htmlEncode(headName) + '</strong>' + headerHidden + '</td>';
        } else {
            rows += '<td class="text-start ps-3"><strong>' + htmlEncode(headName) + '</strong></td>';
        }

     
        rows += '<td>' + instName + '</td>';
        rows += '<td>' + instAmount + '</td>';

        
        rows += '<td style="display:none">';
        rows += '<input type="hidden" class="installment-hidden-row" data-prop="InstallmentId" value="' + instId + '" />';
        rows += '<input type="hidden" class="installment-hidden-row" data-prop="Amount" value="' + instAmount + '" />';
        rows += '<input type="hidden" class="installment-hidden-row" data-prop="feestructuredetailid" value="' + feestructuredetailid + '" />';
        rows += '<input type="hidden" class="installment-hidden-row" data-prop="FeeHeadId" value="' + FeeHeadId + '" />';

        rows += '</td>';

        
        rows += '<td><button type="button" class="btn btn-sm btn-danger remove-head">Remove</button></td>';

        rows += '</tr>';
    }

    return rows;
}

function getFeeDataFromReview() {
    if (typeof reindexReviewRows === 'function') reindexReviewRows();

    var feeItems = [];
    var processedHeads = {};

    
    $('#reviewBody tr').each(function () {
        var $row = $(this);
        var headId = $row.data('head-id') || $row.attr('data-head-id');
        if (!headId) return;

        if (!processedHeads[headId]) {
            processedHeads[headId] = {
                FeeHeadId: [],               
                InstallmentIds: [],
                Amounts: [],
                FeeStructureDetailIds: [],
                IsAllInstallments: false
            };

            
            var $first = $('#reviewBody tr[data-head-id="' + headId + '"]').first();
            var isAllVal = $first.find('input[data-prop="IsAllInstallments"]').val();
            if (typeof isAllVal !== 'undefined') {
                processedHeads[headId].IsAllInstallments = (isAllVal === 'true' || isAllVal === 'True' || isAllVal === '1');
            }

            
            var feeHeadIdHidden = $first.find('input[data-prop="FeeHeadId"]').val();
            if (typeof feeHeadIdHidden !== 'undefined' && feeHeadIdHidden !== null && feeHeadIdHidden !== '') {
                var parsed = parseInt(feeHeadIdHidden, 10);
                processedHeads[headId].FeeHeadId.push(isNaN(parsed) ? feeHeadIdHidden : parsed);
            }
        }

        
        var hidInst = $row.find('.installment-hidden-row[data-prop="InstallmentId"]').val();
        var hidAmt = $row.find('.installment-hidden-row[data-prop="Amount"]').val();
        var hidDetailId = $row.find('.installment-hidden-row[data-prop="feestructuredetailid"]').val();
        var hidheadIdRaw = $row.find('.installment-hidden-row[data-prop="FeeHeadId"]').val() || $row.find('.head-id').val();

      
        if ((typeof hidInst === 'undefined' || hidInst === '') && typeof $row.find('td').eq(1).data('installment-id') !== 'undefined') {
            hidInst = $row.find('td').eq(1).data('installment-id');
        }
        if ((typeof hidAmt === 'undefined' || hidAmt === '') && $row.find('td').eq(2).text().trim()) {
            hidAmt = $row.find('td').eq(2).text().trim();
        }

        if (typeof hidInst !== 'undefined' && hidInst !== '') processedHeads[headId].InstallmentIds.push(Number(hidInst));
        if (typeof hidAmt !== 'undefined' && hidAmt !== '') processedHeads[headId].Amounts.push(Number(hidAmt));

        
        if (typeof hidDetailId !== 'undefined') {
            processedHeads[headId].FeeStructureDetailIds.push(hidDetailId === '' ? null : Number(hidDetailId));
        } else {
            processedHeads[headId].FeeStructureDetailIds.push(null);
        }

        
        if (typeof hidheadIdRaw !== 'undefined' && hidheadIdRaw !== null && hidheadIdRaw !== '') {
            var parsedHeadId = parseInt(hidheadIdRaw, 10);
            processedHeads[headId].FeeHeadId.push(isNaN(parsedHeadId) ? hidheadIdRaw : parsedHeadId);
        } else {
            processedHeads[headId].FeeHeadId.push(null);
        }
    });

    
    for (var k in processedHeads) {
        if (Object.prototype.hasOwnProperty.call(processedHeads, k)) {
            var itm = processedHeads[k];
            if ((itm.InstallmentIds && itm.InstallmentIds.length) || (itm.Amounts && itm.Amounts.length)) {
                feeItems.push(itm);
            }
        }
    }

    return feeItems;
}
function reindexReviewRows() {
    $('#reviewBody tr').each(function (index) {
        $(this).find('input,select,textarea').each(function () {
            var name = $(this).attr('name');
            if (!name) return;
            
            var newName = name.replace(/^FeeInstallAmount\[(?:__IDX__|\d+)\]/, 'FeeInstallAmount[' + index + ']');
            $(this).attr('name', newName);
        });
    });
}


$(document).on('click', '.remove-head', function (e) {
    e.preventDefault();

    var $clickedRow = $(this).closest('tr');
    var headId = $clickedRow.data('head-id');

    // remove only the clicked row
    $clickedRow.remove();

    // remove ALL rows with same FeeHeadId
    $('#reviewBody tr[data-head-id="' + headId + '"]').remove();
    // reindex inputs for model binding
    if (typeof reindexReviewRows === 'function') reindexReviewRows();

    // if no rows left hide review and Save
    if ($('#reviewBody tr').length === 0) {
        $('#reviewSection').hide();
        $('#btnSave').hide();
    }

    // re-enable Add button so user can add again
   
});
$(document).on('change', '#FeeTypeId', function () {
   
    $('#reviewBody').empty();
    if (typeof reindexReviewRows === 'function') reindexReviewRows();

    
    $('.installment-hidden-fields').remove();

    $('#reviewSection').hide();
    $('#btnSave').hide();
   

    $('#tbInstallmentsAmt').empty();

    $('#FeeHeadId').val('').trigger('change');

    if (typeof BindInstallments === 'function') BindInstallments();
});
 function loadAllInstallments(autoAddReview = false) {
    var FeeTypeId = $('#FeeTypeId').val();
    var tbody = $("#tbInstallmentsAmt");
    var structureId = $('#FeeStructureId').val();

    tbody.empty();
    $('.installment-hidden-fields').remove();

    $.ajax({
        url: '/FeesManagement/GetInstallmentsForAll',
        type: 'GET',
        data: {
            feeTypeId: FeeTypeId,
            structureId: structureId
        },
        success: function (data) {
            var data = JSON.parse(data);
            var form = $('#frmFeeStructure');

            $.each(data, function (index, item) {
                var row = `
                <tr>
                    <td>
                        ${item.InstallName}
                    </td>
                    
                    <td>
                        ${item.HeadName}
                    </td>

                    <td>
                        ${item.DueDate}
                    </td>

                    <td>
                        ${item.InvoiceDate}
                    </td>
                    <td>
                        <input type="text" 
                               class="form-control installment-amount" 
                                value="${item.Amount > 0 ? item.Amount : ''}"
                               data-index="${index}" 
                               data-installment-id="${item.Installid}" />
                                <input type="hidden"
               class="fee-structure-detail-id"
               name="FeeStructureDetailIds[${index}]"
               value="${item.FeeStructureDetailId || ''}" />
               <input type="hidden"
               class="head-id"
               name="FeeHeadId[${index}]"
               value="${item.FeeHeadId || ''}" />
   
                    </td>
                </tr>`;
                tbody.append(row);

                form.append(`
                    <input type="hidden" 
                           class="installment-hidden-fields"
                           name="FeeInstallAmount[0].InstallmentIds[${index}]" 
                           value="${item.Installid}" />
                    <input type="hidden" 
                           class="installment-hidden-fields"
                           name="FeeInstallAmount[0].Amounts[${index}]" 
                           value="${item.Amount || 0}" />
                `);
            });

            form.append(`
                <input type="hidden" 
                       class="installment-hidden-fields"
                       name="FeeInstallAmount[0].IsAllInstallments" 
                       value="true" />
            `);

            // Add event listener
            $('.installment-amount').off('input').on('input', function () {
                var index = $(this).data('index');
                var amount = $(this).val();
                $(`input[name="FeeInstallAmount[0].Amounts[${index}]"]`).val(amount);
            });

            if (autoAddReview) {
                var headId = $('#FeeHeadId').val();
                var headText = $('#FeeHeadId option:selected').text() || '';
                var installments = [];

                tbody.find('tr').each(function () {
                    var $tr = $(this);
                    var instId = $tr.find('.installment-amount').data('installment-id') || $tr.data('installid') || '';
                    var instName = $tr.find('td').first().text().trim();
                    var amount = $tr.find('.installment-amount').val();
                    var feeStructureDetailId = $tr.find('.fee-structure-detail-id').val();
                    var headName = $tr.find('td').eq(1).text().trim();      // HeadName is second column
                    var headNameId = $tr.find('.head-id').val();

                    if ((amount !== undefined && amount !== '') && (instId || instName)) {
                        installments.push({ id: instId, name: instName, amount: amount, feestructuredetailid: feeStructureDetailId, headName: headName, headNameId: headNameId });
                    }
                });

                if (installments.length) {
                    $('#reviewBody').find('tr[data-head-id="' + headId + '"]').remove();
                    var rowHtml = buildReviewRowHtml(headId, headText, installments, true);
                    $('#reviewBody').append(rowHtml);
                    reindexReviewRows();
                    $('#reviewSection').show();
                    $('#btnSave').show();
                    //$('#btnAdd').prop('disabled', true);
                }
            }
        }
    });
}
function BindInstallments(installmentData = null) {

    var FeeTypeId = $('#FeeTypeId').val();
    var structureId = $('#FeeStructureId').val();
    $.ajax({
        url: '/FeesManagement/GetInstallments',
        type: 'GET',
        data: {
            feeTypeId: FeeTypeId,
            structureId: structureId
        },
        success: function (data) {
            var data = JSON.parse(data);
            var ddl = $("#ddlInstallment");
            ddl.empty().append('<option value="">Select Installment</option>');

            var selectedInstallmentId = null;
            var installmentAmount = 0;

            $.each(data, function (i, item) {
                ddl.append(`<option value="${item.Installid}">${item.InstallName}</option>`);

            })
        },
    })
}

function loadParticularInstallments(installmentData = null) {

    var FeeTypeId = $('#FeeTypeId').val();
    var structureId = $('#FeeStructureId').val();
    $.ajax({
        url: '/FeesManagement/GetInstallmentsForAll',
        type: 'GET',
        data: {
            feeTypeId: FeeTypeId,
            structureId: structureId
        },
        success: function (data) {
            var data = JSON.parse(data);
            var ddl = $("#ddlInstallment");
            ddl.empty().append('<option value="">Select Installment</option>');

            // Variables to track installment with amount
            var selectedInstallmentId = null;
            var installmentAmount = 0;

            $.each(data, function (i, item) {
                ddl.append(`<option value="${item.Installid}">${item.InstallName}</option>`);

                // Check if this is the installment with amount > 0
                if (item.Amount && parseFloat(item.Amount) > 0) {
                    selectedInstallmentId = item.Installid;
                    installmentAmount = item.Amount;
                }
            });

            // If we have installmentData from edit mode
            if (installmentData && installmentData.InstallmentName) {
                // Find matching installment by name
                var selectedOption = ddl.find('option').filter(function () {
                    return $(this).text() === installmentData.InstallmentName;
                });

                if (selectedOption.length > 0) {
                    ddl.val(selectedOption.val());
                    selectedInstallmentId = selectedOption.val();

                    // Set amount from installmentData
                    if (installmentData.Amount && parseFloat(installmentData.Amount) > 0) {
                        $('input[name="ParticularAmount"]').val(installmentData.Amount || 0);
                    }
                }
            }
            // If we found an installment with amount > 0 from data
            else if (selectedInstallmentId) {
                ddl.val(selectedInstallmentId);
                $('input[name="ParticularAmount"]').val(installmentAmount);
            }

            // Get reference to the form
            var form = $('#frmFeeStructure');

            // Clear previous hidden fields
            $('.installment-hidden-fields').remove();

            // Add hidden fields for selected installment (if any)
            if (ddl.val()) {
                form.append(`
                    <input type="hidden" 
                           class="installment-hidden-fields"
                           name="FeeInstallAmount[0].ParticularInstallmentId" 
                           value="${ddl.val()}" />
                    <input type="hidden" 
                           class="installment-hidden-fields"
                           name="FeeInstallAmount[0].ParticularAmount" 
                           value="${$('input[name="ParticularAmount"]').val() || 0}" />
                `);
            }

            // Add IsAllInstallments flag (false for particular)
            form.append(`
                <input type="hidden" 
                       class="installment-hidden-fields"
                       name="FeeInstallAmount[0].IsAllInstallments" 
                       value="false" />
            `);

            // Add on change event to update hidden field
            ddl.off('change').on('change', function () {
                $('input[name="FeeInstallAmount[0].ParticularInstallmentId"]').remove();
                if ($(this).val()) {
                    form.append(`
                        <input type="hidden" 
                               class="installment-hidden-fields"
                               name="FeeInstallAmount[0].ParticularInstallmentId" 
                               value="${$(this).val()}" />
                    `);
                }
            });

            // Add on input event for amount
            $('input[name="ParticularAmount"]').off('input').on('input', function () {
                $('input[name="FeeInstallAmount[0].ParticularAmount"]').remove();
                if ($(this).val()) {
                    form.append(`
                        <input type="hidden" 
                               class="installment-hidden-fields"
                               name="FeeInstallAmount[0].ParticularAmount" 
                               value="${$(this).val()}" />
                    `);
                }
            });

            //if (structureId > 0) {
            //    $('#ddlInstallment').prop('disabled', true);
            //}
        }
    });
}
function DeleteStructure(id) {
    $.ajax({
        url: '/FeesManagement/DeleteStructure',
        type: 'Get',
        data: { id: id },
        success: function (resp) {
            if (resp > 0) {
                $('#showp').show();
                $('#ptag').html('Record Deleted Successfully');
                loadFeeStructure();
                setTimeout(function () { $('#showp').hide(); }, 2000);


            } else {
                $('#showp').show();
                $('#ptag').html('Error!The record has a reference');
                setTimeout(function () { $('#showp').hide(); }, 2000);
            }
            $('#btnSave').show();
            $('#btnUpdate').hide();

        },
        error: function () {
            $('#ptag').html('Delete failed');
        }
    });

}


///////////////***** Start Mapping****** */
function viewAssignment(assignmentId) {
    if (!assignmentId) return;

    // Show form and hide list
    $("#feeStructureMSection").slideDown();
    $("#FeeStructureMListSection").slideUp();

    // Optional: Reset form first
    $("#frmFeeStructureM")[0].reset();

    // Load data via AJAX
    $.ajax({
        url: '/FeesManagement/GetAssignmentById', // Controller method to get assignment data
        type: 'GET',
        data: { id: assignmentId },
        success: function (res) {
            $('#feeStructureSection').removeClass('d-none');
            $('#classGridSection').removeClass('d-none');

            // res should be JSON object with assignment details
            $("#AssignmentId").val(res.assignmentId);
            $("#SchoolId").val(res.schoolId);
            $("#AcademicSessionId").val(res.academicSessionId);
            $("#AdmissionCategoryId").val(res.admissionCategoryId);
            $("#StreamId").val(res.streamId);
            $("#WingId").val(res.wingId);
            $("#FeeStructureId").val(res.feeStructureId);

            // Show classes checkboxes
            if (res.classList && res.classList.length > 0) {
                res.classList.forEach(function (c) {
                    $("#ClassList_" + c.classId + "_IsForNewStudents").prop("checked", c.isForNewStudents);
                    $("#ClassList_" + c.classId + "_IsForOldStudents").prop("checked", c.isForOldStudents);
                });
            }
            $('#btnAssign').text('Update');
            $('#BtnClearM').hide();
            $('#frmFeeStructureM select').prop('disabled', true);
        },
        error: function (err) {
            alert("Failed to load assignment details.");
        }
    });
}

function DeleteAssignment(assignmentId) {
    if (!assignmentId) return;

    // 🔴 Confirmation
    if (!confirm("Are you sure you want to delete this assignment?")) {
        return;
    }

    $.ajax({
        url: '/FeesManagement/DeleteAssignment',
        type: 'POST', // 🔐 POST recommended
        data: { id: assignmentId },
        success: function (resp) {

            if (resp > 0) {
                $('#showp').show();
                $('#ptag').html('Assignment deleted successfully');

                // Reload page OR remove row
                setTimeout(function () {
                    location.reload();
                }, 1000);

            } else if (resp === -1) {
                $('#showp').show();
                $('#ptag').html('❌ Cannot delete. Assignment is already in use.');
            } else {
                $('#showp').show();
                $('#ptag').html('❌ Delete failed.');
            }

            setTimeout(function () {
                $('#showp').hide();
            }, 3000);
        },
        error: function () {
            $('#showp').show();
            $('#ptag').html('❌ Server error while deleting.');
        }
    });
}


//////////////*****End Mapping */

////////***** Start ConcessionPolicy******/
function EditPolicyList(policyId) {
    $.ajax({
        url: '/FeesManagement/GetConcessionPolicyById', // new controller action
        type: 'GET',
        data: { id: policyId },
        success: function (res) {
            
            if (!res.success) {
                alert(res.message);
                return;
            }
            
            let data = res.data;

            // Show creation section and hide list
            $('#ConcessionPolicyListSection').hide();
            $('#ConcessionPolicyCreationSection').removeClass('d-none').show();

            // Fill form fields
            $('#ConcessionPolicyId').val(data[0].concessionPolicyId);
            $('#CSessionId').val(data[0].sessionId);
            $('#CSchoolId').val(data[0].schoolId);
            $('#CPolicyTypeid').val(data[0].policyTypeid);
            $('#PolicyName').val(data[0].policyName);
            $('#Fdate').val(formatDateDMY(data[0].fromDate));
            $('#Tdate').val(formatDateDMY(data[0].toDate));
            $('#ConbtnSave').text("Update");
            
            $('#CPolicyTypeid').val(data[0].policyTypeid).trigger('change');

        },
        error: function (err) {
            console.error(err);
            alert('Something went wrong while fetching policy details.');
        }
    });
}
function formatDateDMY(dateStr) {
    if (!dateStr) return '';

    dateStr = dateStr.split('T')[0].split(' ')[0];

    let day, month, year;


    if (dateStr.includes('-')) {
        let parts = dateStr.split('-');

        if (parts[0].length === 4) {
            // yyyy-MM-dd
            year = parts[0];
            month = parts[1];
            day = parts[2];
        } else {
            // dd-MM-yyyy
            day = parts[0];
            month = parts[1];
            year = parts[2];
        }
    }
    // dd/MM/yyyy
    else if (dateStr.includes('/')) {
        let parts = dateStr.split('/');
        day = parts[0];
        month = parts[1];
        year = parts[2];
    }
    else {
        return '';
    }

    return `${month.padStart(2, '0')}/${day.padStart(2, '0')}/${year}`;
}


function DeletePolicyList(ConcessionPolicyId) {
    if (!ConcessionPolicyId) return;

    // 🔴 Confirmation
    if (!confirm("Are you sure you want to delete this Concession Policy?")) {
        return;
    }

    $.ajax({
        url: '/FeesManagement/DeletePolicy',
        type: 'POST', // 
        data: { id: ConcessionPolicyId },
        success: function (resp) {

           // if (resp > 0) {
                $('#showp').show();
                $('#ptag').html('Policy deleted successfully');

                // Reload page OR remove row
                setTimeout(function () {
                    location.reload();
                }, 1000);

           // }
            //else if (resp === -1) {
            //    $('#showp').show();
            //    $('#ptag').html('❌ Cannot delete. Assignment is already in use.');
            //} else {
            //    $('#showp').show();
            //    $('#ptag').html('❌ Delete failed.');
            //}

            setTimeout(function () {
                $('#showp').hide();
            }, 3000);
        },
        error: function () {
            $('#showp').show();
            $('#ptag').html('❌ Server error while deleting.');
        }
    });
}
$('#btnFilter').on('click', function () {

    let sessionId = $('#SessionId').val() || null;
    let schoolId = $('#SchoolId').val() || null;
    let policyTypeId = $('#PolicyTypeid').val() || null;
    let searchText = $('#SearchText').val();
    
    $.ajax({
        url: '/FeesManagement/FilterConcessionPolicy',
        type: 'GET',
        dataType: 'json', 
        data: {
            sessionId: sessionId,
            schoolId: schoolId,
            policyTypeId: policyTypeId,
            searchText: searchText
        },
        success: function (res) {
            ;
            console.log(res);
            if (res.success === true) {
                bindPolicyTable(res.data);
            }
        },
        error: function (xhr, status, error) {
            
            console.log("AJAX ERROR", xhr.responseText);
        }
    });
});
function bindPolicyTable(data) {
    
    let tbody = '';

    if (data.length === 0) {
        tbody = `<tr>
                    <td colspan="7" class="text-muted text-center">
                        No policies found
                    </td>
                 </tr>`;
    } else {
        $.each(data, function (i, item) {
            tbody += `<tr>
                <td>
                    <i class="fa fa-pencil" onclick="EditPolicyList(${item.concessionPolicyId})"></i>
                    <i class="fa fa-trash" onclick="DeletePolicyList(${item.concessionPolicyId})"></i>
                </td>
                <td>${item.sessionName}</td>
                <td>${item.schoolName}</td>
                <td>${item.policyType}</td>
                <td class="text-start ps-3">${item.policyName}</td>
                <td>${item.fromDate}</td>
                <td>${item.toDate}</td>
            </tr>`;
        });
    }

    $('table tbody').html(tbody);
}


////////***** End ConcessionPolicy******/

////////***** Start FeeReceipt******/

$('#txtStudentSearch').on('blur', function () {
    var searchText = $(this).val();

    if (searchText === '') return;

    $.ajax({
        url: '/FeesManagement/GetStudentDetails',
        type: 'GET',
        data: { searchText: searchText },
        success: function (res) {
            if (res != null) {
                $('#stName').text(res.studentName);
                $('#admissionNo').text(res.admissionNo);
                $('#classSection').text(res.classSection);
                $('#fatherName').text(res.fatherName);
                $('#category').text(res.category);
                $('#status').text(res.status);
            } else {
                clearStudentDetails();
            }
        }
    });
});
function SearchText() {
    
  
}

function clearStudentDetails() {
    $('#stName,#admissionNo,#classSection,#fatherName,#category,#status').text('-');
}



/////////////////////******** Fees Collection Start ********///////////////
function loadFeesCollectionList() {
    var sessionId = $('#ddlFeesCollectionSession').val() || 0;
    var classId = $('#ddlFeesCollectionClass').val() || '';
    var sectionId = $('#ddlFeesCollectionSection').val() || '';
    var searchText = $('#txtFeesCollectionSearch').val() || '';
    var stuStatusEl = document.getElementById('ddlFeesStudentStatus');
    var studentStatus = 1;
    if (stuStatusEl) {
        var parsedStatus = parseInt(stuStatusEl.value, 10);
        if (!isNaN(parsedStatus)) studentStatus = parsedStatus; // 0 (Inactive) must not fall back to 1
    }

    $.ajax({
        type: "GET",
        url: "/FeesManagement/GetFeesCollectionList",
        data: { sessionId: sessionId, classId: classId, sectionId: sectionId, searchText: searchText, studentStatus: studentStatus },
        success: function (res) {
            var tbody = $('#tbFeesCollectionBody');
            tbody.empty();

            if (!res.success) {
                tbody.append('<tr><td colspan="6" class="text-center text-danger">' + (res.message || 'Error loading data') + '</td></tr>');
                return;
            }

            var data = res.data || [];

            if (data.length === 0) {
                tbody.append('<tr><td colspan="6" class="text-center text-muted">No students found</td></tr>');
                return;
            }

            $.each(data, function (i, row) {
                var badgeClass = 'bg-secondary';
                if (row.statusType === 'success') badgeClass = 'bg-success';
                else if (row.statusType === 'warning') badgeClass = 'bg-warning text-dark';
                else if (row.statusType === 'danger') badgeClass = 'bg-danger';

                var isActive = row.isActive === true || String(row.isActive) === 'True' || Number(row.isActive) === 1;
                var actionCell;
                if (isActive) {
                    actionCell = '<button class="btn btn-outline-primary btn-sm rounded-pill" onclick="collectFees(' + row.studentId + ')">Collect</button>';
                } else {
                    actionCell = '<span class="badge bg-secondary" title="Re-activate the student from Student Details to collect fees">Inactive</span>';
                }

                var tr = '<tr>' +
                    '<td>' + (row.admissionNo || '') + '</td>' +
                    '<td class="text-start ps-3">' + (row.studentName || '') + '</td>' +
                    '<td>' + (row.className || '') + '</td>' +
                    '<td>' + (row.sectionName || '') + '</td>' +
                    '<td><span class="badge rounded-pill ' + badgeClass + '">' + (row.statusText || '') + '</span></td>' +
                    '<td>' + actionCell + '</td>' +
                    '</tr>';

                tbody.append(tr);
            });
        },
        error: function () {
            $('#tbFeesCollectionBody').html('<tr><td colspan="6" class="text-center text-danger">Failed to load list</td></tr>');
        }
    });
}

// ===================================================
// FIXED: previously navigated away to the old FeeReceipt page
// (window.location.href = '/FeesManagement/FeeReceipt?studentId=' + studentId).
// Now opens the new Fees Collection Detail modal (#collectionDetailModal)
// defined in FeesCollection.cshtml, via openFeesCollectionDetail() —
// the same function the modal's own JS already exposes.
// ===================================================
function collectFees(studentId) {
    if (typeof openFeesCollectionDetail === 'function') {
        openFeesCollectionDetail(studentId);
    } else {
        console.error('openFeesCollectionDetail() not found — make sure FeesCollection.cshtml (which defines it) is the page currently loaded.');
    }
}