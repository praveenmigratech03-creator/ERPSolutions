// $(document).ready(function () {
//     Pace.stop();
//     loadClass();
//     loadSession();
//     loadsection();
//     loadSAClass();
//     loadSessionTo();
//     loadMSession();
//     loadICSession();

//   //  loadclassdataM();
//    // loadclassdataA();
//  //   loadStreamTo();
//     loadPromoteGrid();
//     loadsectionMulti();
//     loadClassMultiple();
//     loadTCRequestedData();
//     loadAdmissionData();
//     $("#selectallM").click(function () {
//         if (this.checked) {
//             $('.mcheck').each(function () {
//                 $(".mcheck").prop('checked', true);
//             })
//         }
//         else {
//             $('.mcheck').each(function () {
//                 $(".mcheck").prop('checked', false);
//             })
//         }
//     });


//     if (typeof $.fn.select2 === 'undefined') {
//         $.getScript('/plugins/select2/dist/js/select2.min.js', function () {
//             $('#ddlDynamicColumns').select2({
//                 dropdownParent: $('#filterModal'), // 👈 This is required
//                 width: '100%',
//                 placeholder: 'Select columns',
//                 allowClear: true
//             });
//         });
//     } else {
//         $(".multiple-select2").select2({
//             placeholder: "Select a Column"
//         });
//     }


//     $('#applyFilterAdmBtn').click(function () {
//         loadAdmissionData();
//         // Close modal
//         $('#filterModal').modal('hide');
//     });

//     $("#ShowRTEDetails").hide();
//     $("input[name$='RTEStudent']").click(function () {
//         var test = $(this).val();
//         if (test == "1" || test == "true") {
//             $("#ShowRTEDetails").show();
//             $("#RTEStudentYes").val("true");

//         }
//         //$("#ShowRTEDetails" + test).show();
//         if (test == "0" || test == "false") {
//             $("#ShowRTEDetails").hide();
//             $("#RTEStudentNo").val("false");

//             $('#RTEBaseOn').val("");
//             $('#RCertificate').val("");

//         }
//     });




//     $("input[name$='Transport']").click(function () {
//         var test = $(this).val();
//         if (test == "1" || test == "true") {
//             $("#TransportYes").val("true");

//         }
//         if (test == "0" || test == "false") {
//             $("#TransportNo").val("false");

//         }

//     });
// })

// $('#AdmSession').change(function () {
//     var id = $('#AdmSession').val();
//     loadSchoolSessionWiseClassA(id)
// })
// function loadSchoolSessionWiseClassA(id) {
//     return new Promise((resolve, reject) => {

//         $.ajax({
//             type: "GET",
//             url: "/CommonBinder/loadSchoolSessionWiseClass",
//             contentType: "application/json",
//             datatype: "json",
//             data: { id: id },
//             success: function (data) {
//                 var data = JSON.parse(data);
//                 var s = '<option value="-1">Please Select a Class</option>';
//                 for (var i = 0; i < data.length; i++) {
//                     s += '<option value="' + data[i].classid + '">' + data[i].ClassName + '</option>';
//                 }
//                 $("#Aclass").html("");
//                 $("#Aclass").append(s)
//                 resolve(data);

//             },
//             error: function (e) {
//                 console.log(' fail');
//                 var s = '<option value="-1">Please Select a Class</option>';

//                 $("#Aclass").html("");
//                 $("#Aclass").append(s)
//                 reject(e);

//             }
//         });
//     });
// }
// function loadAdmissionData() {
//     var selectedIds = $("#ddlDynamicColumns").length > 0 ? $("#ddlDynamicColumns").val() : null;
//     var columnIds = (selectedIds && selectedIds.length > 0) ? selectedIds.join(',') : null;
//     $.ajax({
//         type: "GET",
//         url: "/StudentManagement/loadAdmissionData",
//         data: { selectedColumns: columnIds },
//         datatype: "json",
//         success: function (data) {
//             var response = data;
//             if (typeof response === 'string') response = JSON.parse(response);
//             if (typeof response === 'string') response = JSON.parse(response);
//             var columns = response.Table;  // dataset1
//             var columnsName = response.Table1;
//             var data = response.Table2;

//             // ----- Destroy old DataTable -----
//             if ($.fn.DataTable.isDataTable('#AdmissionDetails')) {
//                 $('#AdmissionDetails').DataTable().clear().destroy();
//             }

//             // --- Build Dropdown ---
//             var ddl = $("#ddlDynamicColumns");
//             ddl.empty();
//             if (columns && columns.length > 0) {
//                 // Populate dropdown dynamically
//                 $.each(columns, function (i, col) {
//                     ddl.append($("<option>", {
//                         value: col.ColumnID,
//                         text: col.DisplayName
//                     }));
//                 });

//                 // Preselect all column IDs from dataset1
//                 var selectedIds = columnsName.map(c => c.ColumnID);
//                 ddl.val(selectedIds).trigger("change");
//             } else {
//                 // If no columns, show placeholder in dropdown
//                 ddl.append($("<option>", {
//                     value: "",
//                     text: "Please select column",
//                     disabled: true,
//                     selected: true
//                 }));
//             }

//             // --- Build Table Header ---
//             var header = "";
//             header += "<th>Action</th>";

//             $.each(columnsName, function (i, col) {
//                 header += "<th>" + col.DisplayName + "</th>";
//             });
//             $("#DynamicGridHeaderAdm").html(header);

//             // --- Build Table Body ---
//             var body = "";
//             $.each(data, function (i, row) {
//                 body += "<tr>";

//                 body += `
//     <td>
//         <i class="fa fa-pencil" 
//            onclick="loadAdmissionMasterData('${data[i].AdmissionID}')"
//            title="Edit" 
//            style="cursor:pointer;"></i>&nbsp;

//         <i class="fa fa-print" 
//            onclick="getAdmData('${data[i].AdmissionID}')" 
//            data-bs-toggle="modal" 
//            data-bs-target="#DownloadReg" 
//            title="Print Admission Form" 
//            style="cursor:pointer;"></i>

//                <i class="fa fa-upload"
//        onclick="AdmDocumentUpload('${data[i].AdmissionID}')" 
//        data-bs-toggle="modal" 
//        data-bs-target="#DocumentUpload" 
//        title="Document Upload" 
//        style="cursor:pointer;"></i>&nbsp;

//     <i class="fa fa-eye" 
//        onclick="AdmDocumentShow('${data[i].AdmissionID}')" 
//        title="Show Document" 
//        style="cursor:pointer;"></i>

//     <i class="fa fa-trash" 
//        onclick="DeleteAdmission('${data[i].AdmissionID}')"
//        title="Delete" 
//        style="cursor:pointer;color:red;"></i>
//            <br/>`;


//                 if (data[i].RegistrationID != null && data[i].RegistrationID != 0) {
//                     body += `
//                         <br/>
//                         <i class="fa fa-undo"
//                             onclick="RevertAdmtoReg('${data[i].AdmissionID}')"
//                             data-bs-toggle="modal"
//                             data-bs-target="#AddAction"
//                             title="Revert to Registration"
//                             style="cursor:pointer;"></i> &nbsp;`;
//                 }


//                 body += "</td>";
//                 // action column (static icons)
//                 $.each(columnsName, function (j, col) {
//                     body += "<td>" + (row[col.ColumnName] || '') + "</td>";
//                 });
//                 body += "</tr>";
//             });
//             $("#DynamicGridBodyAdm").html(body);
//             $('#AdmissionDetails').DataTable({
//                 scrollY: "400px",        // 👈 Only table data scrolls
//                 scrollX: true,
//                 scrollCollapse: true,    // collapse empty space if few rows
//                 paging: true,            // keep pagination working
//                 searching: true,         // (optional)
//                 info: true,              // show "Showing 1 to 10 of X entries"
//                 lengthChange: true,      // "Show N entries" dropdown
//                 fixedHeader: false  // IMPORTANT! Header must not be fixed

//             });
//         },
//         error: function (e) {
//             console.error('[AdmissionLoad] AJAX ERROR:', e.status, e.statusText, e.responseText ? e.responseText.substring(0, 300) : '');
//         }
//     });
// }


// $('#FilterAdm').click(function () {
//     var StudentType = $('#StudentType').val()
//     var FSession = $('#FSession').val()
//     var FStream = $('#FStream').val()
//     var Fclass = $('#Fclass').val()
//     var Fsection = $('#Fsection').val()
//     var FAdmissionCategory = $('#FAdmissionCategory').val()
//     var FStatus = $('#FStatus').val()
//     var startDate = $('#startDate').val()
//     var endDate = $('#endDate').val()
//     var selectedIds = $("#ddlDynamicColumns").val();
//     var columnIds = (selectedIds && selectedIds.length > 0) ? selectedIds.join(',') : null;
//     if (FSession == -1) {
//         swal("Error", "Please select academic session", 'error');

//     }
//     else {
//         $.ajax({
//             type: "POST",
//             data: {
//                 "StudentType": StudentType, "FSession": FSession, "FStream": FStream, "Fclass": Fclass, "Fsection": Fsection, "FAdmissionCategory": FAdmissionCategory, "FStatus": FStatus, "startDate": startDate, "endDate": endDate, "selectedColumns": columnIds
//             },
//             url: "/StudentManagement/AdmFilter",
//             success: function (data) {
//                 var response = data;
//                 if (typeof response === 'string') response = JSON.parse(response);
//                 if (typeof response === 'string') response = JSON.parse(response);
//                 var columns = response.Table;  // dataset1
//                 var columnsName = response.Table1;
//                 var data = response.Table2;

//                 // ----- Destroy old DataTable -----
//                 if ($.fn.DataTable.isDataTable('#AdmissionDetails')) {
//                     $('#AdmissionDetails').DataTable().clear().destroy();
//                 }

//                 // --- Build Dropdown ---
//                 var ddl = $("#ddlDynamicColumns");
//                 ddl.empty();
//                 if (columns && columns.length > 0) {
//                     // Populate dropdown dynamically
//                     $.each(columns, function (i, col) {
//                         ddl.append($("<option>", {
//                             value: col.ColumnID,
//                             text: col.DisplayName
//                         }));
//                     });

//                     // Preselect all column IDs from dataset1
//                     var selectedIds = columnsName.map(c => c.ColumnID);
//                     ddl.val(selectedIds).trigger("change");
//                 }
//                 else {
//                     // If no columns, show placeholder in dropdown
//                     ddl.append($("<option>", {
//                         value: "",
//                         text: "Please select column",
//                         disabled: true,
//                         selected: true
//                     }));
//                 }

//                 // --- Build Table Header ---
//                 var header = "";
//                 header += "<th>Action</th>";

//                 $.each(columnsName, function (i, col) {
//                     header += "<th>" + col.DisplayName + "</th>";
//                 });
//                 $("#DynamicGridHeaderAdm").html(header);

//                 // --- Build Table Body ---
//                 var body = "";
//                 $.each(data, function (i, row) {
//                     body += "<tr>";

//                     body += `
//     <td>
//         <i class="fa fa-pencil" 
//            onclick="loadAdmissionMasterData('${data[i].AdmissionID}')"
//            title="Edit" 
//            style="cursor:pointer;"></i>&nbsp;

//         <i class="fa fa-print" 
//            onclick="getAdmData('${data[i].AdmissionID}')" 
//            data-bs-toggle="modal" 
//            data-bs-target="#DownloadReg" 
//            title="Print Admission Form" 
//            style="cursor:pointer;"></i>
//                         <i class="fa fa-upload"
//        onclick="AdmDocumentUpload('${data[i].AdmissionID}')" 
//        data-bs-toggle="modal" 
//        data-bs-target="#DocumentUpload" 
//        title="Document Upload" 
//        style="cursor:pointer;"></i>&nbsp;    <i class="fa fa-eye" 
//        onclick="AdmDocumentShow('${data[i].AdmissionID}')" 
//        title="Show Document" 
//        style="cursor:pointer;"></i>

//     <i class="fa fa-trash" 
//        onclick="DeleteAdmission('${data[i].AdmissionID}')"
//        title="Delete" 
//        style="cursor:pointer;color:red;"></i>

//            <br/>`;



//                     if (data[i].RegistrationID != null && data[i].RegistrationID != 0) {
//                         body += `
//                         <br/>
//                         <i class="fa fa-undo"
//                             onclick="RevertAdmtoReg('${data[i].AdmissionID}')"
//                             data-bs-toggle="modal"
//                             data-bs-target="#AddAction"
//                             title="Revert to Registration"
//                             style="cursor:pointer;"></i> &nbsp;`;
//                     }


//                     body += "</td>";
//                     // action column (static icons)
//                     $.each(columnsName, function (j, col) {
//                         body += "<td>" + (row[col.ColumnName] || '') + "</td>";
//                     });
//                     body += "</tr>";
//                 });
//                 $("#DynamicGridBodyAdm").html(body);
//                 $('#AdmissionDetails').DataTable({
//                     scrollY: "400px",        // 👈 Only table data scrolls
//                     scrollX: true,
//                     scrollCollapse: true,    // collapse empty space if few rows
//                     paging: true,            // keep pagination working
//                     searching: true,         // (optional)
//                     info: true,              // show "Showing 1 to 10 of X entries"
//                     lengthChange: true,      // "Show N entries" dropdown
//                     fixedHeader: false  // IMPORTANT! Header must not be fixed

//                 });
//               //  $('#AdmFilterForm')[0].reset();

//             },
//             error: function (e) {
//                 console.log(' fail');
//             }
//         })
//     }

// })
// function AdmDocumentUpload(id) {
//     $.ajax({
//         type: "GET",
//         url: "/StudentManagement/getAdmDocumentUpload",
//         contentType: "application/json",
//         datatype: "json",
//         data: { id: id },
//         success: function (data) {
//             var data = JSON.parse(data);
//             $('#StudentID').val(data[0].studentID);
//             $('#AdmissionID').val(data[0].AdmissionID);

//             var tbody = '';
//             for (var i = 0; i < data.length; i++) {
//                 tbody += `<tr>
//                     <td>${data[i].DocumentName}</td>
//                     <td>${data[i].IsUploaded ? "Yes" : "No"}</td>
//                     <td>
//                         <input type="file" class="form-control document-file" accept=".jpg,.jpeg,.png,.gif,.pdf" data-docid="${data[i].DocumentID}" onchange="previewFile(this)" data-docname="${data[i].DocumentName}" data-required="${data[i].IsRequired}" />
//                          </td>
//                     <td class="preview-cell"></td>
//                 </tr>`;
//             }
//             $('#AdmDocumentsTable tbody').html(tbody);

//         },
//         error: function (e) {
//             console.log(' fail');
//         }
//     });
// }


// function AdmDocumentShow(id) {
//     window.location.href = window.location.origin + "/StudentManagement/AdmDocumentShow?Id=" + id;
// }

// function AdmDocumentDownload(id) {
//     $.ajax({
//         type: "GET",
//         url: "/StudentManagement/AdmDocumentDownload",
//         data: { id: id },
//         success: function (response) {

//             var data = JSON.parse(response);
//             var tbody = "";

//             for (var i = 0; i < data.length; i++) {

//                 if (!data[i].FolderFilePath) continue;

//                 var FolderFilePath = data[i].FolderFilePath;

//                 tbody += `<tr data-path="${FolderFilePath}">
//                              <td>${data[i].DocumentName}</td>
//                              <td class="preview-cell"> ${getExistingPreview(FolderFilePath)} </td>
//                              <td>  <a href="${FolderFilePath}"  class="btn btn-sm btn-success" download> Download </a> </td>
//                           </tr>`;
//             }

//             $("#AdmDocumentsTable tbody").html(tbody);
//         },
//         error: function () {
//             console.log("Failed to load documents");
//         }
//     });
// }
// function SaveDocuments() {

//     var formData = new FormData();
//     var AdmissionID = $("#AdmissionID").val();
//     var studentID = $("#StudentID").val();

//     var isValid = true;

//     formData.append("StudentId", studentID);
//     formData.append("AdmissionID", AdmissionID);

//     $(".document-file").each(function () {
//         var documentId = $(this).data("docid");
//         var documentName = $(this).data("docname");
//         var file = this.files[0];


//         if (file) {
//             formData.append("Files", file);
//             formData.append("DocumentIds", documentId);
//             formData.append("DocumentNames", documentName);
//         }
//     });
//     $.ajax({
//         url: "/StudentManagement/UploadDocuments",
//         type: "POST",
//         data: formData,
//         contentType: false,
//         processData: false,
//         success: function (res) {
//             alert(res.message);
//             $("#DocumentUpload").modal('hide');
//         },
//         error: function () {
//             alert("Upload failed");
//         }
//     });
// }


// function downloadAllDocuments() {

//     var files = [];

//     $("#AdmDocumentsTable tbody tr").each(function () {
//         var path = $(this).attr("data-path");
//         if (path) {
//             files.push(path);
//         }
//     });

//     if (files.length === 0) {
//         alert("No documents available to download.");
//         return;
//     }

//     $.ajax({
//         type: "POST",
//         url: "/Registration/DownloadAll",
//         contentType: "application/json",
//         data: JSON.stringify(files),
//         xhrFields: {
//             responseType: 'blob'
//         },
//         success: function (blob) {

//             var link = document.createElement('a');
//             link.href = window.URL.createObjectURL(blob);
//             link.download = "Documents.zip";
//             link.click();
//         },
//         error: function () {
//             alert("Failed to download documents.");
//         }
//     });
// }

// function RevertAdmtoReg(id) {
//     ids = id;
//     swal({
//         title: 'Are you sure?',
//         text: 'Are you sure you want to move this Admission back to registration?',
//         icon: 'info',
//         buttons: {
//             confirm: {
//                 text: 'Yes',
//                 value: true,
//                 visible: true,
//                 className: 'btn btn-primary',
//                 closeModal: true,
//                 timer: 10000

//             },
//             cancel: {
//                 text: 'No',
//                 value: null,
//                 visible: true,
//                 className: 'btn btn-default',
//                 closeModal: true,
//             }

//         }
//     }).then(function (result) {
//         if (result) {
//             $.ajax({
//                 url: "/StudentManagement/RevertAdmtoReg",
//                 type: "POST",
//                 data: { "ids": id },
//                 success: function (data) {
//                     if (data > 0) {
//                         swal({
//                             icon: 'success',

//                         });
//                         loadAdmissionData()
//                     }
//                     else {
//                         swal("Error", "Something went Wrong", 'error');
//                     }

//                 }
//             });
//         }
//     },
//         function (dismiss) {
//             if (dismiss == 'cancel') {
//                 swal(
//                     'Cancelled',
//                     'Your imaginary file is safe :)',
//                     'error')
//             }
//         });
// }

// //function loadAdmissionData() {
// //    $.ajax({
// //        type: "GET",
// //        url: "/Enquiry/loadAdmissionData",
// //        contentType: "application/json",
// //        datatype: "json",
// //        success: function (data) {
// //            var data = JSON.parse(data);
// //            var tr = "";
// //            if (data.length > 0) {
// //                for (var i = 0; i < data.length; i++) {
// //                    tr = tr + "<tr>";
// //                    tr = tr + "<td>" + data[i].AdmissionNo + "</td>";
// //                    tr = tr + "<td>" + data[i].DateOfAdm + "</td>";
// //                    tr = tr + "<td>" + data[i].SessionName + "</td>";
// //                    tr = tr + "<td>" + data[i].StudentName + "</td>";
// //                    tr = tr + "<td>" + data[i].ClassName + "</td>";
// //                    tr = tr + "<td>" + data[i].FatherName + "</td>";
// //                    tr = tr + "<td>" + data[i].MotherName + "</td>";
// //                    tr = tr + "<td>" + data[i].Stu_Mobile + "</td>";
// //                    tr = tr + "<td>" + data[i].F_ContactNo + "</td>";
// //                    tr = tr + "<td>" + data[i].M_ContactNo + "</td>";
// //                    tr = tr + '<td><i class="fa fa-pencil" onclick="loadAdmissionMasterData(\'' + data[i].ID + '\')" aria-hidden="true" title="Edit"   style="cursor:pointer;"></i>&nbsp;&nbsp;&nbsp;&nbsp;<i data-bs-toggle="modal" data-bs-target="#DownloadAdm" class="fa fa-print" onclick="getAdmData(\'' + data[i].ID + '\')"  style="cursor:pointer;" aria-hidden="true" title="Print Admission Form"></i>&nbsp;&nbsp;&nbsp;&nbsp; <i data-bs-toggle="modal" data-bs-target="" class="fa fa-file" onclick="" style="cursor:pointer;" aria-hidden="true" title="Document Upload"></i></td>';
// //                    tr = tr + "</tr>";
// //                }
// //            }
// //            else {
// //                tr = tr + "<tr style='text-align: center;'><td colspan='5'>No data found</td ></tr >";
// //            }
// //            $('#tbData').html(tr);
// //            $('#AdmissionDetails').DataTable();
// //        },
// //        error: function (e) {
// //            console.log(' fail');
// //        }
// //    });
// //}

// $("input[name$='Type']").click(function () {
//     var test = $(this).val();
//     if (test == "Manual") {
//         $('#SessionTo').attr("disabled", false);
//         $('#classTo').attr("disabled", false);
    
//     }
//     if (test == "Automatic") {
       
//         $('#SessionTo').attr("disabled", true);
//         /*$('#StreamTo').attr("disabled", true);*/
//         $('#classTo').attr("disabled", true);

//         $('#MStream').change(function () {
//             var id = $('#MStream').val();
//             loadMClass(id)
//         })
//     }

// })
// $('#MStream').change(function () {
//     var id = $('#MStream').val();
//     loadMClass(id)
// })



// $('#MSession').change(function () {
//     var nextsession = $("#MSession option:selected").index()
//     if ($("#MSession option:selected").index() > 0) {
//         nextsession = nextsession + 1
//     }

//     $('#SessionTo option')[nextsession].selected = true;
//     var id = $('#MSession').val();
//     sessionWiseStream(id)
// })
// $('#AdmSession').change(function () {
//     var id = $('#AdmSession').val();
//     sessionWiseStream(id)
// })

// $('#Mclass').change(function () {
//     var nextsession = $("#Mclass option:selected").index()
//     if ($("#Mclass option:selected").index() > 0) {
//         nextsession = nextsession + 1
//     }

//     $('#classTo option')[nextsession].selected = true;

//     var id = $('#Mclass').val();
//     loadMsection(id) // <-- time in milliseconds
// })



// function loadClass() {
//     $.ajax({
//         type: "GET",
//         url: "/SetUp/loadClassData",
//         contentType: "application/json",
//         datatype: "json",
//         success: function (data) {
//             var data = JSON.parse(data);
//             var s = '<option value="-1">Please Select a Class</option>';
//             for (var i = 0; i < data.length; i++) {
//                 s += '<option value="' + data[i].classId + '">' + data[i].ClassName + '</option>';
//             }
//             $("#Aclass").html("");
//             $("#Aclass").append(s)
//         },
//         error: function (e) {
//             console.log(' fail');
//         }
//     });
// }



// function loadClassMultiple() {
//     $.ajax({
//         type: "GET",
//         url: "/SetUp/loadClassData",
//         contentType: "application/json",
//         datatype: "json",
//         success: function (data) {
//             var data = JSON.parse(data);
//             var s = '<option value="-1"><span>hhdjsahdj<input type="checkbox">Please Select a Class</option></span>';
//             for (var i = 0; i < data.length; i++) {
//                 s += '<option value="' + data[i].classId + '">' + data[i].ClassName + '</option>';
//             }
//             $("#AclassMulti").html("");
//             $("#AclassMulti").append(s)
//         },
//         error: function (e) {
//             console.log(' fail');
//         }
//     });
// }

// function loadsectionMulti() {

//     $.ajax({
//         type: "POST",
//         url: "/SetUp/loadsectioData",
//         contentType: "application/json",
//         datatype: "json",
//         success: function (data) {
//             var data = JSON.parse(data);

//             var s = '<option value="-1">Please Select a section</option>';
//             for (var i = 0; i < data.length; i++) {
//                 s += '<option value="' + data[i].SectionID + '">' + data[i].SectionName + '</option>';
//             }
//             $("#ASectionMulti").html("");
//             $("#ASectionMulti").append(s)
//         },
//         error: function (e) {
//             console.log(' fail');
//         }
//     });
// }

// function loadSAClass() {
//     $.ajax({
//         type: "GET",
//         url: "/SetUp/loadClassData",
//         contentType: "application/json",
//         datatype: "json",
//         success: function (data) {
//             var data = JSON.parse(data);
//             var s = '<option value="-1">Please Select a Class</option>';
//             for (var i = 0; i < data.length; i++) {
//                 s += '<option value="' + data[i].classId + '">' + data[i].ClassName + '</option>';
//             }
//             $("#SAclass").html("");
//             $("#SAclass").append(s)
//         },
//         error: function (e) {
//             console.log(' fail');
//         }
//     });
// }
// function loadSession() {
//     $.ajax({
//         type: "GET",
//         url: "/SetUp/loadsession",
//         contentType: "application/json",
//         datatype: "json",
//         success: function (data) {
//             var data = JSON.parse(data);
//             var s = '<option value="-1">Please Select Session</option>';
//             for (var i = 0; i < data.length; i++) {
//                 s += '<option value="' + data[i].SessionID + '">' + data[i].SessionName + '</option>';
//             }
//             $("#AdmSession").html("");
//             $("#AdmSession").append(s)
//         },
//         error: function (e) {
//             console.log(' fail');
//         }
//     });
// }

// Session is now driven by the topbar dropdown (SelectedSessionId cookie) and
// #AdmSession is a hidden field, so this sync keeps the admission form's hidden
// session value aligned with the session chosen in the topbar. Kept as a real
// function because page init calls it - a missing definition crashed the whole
// page script chain and left the Student Details table un-rendered.
function loadSession() {
    var cookieSessionId = getCookie('SelectedSessionId');
    if (cookieSessionId && cookieSessionId !== '0') {
        $('#AdmSession').val(cookieSessionId);
        $('#ActiveSessionId').val(cookieSessionId);
    }
}

// function loadsection() {
//     $.ajax({
//         type: "POST",
//         url: "/SetUp/loadsectioData",
//         contentType: "application/json",
//         datatype: "json",
//         success: function (data) {
//             var data = JSON.parse(data);

//             var s = '<option value="-1">Please Select a section</option>';
//             for (var i = 0; i < data.length; i++) {
//                 s += '<option value="' + data[i].SectionID + '">' + data[i].SectionName + '</option>';
//             }
//             $("#ASection").html("");
//             $("#ASection").append(s)
//         },
//         error: function (e) {
//             console.log(' fail');

//             var s = '<option value="-1">Please Select a section</option>';
          
//             $("#ASection").html("");
//             $("#ASection").append(s)
//         }
//     });
// }
// function BindGrid() {
   
//     var AdmOrder = $('#AdmOrder').val()
//     var AdmSession = $('#AdmSession').val()
//     var Aclass = $('#Aclass').val()
//     var Asection = $('#Asection').val()
//     if (AdmSession == -1) {
//         swal("Error", "Please select academic session", 'error');
//         return false;
//     }
//     else if(AdmOrder == -1)
//     {
//         swal("Error", "Please select order wise", 'error');
//         return false;
//     }
//     else if (Aclass == -1)
//     {
//         swal("Error", "Please select class", 'error');
//         return false;
//     }
//     else {
//         $.ajax({
//             type: "POST",
//             data: {
//                 "AdmOrder": AdmOrder, "AdmSession": AdmSession, "Aclass": Aclass, "Asection": Asection
//             },
//             url: "/StudentManagement/loadsectionbind",
//             success: function (data) {
//                 $('#AdmOrder').attr("disabled", true);
//                 $('#AdmSession').attr("disabled", true);
//                 $('#Aclass').attr("disabled", true);
//                 $('#Asection').attr("disabled", true);
//                 $('#saveRollNo').show();

//                 $('#grid').show()
//                 var data = JSON.parse(data);
//                 var tr = "";
//                 if (data.length > 0) {
//                     for (var i = 0; i < data.length; i++) {
//                         tr = tr + "<tr>";
//                         tr = tr + "<td style='display:None'><input type ='checkbox' id='checkboxroll' class='rcheck' checked value=" + data[i].ID +"></td>"; 
//                         tr = tr + "<td>" + data[i].AdmissionNo + "</td>";
//                         tr = tr + "<td>" + data[i].StudentName + "</td>";
//                         tr = tr + "<td>" + data[i].F_ContactNo + "</td>";
//                         tr = tr + "<td>" + data[i].F_Email + "</td>";
//                         tr = tr + "<td>" + data[i].RollNo + "</td>";
//                         tr = tr + "</tr>";
//                     }
//                 }
//                 else {
//                     tr = tr + "<tr style='text-align: center;'><td colspan='5'>No data found</td ></tr >";
//                 }
//                 $('#tbData').html(tr);
//                 $('#AdmissionDetails').DataTable();
               

//             }
//         })
//     }


// }
// $('#Reset').click(function () {
//     window.location.reload();
// })

// $(".rcheck").click(function () {
//     checkall();
// })
// $('#GenerateRollNo').click(function () {
//     var table = $("#AdmissionDetailsRoll");

//     var rowLength = $("#AdmissionDetailsRoll tr").length;
//     var rowNumber = 1;
//     if ($('#ARollno').val() != "") {
//         var rolllno = $('#ARollno').val();
//     }
//     var columnNumber = 5;
//     for (var i = 1; i < rowLength; i++) {
//         table[0].rows[rowNumber].cells[columnNumber].innerHTML = rolllno;
//         rowNumber++;
//         rolllno++;
//     }
// })

// $("#selectall").click(function () {
//     if (this.checked) {
//         $('.rcheck').each(function () {
//             $(".rcheck").prop('checked', true);
//         })
//     } else {
//         $('.rcheck').each(function () {
//             $(".rcheck").prop('checked', false);
//         })
//     }
// });



// function checkall() {
//     var array = [];
//     var count = [];
//     $(".rcheck").each(function () {
//         count.push($(this).val());
//         if ($(this).is(':checked')) {
//             array.push($(this).val());
//         }
//     });
//     if (array.length == count.length) {
//         $("#selectall").prop('checked', true);
//     }
//     else {
//         $("#selectall").prop('checked', false);
//     }
// }
// $('#saveRollNo').click(function () {
//     var array = [];
//     $(".rcheck").each(function () {
//         if ($(this).is(':checked')) {
//             array.push($(this).val() + "#~#" + this.parentElement.parentElement.lastChild.innerHTML);
//             $('#rollNoval').val(array);
//         }
//     });
//     var RollValue = $('#rollNoval').val();
//     $.ajax({
//         type: "POST",
//         url: "/StudentManagement/saveRollNO",
//         data: { RollValue: RollValue },
//         datatype: "json",
//         success: function (data) {
//             if (data > 0) {
//                 swal("Success", "Roll No assign Successfully", 'success');
//                 $('#AdmOrder').attr("disabled", false);
//                 $('#AdmOrder').val(-1)
//                 $('#AdmSession').attr("disabled", false);
//                 $('#AdmSession').val(-1)
//                 $('#Aclass').attr("disabled", false);
//                 $('#Aclass').val(-1)
//                 $('#Asection').attr("disabled", false);
//                 $('#Asection').val(-1)
//                 $('#ARollno').val("")
//                 $('#tbData').html('');
//                 $('#saveRollNo').hide();
//                 $('#grid').hide();
//             }
//             else {
//                 swal("Error", "Something went wrong", 'error');
//                 $('#AdmOrder').attr("disabled", false);
//                 $('#AdmOrder').val(-1)
//                 $('#AdmSession').attr("disabled", false);
//                 $('#AdmSession').val(-1)
//                 $('#Aclass').attr("disabled", false);
//                 $('#Aclass').val(-1)
//                 $('#ARollno').val("")
//                 $('#Asection').attr("disabled", false);
//                 $('#Asection').val(-1)
//                 $('#tbData').html('');
//                 $('#saveRollNo').hide();
//                 $('#grid').hide();
//             }
//         },
//         error: function (e) {
//             console.log(' fail');
//         }
//     });
// })
// $('#SAclass').change(function () {
//     var FSession = $('#Session').val()
//     var Stream = $('#Stream').val()
//     var Aclass = $('#SAclass').val()
//     if (FSession == -1) {
//         swal("Error", "Please select Academic session", 'error');
//         return false;
//     }
//     else if (Stream == -1) {
//         swal("Error", "Please select Stream", 'error');
//         return false;

//     }
//     else if (Aclass == -1) {
//         swal("Error", "Please select class", 'error');
//         return false;
//     }
//     else {
//         $.ajax({
//             type: "POST",
//             data: {
//                 "FSession": FSession, "Stream": Stream, "Aclass": Aclass
//             },
//             url: "/StudentManagement/loadSectionData",
//             success: function (data) {
//                 $('#grid1').show()
//                 var data = JSON.parse(data);
//                 var tr = "";
//                 if (data.length > 0) {
//                     for (var i = 0; i < data.length; i++) {
//                         tr = tr + "<tr>";
//                         tr = tr + "<td><input type ='radio' id='secradio' name='abc'  value=" + data[i].SectionId + "></td>";
//                         tr = tr + "<td>" + data[i].SectionName + "</td>";
//                         tr = tr + "<td>" + data[i].sectioncapacity + "</td>";
//                         tr = tr + "</tr>";
//                     }
//                 }
//                 else {
//                     tr = tr + "<tr style='text-align: center;'><td colspan='3'>No data found</td ></tr >";
//                 }
//                 $('#tbData').html(tr);
//                 $('#SectionsDet').DataTable();
//                $('#Session').val(FSession)
//                $('#Stream').val(Stream)
//                $('#SAclass').val(Aclass)
//             }
//         })
//     }
// })

// $('#gender').change(function () {
//     var FSession = $('#Session').val()
//     var Stream = $('#Stream').val()
//     var Aclass = $('#SAclass').val()
//     var gender = $('#gender').val()
//     if (FSession == -1) {
//         swal("Error", "Please select Academic session", 'error');
//     }
//     else if (Stream == -1) {
//         swal("Error", "Please select Stream", 'error');

//     }
//     else if (Aclass == -1) {
//         swal("Error", "Please select class", 'error');

//     }
//     else {
//         $.ajax({
//             type: "POST",
//             data: {
//                 "FSession": FSession, "Stream": Stream, "Aclass": Aclass, "gender": gender
//             },
//             url: "/StudentManagement/loadSectionDataGenderWise",
//             success: function (data) {
//                 $('#StudentDetals').show()
//                 var data = JSON.parse(data);
//                 var tr = "";
//                 if (data.Table.length > 0) {
//                     for (var i = 0; i < data.Table.length; i++) {
//                         tr = tr + "<tr>";
//                         tr = tr + "<td><input type ='checkbox' class='secCheck'  value=" + data.Table[i].id + "></td>";
//                         tr = tr + "<td>" + data.Table[i].AdmissionNo + "</td>";
//                         tr = tr + "<td>" + data.Table[i].StudentName + "</td>";
//                         tr = tr + "<td>" + data.Table[i].FatherName + "</td>";
//                         //tr = tr + "<td>" + data.Table[i].FeeStatus + "</td>";
//                         //tr = tr + "<td>" + data.Table[i].documentStatus + "</td>";
//                         tr = tr + "</tr>";
//                     }
//                     $('#girls').text("("+data.Table1[0].girls+")")
//                     $('#boys').text("("+data.Table2[0].boys+")")
//                     $('#gendercount').show();
//                 }
//                 else {
//                     tr = tr + "<tr style='text-align: center;'><td colspan='3'>No data found</td ></tr >";
//                 }
//                 $('#tbdataG').html(tr);
//                 $('#stuDet').DataTable();
//                 $('#saveSectionAllot').show();
//                 $('#Session').val(FSession)
//                 $('#Stream').val(Stream)
//                 $('#SAclass').val(Aclass)
//             }
//         })
//     }
// })
// $("#GeneratSectionDetail").click(function () {
//     var AdmSession = $('#AdmSession').val()
//     var Aclass = $('#Aclass').val()
//     var Asection = $('#section').val()
//     if (AdmSession == -1) {
//         swal("Error", "Please select academic session", 'error');
//     }
//     else if (Aclass == -1) {
//         swal("Error", "Please select class", 'error');

//     }
//     else {
//         $.ajax({
//             type: "POST",
//             data: {
//                 "AdmSession": AdmSession, "Aclass": Aclass, "Asection": Asection
//             },
//             url: "/StudentManagement/loadbulksection",
//             success: function (data) {
//                 $('#grid').show()
//                 var data = JSON.parse(data);
//                 var tr = "";
//                 if (data.length > 0) {
//                     for (var i = 0; i < data.length; i++) {
//                         tr = tr + "<tr>";
//                         tr = tr + "<td><input type ='checkbox' class='bcheck' value=" + data[i].ID + "></td>";
//                         tr = tr + "<td>" + data[i].AdmissionNo + "</td>";
//                         tr = tr + "<td>" + data[i].StudentName + "</td>";
//                         tr = tr + "<td>" + data[i].F_ContactNo + "</td>";
//                         tr = tr + "<td>" + data[i].F_Email + "</td>";
//                         tr = tr + "<td>" + data[i].RollNo + "</td>";
//                         tr = tr + "</tr>";
//                     }
//                 }
//                 else {
//                     tr = tr + "<tr style='text-align: center;'><td colspan='5'>No data found</td ></tr >";
//                 }
//                 $('#tbData').html(tr);
             
//             }
//         })
//         loadsectionB();
//     }
// });

// $("#selectall").click(function () {
//     if (this.checked) {
//         $('.secCheck').each(function () {
//             $(".secCheck").prop('checked', true);
//         })
//     } else {
//         $('.secCheck').each(function () {
//             $(".secCheck").prop('checked', false);
//         })
//     }

// });

// $('.secCheck').change(function () {
//     checkuserscheck();
// })

// function checkuserscheck() {
//     var array = [];
//     var count = [];
//     $(".secCheck").each(function () {
//         count.push($(this).val());
//         if ($(this).is(':checked')) {
//             array.push($(this).val());
//         }
//     });
//     if (array.length == count.length) {
//         $("#selectall").prop('checked', true);
//     }
//     else {
//         $("#selectall").prop('checked', false);
//     }
// }
// $('#saveSectionAllot').click(function () {
//     var array = [];
//     $(".secCheck").each(function () {
//         if ($(this).is(':checked')) {
//             array.push($(this).val());
//             $('#admId').val(array);
//         }
//     });
//     var AdmissionNo = $('#admId').val();
//     var sectionId = $('input[name="abc"]:checked').val();
//     $.ajax({
//         type: "POST",
//         url: "/StudentManagement/saveStudentData",
//         data: { SectionId: sectionId, StudentIds: AdmissionNo },
//         success: function (data) {
//             if (data == 1) {
//                 swal("Success", "Section change Successfully", 'success');
//                 $('#Session').val(-1);
//                 $('#Stream').val(-1);
//                 $('#SAclass').val(-1);
//                 $('#gender').val(-1);
//                 $('#StudentDetals').hide();
//                 $('#grid1').hide();
//                 $('#saveSectionAllot').hide();
//                 $('#gendercount').hide();
//             }
//             else {
//                 swal("Error", "Please select academic session", 'error');

//             }
//         },
//          error: function (e) {
//             console.log(' fail');
//         }
//     });

// })
// function saveStudentData() {
//     var array = [];
//     $(".bcheck").each(function () {
//         if ($(this).is(':checked')) {
//             array.push($(this).val());
//             $('#students').val(array);
//         }
//     });
//     var list = $('#students').val();
//     var sectionId = $('#Bsection').val();
//     if (list != "") {
//         $.ajax({
//             type: "POST",
//             url: "/StudentManagement/saveStudentData",
//             data: { SectionId: sectionId, StudentIds: list },
//             success: function (data) {
//                 if (data == 1) {
//                     swal("Success", "Section change Successfully", 'success');
//                     $('#AdmSession').val(-1);
//                     $('#Aclass').val(-1);
//                     $('#section').val(-1);
//                     $('#Bsection').val(-1);
//                     $('#Bsection').hide();
//                     $('#grid').hide();
//                 }
//                 else {
//                     swal("Error", "Please select academic session", 'error');
                   
//                 }
//             },
//             error: function (e) {
//                 console.log(' fail');
//             }
//         });
//     }
//     else {
//         alert('please select 1 users')
//     }
// }

// function loadsectionB() {

//     $.ajax({
//         type: "POST",
//         url: "/SetUp/loadsectioData",
//         contentType: "application/json",
//         datatype: "json",
//         success: function (data) {
//             var data = JSON.parse(data);

//             var s = '<option value="-1">Please Select a section</option>';
//             for (var i = 0; i < data.length; i++) {
//                 s += '<option value="' + data[i].SectionID + '">' + data[i].SectionName + '</option>';
//             }
//             $("#Bsection").html("");
//             $("#Bsection").append(s)

//         },
//         error: function (e) {
//             console.log(' fail');
//         }
//     });
// }

// function LoadsectionBulk() {
//     $.ajax({
//         type: "POST",
//         url: "/SetUp/loadsectioData",
//         contentType: "application/json",
//         datatype: "json",
//         success: function (data) {
//             var data = JSON.parse(data);

//             var s = '<option value="-1">Please Select a section</option>';
//             for (var i = 0; i < data.length; i++) {
//                 s += '<option value="' + data[i].SectionID + '">' + data[i].SectionName + '</option>';
//             }
//             $("#section").html("");
//             $("#section").append(s)

//         },
//         error: function (e) {
//             console.log(' fail');
//         }
//     });
// }

// function loadMSession() {
//     $.ajax({
//         type: "GET",
//         url: "/SetUp/loadsession",
//         contentType: "application/json",
//         datatype: "json",
//         success: function (data) {
//             var data = JSON.parse(data);
//             var s = '<option value="-1">Please Select Session</option>';
//             for (var i = 0; i < data.length; i++) {
//                 s += '<option value="' + data[i].SessionID + '">' + data[i].SessionName + '</option>';
//             }
//             $("#MSession").html("");
//             $("#MSession").append(s)
//         },
//         error: function (e) {
//             console.log(' fail');
//         }
//     });
// }
// function loadSessionTo() {
//     $.ajax({
//         type: "GET",
//         url: "/SetUp/loadsession",
//         contentType: "application/json",
//         datatype: "json",
//         success: function (data) {
//             var data = JSON.parse(data);
//             var s = '<option value="-1">Please Select Session</option>';
//             for (var i = 0; i < data.length; i++) {
//                 s += '<option value="' + data[i].SessionID + '">' + data[i].SessionName + '</option>';
//             }
//             $("#SessionTo").html("");
//             $("#SessionTo").append(s)
//         },
//         error: function (e) {
//             console.log(' fail');
//         }
//     });
// }

// function loadclassdataM() {
//     $.ajax({
//         type: "GET",
//         url: "/SetUp/loadClassData",
//         contentType: "application/json",
//         datatype: "json",
//         success: function (data) {
//             var data = JSON.parse(data);
//             var s = '<option value="-1">Please Select a Class</option>';
//             for (var i = 0; i < data.length; i++) {
//                 s += '<option value="' + data[i].classId + '">' + data[i].ClassName + '</option>';
//             }
//             $("#Mclass").html("");
//             $("#Mclass").append(s)
//         },
//         error: function (e) {
//             console.log(' fail');
//         }
//     });
// }
// function loadclassdataA() {
//     $.ajax({
//         type: "GET",
//         url: "/SetUp/loadClassData",
//         contentType: "application/json",
//         datatype: "json",
//         success: function (data) {
//             var data = JSON.parse(data);
//             var s = '<option value="-1">Please Select a Class</option>';
//             for (var i = 0; i < data.length; i++) {
//                 s += '<option value="' + data[i].classId + '">' + data[i].ClassName + '</option>';
//             }
//             $("#classTo").html("");
//             $("#classTo").append(s)
//         },
//         error: function (e) {
//             console.log(' fail');
//         }
//     });
// }
// function sessionWiseStream(id) {
//     $.ajax({
//         type: "GET",
//         url: "/StudentManagement/sessionWiseStream",
//         contentType: "application/json",
//         datatype: "json",
//         data: { id: id },
//         success: function (data) {
//             var data = JSON.parse(data);
//             var s = '<option value="-1">Please Select a Stream</option>';
//             for (var i = 0; i < data.length; i++) {
//                 s += '<option value="' + data[i].StreamID + '">' + data[i].StreamName + '</option>';
//             }
//             $("#MStream").html("");
//             $("#MStream").append(s)
//         },
//         error: function (e) {
//             console.log(' fail');
//         }
//     });

// }
// function sessionWiseStreamTo(id) {
//     $.ajax({
//         type: "GET",
//         url: "/StudentManagement/sessionWiseStream",
//         contentType: "application/json",
//         datatype: "json",
//         data: { id: id },
//         success: function (data) {
//             var data = JSON.parse(data);
//             var s = '<option value="-1">Please Select a Stream</option>';
//             for (var i = 0; i < data.length; i++) {
//                 s += '<option value="' + data[i].StreamID + '">' + data[i].StreamName + '</option>';
//             }
//             $("#StreamTo").html("");
//             $("#StreamTo").append(s)
//         },
//         error: function (e) {
//             console.log(' fail');
//         }
//     });

// }

// function loadMClass(id) {
//     $.ajax({
//         type: "GET",
//         url: "/Enquiry/loadEnqClass",
//         contentType: "application/json",
//         datatype: "json",
//         data: { id: id },
//         success: function (data) {
//             var data = JSON.parse(data);
//             var s = '<option value="-1">Please Select a Class</option>';
//             for (var i = 0; i < data.length; i++) {
//                 s += '<option value="' + data[i].classid + '">' + data[i].ClassName + '</option>';
//             }
//             $("#Mclass").html("");
//             $("#Mclass").append(s)
//         },
//         error: function (e) {
//             console.log(' fail');
//         }
//     });
// }

// function loadClassTo(id) {
//     $.ajax({
//         type: "GET",
//         url: "/Enquiry/loadEnqClass",
//         contentType: "application/json",
//         datatype: "json",
//         data: { id: id },
//         success: function (data) {
//             var data = JSON.parse(data);
//             var s = '<option value="-1">Please Select a Class</option>';
//             for (var i = 0; i < data.length; i++) {
//                 s += '<option value="' + data[i].classid + '">' + data[i].ClassName + '</option>';
//             }
//             $("#classTo").html("");
//             $("#classTo").append(s)
//         },
//         error: function (e) {
//             console.log(' fail');
//         }
//     });
// }
// function loadStreamTo() {
//     $.ajax({
//         type: "GET",
//         url: "/SetUp/loadStream",
//         contentType: "application/json",
//         datatype: "json",
//         success: function (data) {
//             var data = JSON.parse(data);
//             var s = '<option value="-1">Please Select a Stream</option>';
//             for (var i = 0; i < data.length; i++) {
//                 s += '<option value="' + data[i].StreamID + '">' + data[i].StreamName + '</option>';
//             }
//             $("#StreamTo").html("");
//             $("#StreamTo").append(s)
//         },
//         error: function (e) {
//             console.log(' fail');
//         }
//     });
// }

// function loadMsection(id) {
//    $.ajax({
//         type: "Get",
//         url: "/StudentManagement/classWiseSection",
//         contentType: "application/json",
//        datatype: "json",
//        data: { id: id },
//         success: function (data) {
//             var data = JSON.parse(data);

//             var s = '<option value="-1">Please Select a section</option>';
//             for (var i = 0; i < data.length; i++) {
//                 s += '<option value="' + data[i].sectionId + '">' + data[i].SectionName + '</option>';
//             }
//             $("#Msection").html("");
//             $("#Msection").append(s)

//         },
//         error: function (e) {
//             console.log(' fail');
//         }
//     });
// }

// $('.mcheck').change(function () {
//     checkAdmidcheck();
// })

// function checkAdmidcheck() {
//     var array = [];
//     var count = [];
//     $(".mcheck").each(function () {
//         count.push($(this).val());
//         if ($(this).is(':checked')) {
//             array.push($(this).val());
//         }
//     });
//     if (array.length == count.length) {
//         $("#selectallM").prop('checked', true);
//     }
//     else {
//         $("#selectallM").prop('checked', false);
//     }
// }

// function loadAdmissionMasterData(id) {
//     //    LoadALLState()
//     //   LoadALLCity();
//     //  LoadALLCity1();
//     //    LoadALLState1();
//     //   LoadAllSubCategory();
//     //   loadClass();
//     //    loadStream();
//     //    loadAClass();
//     //    loadAStream();
//     $.ajax({
//         type: "GET",
//         url: "/Enquiry/loadAdmissionMasterData",
//         contentType: "application/json",
//         datatype: "json",
//         data: { id: id },
//         success: function (data) {
//             var data = JSON.parse(data);

//             loadSchoolSessionWiseClassReg(data.Table[0].Session)
//                 .then(() => loadClassWiseStreamReg(data.Table[0].Class, data.Table[0].Session))
//                 .then(() => LoadSubCategory(data.Table[0].Category))
//                 .then(() => LoadState1(data.Table[0].Cor_Country))
//                 .then(() => LoadState(data.Table[0].Per_Country))
//                 .then(() => LoadCity1(data.Table[0].Cor_State))
//                 .then(() => LoadCity(data.Table[0].Per_State))
//                 .then(() => {
//                     $('#form1').show();
//                     $('#grid').hide();
//                     $('#addSchool').hide();
//                     $('#admToolbarRow').hide();
//                     $('#btnSave').text("Update");
//                     $('#filterAdmbutton').hide();
//                     $('#ExcelAdmission').hide();
//                     $('#AdmissionSheet').hide();

//                     $('#ExcelDownloadAdm').hide();
//                     $('#CSVDownloadAdm').hide();
//                     $('#PDFDownloadAdm').hide();

//                     $('#AdmissionID').val(data.Table[0].ID);
//                     $('#Fname').val(data.Table[0].FirstName);
//                     $('#Mname').val(data.Table[0].MiddleName);
//                     $('#Lname').val(data.Table[0].LastName);
//                     $('#SDOB').val(data.Table[0].DOB);
//                     $('#Gender').val(data.Table[0].Gender);
//                     $('#SMNo').val(data.Table[0].Stu_Mobile);
//                     $('#SEmail').val(data.Table[0].Stu_Email);
//                     $('#SReligion').val(data.Table[0].Religion);
//                     $('#Saadhar').val(data.Table[0].AadharNo);
//                     $('#SPan').val(data.Table[0].PanNo);
//                     $('#SCategory').val(data.Table[0].Category);
//                     $('#SubCategory').val(data.Table[0].SubCategory);

//                     $('#Adate').val(data.Table[0].AddmissionDate);
//                     $('#joiningDate').val(data.Table[0].JoiningDate);
//                     $('#Asection').val(data.Table[0].Section);
//                     $('#ARollno').val(data.Table[0].RollNo);
//                     $('#House').val(data.Table[0].House);
//                     $('#ASubject').val(data.Table[0].SelectedSubject);

//                     $('#Aclass').val(data.Table[0].Class);
//                     $('#AStream').val(data.Table[0].Stream);
//                     $('#RegSession').val(data.Table[0].Session);
//                     $('#AdmissionCategory').val(data.Table[0].AdmCategory);
//                     $('#Transport').val(data.Table[0].TransportFacility);

//                     var a = (data.Table[0].TransportFacility);
//                     if (a == true || a == 1) {
//                         $("#TransportYes").prop('checked', true);
//                     }
//                     else {
//                         $("#TransportNo").prop('checked', true);
//                     }

//                     /*------Sub Category----*/
//                     $('#FTitle').val(data.Table[0].FatherTitle);
//                     $('#Fathername').val(data.Table[0].FatherName);
//                     $('#fQualification').val(data.Table[0].F_Qualification);
//                     $('#fOccupation').val(data.Table[0].F_Occupation);
//                     $('#F_ContactNo').val(data.Table[0].F_ContactNo);
//                     $('#F_Email').val(data.Table[0].F_Email);
//                     $('#MTitle').val(data.Table[0].MotherTitle);
//                     $('#MotherName').val(data.Table[0].MotherName);
//                     $('#mQualification').val(data.Table[0].M_Qualification);
//                     $('#mOccupation').val(data.Table[0].M_Occupation);
//                     $('#M_ContactNo').val(data.Table[0].M_ContactNo);
//                     $('#M_Email').val(data.Table[0].M_Email);

//                     $('#GTitle').val(data.Table[0].GurTitle);
//                     $('#GName').val(data.Table[0].GName);
//                     $('#GQualification').val(data.Table[0].G_Qualification);
//                     $('#GOccupation').val(data.Table[0].G_Occupation);
//                     $('#GMNo').val(data.Table[0].Gur_Mobile);
//                     $('#GEmail').val(data.Table[0].Gur_Email);
//                     /*---------------------------*/
//                     //$('#ACNumber').val(data.Table[0].AccountNo);
//                     //$('#ACName').val(data.Table[0].AccountName);
//                     //$('#IFSCode').val(data.Table[0].IFSC_Code);

//                     var tr = "";
//                     if (data.Table1.length > 0) {
//                         $('#showRegLastSchool').show();
//                         for (var i = 0; i < data.Table1.length; i++) {
//                             tr = tr + "<tr>";
//                             tr = tr + "<td>" + data.Table1[i].LSchoolName + "</td>";
//                             tr = tr + "<td>" + data.Table1[i].LAddress + "</td>";
//                             tr = tr + "<td>" + data.Table1[i].LastClassName + "</td>";
//                             tr = tr + "<td>" + data.Table1[i].Year + "</td>";
//                             tr = tr + "<td>" + data.Table1[i].MaxMark + "</td>";
//                             tr = tr + "<td>" + data.Table1[i].PassMark + "</td>";
//                             tr = tr + "<td>" + data.Table1[i].Percentage + "</td>";
//                             tr = tr + "<td>" + data.Table1[i].BoardName + "</td>";
//                             tr = tr + '<td><i class="fa fa-trash"  aria-hidden="true" title="Delete" onclick="removeTR(this)"  style="cursor:pointer;"></i></td>';
//                             tr = tr + "</tr>";
//                         }
//                         $('#tbRegLastSchooldata').html(tr);
//                         $('#RegLastSchoolData').DataTable();
//                     }
//                     else {
//                         $('#showRegLastSchool').hide();
//                     }




//                     var tr = "";
//                     if (data.Table2.length > 0) {
//                         $('#showRegSibling').show();
//                         for (var i = 0; i < data.Table2.length; i++) {
//                             tr = tr + "<tr>";
//                             tr = tr + "<td>" + data.Table2[i].SiblingName + "</td>";
//                             tr = tr + "<td>" + data.Table2[i].SClassName + "</td>";
//                             tr = tr + "<td>" + data.Table2[i].SRelationName + "</td>";
//                             tr = tr + '<td><i class="fa fa-trash"  aria-hidden="true" title="Delete" onclick="removeTR(this)"  style="cursor:pointer;"></i></td>';
//                             tr = tr + "</tr>";
//                         }
//                         $('#tbRegsibdata').html(tr);
//                         $('#RegSiblingData').DataTable();
//                     }
//                     else {
//                         $('#showRegSibling').hide();
//                     }




//                     //$('#LSchoolName').val(data[0].SchoolName);
//                     //$('#LAddress').val(data[0].SchoolAddress);
//                     //$('#Lclass').val(data[0].LastClass);
//                     //$('#LYear').val(data[0].Year);
//                     //$('#MMarks').val(data[0].MaxMark);
//                     //$('#PMarks').val(data[0].PassMark);
//                     //$('#Percentage').val(data[0].Percentage);
//                     //$('#Board').val(data[0].Board);
//                     //$('#SName').val(data[0].SiblingName);
//                     //$('#Sclass').val(data[0].SiblingClass);
//                     //$('#SRelation').val(data[0].Relation);

//                     /*------------Document----------------*/

//                     //$('#showbirthimage').attr('src', data[0].BirthCertificate);
//                     //$('#birthimagea').attr('href', data[0].BirthCertificate);
//                     //$("#BirthCertificate").val(data[0].BirthCertificate);
//                     //if (data[0].BirthCertificate == 'NULL' || data[0].BirthCertificate == '') {
//                     //    $("#showbirth").hide();
//                     //}
//                     //else {
//                     //    $("#showbirth").show();
//                     //}

//                     //$('#showcastimage').attr('src', data[0].CastCertificate);
//                     //$('#castimagea').attr('href', data[0].CastCertificate);
//                     //$("#CastCertificate").val(data[0].CastCertificate);
//                     //if (data[0].CastCertificate == 'NULL' || data[0].CastCertificate == '') {
//                     //    $("#showcast").hide();
//                     //}
//                     //else {
//                     //    $("#showcast").show();
//                     //}

//                     //$('#showTCimage').attr('src', data[0].TC);
//                     //$('#TCimagea').attr('href', data[0].TC);
//                     //$("#TC").val(data[0].TC);
//                     //if (data[0].TC == 'NULL' || data[0].TC == '') {
//                     //    $("#showTC").hide();

//                     //}
//                     //else {
//                     //    $("#showTC").show();
//                     //}

//                     //$('#showMarksheetimage').attr('src', data[0].MarkSheet);
//                     //$('#Marksheetimagea').attr('href', data[0].MarkSheet);
//                     //$("#MarkSheet").val(data[0].MarkSheeta);
//                     //if (data[0].MarkSheet == 'NULL' || data[0].MarkSheet == '') {
//                     //    $("#showMarksheet").hide();

//                     //}
//                     //else {
//                     //    $("#showMarksheet").show();
//                     //}

//                     //$('#showRFormimage').attr('src', data[0].Reg_Form);
//                     //$('#RFormimagea').attr('href', data[0].Reg_Form);
//                     //$("#RegistrationForm").val(data[0].Reg_Form);
//                     //if (data[0].Reg_Form == 'NULL' || data[0].Reg_Form == '') {
//                     //    $("#showRForm").hide();

//                     //}
//                     //else {
//                     //    $("#showRForm").show();
//                     //}
//                     //$("#showSPhoto").show();
//                     //$('#showSPhotoimage').attr('src', data[0].Stu_Photo);
//                     //$('#SPhotoimagea').attr('href', data[0].Stu_Photo);
//                     //$("#StuPhoto").val(data[0].Stu_Photo);
//                     //if (data[0].Stu_Photo == 'NULL' || data[0].Stu_Photo == '') {
//                     //    $("#showSPhoto").hide();

//                     //}
//                     //else {
//                     //    $("#showSPhoto").show();
//                     //}
//                     //$("#showGPhoto").show();
//                     //$('#showGPhotoimage').attr('src', data[0].Gur_Photo);
//                     //$('#GPhotoimagea').attr('href', data[0].Gur_Photo);
//                     //$("#GurPhoto").val(data[0].Gur_Photo);
//                     //if (data[0].Gur_Photo == 'NULL' || data[0].Gur_Photo == '') {
//                     //    $("#showGPhoto").hide();

//                     //}
//                     //else {
//                     //    $("#showGPhoto").show();
//                     //}

//                     //$('#showICCertificateimage').attr('src', data[0].IncomeCertificate);
//                     //$('#ICCertificateimagea').attr('href', data[0].IncomeCertificate);
//                     //$("#IncomeCertificate").val(data[0].IncomeCertificate);
//                     //if (data[0].IncomeCertificate == 'NULL' || data[0].IncomeCertificate == '') {
//                     //    $("#showICCertificate").hide();

//                     //}
//                     //else {
//                     //    $("#showICCertificate").show();
//                     //}

//                     //$('#showDCertificateimage').attr('src', data[0].DomicileCertificate);
//                     //$('#DCertificateimagea').attr('href', data[0].DomicileCertificate);
//                     //$("#DomicileCertificate").val(data[0].DomicileCertificate);
//                     //if (data[0].DomicileCertificate == 'NULL' || data[0].DomicileCertificate == '') {
//                     //    $("#showDCertificate").hide();

//                     //}
//                     //else {
//                     //    $("#showDCertificate").show();
//                     //}

//                     /*-----------------------*/
//                     $('#PAddress').val(data.Table[0].Per_Address,);
//                     $('#ddlCountry').val(data.Table[0].Per_Country);
//                     $('#ddlState').val(data.Table[0].Per_State);
//                     $('#ddlCity').val(data.Table[0].Per_City);
//                     $('#PPost').val(data.Table[0].Per_Post);
//                     $('#PThana').val(data.Table[0].Per_Thana);
//                     $('#PTahsil').val(data.Table[0].Per_Tahsil);
//                     $('#PPinCode').val(data.Table[0].Per_PinCode);
//                     $('#CAddress').val(data.Table[0].Cor_Address);
//                     $('#ddlCountry1').val(data.Table[0].Cor_Country);
//                     $('#ddlState1').val(data.Table[0].Cor_State);
//                     $('#ddlCity1').val(data.Table[0].Cor_City);
//                     $('#CPost').val(data.Table[0].Cor_Post);
//                     $('#CThana').val(data.Table[0].Cor_Thana);
//                     $('#CTahsil').val(data.Table[0].Cor_Tahsil);
//                     $('#CPinCode').val(data.Table[0].Cor_Pincode);

//                     var a = (data.Table[0].RTE_Student);
//                     if (a == true || a === 1 || a === '1' || a === 'true') {
//                         $("#RTEStudentCheck").prop('checked', true);
//                         $("#RTEStudentHidden").val('1');
//                         $("#ShowRTEDetails").removeClass('d-none');
//                         $('#RTEBaseOn').val(data.Table[0].RTE_Student_Base);
//                         $('#RCertificate').val(data.Table[0].RTE_CertificateNO);
//                     }
//                     else {
//                         $("#RTEStudentCheck").prop('checked', false);
//                         $("#RTEStudentHidden").val('0');
//                         $("#ShowRTEDetails").addClass('d-none');
//                         $('#RTEBaseOn').val("");
//                         $('#RCertificate').val("");
//                     }
//                 })
//         },
//         error: function (e) {
//             console.log(' fail');
//         }



//     });
// }

// $('#DownloadAdmPDFform').click(function () {
//     var report = $('#DownloadAdmPDFform').val()

//     var url = window.location.origin + "/Enquiry/DownloadAdmPDFform?report=" + report
//     var windowName = "popUp";//$(this).attr("name");
//     var windowSize = ["10", "500"]

//     window.open(url, windowName, windowSize);

//     event.preventDefault();
// });
// $('#DownloadadmPDF').click(function () {
//     var ID = $('#AdmId').val()

//     var report = $('#DownloadadmPDF').val()

//     var url = window.location.origin + "/Enquiry/AdmissionDownload?Id=" + ID + "&report=" + report
//     var windowName = "popUp";//$(this).attr("name");
//     var windowSize = ["10", "500"]

//     window.open(url, windowName, windowSize);

//     event.preventDefault();
// });

// function getAdmData(id) {
//     $('#AdmId').val(id);
//     //   $.ajax({
//     //       type: "GET",
//     //       url: "/Enquiry/getAdmData",
//     //       contentType: "application/json",
//     //       datatype: "json",
//     //       data: { id: id },
//     //       success: function (data) {
//     //           var data = JSON.parse(data);
//     //           $('#AdmId').val(data[0].ID);
//     //       },
//     //       error: function (e) {
//     //           console.log(' fail');
//     //       }
//     //   });
// }


// $("#CSVDownloadAdm").on("click", function () {
//     downloadTableAsCSV("AdmissionDetails", "AdmissionData.csv");
// });

// // ExcelDownloadAdm now opens modal (data-bs-toggle handles it)


// $("#ExcelDownloadAdmGrid").on("click", function () {
//     downloadTableAsExcel("AdmissionDetails", "AdmissionData.xlsx");
// });

// $("#PDFDownloadAdm").on("click", function () {
//     downloadTableAsPDF("AdmissionDetails", "AdmissionData.pdf");
// });

// $("#PrintAdmGrid").on("click", function () {
//     printTable("AdmissionDetails");
// });


// $('#MFilter').click(function () {
//     var MSession = $('#MSession').val()
//     var MStream = $('#MStream').val()
//     var Mclass = $('#Mclass').val()
//     var Msection = $('#Msection').val()
//     if (MSession == -1) {
//         swal("Error", "Please select academic session", 'error');

//     }
//     else {
//         $.ajax({
//             type: "POST",
//             data: {
//                 "MSession": MSession, "MStream": MStream, "Mclass": Mclass, "Msection": Msection
//             },
//             url: "/StudentManagement/FilterManualPromotion",
//             success: function (data) {
//                 var data = JSON.parse(data);
//                 var tr = "";
//                 if (data.length > 0) {
//                     for (var i = 0; i < data.length; i++) {
//                         tr = tr + "<tr>";
//                         tr = tr + "<td><input type ='checkbox' class='mcheck' value=" + data[i].ID + "></td>";
//                         tr = tr + "<td>" + data[i].AdmissionNo + "</td>";
//                         tr = tr + "<td>" + data[i].StudentName + "</td>";
//                         tr = tr + "<td>" + data[i].ClassName + "</td>";
//                         tr = tr + "<td>" + data[i].SectionName + "</td>";
//                         tr = tr + "</tr>";
//                     }
//                 }
//                 else {
//                     tr = tr + "<tr style='text-align: center;'><td colspan='5'>No data found</td ></tr >";
//                 }
//                 $('#ManualPromoteData').html(tr);
//                 $('#ManualPromote').DataTable();
//             },
//             error: function (e) {
//                 console.log(' fail');
//             }
//         })
//     }

// })



// function loadICSession() {
//     $.ajax({
//         type: "GET",
//         url: "/SetUp/loadsession",
//         contentType: "application/json",
//         datatype: "json",
//         success: function (data) {
//             var data = JSON.parse(data);
//             var s = '<option value="-1">Please Select Session</option>';
//             for (var i = 0; i < data.length; i++) {
//                 s += '<option value="' + data[i].SessionID + '">' + data[i].SessionName + '</option>';
//             }
//             $("#AcademicSession").html("");
//             $("#AcademicSession").append(s)
//         },
//         error: function (e) {
//             console.log(' fail');
//         }
//     });
// }

// function loadICClass() {
//     $.ajax({
//         type: "GET",
//         url: "/SetUp/loadClassData",
//         contentType: "application/json",
//         datatype: "json",
//         success: function (data) {
//             var data = JSON.parse(data);
//             var s = '<option value="-1">Please Select a Class</option>';
//             for (var i = 0; i < data.length; i++) {
//                 s += '<option value="' + data[i].classId + '">' + data[i].ClassName + '</option>';
//             }
//             $("#Class").html("");
//             $("#Class").append(s)
//         },
//         error: function (e) {
//             console.log(' fail');
//         }
//     });
// }

// function loadICsection() {

//     $.ajax({
//         type: "POST",
//         url: "/SetUp/loadsectioData",
//         contentType: "application/json",
//         datatype: "json",
//         success: function (data) {
//             var data = JSON.parse(data);

//             var s = '<option value="-1">Please Select a section</option>';
//             for (var i = 0; i < data.length; i++) {
//                 s += '<option value="' + data[i].SectionID + '">' + data[i].SectionName + '</option>';
//             }
//             $("#Section").html("");
//             $("#Section").append(s)

//         },
//         error: function (e) {
//             console.log(' fail');
//         }
//     });
// }


// $('#Transfer').click(function () {
//     var array = [];
//     $(".mcheck").each(function () {
//         if ($(this).is(':checked')) {
//             array.push($(this).val());
//             $('#admId').val(array);
//         }
//     });
//     var admID = $('#admId').val()
//     var Status = $('#Status').val()
//     var SessionTo = $('#SessionTo').val()
//     var StreamTo = $('#StreamTo').val()
//     var classTo = $('#classTo').val()
//     if (Status == '') {
//         swal("Error", "Please select Status", 'error');

//     }
//     else {
//         $.ajax({
//             type: "POST",
//             data: {
//                 "admID": admID,"Status": Status, "SessionTo": SessionTo, "StreamTo": StreamTo, "classTo": classTo
//             },
//             url: "/StudentManagement/StudentPromote",
//             success: function (data) {
//                 if (data > 0) {
//                     swal("Success", "Data Inserted Successfully", 'success');
//                     loadPromoteGrid()
//                 }
               
//             },
//             error: function (e) {
//                 console.log(' fail');
//             }
//         })
//     }

// })

// function loadPromoteGrid() {
//     $.ajax({
//         type: "GET",
//         url: "/StudentManagement/loadPromoteGrid",
//         contentType: "application/json",
//         datatype: "json",
//         success: function (data) {
//             var data = JSON.parse(data);
//             var tr = "";
//             if (data.length > 0) {
//                 for (var i = 0; i < data.length; i++) {
//                     tr = tr + "<tr>";
//                     tr = tr + "<td>" + data[i].StudentName + "</td>";
//                     tr = tr + "<td>" + data[i].PClassName + "</td>";
//                     tr = tr + "<td>" + data[i].PSectionName + "</td>";
//                     tr = tr + "<td>" + data[i].NClassName + "</td>";
//                     tr = tr + "</tr>";
//                 }
//             }
//             else {
//                 tr = tr + "<tr style='text-align: center;'><td colspan='5'>No data found</td ></tr >";
//             }
//             $('#StudentPromoteData').html(tr);
//             $('#StudentPromote').DataTable();
//         },
//         error: function (e) {
//             console.log(' fail');
//         }
//     });
// }
// $('#Fsection').change(function () {
//     var classID = $('#Fclass').val();
//     var sessionID = $('#FSession').val();
//     var sectionID = $('#Fsection').val();
//     loadStudentDropList(classID, sessionID, sectionID);
// });

// function loadStudentDropList(classId, sessionID, sectionID) {
//     $.ajax({
//         type: "GET",
//         url: "/StudentManagement/loadStudentDropList",
//         contentType: "application/json",
//         datatype: "json",
//         data: { classId: classId, sessionID: sessionID, sectionID: sectionID },
//         success: function (data) {
//             var data = JSON.parse(data);
//             var s = '<option value="-1">Select One</option>';
//             for (var i = 0; i < data.length; i++) {
//                 s += '<option value="' + data[i].ID + '">' + data[i].StudentName + '</option>';
//             }
//             $("#StudentId").html("");
//             $("#StudentId").append(s)
//         },
//         error: function (e) {
//             console.log(' fail');
//         }
//     });
// }


// function loadTCRequestedData() {
//     $.ajax({
//         type: "GET",
//         url: "/StudentManagement/loadTCRequestedData",
//         contentType: "application/json",
//         datatype: "json",
//         success: function (data) {
//             var data = JSON.parse(data);
//             var tr = "";
//             if (data.length > 0) {
//                 for (var i = 0; i < data.length; i++) {
//                     tr = tr + "<tr>";
//                     tr = tr + "<td>" + data[i].SessionName + "</td>";
//                     tr = tr + "<td>" + data[i].StudentName + "</td>";
//                     tr = tr + "<td>" + data[i].ClassName + "</td>";
//                     tr = tr + "<td>" + data[i].SectionName + "</td>";
//                     tr = tr + "<td>" + data[i].FatherName + "</td>";
//                     tr = tr + "<td>" + data[i].RequestBy + "</td>";
//                     tr = tr + "<td>" + data[i].Reason + "</td>";
//                     tr = tr + "<td>" + data[i].Status + "</td>";
//                     tr = tr + "<td>" + data[i].TcRequest + "</td>";
//                     tr = tr + '<td><i class="fa fa-check-square" onclick="TCApproval(\'' + data[i].ID + '\')" aria-hidden="true" title="Edit"   style="cursor:pointer;"></i>&nbsp;&nbsp;&nbsp;&nbsp;<i data-bs-toggle="modal" data-bs-target="#DownloadTCModal" class="fa fa-print" onclick="getTCData(\'' + data[i].ID + '\')"  style="cursor:pointer;" aria-hidden="true" title="Print TC Form"></i></td>';
//                     tr = tr + "</tr>";
//                 }
//             }
//             else {
//                 tr = tr + "<tr style='text-align: center;'><td colspan='5'>No data found</td ></tr >";
//             }
//             $('#tbData').html(tr);
//             $('#TcDetails').DataTable();
//         },
//         error: function (e) {
//             console.log(' fail');
//         }
//     });
// }



// $('#FilterTc').click(function () {
//     var FSession = $('#FSession').val()
//     var Fsection = $('#Fsection').val()
//     var Fclass = $('#Fclass').val()
//     var TCStatus = $('#TCStatus').val()
//     var RequestBy = $('#RequestBy').val()
//     var Reason = $('#Reason').val()
//     var RequestType = $('#RequestType').val()
//     if (FSession == -1) {
//         swal("Error", "Please select academic session", 'error');
//     }
//     else {
//         $.ajax({
//             type: "POST",
//             data: {
//                 "FSession": FSession, "Fclass": Fclass, "Fsection": Fsection, "TCStatus": TCStatus, "RequestBy": RequestBy, "Reason": Reason, "RequestType": RequestType
//             },
//             url: "/StudentManagement/TCRequestFilter",
//             success: function (data) {
//                 var data = JSON.parse(data);
//                 var tr = "";
//                 if (data.length > 0) {
//                     for (var i = 0; i < data.length; i++) {
//                         tr = tr + "<tr>";
//                         tr = tr + "<td>" + data[i].SessionName + "</td>";
//                         tr = tr + "<td>" + data[i].StudentName + "</td>";
//                         tr = tr + "<td>" + data[i].ClassName + "</td>";
//                         tr = tr + "<td>" + data[i].SectionName + "</td>";
//                         tr = tr + "<td>" + data[i].FatherName + "</td>";
//                         tr = tr + "<td>" + data[i].RequestBy + "</td>";
//                         tr = tr + "<td>" + data[i].Reason + "</td>";
//                         tr = tr + "<td>" + data[i].Status + "</td>";
//                         tr = tr + "<td>" + data[i].TcRequest + "</td>";
//                         tr = tr + '<td><i class="fa fa-check-square" onclick="TCApproval(\'' + data[i].ID + '\')" aria-hidden="true" title="Edit"   style="cursor:pointer;"></i>&nbsp;&nbsp;&nbsp;&nbsp;<i data-bs-toggle="modal" data-bs-target="#DownloadTCModal" class="fa fa-print" onclick="getTCData(\'' + data[i].ID + '\')"  style="cursor:pointer;" aria-hidden="true" title="Print TC Form"></i></td>';
//                         tr = tr + "</tr>";
//                     }
//                 }
//                 else {
//                     tr = tr + "<tr style='text-align: center;'><td colspan='5'>No data found</td ></tr >";
//                 }
//                 $('#tbData').html(tr);
//                 $('#TcDetails').DataTable();
//             }
//         })
//     }

// })

// function getTCData(id) {
//     $('#TCID').val(id);
// }
// $('#DownloadTCPDF').click(function () {
//     var ID = $('#TCID').val()

//     var report = $('#DownloadTCPDF').val()

//     var url = window.location.origin + "/StudentManagement/TCRequestdownload?Id=" + ID + "&report=" + report
//     var windowName = "popUp";//$(this).attr("name");
//     var windowSize = ["10", "500"]

//     window.open(url, windowName, windowSize);

//     event.preventDefault();
// });

// function TCApproval(id) {
//     window.location.href = window.location.origin + "/StudentManagement/TCApproval?Id=" + id;
// }

// $('#btnApprove').click(function () {
//     var TCID = $('#TCID').val()
//     var Remarks = $('#Remarks').val()
//     var btnvalue = $('#btnApprove').val()
//         $.ajax({
//             type: "POST",
//             data: {
//                 "TCID": TCID, "Remarks": Remarks, "Status": btnvalue
//             },
//             url: "/StudentManagement/TCApprovalStatus",
//             success: function (data) {
//                 var data = JSON.parse(data);
//                 if (data > 0) {
//                     swal("Success", "Status change Successfully", 'success');
//                     window.location.href = window.location.origin + "/StudentManagement/TCWithdrawalRequest";
                    
//                 }
//                 else {
//                     swal("error", "Something went wrong", 'error');
//                 }
//             }
//         })


// })
// $('#btnReject').click(function () {
//     var TCID = $('#TCID').val()
//     var Remarks = $('#Remarks').val()
//     var btnvalue = $('#btnReject').val()
//     $.ajax({
//         type: "POST",
//         data: {
//             "TCID": TCID, "Remarks": Remarks, "Status": btnvalue
//         },
//         url: "/StudentManagement/TCApprovalStatus",
//         success: function (data) {
//             var data = JSON.parse(data);
//             if (data > 0) {
//                 swal("Success", "Status change Successfully", 'success');
//                 window.location.href = window.location.origin + "/StudentManagement/TCWithdrawalRequest";
                
//             }
//             else {
//                 swal("error", "Something went wrong", 'error');
//             }
//         }
//     })


// })


// function UploadZipPhoto() {
//     var files = $('#uploadFile2').prop("files");
//     var url = "/StudentManagement/PhotoUpload?handler=MyUploader";
//     formData = new FormData();
//     formData.append("MyUploader", files[0]);
//     $.ajax({
//         type: 'POST',
//         url: url,
//         data: formData,
//         cache: false,
//         contentType: false,
//         processData: false,
//         beforeSend: function (xhr) {
//             xhr.setRequestHeader("XSRF-TOKEN",
//                 $('input:hidden[name="__RequestVerificationToken"]').val());
//         },
//         success: function (data) {
//             $("#showbirth").show();
//             $('#showbirthimage').attr('src', data);
//             $('#birthimagea').attr('href', data);
//             $("#BirthCertificate").val(data);
//         },
//         complete: function () {

//         }
//     });
// }

// $('#saveRegSibling').click(function () {

//     $("#showRegSibling").show();

//     var SNameVal = $('#SName').val();
//     if (SNameVal == -1) {
//         swal('Error', 'Please select a sibling student', 'error');
//         return;
//     }
//     var SName = $('#SName option:selected').data('name') || $('#SName option:selected').text();

//     if ($('#Sclass').val() == -1) {
//         var Sclass = ''
//     }
//     else {
//         var Sclass = $('select#Sclass option:selected').text()
//     }
//     if ($('#Ssection').val() == -1) {
//         var Ssection = ''
//     }
//     else {
//         var Ssection = $('select#Ssection option:selected').text()
//     }


//     var SDiscount = $('#SDiscount').val() || '0';

//     var tr = "";
//     tr = tr + "<tr><td>" + SName + "</td>";
//     tr = tr + "<td>" + Sclass + "</td>";
//     tr = tr + "<td>" + Ssection + "</td>";
//     tr = tr + "<td>₹" + SDiscount + "</td>";

//     tr = tr + '<td><i class="fa fa-trash"  aria-hidden="true" title="Delete" onclick="removeTR(this)"  style="cursor:pointer;"></i></td></tr>';

//     tr = tr + "</tr>";

//     $('#tbRegsibdata').append(tr);
//     $('#SName').val(-1)
//     $('#SDiscount').val(0)
//     $('#siblingInfo').text('');

// })


// $('#saveRegLastSchool').click(function () {

//     $("#showRegLastSchool").show();

//     var LSchoolName = $('#LSchoolName').val()
//     var LAddress = $('#LAddress').val()
//     if ($('#Lclass').val() == -1) {
//         var Lclass = ''
//     }
//     else {
//         var Lclass = $('select#Lclass option:selected').text()
//     }
//     var LYear = $('#LYear').val()
//     var MMarks = $('#MMarks').val()
//     var PMarks = $('#PMarks').val()
//     var Percentage = $('#Percentage').val()
//     if ($('#Board').val() == -1) {
//         var Board = ''
//     }
//     else {
//         var Board = $('select#Board option:selected').text()
//     }

//     var tr = "";
//     tr = tr + "<tr><td>" + LSchoolName + "</td>";
//     tr = tr + "<td>" + LAddress + "</td>";
//     tr = tr + "<td>" + Lclass + "</td>";
//     tr = tr + "<td>" + LYear + "</td>";
//     tr = tr + "<td>" + MMarks + "</td>";
//     tr = tr + "<td>" + PMarks + "</td>";
//     tr = tr + "<td>" + Percentage + "</td>";
//     tr = tr + "<td>" + Board + "</td>";


//     tr = tr + '<td><i class="fa fa-trash"  aria-hidden="true" title="Delete" onclick="removeTR(this)"  style="cursor:pointer;"></i></td></tr>';

//     tr = tr + "</tr>";

//     $('#tbRegLastSchooldata').append(tr);
//     $('#LSchoolName').val('')
//     $('#LAddress').val('')
//     $('#Lclass').val('-1')
//     $('#LYear').val('')
//     $('#MMarks').val('')
//     $('#PMarks').val('')
//     $('#Percentage').val('')
//     $('#Board').val('-1')
//     /*    $('#RSiblingtbData').DataTable();*/

// })


// $("#btnSave").click(function (e) {
//     e.preventDefault();
//     e.stopPropagation();
//     $("#ddlCountry").removeAttr("disabled");
//     $("#ddlState").removeAttr("disabled");
//     $("#ddlCity").removeAttr("disabled");

//     // Validate file uploads (max 3MB, only png/jpg/jpeg/pdf)
//     if (!validateAdmissionFiles()) return;

//     var array1 = [];
//     var array2 = [];
//     var table1 = $("#tbRegsibdata");
//     var table2 = $("#tbRegLastSchooldata");

//     var rowLength1 = $("#tbRegsibdata tr").length;
//     var rowLength2 = $("#tbRegLastSchooldata tr").length;
//     var rowNumber1 = 0;
//     var rowNumber = 0;
//     if (rowLength1 > 0) {
//         for (var i = 0; i < rowLength1; i++) {
//             // var a = table[0].rows[rowNumber].cells[columnNumber].innerHTML;

//             var disc = table1[0].rows[rowNumber1].cells[3].innerHTML.replace('₹', '').trim();
//             var row = table1[0].rows[rowNumber1].cells[0].innerHTML + '##' + table1[0].rows[rowNumber1].cells[1].innerHTML + '##' + table1[0].rows[rowNumber1].cells[2].innerHTML + '##' + disc

//             array1.push(row)
//             rowNumber1++;

//         }
//         $('#RegSibling').val(array1);
//     }
//     if (rowLength2 > 0) {
//         for (var i = 0; i < rowLength2; i++) {
//             // var a = table[0].rows[rowNumber].cells[columnNumber].innerHTML;

//             var row = table2[0].rows[rowNumber].cells[0].innerHTML + '##' + table2[0].rows[rowNumber].cells[1].innerHTML + '##' + table2[0].rows[rowNumber].cells[2].innerHTML + '##' + table2[0].rows[rowNumber].cells[3].innerHTML + '##' + table2[0].rows[rowNumber].cells[4].innerHTML + '##' + table2[0].rows[rowNumber].cells[5].innerHTML + '##' + table2[0].rows[rowNumber].cells[6].innerHTML + '##' + table2[0].rows[rowNumber].cells[7].innerHTML

//             array2.push(row)
//             rowNumber++;
//         }
//         $('#RegLastSchool').val(array2);
//     }




//     // Validate with Parsley first
//     var $form = $('#enqForm');
//     if ($form.parsley) {
//         $form.parsley().validate();
//         if (!$form.parsley().isValid()) {
//             return; // Stop if validation fails
//         }
//     }

//     // Use AJAX submit so we can show listing after save
//     var form = document.getElementById('enqForm');
//     var formData = new FormData(form);
//     // Ensure RTE value is always sent (checkbox + hidden field sync)
//     formData.delete('RTEStudent');
//     formData.append('RTEStudent', $('#RTEStudentCheck').is(':checked') ? 'true' : 'false');

//     $.ajax({
//         url: '/StudentManagement/SaveAdmissionAjax',
//         type: 'POST',
//         data: formData,
//         processData: false,
//         contentType: false,
//         success: function (response) {
//             if (response.result > 0) {
//                 swal({ title: 'Success!', text: response.message || 'Admission saved successfully', icon: 'success' });
//                 // Show listing, hide form
//                 $('#form1').hide();
//                 $('#grid').show();
//                 $('#admToolbarRow').show();
//                 $('#addSchool').show();
//                 // Reload admission data
//                 loadAdmissionData();
//                 // Reset form
//                 form.reset();
//             } else {
//                 swal('Error', response.message || 'Something went wrong', 'error');
//             }
//         },
//         error: function (e) {
//             console.log('Save failed:', e);
//             swal('Error', 'Something went wrong. Please try again.', 'error');
//         }
//     });

// })

// function removeTR(e) {
//     e.parentElement.parentElement.remove()
// }


// // ============ DELETE ADMISSION ============
// function DeleteAdmission(id) {
//     swal({
//         title: 'Are you sure?',
//         text: 'Are you sure you want to delete this admission?',
//         icon: 'warning',
//         buttons: {
//             confirm: { text: 'Yes', value: true, visible: true, className: 'btn btn-primary', closeModal: true },
//             cancel: { text: 'No', value: null, visible: true, className: 'btn btn-default', closeModal: true }
//         }
//     }).then(function (result) {
//         if (result) {
//             $.ajax({
//                 url: "/StudentManagement/DeleteAdmission",
//                 type: "POST",
//                 data: { id: id },
//                 success: function (data) {
//                     if (data > 0) {
//                         swal({ title: 'Deleted', text: 'Admission deleted successfully', icon: 'success' });
//                         loadAdmissionData();
//                     } else {
//                         swal('Error', 'Something went wrong', 'error');
//                     }
//                 },
//                 error: function () {
//                     swal('Error', 'Something went wrong', 'error');
//                 }
//             });
//         }
//     });
// }

// // ============ CLASS CHANGE → AUTO-FETCH FEES ============
// $('#Aclass').change(function () {
//     var classId = $(this).val();
//     // Get active session from DB via hidden field or default to 1
//     var sessionId = $('#ActiveSessionId').val() || 1;
//     if (!classId || classId == -1) {
//         $('#admissionFeeDisplay').html('<span class="text-muted">Select a class to view fees</span>');
//         $('#AdmissionFeeAmount').val('');
//         return;
//     }
//     $.ajax({
//         type: "GET",
//         url: "/StudentManagement/GetClassWiseFees",
//         data: { classId: classId, session: sessionId },
//         dataType: "json",
//         success: function (data) {
//             var parsed = typeof data === 'string' ? JSON.parse(data) : data;
//             if (parsed && parsed.length > 0) {
//                 var totalFees = 0;
//                 var html = '<table class="table table-sm table-bordered mb-0"><thead><tr><th>Fee Type</th><th>Amount (₹)</th></tr></thead><tbody>';
//                 for (var i = 0; i < parsed.length; i++) {
//                     var amt = parseFloat(parsed[i].TotalAmount) || 0;
//                     totalFees += amt;
//                     html += '<tr><td>' + parsed[i].FeeTypeName + '</td><td>' + amt.toFixed(2) + '</td></tr>';
//                 }
//                 html += '<tr class="table-success fw-bold"><td>Total</td><td>' + totalFees.toFixed(2) + '</td></tr>';
//                 html += '</tbody></table>';
//                 $('#admissionFeeDisplay').html(html);
//                 $('#AdmissionFeeAmount').val(totalFees.toFixed(2));
//             } else {
//                 $('#admissionFeeDisplay').html('<span class="text-muted">No fee structure found for this class</span>');
//                 $('#AdmissionFeeAmount').val('');
//             }
//         },
//         error: function () {
//             $('#admissionFeeDisplay').html('<span class="text-danger">Failed to load fees</span>');
//         }
//     });
// });



$(document).ready(function () {
    Pace.stop();

    // Load session from topbar cookie
    var cookieSessionId = getCookie('SelectedSessionId');
    if (cookieSessionId && cookieSessionId !== '0') {
        $('#AdmSession').val(cookieSessionId);
        $('#ActiveSessionId').val(cookieSessionId);
    }

    loadClass();
    loadSession();
    loadICSession();
    // NOTE: loadsection() was removed with the Section Allotment module - calling
    // it here threw ReferenceError and killed the init chain before
    // loadAdmissionData() could render the admission listing.
    loadsectionMulti();
    loadClassMultiple();
    loadAdmissionData();
    $("#selectallM").click(function () {
        if (this.checked) {
            $('.mcheck').each(function () {
                $(".mcheck").prop('checked', true);
            })
        }
        else {
            $('.mcheck').each(function () {
                $(".mcheck").prop('checked', false);
            })
        }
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


    $('#applyFilterAdmBtn').click(function () {
        loadAdmissionData();
        // Close modal
        $('#filterModal').modal('hide');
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
})

$('#AdmSession').change(function () {
    var id = $('#AdmSession').val();
    loadSchoolSessionWiseClassA(id)
})
function loadSchoolSessionWiseClassA(id) {
    return new Promise((resolve, reject) => {

        $.ajax({
            type: "GET",
            url: "/CommonBinder/loadSchoolSessionWiseClass",
            contentType: "application/json",
            datatype: "json",
            data: { id: id },
            success: function (data) {
                var data = JSON.parse(data);
                var s = '<option value="-1">Please Select a Class</option>';
                for (var i = 0; i < data.length; i++) {
                    s += '<option value="' + data[i].classid + '">' + data[i].ClassName + '</option>';
                }
                $("#Aclass").html("");
                $("#Aclass").append(s)
                resolve(data);

            },
            error: function (e) {
                console.log(' fail');
                var s = '<option value="-1">Please Select a Class</option>';

                $("#Aclass").html("");
                $("#Aclass").append(s)
                reject(e);

            }
        });
    });
}
// Returns the Active/Inactive toggle icon HTML for a student row
function admToggleIcon(row) {
    var isAct = (row.IsActive === true || String(row.IsActive) === 'True' || Number(row.IsActive) === 1);
    var id = row.AdmissionID;
    if (isAct) {
        return '<span class="badge bg-success me-1">Active</span>' +
            '<i class="fa fa-toggle-on" style="color:#16A34A;font-size:17px;cursor:pointer;" title="Active - click to make Inactive" onclick="ToggleStudentActive(' + id + ',1)"></i>&nbsp;';
    }
    return '<span class="badge bg-danger me-1">Inactive</span>' +
        '<i class="fa fa-toggle-off" style="color:#dc3545;font-size:17px;cursor:pointer;" title="Inactive - click to make Active" onclick="ToggleStudentActive(' + id + ',0)"></i>&nbsp;';
}

function ToggleStudentActive(admissionId, currentlyActive) {
    // Making a student inactive requires the authority details and a second
    // confirmation by a user from another role. Open the request modal.
    if (currentlyActive === 1 || currentlyActive === true) {
        $('#InactiveAdmissionId').val(admissionId);
        $('#InactiveAuthority').val('');
        $('#InactiveAuthorityDesignation').val('');
        $('#InactiveReason').val('');
        $('#inactiveRequestError').addClass('d-none').text('');
        var modalEl = document.getElementById('inactiveRequestModal');
        if (modalEl && window.bootstrap) {
            bootstrap.Modal.getOrCreateInstance(modalEl).show();
        }
        return;
    }

    // Re-activating is a direct action.
    swal({
        title: 'Are you sure?',
        text: 'Mark this student as ACTIVE (rejoined school)?',
        icon: 'warning',
        buttons: {
            confirm: { text: 'Yes', value: true, visible: true, className: 'btn btn-primary', closeModal: true },
            cancel: { text: 'No', value: null, visible: true, className: 'btn btn-default', closeModal: true }
        }
    }).then(function (result) {
        if (!result) return;
        $.ajax({
            url: "/StudentManagement/SetStudentActiveStatus",
            type: "POST",
            data: { admissionId: admissionId, isActive: 1 },
            success: function (res) {
                if (res && res.success) {
                    swal({ title: 'Updated', text: res.message, icon: 'success' });
                    if (typeof reloadStudentGrid === 'function') reloadStudentGrid();
                    else if (typeof loadAdmissionData === 'function') loadAdmissionData();
                } else {
                    swal('Error', (res && res.message) || 'Something went wrong. Please try again.', 'error');
                }
            },
            error: function () {
                swal('Error', 'Something went wrong. Please try again.', 'error');
            }
        });
    });
}

$(document).on('click', '#btnSubmitInactiveRequest', function () {
    var admissionId = $('#InactiveAdmissionId').val();
    var authority = ($('#InactiveAuthority').val() || '').trim();
    var designation = ($('#InactiveAuthorityDesignation').val() || '').trim();
    var reason = ($('#InactiveReason').val() || '').trim();

    if (!authority) {
        $('#inactiveRequestError').removeClass('d-none').text('Please enter the authority name/designation.');
        return;
    }
    if (!reason) {
        $('#inactiveRequestError').removeClass('d-none').text('Please enter the reason for deactivation.');
        return;
    }

    var $btn = $(this);
    $btn.prop('disabled', true);
    $.ajax({
        url: "/StudentManagement/SetStudentActiveStatus",
        type: "POST",
        data: {
            admissionId: admissionId,
            isActive: 0,
            authorityName: authority,
            authorityDesignation: designation,
            reason: reason
        },
        success: function (res) {
            $btn.prop('disabled', false);
            if (res && res.success) {
                var modalEl = document.getElementById('inactiveRequestModal');
                if (modalEl && window.bootstrap) bootstrap.Modal.getOrCreateInstance(modalEl).hide();
                swal({ title: 'Request submitted', text: res.message, icon: 'success' });
                if (typeof reloadStudentGrid === 'function') reloadStudentGrid();
                else if (typeof loadAdmissionData === 'function') loadAdmissionData();
            } else {
                $('#inactiveRequestError').removeClass('d-none').text((res && res.message) || 'Something went wrong.');
            }
        },
        error: function () {
            $btn.prop('disabled', false);
            $('#inactiveRequestError').removeClass('d-none').text('Something went wrong. Please try again.');
        }
    });
});

// ----- Offline save support: renderer for locally-saved (pending) admissions -----
if (window.OfflineSync) {
    OfflineSync.registerRowRenderer('#AdmissionDetails', function (rec, p) {
        var name = [p.FirstName, p.MiddleName, p.LastName].filter(Boolean).join(' ');
        return {
            cells: [
                '<span class="badge bg-warning text-dark">Pending Sync</span>',
                OfflineSync.escapeHtml(name || 'New Admission'),
                OfflineSync.escapeHtml(p.FatherName || ''),
                OfflineSync.escapeHtml(p.F_ContactNo || p.FatherContact || '')
            ],
            info: 'Admission saved OFFLINE on ' + OfflineSync.formatDate(rec.SavedAt) + ' — will be synced to the server database automatically when internet is restored.'
        };
    });
}

function loadAdmissionData() {
    var selectedIds = $("#ddlDynamicColumns").length > 0 ? $("#ddlDynamicColumns").val() : null;
    var columnIds = (selectedIds && selectedIds.length > 0) ? selectedIds.join(',') : null;
    var admEl = document.getElementById('ddlAdmStatus');
    var admStatus = 1;
    if (admEl) {
        var parsedAdmStatus = parseInt(admEl.value, 10);
        if (!isNaN(parsedAdmStatus)) admStatus = parsedAdmStatus; // 0 (Inactive) must not fall back to 1
    }
    $.ajax({
        type: "GET",
        url: "/StudentManagement/loadAdmissionData",
        data: { selectedColumns: columnIds, admStatus: admStatus },
        datatype: "json",
        success: function (data) {
            var response = data;
            if (typeof response === 'string') response = JSON.parse(response);
            if (typeof response === 'string') response = JSON.parse(response);
            var columns = response.Table;  // dataset1
            var columnsName = response.Table1;
            var data = response.Table2;

            // ----- Destroy old DataTable -----
            if ($.fn.DataTable.isDataTable('#AdmissionDetails')) {
                $('#AdmissionDetails').DataTable().clear().destroy();
            }

            // --- Build Dropdown ---
            var ddl = $("#ddlDynamicColumns");
            ddl.empty();
            if (columns && columns.length > 0) {
                // Populate dropdown dynamically
                $.each(columns, function (i, col) {
                    ddl.append($("<option>", {
                        value: col.ColumnID,
                        text: col.DisplayName
                    }));
                });

                // Preselect all column IDs from dataset1
                var selectedIds = columnsName.map(c => c.ColumnID);
                ddl.val(selectedIds).trigger("change");
            } else {
                // If no columns, show placeholder in dropdown
                ddl.append($("<option>", {
                    value: "",
                    text: "Please select column",
                    disabled: true,
                    selected: true
                }));
            }

            // --- Build Table Header ---
            var header = "";
            header += "<th>Action</th>";

            $.each(columnsName, function (i, col) {
                header += "<th>" + col.DisplayName + "</th>";
            });
            $("#DynamicGridHeaderAdm").html(header);

            // --- Build Table Body ---
            // Filter data by selected session (topbar)
            // SP returns session NAME (e.g. '2018-2020'), so compare against SelectedSessionName cookie
            var filterSessionName = getCookie('SelectedSessionName') || '';
            if (filterSessionName && filterSessionName !== '-1') {
                data = data.filter(function (row) {
                    var rowSession = String(row.Session || '').trim();
                    return rowSession === filterSessionName.trim();
                });
            }

            var body = "";
            $.each(data, function (i, row) {
                var rowClass = (row.IsActive === true || String(row.IsActive) === 'True' || Number(row.IsActive) === 1) ? '' : ' class="inactive-student-row"';
                body += "<tr" + rowClass + ">";

                body += `
    <td>
        <button type="button" class="adm-act-btn adm-act-edit" onclick="loadAdmissionMasterData('${data[i].AdmissionID}')" title="Edit"><i class="fa fa-pencil"></i></button>
        <button type="button" class="adm-act-btn adm-act-view" onclick="AdmDocumentShow('${data[i].AdmissionID}')" title="Show Document"><i class="fa fa-eye"></i></button>
        <button type="button" class="adm-act-btn adm-act-delete" onclick="RequestRecordDelete('Admission', '${data[i].AdmissionID}')" title="Delete (needs reason + admin permission)"><i class="fa fa-trash"></i></button>

           <br/>` + admToggleIcon(data[i]);


                if (data[i].RegistrationID != null && data[i].RegistrationID != 0) {
                    body += `
                        <br/>
                        <button type="button" class="adm-act-btn adm-act-revert" onclick="RevertAdmtoReg('${data[i].AdmissionID}')" data-bs-toggle="modal" data-bs-target="#AddAction" title="Revert to Registration"><i class="fa fa-undo"></i></button>`;
                }


                body += "</td>";
                // action column (static icons)
                $.each(columnsName, function (j, col) {
                    body += "<td>" + (row[col.ColumnName] || '') + "</td>";
                });
                body += "</tr>";
            });
            $("#DynamicGridBodyAdm").html(body);
            $('#AdmissionDetails').DataTable({
                scrollY: "400px",        // 👈 Only table data scrolls
                scrollX: true,
                scrollCollapse: true,    // collapse empty space if few rows
                paging: true,            // keep pagination working
                searching: true,         // (optional)
                info: true,              // show "Showing 1 to 10 of X entries"
                lengthChange: true,      // "Show N entries" dropdown
                fixedHeader: false  // IMPORTANT! Header must not be fixed

            });

            // Show locally-saved offline admissions in the listing (Pending Sync)
            if (window.OfflineSync) OfflineSync.injectPendingRows('#AdmissionDetails', 'StudentAdmission');
        },
        error: function (e) {
            console.error('[AdmissionLoad] AJAX ERROR:', e.status, e.statusText, e.responseText ? e.responseText.substring(0, 300) : '');
        }
    });
}


$('#FilterAdm').click(function () {
    var StudentType = $('#StudentType').val()
    var FSession = getCookie('SelectedSessionId') || '0';
    var FStream = $('#FStream').val()
    var Fclass = $('#Fclass').val()
    var Fsection = $('#Fsection').val()
    var FAdmissionCategory = $('#FAdmissionCategory').val()
    var FStatus = $('#FStatus').val()
    var startDate = $('#startDate').val()
    var endDate = $('#endDate').val()
    var admEl = document.getElementById('ddlAdmStatus');
    var admStatus = 1;
    if (admEl) {
        var parsedAdmStatus = parseInt(admEl.value, 10);
        if (!isNaN(parsedAdmStatus)) admStatus = parsedAdmStatus; // 0 (Inactive) must not fall back to 1
    }
    var selectedIds = $("#ddlDynamicColumns").val();
    var columnIds = (selectedIds && selectedIds.length > 0) ? selectedIds.join(',') : null;
    $.ajax({
            type: "POST",
            data: {
                "StudentType": StudentType, "FSession": FSession, "FStream": FStream, "Fclass": Fclass, "Fsection": Fsection, "FAdmissionCategory": FAdmissionCategory, "FStatus": FStatus, "startDate": startDate, "endDate": endDate, "selectedColumns": columnIds, "admStatus": admStatus
            },
            url: "/StudentManagement/AdmFilter",
            success: function (data) {
                var response = data;
                if (typeof response === 'string') response = JSON.parse(response);
                if (typeof response === 'string') response = JSON.parse(response);
                var columns = response.Table;  // dataset1
                var columnsName = response.Table1;
                var data = response.Table2;

                // ----- Destroy old DataTable -----
                if ($.fn.DataTable.isDataTable('#AdmissionDetails')) {
                    $('#AdmissionDetails').DataTable().clear().destroy();
                }

                // --- Build Dropdown ---
                var ddl = $("#ddlDynamicColumns");
                ddl.empty();
                if (columns && columns.length > 0) {
                    // Populate dropdown dynamically
                    $.each(columns, function (i, col) {
                        ddl.append($("<option>", {
                            value: col.ColumnID,
                            text: col.DisplayName
                        }));
                    });

                    // Preselect all column IDs from dataset1
                    var selectedIds = columnsName.map(c => c.ColumnID);
                    ddl.val(selectedIds).trigger("change");
                }
                else {
                    // If no columns, show placeholder in dropdown
                    ddl.append($("<option>", {
                        value: "",
                        text: "Please select column",
                        disabled: true,
                        selected: true
                    }));
                }

                // --- Build Table Header ---
                var header = "";
                header += "<th>Action</th>";

                $.each(columnsName, function (i, col) {
                    header += "<th>" + col.DisplayName + "</th>";
                });
                $("#DynamicGridHeaderAdm").html(header);

                // Filter data by selected session (topbar)
                // SP returns session NAME (e.g. '2018-2020'), so compare against SelectedSessionName cookie
                var filterSessionName = getCookie('SelectedSessionName') || '';
                if (filterSessionName && filterSessionName !== '-1') {
                    data = data.filter(function (row) {
                        var rowSession = String(row.Session || '').trim();
                        return rowSession === filterSessionName.trim();
                    });
                }

                // --- Build Table Body ---
                var body = "";
                $.each(data, function (i, row) {
                    var rowClass = (row.IsActive === true || String(row.IsActive) === 'True' || Number(row.IsActive) === 1) ? '' : ' class="inactive-student-row"';
                    body += "<tr" + rowClass + ">";

                    body += `
    <td>
        <button type="button" class="adm-act-btn adm-act-edit" onclick="loadAdmissionMasterData('${data[i].AdmissionID}')" title="Edit"><i class="fa fa-pencil"></i></button>
        <button type="button" class="adm-act-btn adm-act-view" onclick="AdmDocumentShow('${data[i].AdmissionID}')" title="Show Document"><i class="fa fa-eye"></i></button>
        <button type="button" class="adm-act-btn adm-act-delete" onclick="RequestRecordDelete('Admission', '${data[i].AdmissionID}')" title="Delete (needs reason + admin permission)"><i class="fa fa-trash"></i></button>

           <br/>` + admToggleIcon(data[i]);



                    if (data[i].RegistrationID != null && data[i].RegistrationID != 0) {
                        body += `
                        <br/>
                        <button type="button" class="adm-act-btn adm-act-revert" onclick="RevertAdmtoReg('${data[i].AdmissionID}')" data-bs-toggle="modal" data-bs-target="#AddAction" title="Revert to Registration"><i class="fa fa-undo"></i></button>`;
                    }


                    body += "</td>";
                    // action column (static icons)
                    $.each(columnsName, function (j, col) {
                        body += "<td>" + (row[col.ColumnName] || '') + "</td>";
                    });
                    body += "</tr>";
                });
                $("#DynamicGridBodyAdm").html(body);
                $('#AdmissionDetails').DataTable({
                    scrollY: "400px",        // 👈 Only table data scrolls
                    scrollX: true,
                    scrollCollapse: true,    // collapse empty space if few rows
                    paging: true,            // keep pagination working
                    searching: true,         // (optional)
                    info: true,              // show "Showing 1 to 10 of X entries"
                    lengthChange: true,      // "Show N entries" dropdown
                    fixedHeader: false  // IMPORTANT! Header must not be fixed

                });
              //  $('#AdmFilterForm')[0].reset();

            },
            error: function (e) {
                console.log(' fail');
            }
        });
})
function AdmDocumentUpload(id) {
    $.ajax({
        type: "GET",
        url: "/StudentManagement/getAdmDocumentUpload",
        contentType: "application/json",
        datatype: "json",
        data: { id: id },
        success: function (data) {
            var data = JSON.parse(data);
            $('#DocStudentID').val(data[0].studentID);
            $('#DocAdmissionID').val(data[0].AdmissionID);

            var tbody = '';
            for (var i = 0; i < data.length; i++) {
                tbody += `<tr>
                    <td>${data[i].DocumentName}</td>
                    <td>${data[i].IsUploaded ? "Yes" : "No"}</td>
                    <td>
                        <input type="file" class="form-control document-file" accept=".jpg,.jpeg,.png,.gif,.pdf" data-docid="${data[i].DocumentID}" onchange="previewFile(this)" data-docname="${data[i].DocumentName}" data-required="${data[i].IsRequired}" />
                         </td>
                    <td class="preview-cell"></td>
                </tr>`;
            }
            $('#AdmDocumentsTable tbody').html(tbody);

        },
        error: function (e) {
            console.log(' fail');
        }
    });
}


function AdmDocumentShow(id) {
    window.location.href = window.location.origin + "/StudentManagement/AdmDocumentShow?Id=" + id;
}

function AdmDocumentDownload(id) {
    $.ajax({
        type: "GET",
        url: "/StudentManagement/AdmDocumentDownload",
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

            $("#AdmDocumentsTable tbody").html(tbody);
        },
        error: function () {
            console.log("Failed to load documents");
        }
    });
}
function SaveDocuments() {

    var formData = new FormData();
    var AdmissionID = $("#DocAdmissionID").val();
    var studentID = $("#DocStudentID").val();

    var isValid = true;

    formData.append("StudentId", studentID);
    formData.append("AdmissionID", AdmissionID);

    $(".document-file").each(function () {
        var documentId = $(this).data("docid");
        var documentName = $(this).data("docname");
        var file = this.files[0];


        if (file) {
            formData.append("Files", file);
            formData.append("DocumentIds", documentId);
            formData.append("DocumentNames", documentName);
        }
    });
    $.ajax({
        url: "/StudentManagement/UploadDocuments",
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


function downloadAllDocuments() {

    var files = [];

    $("#AdmDocumentsTable tbody tr").each(function () {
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

function RevertAdmtoReg(id) {
    ids = id;
    swal({
        title: 'Are you sure?',
        text: 'Are you sure you want to move this Admission back to registration?',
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
                url: "/StudentManagement/RevertAdmtoReg",
                type: "POST",
                data: { "ids": id },
                success: function (data) {
                    if (data > 0) {
                        swal({
                            icon: 'success',

                        });
                        loadAdmissionData()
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

//function loadAdmissionData() {
//    $.ajax({
//        type: "GET",
//        url: "/Enquiry/loadAdmissionData",
//        contentType: "application/json",
//        datatype: "json",
//        success: function (data) {
//            var data = JSON.parse(data);
//            var tr = "";
//            if (data.length > 0) {
//                for (var i = 0; i < data.length; i++) {
//                    tr = tr + "<tr>";
//                    tr = tr + "<td>" + data[i].AdmissionNo + "</td>";
//                    tr = tr + "<td>" + data[i].DateOfAdm + "</td>";
//                    tr = tr + "<td>" + data[i].SessionName + "</td>";
//                    tr = tr + "<td>" + data[i].StudentName + "</td>";
//                    tr = tr + "<td>" + data[i].ClassName + "</td>";
//                    tr = tr + "<td>" + data[i].FatherName + "</td>";
//                    tr = tr + "<td>" + data[i].MotherName + "</td>";
//                    tr = tr + "<td>" + data[i].Stu_Mobile + "</td>";
//                    tr = tr + "<td>" + data[i].F_ContactNo + "</td>";
//                    tr = tr + "<td>" + data[i].M_ContactNo + "</td>";
//                    tr = tr + '<td><i class="fa fa-pencil" onclick="loadAdmissionMasterData(\'' + data[i].ID + '\')" aria-hidden="true" title="Edit"   style="cursor:pointer;"></i>&nbsp;&nbsp;&nbsp;&nbsp;<i data-bs-toggle="modal" data-bs-target="#DownloadAdm" class="fa fa-print" onclick="getAdmData(\'' + data[i].ID + '\')"  style="cursor:pointer;" aria-hidden="true" title="Print Admission Form"></i>&nbsp;&nbsp;&nbsp;&nbsp; <i data-bs-toggle="modal" data-bs-target="" class="fa fa-file" onclick="" style="cursor:pointer;" aria-hidden="true" title="Document Upload"></i></td>';
//                    tr = tr + "</tr>";
//                }
//            }
//            else {
//                tr = tr + "<tr style='text-align: center;'><td colspan='5'>No data found</td ></tr >";
//            }
//            $('#tbData').html(tr);
//            $('#AdmissionDetails').DataTable();
//        },
//        error: function (e) {
//            console.log(' fail');
//        }
//    });
//}

$("input[name$='Type']").click(function () {
    var test = $(this).val();
    if (test == "Manual") {
        $('#SessionTo').attr("disabled", false);
        $('#classTo').attr("disabled", false);
    
    }
    if (test == "Automatic") {
       
        $('#SessionTo').attr("disabled", true);
        /*$('#StreamTo').attr("disabled", true);*/
        $('#classTo').attr("disabled", true);

        $('#MStream').change(function () {
            var id = $('#MStream').val();
            loadMClass(id)
        })
    }

})
$('#MStream').change(function () {
    var id = $('#MStream').val();
    loadMClass(id)
})



$('#MSession').change(function () {
    var nextsession = $("#MSession option:selected").index()
    if ($("#MSession option:selected").index() > 0) {
        nextsession = nextsession + 1
    }

    $('#SessionTo option')[nextsession].selected = true;
    var id = $('#MSession').val();
    sessionWiseStream(id)
})
$('#AdmSession').change(function () {
    var id = $('#AdmSession').val();
    sessionWiseStream(id)
})

$('#Mclass').change(function () {
    var nextsession = $("#Mclass option:selected").index()
    if ($("#Mclass option:selected").index() > 0) {
        nextsession = nextsession + 1
    }

    $('#classTo option')[nextsession].selected = true;

    var id = $('#Mclass').val();
    loadMsection(id) // <-- time in milliseconds
})



function loadClass() {
    $.ajax({
        type: "GET",
        url: "/SetUp/loadClassData",
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);
            var s = '<option value="-1">Please Select a Class</option>';
            for (var i = 0; i < data.length; i++) {
                s += '<option value="' + data[i].classId + '">' + data[i].ClassName + '</option>';
            }
            $("#Aclass").html("");
            $("#Aclass").append(s)
        },
        error: function (e) {
            console.log(' fail');
        }
    });
}



function loadClassMultiple() {
    $.ajax({
        type: "GET",
        url: "/SetUp/loadClassData",
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);
            var s = '<option value="-1"><span>hhdjsahdj<input type="checkbox">Please Select a Class</option></span>';
            for (var i = 0; i < data.length; i++) {
                s += '<option value="' + data[i].classId + '">' + data[i].ClassName + '</option>';
            }
            $("#AclassMulti").html("");
            $("#AclassMulti").append(s)
        },
        error: function (e) {
            console.log(' fail');
        }
    });
}

function loadsectionMulti() {

    $.ajax({
        type: "POST",
        url: "/SetUp/loadsectioData",
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);

            var s = '<option value="-1">Please Select a section</option>';
            for (var i = 0; i < data.length; i++) {
                s += '<option value="' + data[i].SectionID + '">' + data[i].SectionName + '</option>';
            }
            $("#ASectionMulti").html("");
            $("#ASectionMulti").append(s)
        },
        error: function (e) {
            console.log(' fail');
        }
    });
}

$('#Reset').click(function () {
    window.location.reload();
})

$(".rcheck").click(function () {
    checkall();
})
$('#GenerateRollNo').click(function () {
    var table = $("#AdmissionDetailsRoll");

    var rowLength = $("#AdmissionDetailsRoll tr").length;
    var rowNumber = 1;
    if ($('#ARollno').val() != "") {
        var rolllno = $('#ARollno').val();
    }
    var columnNumber = 5;
    for (var i = 1; i < rowLength; i++) {
        table[0].rows[rowNumber].cells[columnNumber].innerHTML = rolllno;
        rowNumber++;
        rolllno++;
    }
})

$("#selectall").click(function () {
    if (this.checked) {
        $('.rcheck').each(function () {
            $(".rcheck").prop('checked', true);
        })
    } else {
        $('.rcheck').each(function () {
            $(".rcheck").prop('checked', false);
        })
    }
});



$('#saveRollNo').click(function () {
    var array = [];
    $(".rcheck").each(function () {
        if ($(this).is(':checked')) {
            array.push($(this).val() + "#~#" + this.parentElement.parentElement.lastChild.innerHTML);
            $('#rollNoval').val(array);
        }
    });
    var RollValue = $('#rollNoval').val();
    $.ajax({
        type: "POST",
        url: "/StudentManagement/saveRollNO",
        data: { RollValue: RollValue },
        datatype: "json",
        success: function (data) {
            if (data > 0) {
                swal("Success", "Roll No assign Successfully", 'success');
                $('#AdmOrder').attr("disabled", false);
                $('#AdmOrder').val(-1)
                $('#AdmSession').attr("disabled", false);
                $('#AdmSession').val(-1)
                $('#Aclass').attr("disabled", false);
                $('#Aclass').val(-1)
                $('#Asection').attr("disabled", false);
                $('#Asection').val(-1)
                $('#ARollno').val("")
                $('#tbData').html('');
                $('#saveRollNo').hide();
                $('#grid').hide();
            }
            else {
                swal("Error", "Something went wrong", 'error');
                $('#AdmOrder').attr("disabled", false);
                $('#AdmOrder').val(-1)
                $('#AdmSession').attr("disabled", false);
                $('#AdmSession').val(-1)
                $('#Aclass').attr("disabled", false);
                $('#Aclass').val(-1)
                $('#ARollno').val("")
                $('#Asection').attr("disabled", false);
                $('#Asection').val(-1)
                $('#tbData').html('');
                $('#saveRollNo').hide();
                $('#grid').hide();
            }
        },
        error: function (e) {
            console.log(' fail');
        }
    });
})
$('#SAclass').change(function () {
    var FSession = $('#Session').val()
    var Stream = $('#Stream').val()
    var Aclass = $('#SAclass').val()
    if (FSession == -1) {
        swal("Error", "Please select Academic session", 'error');
        return false;
    }
    else if (Stream == -1) {
        swal("Error", "Please select Stream", 'error');
        return false;

    }
    else if (Aclass == -1) {
        swal("Error", "Please select class", 'error');
        return false;
    }
    else {
        $.ajax({
            type: "POST",
            data: {
                "FSession": FSession, "Stream": Stream, "Aclass": Aclass
            },
            url: "/StudentManagement/loadSectionData",
            success: function (data) {
                $('#grid1').show()
                var data = JSON.parse(data);
                var tr = "";
                if (data.length > 0) {
                    for (var i = 0; i < data.length; i++) {
                        tr = tr + "<tr>";
                        tr = tr + "<td><input type ='radio' id='secradio' name='abc'  value=" + data[i].SectionId + "></td>";
                        tr = tr + "<td>" + data[i].SectionName + "</td>";
                        tr = tr + "<td>" + data[i].sectioncapacity + "</td>";
                        tr = tr + "</tr>";
                    }
                }
                else {
                    tr = tr + "<tr style='text-align: center;'><td colspan='3'>No data found</td ></tr >";
                }
                $('#tbData').html(tr);
                $('#SectionsDet').DataTable();
               $('#Session').val(FSession)
               $('#Stream').val(Stream)
               $('#SAclass').val(Aclass)
            }
        })
    }
})

$('#gender').change(function () {
    var FSession = $('#Session').val()
    var Stream = $('#Stream').val()
    var Aclass = $('#SAclass').val()
    var gender = $('#gender').val()
    if (FSession == -1) {
        swal("Error", "Please select Academic session", 'error');
    }
    else if (Stream == -1) {
        swal("Error", "Please select Stream", 'error');

    }
    else if (Aclass == -1) {
        swal("Error", "Please select class", 'error');

    }
    else {
        $.ajax({
            type: "POST",
            data: {
                "FSession": FSession, "Stream": Stream, "Aclass": Aclass, "gender": gender
            },
            url: "/StudentManagement/loadSectionDataGenderWise",
            success: function (data) {
                $('#StudentDetals').show()
                var data = JSON.parse(data);
                var tr = "";
                if (data.Table.length > 0) {
                    for (var i = 0; i < data.Table.length; i++) {
                        tr = tr + "<tr>";
                        tr = tr + "<td><input type ='checkbox' class='secCheck'  value=" + data.Table[i].id + "></td>";
                        tr = tr + "<td>" + data.Table[i].AdmissionNo + "</td>";
                        tr = tr + "<td>" + data.Table[i].StudentName + "</td>";
                        tr = tr + "<td>" + data.Table[i].FatherName + "</td>";
                        //tr = tr + "<td>" + data.Table[i].FeeStatus + "</td>";
                        //tr = tr + "<td>" + data.Table[i].documentStatus + "</td>";
                        tr = tr + "</tr>";
                    }
                    $('#girls').text("("+data.Table1[0].girls+")")
                    $('#boys').text("("+data.Table2[0].boys+")")
                    $('#gendercount').show();
                }
                else {
                    tr = tr + "<tr style='text-align: center;'><td colspan='3'>No data found</td ></tr >";
                }
                $('#tbdataG').html(tr);
                $('#stuDet').DataTable();
                $('#saveSectionAllot').show();
                $('#Session').val(FSession)
                $('#Stream').val(Stream)
                $('#SAclass').val(Aclass)
            }
        })
    }
})
$("#GeneratSectionDetail").click(function () {
    var AdmSession = $('#AdmSession').val()
    var Aclass = $('#Aclass').val()
    var Asection = $('#section').val()
    if (AdmSession == -1) {
        swal("Error", "Please select academic session", 'error');
    }
    else if (Aclass == -1) {
        swal("Error", "Please select class", 'error');

    }
    else {
        $.ajax({
            type: "POST",
            data: {
                "AdmSession": AdmSession, "Aclass": Aclass, "Asection": Asection
            },
            url: "/StudentManagement/loadbulksection",
            success: function (data) {
                $('#grid').show()
                var data = JSON.parse(data);
                var tr = "";
                if (data.length > 0) {
                    for (var i = 0; i < data.length; i++) {
                        tr = tr + "<tr>";
                        tr = tr + "<td><input type ='checkbox' class='bcheck' value=" + data[i].ID + "></td>";
                        tr = tr + "<td>" + data[i].AdmissionNo + "</td>";
                        tr = tr + "<td>" + data[i].StudentName + "</td>";
                        tr = tr + "<td>" + data[i].F_ContactNo + "</td>";
                        tr = tr + "<td>" + data[i].F_Email + "</td>";
                        tr = tr + "<td>" + data[i].RollNo + "</td>";
                        tr = tr + "</tr>";
                    }
                }
                else {
                    tr = tr + "<tr style='text-align: center;'><td colspan='5'>No data found</td ></tr >";
                }
                $('#tbData').html(tr);
             
            }
        })
        loadsectionB();
    }
});

$("#selectall").click(function () {
    if (this.checked) {
        $('.secCheck').each(function () {
            $(".secCheck").prop('checked', true);
        })
    } else {
        $('.secCheck').each(function () {
            $(".secCheck").prop('checked', false);
        })
    }

});

$('.secCheck').change(function () {
    checkuserscheck();
})

$('#saveSectionAllot').click(function () {
    var array = [];
    $(".secCheck").each(function () {
        if ($(this).is(':checked')) {
            array.push($(this).val());
            $('#admId').val(array);
        }
    });
    var AdmissionNo = $('#admId').val();
    var sectionId = $('input[name="abc"]:checked').val();
    $.ajax({
        type: "POST",
        url: "/StudentManagement/saveStudentData",
        data: { SectionId: sectionId, StudentIds: AdmissionNo },
        success: function (data) {
            if (data == 1) {
                swal("Success", "Section change Successfully", 'success');
                $('#Session').val(-1);
                $('#Stream').val(-1);
                $('#SAclass').val(-1);
                $('#gender').val(-1);
                $('#StudentDetals').hide();
                $('#grid1').hide();
                $('#saveSectionAllot').hide();
                $('#gendercount').hide();
            }
            else {
                swal("Error", "Please select academic session", 'error');

            }
        },
         error: function (e) {
            console.log(' fail');
        }
    });

})
$('.mcheck').change(function () {
    checkAdmidcheck();
})

function loadAdmissionMasterData(id) {
    $.ajax({
        type: "GET",
        url: "/Enquiry/loadAdmissionMasterData",
        contentType: "application/json",
        datatype: "json",
        data: { id: id },
        success: function (data) {
            var data = JSON.parse(data);

            // 1. Load ALL classes from Class & Section Master
            $.ajax({
                type: 'GET', url: '/CommonBinder/loadSchoolWiseClassData', dataType: 'json',
                success: function (clsData) {
                    var parsedCls = typeof clsData === 'string' ? JSON.parse(clsData) : clsData;
                    var s = '<option value="-1">Please Select a Class</option>';
                    for (var i = 0; i < parsedCls.length; i++) {
                        s += '<option value="' + parsedCls[i].classId + '">' + parsedCls[i].ClassName + '</option>';
                    }
                    $('#Aclass').html(s);
                    $('#Aclass').val(String(data.Table[0].Class));

                    // 2. Load sections for this class, then set section value
                    var editClassId = data.Table[0].Class;
                    var editSectionVal = data.Table[0].Section;
                    if (editClassId && editClassId != '-1') {
                        $.ajax({
                            type: 'GET', url: '/CommonBinder/loadClassWiseSection', dataType: 'json',
                            data: { classId: editClassId, sessionID: $('#AdmSession').val() || 1 },
                            success: function (secData) {
                                var parsedSec = typeof secData === 'string' ? JSON.parse(secData) : secData;
                                var s2 = '<option value="-1">Please Select a Section</option>';
                                for (var i = 0; i < parsedSec.length; i++) {
                                    s2 += '<option value="' + parsedSec[i].SectionID + '">' + parsedSec[i].SectionName + '</option>';
                                }
                                $('#Asection').html(s2);
                                if (editSectionVal && editSectionVal != '-1' && editSectionVal != '' && editSectionVal != '0') {
                                    $('#Asection').val(String(editSectionVal));
                                }
                            },
                            error: function () {
                                $('#Asection').html('<option value="-1">Please Select a Section</option>');
                            }
                        });
                    }
                },
                error: function () {
                    $('#Aclass').html('<option value="-1">Please Select a Class</option>');
                }
            });

            // 3. Set all other form fields
            $('#form1').show();
            $('#grid').hide();
            $('#addSchool').hide();
            $('#admToolbarRow').hide();
            $('#btnSave').text("Update");
            $('#ExcelAdmission').hide();
            $('#AdmissionSheet').hide();
            $('#ExcelDownloadAdm').hide();
            $('#CSVDownloadAdm').hide();
            $('#PDFDownloadAdm').hide();

            $('#AdmissionID').val(data.Table[0].ID);
            $('#Fname').val(data.Table[0].FirstName);
            $('#Mname').val(data.Table[0].MiddleName);
            $('#Lname').val(data.Table[0].LastName);
            $('#SDOB').val(data.Table[0].DOB);
            $('#Gender').val(data.Table[0].Gender);
            $('#SMNo').val(data.Table[0].Stu_Mobile);
            $('#SEmail').val(data.Table[0].Stu_Email);
            $('#SReligion').val(data.Table[0].Religion);
            $('#Saadhar').val(data.Table[0].AadharNo);
            $('#SPan').val(data.Table[0].PanNo);
            $('#ApaarId').val('');
            $.ajax({
                url: '/StudentManagement/GetStudentApaarId',
                type: 'GET',
                data: { admissionId: id },
                dataType: 'json',
                success: function (res) {
                    $('#ApaarId').val(res && res.apaarId ? res.apaarId : '');
                }
            });
            $('#SCategory').val(data.Table[0].Category);
            $('#SubCategory').val(data.Table[0].SubCategory);
            $('#Adate').val(data.Table[0].AddmissionDate);
            $('#joiningDate').val(data.Table[0].JoiningDate);
            $('#ARollno').val(data.Table[0].RollNo);
            $('#House').val(data.Table[0].House);
            $('#ASubject').val(data.Table[0].SelectedSubject);
            $('#AStream').val(data.Table[0].Stream);
            $('#RegSession').val(data.Table[0].Session);
            $('#AdmissionCategory').val(data.Table[0].AdmCategory);
            $('#Transport').val(data.Table[0].TransportFacility);

            var a = (data.Table[0].TransportFacility);
                    if (a == true || a == 1) {
                        $("#TransportYes").prop('checked', true);
                    }
                    else {
                        $("#TransportNo").prop('checked', true);
                    }

                    /*------Sub Category----*/
                    $('#FTitle').val(data.Table[0].FatherTitle);
                    $('#Fathername').val(data.Table[0].FatherName);
                    $('#fQualification').val(data.Table[0].F_Qualification);
                    $('#fOccupation').val(data.Table[0].F_Occupation);
                    $('#F_ContactNo').val(data.Table[0].F_ContactNo);
                    $('#F_AltContactNo').val(data.Table[0].F_AltContactNo || '');
                    $('#F_Email').val(data.Table[0].F_Email);
                    $('#MTitle').val(data.Table[0].MotherTitle);
                    $('#MotherName').val(data.Table[0].MotherName);
                    $('#mQualification').val(data.Table[0].M_Qualification);
                    $('#mOccupation').val(data.Table[0].M_Occupation);
                    $('#M_ContactNo').val(data.Table[0].M_ContactNo);
                    $('#M_AltContactNo').val(data.Table[0].M_AltContactNo || '');
                    $('#M_Email').val(data.Table[0].M_Email);

                    $('#GTitle').val(data.Table[0].GurTitle);
                    $('#GName').val(data.Table[0].GName);
                    $('#GQualification').val(data.Table[0].G_Qualification);
                    $('#GOccupation').val(data.Table[0].G_Occupation);
                    $('#GMNo').val(data.Table[0].Gur_Mobile);
                    $('#GAltMNo').val(data.Table[0].Gur_AltMobile || '');
                    $('#GEmail').val(data.Table[0].Gur_Email);
                    /*---------------------------*/
                    //$('#ACNumber').val(data.Table[0].AccountNo);
                    //$('#ACName').val(data.Table[0].AccountName);
                    //$('#IFSCode').val(data.Table[0].IFSC_Code);

                    var tr = "";
                    if (data.Table1.length > 0) {
                        $('#showRegLastSchool').show();
                        for (var i = 0; i < data.Table1.length; i++) {
                            tr = tr + "<tr>";
                            tr = tr + "<td>" + data.Table1[i].LSchoolName + "</td>";
                            tr = tr + "<td>" + data.Table1[i].LAddress + "</td>";
                            tr = tr + "<td>" + data.Table1[i].LastClassName + "</td>";
                            tr = tr + "<td>" + data.Table1[i].Year + "</td>";
                            tr = tr + "<td>" + data.Table1[i].MaxMark + "</td>";
                            tr = tr + "<td>" + data.Table1[i].PassMark + "</td>";
                            tr = tr + "<td>" + data.Table1[i].Percentage + "</td>";
                            tr = tr + "<td>" + data.Table1[i].BoardName + "</td>";
                            tr = tr + '<td><i class="fa fa-trash"  aria-hidden="true" title="Delete" onclick="removeTR(this)"  style="cursor:pointer;"></i></td>';
                            tr = tr + "</tr>";
                        }
                        $('#tbRegLastSchooldata').html(tr);
                        $('#RegLastSchoolData').DataTable();
                    }
                    else {
                        $('#showRegLastSchool').hide();
                    }




                    var tr = "";
                    if (data.Table2.length > 0) {
                        $('#showRegSibling').show();
                        for (var i = 0; i < data.Table2.length; i++) {
                            tr = tr + "<tr>";
                            tr = tr + "<td>" + data.Table2[i].SiblingName + "</td>";
                            tr = tr + "<td>" + data.Table2[i].SClassName + "</td>";
                            tr = tr + "<td>" + data.Table2[i].SRelationName + "</td>";
                            tr = tr + '<td><i class="fa fa-trash"  aria-hidden="true" title="Delete" onclick="removeTR(this)"  style="cursor:pointer;"></i></td>';
                            tr = tr + "</tr>";
                        }
                        $('#tbRegsibdata').html(tr);
                        $('#RegSiblingData').DataTable();
                    }
                    else {
                        $('#showRegSibling').hide();
                    }




                    //$('#LSchoolName').val(data[0].SchoolName);
                    //$('#LAddress').val(data[0].SchoolAddress);
                    //$('#Lclass').val(data[0].LastClass);
                    //$('#LYear').val(data[0].Year);
                    //$('#MMarks').val(data[0].MaxMark);
                    //$('#PMarks').val(data[0].PassMark);
                    //$('#Percentage').val(data[0].Percentage);
                    //$('#Board').val(data[0].Board);
                    //$('#SName').val(data[0].SiblingName);
                    //$('#Sclass').val(data[0].SiblingClass);
                    //$('#SRelation').val(data[0].Relation);

                    /*------------Document----------------*/

                    //$('#showbirthimage').attr('src', data[0].BirthCertificate);
                    //$('#birthimagea').attr('href', data[0].BirthCertificate);
                    //$("#BirthCertificate").val(data[0].BirthCertificate);
                    //if (data[0].BirthCertificate == 'NULL' || data[0].BirthCertificate == '') {
                    //    $("#showbirth").hide();
                    //}
                    //else {
                    //    $("#showbirth").show();
                    //}

                    //$('#showcastimage').attr('src', data[0].CastCertificate);
                    //$('#castimagea').attr('href', data[0].CastCertificate);
                    //$("#CastCertificate").val(data[0].CastCertificate);
                    //if (data[0].CastCertificate == 'NULL' || data[0].CastCertificate == '') {
                    //    $("#showcast").hide();
                    //}
                    //else {
                    //    $("#showcast").show();
                    //}

                    //$('#showTCimage').attr('src', data[0].TC);
                    //$('#TCimagea').attr('href', data[0].TC);
                    //$("#TC").val(data[0].TC);
                    //if (data[0].TC == 'NULL' || data[0].TC == '') {
                    //    $("#showTC").hide();

                    //}
                    //else {
                    //    $("#showTC").show();
                    //}

                    //$('#showMarksheetimage').attr('src', data[0].MarkSheet);
                    //$('#Marksheetimagea').attr('href', data[0].MarkSheet);
                    //$("#MarkSheet").val(data[0].MarkSheeta);
                    //if (data[0].MarkSheet == 'NULL' || data[0].MarkSheet == '') {
                    //    $("#showMarksheet").hide();

                    //}
                    //else {
                    //    $("#showMarksheet").show();
                    //}

                    //$('#showRFormimage').attr('src', data[0].Reg_Form);
                    //$('#RFormimagea').attr('href', data[0].Reg_Form);
                    //$("#RegistrationForm").val(data[0].Reg_Form);
                    //if (data[0].Reg_Form == 'NULL' || data[0].Reg_Form == '') {
                    //    $("#showRForm").hide();

                    //}
                    //else {
                    //    $("#showRForm").show();
                    //}
                    //$("#showSPhoto").show();
                    //$('#showSPhotoimage').attr('src', data[0].Stu_Photo);
                    //$('#SPhotoimagea').attr('href', data[0].Stu_Photo);
                    //$("#StuPhoto").val(data[0].Stu_Photo);
                    //if (data[0].Stu_Photo == 'NULL' || data[0].Stu_Photo == '') {
                    //    $("#showSPhoto").hide();

                    //}
                    //else {
                    //    $("#showSPhoto").show();
                    //}
                    //$("#showGPhoto").show();
                    //$('#showGPhotoimage').attr('src', data[0].Gur_Photo);
                    //$('#GPhotoimagea').attr('href', data[0].Gur_Photo);
                    //$("#GurPhoto").val(data[0].Gur_Photo);
                    //if (data[0].Gur_Photo == 'NULL' || data[0].Gur_Photo == '') {
                    //    $("#showGPhoto").hide();

                    //}
                    //else {
                    //    $("#showGPhoto").show();
                    //}

                    //$('#showICCertificateimage').attr('src', data[0].IncomeCertificate);
                    //$('#ICCertificateimagea').attr('href', data[0].IncomeCertificate);
                    //$("#IncomeCertificate").val(data[0].IncomeCertificate);
                    //if (data[0].IncomeCertificate == 'NULL' || data[0].IncomeCertificate == '') {
                    //    $("#showICCertificate").hide();

                    //}
                    //else {
                    //    $("#showICCertificate").show();
                    //}

                    //$('#showDCertificateimage').attr('src', data[0].DomicileCertificate);
                    //$('#DCertificateimagea').attr('href', data[0].DomicileCertificate);
                    //$("#DomicileCertificate").val(data[0].DomicileCertificate);
                    //if (data[0].DomicileCertificate == 'NULL' || data[0].DomicileCertificate == '') {
                    //    $("#showDCertificate").hide();

                    //}
                    //else {
                    //    $("#showDCertificate").show();
                    //}

                    /*-----------------------*/
                    $('#PAddress').val(data.Table[0].Per_Address,);
                    $('#ddlCountry').val(data.Table[0].Per_Country);
                    $('#ddlState').val(data.Table[0].Per_State);
                    $('#ddlCity').val(data.Table[0].Per_City);
                    $('#PPost').val(data.Table[0].Per_Post);
                    $('#PThana').val(data.Table[0].Per_Thana);
                    $('#PTahsil').val(data.Table[0].Per_Tahsil);
                    $('#PPinCode').val(data.Table[0].Per_PinCode);
                    $('#CAddress').val(data.Table[0].Cor_Address);
                    $('#ddlCountry1').val(data.Table[0].Cor_Country);
                    $('#ddlState1').val(data.Table[0].Cor_State);
                    $('#ddlCity1').val(data.Table[0].Cor_City);
                    $('#CPost').val(data.Table[0].Cor_Post);
                    $('#CThana').val(data.Table[0].Cor_Thana);
                    $('#CTahsil').val(data.Table[0].Cor_Tahsil);
                    $('#CPinCode').val(data.Table[0].Cor_Pincode);

                    var a = (data.Table[0].RTE_Student);
                    if (a == true || a === 1 || a === '1' || a === 'true') {
                        $("#RTEStudentCheck").prop('checked', true);
                        $("#RTEStudentHidden").val('1');
                        $("#ShowRTEDetails").removeClass('d-none');
                        $('#RTEBaseOn').val(data.Table[0].RTE_Student_Base);
                        $('#RCertificate').val(data.Table[0].RTE_CertificateNO);
                    }
                    else {
                        $("#RTEStudentCheck").prop('checked', false);
                        $("#RTEStudentHidden").val('0');
                        $("#ShowRTEDetails").addClass('d-none');
                        $('#RTEBaseOn').val("");
                        $('#RCertificate').val("");
                    }
        },
        error: function (e) {
            console.log(' fail');
        }
    });
}

$('#DownloadAdmPDFform').click(function () {
    var report = $('#DownloadAdmPDFform').val()

    var url = window.location.origin + "/Enquiry/DownloadAdmPDFform?report=" + report
    var windowName = "popUp";//$(this).attr("name");
    var windowSize = ["10", "500"]

    window.open(url, windowName, windowSize);

    event.preventDefault();
});
$('#DownloadadmPDF').click(function () {
    var ID = $('#AdmId').val()

    var report = $('#DownloadadmPDF').val()

    var url = window.location.origin + "/Enquiry/AdmissionDownload?Id=" + ID + "&report=" + report
    var windowName = "popUp";//$(this).attr("name");
    var windowSize = ["10", "500"]

    window.open(url, windowName, windowSize);

    event.preventDefault();
});

function getAdmData(id) {
    $('#AdmId').val(id);
    //   $.ajax({
    //       type: "GET",
    //       url: "/Enquiry/getAdmData",
    //       contentType: "application/json",
    //       datatype: "json",
    //       data: { id: id },
    //       success: function (data) {
    //           var data = JSON.parse(data);
    //           $('#AdmId').val(data[0].ID);
    //       },
    //       error: function (e) {
    //           console.log(' fail');
    //       }
    //   });
}


$("#CSVDownloadAdm").on("click", function () {
    downloadTableAsCSV("AdmissionDetails", "AdmissionData.csv");
});

// ExcelDownloadAdm now opens modal (data-bs-toggle handles it)


$("#ExcelDownloadAdmGrid").on("click", function () {
    downloadTableAsExcel("AdmissionDetails", "AdmissionData.xlsx");
});

$("#PDFDownloadAdm").on("click", function () {
    downloadTableAsPDF("AdmissionDetails", "AdmissionData.pdf");
});

$("#PrintAdmGrid").on("click", function () {
    printTable("AdmissionDetails");
});


$('#MFilter').click(function () {
    var MSession = $('#MSession').val()
    var MStream = $('#MStream').val()
    var Mclass = $('#Mclass').val()
    var Msection = $('#Msection').val()
    if (MSession == -1) {
        swal("Error", "Please select academic session", 'error');

    }
    else {
        $.ajax({
            type: "POST",
            data: {
                "MSession": MSession, "MStream": MStream, "Mclass": Mclass, "Msection": Msection
            },
            url: "/StudentManagement/FilterManualPromotion",
            success: function (data) {
                var data = JSON.parse(data);
                var tr = "";
                if (data.length > 0) {
                    for (var i = 0; i < data.length; i++) {
                        tr = tr + "<tr>";
                        tr = tr + "<td><input type ='checkbox' class='mcheck' value=" + data[i].ID + "></td>";
                        tr = tr + "<td>" + data[i].AdmissionNo + "</td>";
                        tr = tr + "<td>" + data[i].StudentName + "</td>";
                        tr = tr + "<td>" + data[i].ClassName + "</td>";
                        tr = tr + "<td>" + data[i].SectionName + "</td>";
                        tr = tr + "</tr>";
                    }
                }
                else {
                    tr = tr + "<tr style='text-align: center;'><td colspan='5'>No data found</td ></tr >";
                }
                $('#ManualPromoteData').html(tr);
                $('#ManualPromote').DataTable();
            },
            error: function (e) {
                console.log(' fail');
            }
        })
    }

})



function loadICSession() {
    $.ajax({
        type: "GET",
        url: "/SetUp/loadsession",
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);
            var s = '<option value="-1">Please Select Session</option>';
            for (var i = 0; i < data.length; i++) {
                s += '<option value="' + data[i].SessionID + '">' + data[i].SessionName + '</option>';
            }
            $("#AcademicSession").html("");
            $("#AcademicSession").append(s)
        },
        error: function (e) {
            console.log(' fail');
        }
    });
}

function loadICClass() {
    $.ajax({
        type: "GET",
        url: "/SetUp/loadClassData",
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);
            var s = '<option value="-1">Please Select a Class</option>';
            for (var i = 0; i < data.length; i++) {
                s += '<option value="' + data[i].classId + '">' + data[i].ClassName + '</option>';
            }
            $("#Class").html("");
            $("#Class").append(s)
        },
        error: function (e) {
            console.log(' fail');
        }
    });
}

function loadICsection() {

    $.ajax({
        type: "POST",
        url: "/SetUp/loadsectioData",
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);

            var s = '<option value="-1">Please Select a section</option>';
            for (var i = 0; i < data.length; i++) {
                s += '<option value="' + data[i].SectionID + '">' + data[i].SectionName + '</option>';
            }
            $("#Section").html("");
            $("#Section").append(s)

        },
        error: function (e) {
            console.log(' fail');
        }
    });
}


$('#Transfer').click(function () {
    var array = [];
    $(".mcheck").each(function () {
        if ($(this).is(':checked')) {
            array.push($(this).val());
            $('#admId').val(array);
        }
    });
    var admID = $('#admId').val()
    var Status = $('#Status').val()
    var SessionTo = $('#SessionTo').val()
    var StreamTo = $('#StreamTo').val()
    var classTo = $('#classTo').val()
    if (Status == '') {
        swal("Error", "Please select Status", 'error');

    }
    else {
        $.ajax({
            type: "POST",
            data: {
                "admID": admID,"Status": Status, "SessionTo": SessionTo, "StreamTo": StreamTo, "classTo": classTo
            },
            url: "/StudentManagement/StudentPromote",
            success: function (data) {
                if (data > 0) {
                    swal("Success", "Data Inserted Successfully", 'success');
                    loadPromoteGrid()
                }
               
            },
            error: function (e) {
                console.log(' fail');
            }
        })
    }

})

$('#Fsection').change(function () {
    var classID = $('#Fclass').val();
    var sessionID = $('#FSession').val();
    var sectionID = $('#Fsection').val();
    loadStudentDropList(classID, sessionID, sectionID);
});




$('#FilterTc').click(function () {
    var FSession = $('#FSession').val()
    var Fsection = $('#Fsection').val()
    var Fclass = $('#Fclass').val()
    var TCStatus = $('#TCStatus').val()
    var RequestBy = $('#RequestBy').val()
    var Reason = $('#Reason').val()
    var RequestType = $('#RequestType').val()
    if (FSession == -1) {
        swal("Error", "Please select academic session", 'error');
    }
    else {
        $.ajax({
            type: "POST",
            data: {
                "FSession": FSession, "Fclass": Fclass, "Fsection": Fsection, "TCStatus": TCStatus, "RequestBy": RequestBy, "Reason": Reason, "RequestType": RequestType
            },
            url: "/StudentManagement/TCRequestFilter",
            success: function (data) {
                var data = JSON.parse(data);
                var tr = "";
                if (data.length > 0) {
                    for (var i = 0; i < data.length; i++) {
                        tr = tr + "<tr>";
                        tr = tr + "<td>" + data[i].SessionName + "</td>";
                        tr = tr + "<td>" + data[i].StudentName + "</td>";
                        tr = tr + "<td>" + data[i].ClassName + "</td>";
                        tr = tr + "<td>" + data[i].SectionName + "</td>";
                        tr = tr + "<td>" + data[i].FatherName + "</td>";
                        tr = tr + "<td>" + data[i].RequestBy + "</td>";
                        tr = tr + "<td>" + data[i].Reason + "</td>";
                        tr = tr + "<td>" + data[i].Status + "</td>";
                        tr = tr + "<td>" + data[i].TcRequest + "</td>";
                        tr = tr + '<td><i class="fa fa-check-square" onclick="TCApproval(\'' + data[i].ID + '\')" aria-hidden="true" title="Edit"   style="cursor:pointer;"></i>&nbsp;&nbsp;&nbsp;&nbsp;<i data-bs-toggle="modal" data-bs-target="#DownloadTCModal" class="fa fa-print" onclick="getTCData(\'' + data[i].ID + '\')"  style="cursor:pointer;" aria-hidden="true" title="Print TC Form"></i></td>';
                        tr = tr + "</tr>";
                    }
                }
                else {
                    tr = tr + "<tr style='text-align: center;'><td colspan='5'>No data found</td ></tr >";
                }
                $('#tbData').html(tr);
                $('#TcDetails').DataTable();
            }
        })
    }

})

$('#DownloadTCPDF').click(function () {
    var ID = $('#TCID').val()

    var report = $('#DownloadTCPDF').val()

    var url = window.location.origin + "/StudentManagement/TCRequestdownload?Id=" + ID + "&report=" + report
    var windowName = "popUp";//$(this).attr("name");
    var windowSize = ["10", "500"]

    window.open(url, windowName, windowSize);

    event.preventDefault();
});

$('#btnApprove').click(function () {
    var TCID = $('#TCID').val()
    var Remarks = $('#Remarks').val()
    var btnvalue = $('#btnApprove').val()
        $.ajax({
            type: "POST",
            data: {
                "TCID": TCID, "Remarks": Remarks, "Status": btnvalue
            },
            url: "/StudentManagement/TCApprovalStatus",
            success: function (data) {
                var data = JSON.parse(data);
                if (data > 0) {
                    swal("Success", "Status change Successfully", 'success');
                    window.location.href = window.location.origin + "/StudentManagement/TCWithdrawalRequest";
                    
                }
                else {
                    swal("error", "Something went wrong", 'error');
                }
            }
        })


})
$('#btnReject').click(function () {
    var TCID = $('#TCID').val()
    var Remarks = $('#Remarks').val()
    var btnvalue = $('#btnReject').val()
    $.ajax({
        type: "POST",
        data: {
            "TCID": TCID, "Remarks": Remarks, "Status": btnvalue
        },
        url: "/StudentManagement/TCApprovalStatus",
        success: function (data) {
            var data = JSON.parse(data);
            if (data > 0) {
                swal("Success", "Status change Successfully", 'success');
                window.location.href = window.location.origin + "/StudentManagement/TCWithdrawalRequest";
                
            }
            else {
                swal("error", "Something went wrong", 'error');
            }
        }
    })


})


$('#saveRegSibling').click(function () {

    $("#showRegSibling").show();

    var SNameVal = $('#SName').val();
    if (SNameVal == -1) {
        swal('Error', 'Please select a sibling student', 'error');
        return;
    }
    var SName = $('#SName option:selected').data('name') || $('#SName option:selected').text();

    if ($('#Sclass').val() == -1) {
        var Sclass = ''
    }
    else {
        var Sclass = $('select#Sclass option:selected').text()
    }
    if ($('#Ssection').val() == -1) {
        var Ssection = ''
    }
    else {
        var Ssection = $('select#Ssection option:selected').text()
    }


    var SDiscount = $('#SDiscount').val() || '0';

    var tr = "";
    tr = tr + "<tr><td>" + SName + "</td>";
    tr = tr + "<td>" + Sclass + "</td>";
    tr = tr + "<td>" + Ssection + "</td>";
    tr = tr + "<td>₹" + SDiscount + "</td>";

    tr = tr + '<td><i class="fa fa-trash"  aria-hidden="true" title="Delete" onclick="removeTR(this)"  style="cursor:pointer;"></i></td></tr>';

    tr = tr + "</tr>";

    $('#tbRegsibdata').append(tr);
    $('#SName').val(-1)
    $('#SDiscount').val(0)
    $('#siblingInfo').text('');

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


$("#btnSave").click(function (e) {
    e.preventDefault();
    e.stopPropagation();
    $("#ddlCountry").removeAttr("disabled");
    $("#ddlState").removeAttr("disabled");
    $("#ddlCity").removeAttr("disabled");

    // Validate file uploads (max 3MB, only png/jpg/jpeg/pdf)
    if (!validateAdmissionFiles()) return;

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

            var disc = table1[0].rows[rowNumber1].cells[3].innerHTML.replace('₹', '').trim();
            var row = table1[0].rows[rowNumber1].cells[0].innerHTML + '##' + table1[0].rows[rowNumber1].cells[1].innerHTML + '##' + table1[0].rows[rowNumber1].cells[2].innerHTML + '##' + disc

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




    // Validate with Parsley first
    var $form = $('#enqForm');
    if ($form.parsley) {
        $form.parsley().validate();
        if (!$form.parsley().isValid()) {
            return; // Stop if validation fails
        }
    }

    // Use AJAX submit so we can show listing after save
    var form = document.getElementById('enqForm');
    var formData = new FormData(form);
    // Ensure RTE value is always sent (checkbox + hidden field sync)
    formData.delete('RTEStudent');
    formData.append('RTEStudent', $('#RTEStudentCheck').is(':checked') ? 'true' : 'false');

    $.ajax({
        url: '/StudentManagement/SaveAdmissionAjax',
        type: 'POST',
        data: formData,
        processData: false,
        contentType: false,
        success: function (response) {
            if (response.result > 0) {
                swal({ title: 'Success!', text: response.message || 'Admission saved successfully', icon: 'success' });
                // Show listing, hide form
                $('#form1').hide();
                $('#grid').show();
                $('#admToolbarRow').show();
                $('#addSchool').show();
                // Reload admission data
                loadAdmissionData();
                // Reset form
                form.reset();
            } else {
                swal('Error', response.message || 'Something went wrong', 'error');
            }
        },
        error: function (e) {
            console.log('Save failed:', e);
            swal('Error', 'Something went wrong. Please try again.', 'error');
        }
    });

})

function removeTR(e) {
    e.parentElement.parentElement.remove()
}


// ============ DELETE ADMISSION ============
function DeleteAdmission(id) {
    swal({
        title: 'Are you sure?',
        text: 'Are you sure you want to delete this admission?',
        icon: 'warning',
        buttons: {
            confirm: { text: 'Yes', value: true, visible: true, className: 'btn btn-primary', closeModal: true },
            cancel: { text: 'No', value: null, visible: true, className: 'btn btn-default', closeModal: true }
        }
    }).then(function (result) {
        if (result) {
            $.ajax({
                url: "/StudentManagement/DeleteAdmission",
                type: "POST",
                data: { id: id },
                success: function (data) {
                    if (data > 0) {
                        swal({ title: 'Deleted', text: 'Admission deleted successfully', icon: 'success' });
                        loadAdmissionData();
                    } else {
                        swal('Error', 'Something went wrong', 'error');
                    }
                },
                error: function () {
                    swal('Error', 'Something went wrong', 'error');
                }
            });
        }
    });
}

// ============ CLASS CHANGE → AUTO-FETCH FEES ============
$('#Aclass').change(function () {
    var classId = $(this).val();
    // Get active session from DB via hidden field or default to 1
    var sessionId = $('#ActiveSessionId').val() || 1;
    if (!classId || classId == -1) {
        $('#admissionFeeDisplay').html('<span class="text-muted">Select a class to view fees</span>');
        $('#AdmissionFeeAmount').val('');
        return;
    }
    $.ajax({
        type: "GET",
        url: "/StudentManagement/GetClassWiseFees",
        data: { classId: classId, session: sessionId },
        dataType: "json",
        success: function (data) {
            var parsed = typeof data === 'string' ? JSON.parse(data) : data;
            if (parsed && parsed.length > 0) {
                var totalFees = 0;
                var html = '<table class="table table-sm table-bordered mb-0"><thead><tr><th>Fee Type</th><th>Amount (₹)</th></tr></thead><tbody>';
                for (var i = 0; i < parsed.length; i++) {
                    var amt = parseFloat(parsed[i].TotalAmount) || 0;
                    totalFees += amt;
                    html += '<tr><td>' + parsed[i].FeeTypeName + '</td><td>' + amt.toFixed(2) + '</td></tr>';
                }
                html += '<tr class="table-success fw-bold"><td>Total</td><td>' + totalFees.toFixed(2) + '</td></tr>';
                html += '</tbody></table>';
                $('#admissionFeeDisplay').html(html);
                $('#AdmissionFeeAmount').val(totalFees.toFixed(2));
            } else {
                $('#admissionFeeDisplay').html('<span class="text-muted">No fee structure found for this class</span>');
                $('#AdmissionFeeAmount').val('');
            }
        },
        error: function () {
            $('#admissionFeeDisplay').html('<span class="text-danger">Failed to load fees</span>');
        }
    });
});



