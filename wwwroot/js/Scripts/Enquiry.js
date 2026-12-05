
// Some pages that reuse this file (Enquiry form, Follow-up form) do not load
// loader.js / Common.js. Calling showLoader()/getCookie() at parse time used to
// throw a ReferenceError and abort the rest of this script, so the grid never
// loaded. Provide safe fallbacks before anything else runs.
if (typeof window.showLoader !== 'function') { window.showLoader = function () { }; }
if (typeof window.hideLoader !== 'function') { window.hideLoader = function () { }; }
if (typeof window.getCookie !== 'function') {
    window.getCookie = function (name) {
        var m = document.cookie.match('(^|;) ?' + name + '=([^;]*)(;|$)');
        return m ? decodeURIComponent(m[2]) : null;
    };
}

// $(document).ready(function () {
//     //Pace.stop();
//     //LoadCountry();
//     //LoadCountry1();
//     // loadsession();
//     // loadBoard();
//   //  LoadCategory();
//    // loadClass();
//     //loadClass1();
//     //loadClassS();
//   /*  loadsection();*/
//     //LoadALLCity1();
//     //LoadALLState1();
//     //loadStudentTitle();
//     //loadRelation();
//     //loadAdmissionData();
//     /* loadStream();*/
//     /*  loadStreamReg()*/
loadEnquiryData();
//     loadEnqStatus();
//     loadRegStatus();

//     /*loadOccupation();*/
//     //loadQualification();
//     // loadClassFilter();
//     //loadsessionF();
//    /* loadStatusF();*/
//     // loadStreamF();
//    /* loadSchoolWiseWingF();*/
// /*    loadAdmStatusF();*/
//     // loadRegSession();
//     /*loadsessionAdm();*/
//     //loadAdmissionCategory();
//     //loadFAdmissionCategory();
// /*    loadsectionF();*/
loadFollowUpFEnquiry();
//  //   loadFollowUpFRegistration();
// //    loadRegReceipt($('#RegID').val());
//  //   loadRegAdvReceipt($('#RegID').val());
//     $(function () {
//         setTimeout(function () {
//             $('.TEXTMESAGE').fadeOut('fast');
//         }, 5000); // <-- time in milliseconds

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
//         // $("#RTEStudentYes").val("YES")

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
//     //if (typeof $.fn.select2 === 'undefined') {
//     //    $.getScript('/plugins/select2/dist/js/select2.min.js', function () {
//     //        $(".multiple-select2").select2({
//     //            placeholder: "Select a Grid Column"
//     //        });
//     //    });
//     //} else {
//     //    $(".multiple-select2").select2({
//     //        placeholder: "Select a Grid Column"
//     //    });
//     //}
    

//     $("#CSVDownloadEnquiry").on("click", function () {
//         downloadTableAsCSV("EnquiryData", "EnquiryData.csv");
//     });

//     $("#ExcelDownloadEnquiry").on("click", function () {
//         downloadTableAsExcel("EnquiryData", "EnquiryData.xlsx");
//     });

//     $("#PDFDownloadEnquiry").on("click", function () {
//         downloadTableAsPDF("EnquiryData", "EnquiryData.pdf");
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

//     // Click handler for Apply
//     $('#applyFilterBtn').click(function () {
//         loadEnquiryData();
//         // Close modal
//         $('#filterModal').modal('hide');
//     });
//     $('#applyFilterRegBtn').click(function () {
//         loadRegistration();
//         // Close modal
//         $('#filterModal').modal('hide');
//     });

// })

// //$("#Copypaddress").on("click", function () {
// //    LoadALLState()
// //    LoadALLCity();
// //    if (this.checked) {

// //        $("#ddlCountry").val($("#ddlCountry1").val());
// //        $("#PAddress").val($("#CAddress").val());

// //        $("#PPost").val($("#CPost").val());
// //        $("#PThana").val($("#CThana").val());
// //        $("#PTahsil").val($("#CTahsil").val());
// //        $("#PPinCode").val($("#CPinCode").val());

// //        $("#PAddress").attr('readonly', 'true');
// //        $("#PPost").attr('readonly', 'true');
// //        $("#PThana").attr('readonly', 'true');
// //        $("#PTahsil").attr('readonly', 'true');
// //        $("#PPinCode").attr('readonly', 'true');

// //        $("#ddlState").val($("#ddlState1").val());
// //        $("#ddlCity").val($("#ddlCity1").val());

// //        $("#ddlCountry").prop('disabled', 'disabled');
// //        $("#ddlState").prop('disabled', 'disabled');
// //        $("#ddlCity").prop('disabled', 'disabled');


// //    }
// //    else {
// //        $("#PAddress").val('');
// //        $("#ddlCountry option[value='-1']").attr("selected", "true");
// //        $("#ddlState option[value='-1']").attr("selected", "selected");
// //        $("#ddlCity option[value='-1']").attr("selected", "selected");
// //        $("#PPost").val('');
// //        $("#PThana").val('');
// //        $("#PTahsil").val('');
// //        $("#PPinCode").val('');

// //        $("#PAddress").removeAttr("readonly");
// //        $("#ddlCountry").removeAttr("disabled");
// //        $("#ddlState").removeAttr("disabled");
// //        $("#ddlCity").removeAttr("disabled");
// //        $("#PPost").removeAttr("readonly");
// //        $("#PThana").removeAttr("readonly");
// //        $("#PTahsil").removeAttr("readonly");
// //        $("#PPinCode").removeAttr("readonly");
// //    }
// //});

// //$('#SCategory').change(function () {
// //    var id = $('#SCategory').val();
// //    LoadSubCategory(id)
// //})

// //$('#Stream').change(function () {
// //    var id = $('#Stream').val();
// //    loadEnqClass(id)
// //})
// //$('#FStream').change(function () {
// //    var id = $('#FStream').val();
// //    loadClassF(id)
// //})
// //$('#FFStream').change(function () {
// //    var id = $('#FFStream').val();
// //    loadClassF(id)
// //})








// function UploadBirth() {
//     var files = $('#BCertificate').prop("files");
//     var url = "/Enquiry/UploadDocumentFile?handler=MyUploader";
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
// $("#removebirth").click(function () {
//     $("#showbirth").hide();
//     $('#BCertificate').val(null);
//     $("#BirthCertificate").val(null);
// });


// function UploadCast() {
//     var files = $('#CCertificate').prop("files");
//     var url = "/Enquiry/UploadDocumentFile?handler=MyUploader";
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
//             $("#showcast").show();
//             $('#showcastimage').attr('src', data);
//             $('#castimagea').attr('href', data);
//             $("#CastCertificate").val(data);
//         },
//         complete: function () {

//         }
//     });
// }
// $("#removecast").click(function () {
//     $("#showcast").hide();
//     $('#CCertificate').val(null);
//     $("#CastCertificate").val(null);
// });

// function UploadTC() {
//     var files = $('#TCfiles').prop("files");
//     var url = "/Enquiry/UploadDocumentFile?handler=MyUploader";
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
//             $("#showTC").show();
//             $('#showTCimage').attr('src', data);
//             $('#TCimagea').attr('href', data);
//             $("#TC").val(data);
//         },
//         complete: function () {

//         }
//     });
// }
// $("#removeTC").click(function () {
//     $("#showTC").hide();
//     $('#TC').val(null);
//     $('#TCfiles').val(null);

// });

// function UploadMarksheet() {
//     var files = $('#MCertificate').prop("files");
//     var url = "/Enquiry/UploadDocumentFile?handler=MyUploader";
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
//             $("#showMarksheet").show();
//             $('#showMarksheetimage').attr('src', data);
//             $('#Marksheetimagea').attr('href', data);
//             $("#MarkSheet").val(data);
//         },
//         complete: function () {

//         }
//     });
// }
// $("#removeMarksheet").click(function () {
//     $('#showMarksheet').hide();
//     $('#MCertificate').val(null);
//     $("#MarkSheet").val(null);
// });

// function UploadRForm() {
//     var files = $('#RForm').prop("files");
//     var url = "/Enquiry/UploadDocumentFile?handler=MyUploader";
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
//             $("#showRForm").show();
//             $('#showRFormimage').attr('src', data);
//             $('#RFormimagea').attr('href', data);
//             $("#RegistrationForm").val(data);
//         },
//         complete: function () {

//         }
//     });
// }
// $("#removeRForm").click(function () {
//     $('#showRForm').hide();
//     $('#RForm').val(null);
//     $("#RegistrationForm").val(null);
// });

// function UploadStudentPhoto() {
//     var files = $('#SPhoto').prop("files");
//     var url = "/Enquiry/UploadDocumentFile?handler=MyUploader";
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
//             $("#showSPhoto").show();
//             $('#showSPhotoimage').attr('src', data);
//             $('#SPhotoimagea').attr('href', data);
//             $("#StuPhoto").val(data);
//         },
//         complete: function () {

//         }
//     });
// }
// $("#removeSPhoto").click(function () {
//     $('#showSPhoto').hide();
//     $('#SPhoto').val(null);
//     $("#StuPhoto").val(null);
// });
// function UploadGPhoto() {
//     var files = $('#GPhoto').prop("files");
//     var url = "/Enquiry/UploadDocumentFile?handler=MyUploader";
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
//             $("#showGPhoto").show();
//             $('#showGPhotoimage').attr('src', data);
//             $('#GPhotoimagea').attr('href', data);
//             $("#GurPhoto").val(data);
//         },
//         complete: function () {

//         }
//     });
// }
// $("#removeGPhoto").click(function () {
//     $('#showGPhoto').hide();
//     $('#GPhoto').val(null);
//     $("#GurPhoto").val(null);
// });

// function UploadICCertificate() {
//     var files = $('#ICCertificate').prop("files");
//     var url = "/Enquiry/UploadDocumentFile?handler=MyUploader";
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
//             $("#showICCertificate").show();
//             $('#showICCertificateimage').attr('src', data);
//             $('#ICCertificateimagea').attr('href', data);
//             $("#IncomeCertificate").val(data);
//         },
//         complete: function () {

//         }
//     });
// }
// $("#removeICCertificate").click(function () {
//     $('#showICCertificate').hide();
//     $('#ICCertificate').val(null);
//     $("#IncomeCertificate").val(null);
// });

// function UploadDCertificate() {
//     var files = $('#DCertificate').prop("files");
//     var url = "/Enquiry/UploadDocumentFile?handler=MyUploader";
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
//             $("#showDCertificate").show();
//             $('#showDCertificateimage').attr('src', data);
//             $('#DCertificateimagea').attr('href', data);
//             $("#DomicileCertificate").val(data);
//         },
//         complete: function () {

//         }
//     });
// }
// $("#removeDCertificate").click(function () {
//     $('#showDCertificate').hide();
//     $('#DCertificate').val(null);
//     $("#DomicileCertificate").val(null);
// });



// //function loadEnqClass(id) {
// //    $.ajax({
// //        type: "GET",
// //        url: "/Enquiry/loadEnqClass",
// //        contentType: "application/json",
// //        datatype: "json",
// //        data: { id: id },
// //        success: function (data) {
// //            var data = JSON.parse(data);
// //            var s = '<option value="-1">Please Select a Class</option>';
// //            for (var i = 0; i < data.length; i++) {
// //                s += '<option value="' + data[i].classid + '">' + data[i].ClassName + '</option>';
// //            }
// //            $("#Enqclass").html("");
// //            $("#Enqclass").append(s)
// //        },
// //        error: function (e) {
// //            console.log(' fail');
// //        }
// //    });
// //}
// //function loadEnqClass() {

// //    $.ajax({
// //        type: "GET",
// //        url: "/SetUp/loadClassData",
// //        contentType: "application/json",
// //        datatype: "json",
// //        success: function (data) {
// //            var data = JSON.parse(data);
// //            var s = '<option value="-1">Please Select a Class</option>';
// //            for (var i = 0; i < data.length; i++) {
// //                s += '<option value="' + data[i].classId + '">' + data[i].ClassName + '</option>';
// //            }
// //            $("#Enqclass").html("");
// //            $("#Enqclass").append(s)
// //        },
// //        error: function (e) {
// //            console.log(' fail');
// //        }
// //    });
// //}





// //$('#GridFilter').click(function () {
// //    // Get selected column IDs as comma-separated string
// //    var selectedIds = $("#ddlDynamicColumns").val(); // returns array
// //    if (!selectedIds || selectedIds.length === 0) {
// //        alert("Please select at least one column.");
// //        return;
// //    }
   

// //    // Call the AJAX function and pass the selected IDs
// //    loadEnquiryData();
// //});

// var enquiryTable = null;

// function loadEnquiryData() {
//     var selectedIds = $("#ddlDynamicColumns").val();
//     var columnIds = (selectedIds && selectedIds.length > 0) ? selectedIds.join(',') : null;
//     showLoader();
//     $.ajax({
//         type: "GET",
//         url: "/Enquiry/loadEnquiryData",
//         data: { selectedColumns: columnIds },
//         contentType: "application/json",
//         datatype: "json",
//         success: function (data) {
//             /* ---------- DESTROY DATATABLE BEFORE HTML CHANGE ---------- */
//             if ($.fn.DataTable.isDataTable('#EnquiryData')) {
//                 $('#EnquiryData').DataTable().clear().destroy();
//                 $('#EnquiryData tbody').empty();   // ✅ yahin clear karo
//             }
//             // Response should have 2 datasets
//             var response = JSON.parse(data); 
//             var columns = response.Table;  // dataset1
//             var columnsName = response.Table1;
//             var data = response.Table2;       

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
//             }
//             else {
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
//             $("#DynamicGridHeader").html(header);

//             // --- Build Table Body ---
//             var body = "";
//             $.each(data, function (i, row) {
//                 body += "<tr>";
//                 body += `<td>
//                            <i class="fa fa-pencil" onclick="loadEnquiryMasterData('${row.ID}')" title="Edit"></i>&nbsp;
//                            <i class="fa fa-plus" data-bs-toggle="modal" data-bs-target="#AddStatus" onclick="getStatusData('${row.ID}')" title="Status"></i>&nbsp;
//                            <i class="fa fa-check" data-bs-toggle="modal" data-bs-target="#AddAction" onclick="saveAction('${row.ID}')" title="Action"></i><br/>
//                            <i class="fa fa-print" data-bs-toggle="modal" data-bs-target="#DownloadEnq" onclick="getStatusData('${row.ID}')" title="Print Enquiry Form"></i>&nbsp;
//                            <i class="fa fa-tasks" onclick="EnqFollowUp('${row.ID}')" title="Follow Up"></i>
//                          </td>`;
//                 $.each(columnsName, function (j, col) {
//                     body += "<td>" + (row[col.ColumnName] || '') + "</td>";
//                 });

//                 // action column (static icons)

//                 body += "</tr>";
//             });
//             $("#DynamicGridBody").html(body);
          

//             $('#EnquiryData').DataTable({
//                 scrollY: "400px",        // 👈 Only table data scrolls
//                 scrollCollapse: true,    // collapse empty space if few rows
//                 paging: true,            // keep pagination working
//                 searching: true,         // (optional)
//                 info: true,              // show "Showing 1 to 10 of X entries"
//                 lengthChange: true       // "Show N entries" dropdown
//             });
            
//             hideLoader();

//         },
//         error: function (e) {
//             console.log(' fail');
//         }
//     });
// }


// function EnqFollowUp(id) {
//     window.location.href = window.location.origin + "/Enquiry/EnqFollowUp?Id=" + id;
// }
// function getDataFollowUpFEnquiry(id) {
//     window.location.href = window.location.origin + "/Enquiry/EnqFollowUp?Id=" + id;
// }




// function loadEnquiryMasterData(id) {
//    // loadEnqClass();
//   //  loadStream();
//     LoadCountry1();
//   //  LoadALLState1()
//  //   LoadALLCity1();
//     $.ajax({
//         type: "GET",
//         url: "/Enquiry/loadEnquiryMasterData",
//         contentType: "application/json",
//         datatype: "json",
//         data: { id: id },
//         success: function (data) {
//             var data = JSON.parse(data);

//             loadSchoolSessionWiseClass(data[0].Session)
//                 .then(() => loadClassWiseStream(data[0].Class, data[0].Session))
//                 .then(() => LoadState1(data[0].Cor_Country))
//                 .then(() => LoadCity1(data[0].Cor_State))
//                 .then(() => {
//                     $('#form1').show();
//                     $('#grid').hide();
//                     $('#addEnquiry').hide();
//                     $('#filterEnquiry').hide();
//                     $('#ExcelEnquiry').hide();
//                     $('#Sheet').hide();

//                     $('#ExcelDownloadEnquiry').hide();
//                     $('#CSVDownloadEnquiry').hide();
//                     $('#PDFDownloadEnquiry').hide();

//                     $('#btnSave').text("Update");

//                     //loadSchoolSessionWiseClass(data[0].Session)
//                     //loadClassWiseStream(data[0].Class, data[0].Session)
//                     //LoadState(data[0].Cor_State)
//                     //LoadCity1(data[0].Cor_State)

//                     $('#ENQ_ID').val(data[0].ID);
//                     $('#Stu_FName').val(data[0].Stu_FName);
//                     $('#Stu_MName').val(data[0].Stu_MName);
//                     $('#Stu_LName').val(data[0].Stu_LName);
//                     $('#SDOB').val(data[0].DOB);
//                     $('#Gender').val(data[0].Gender);
//                     $('#Stu_MobileNo').val(data[0].Stu_Mobile);
//                     $('#Stu_Email').val(data[0].Stu_Email);
//                     $('#Saadhar').val(data[0].AadharNo);
//                     $('#AStream').val(data[0].Stream);
//                     $('#Aclass').val(data[0].Class);

//                     $('#FTitle').val(data[0].FatherTitle);
//                     $('#Fathername').val(data[0].FatherName);
//                     $('#fQualification').val(data[0].F_Qualification);
//                     $('#fOccupation').val(data[0].F_Occupation);
//                     $('#F_ContactNo').val(data[0].F_ContactNo);
//                     $('#F_Email').val(data[0].F_Email);

//                     $('#MTitle').val(data[0].MotherTitle);
//                     $('#MotherName').val(data[0].MotherName);
//                     $('#mQualification').val(data[0].M_Qualification);
//                     $('#mOccupation').val(data[0].M_Occupation);
//                     $('#M_ContactNo').val(data[0].M_ContactNo);
//                     $('#M_Email').val(data[0].M_Email);
//                     $('#CAddress').val(data[0].Cor_Address);
//                     $('#ddlCountry1').val(data[0].Cor_Country);
//                     $('#ddlState1').val(data[0].Cor_State);
//                     $('#ddlCity1').val(data[0].Cor_City);
//                     $('#CPost').val(data[0].Cor_Post);
//                     $('#CThana').val(data[0].Cor_Thana);
//                     $('#CTahsil').val(data[0].Cor_Tahsil);
//                     $('#CPinCode').val(data[0].Cor_Pincode);
//                     $('#Source').val(data[0].Source);
//                     $('#SubSource').val(data[0].SubSource);
//                     $('#Transport').val(data[0].Transport);
//                     // Session from topbar cookie
//                     var cookieSessionId = getCookie('SelectedSessionId');
//                     $('#RegSession').val(cookieSessionId || data[0].Session);

//                     var a = (data[0].Transport);
//                     if (a == true) {
//                         $("#TransportYes").prop('checked', true);
//                     }
//                     else {
//                         $("#TransportNo").prop('checked', true);
//                     }
//                 });

      


//         },
//         error: function (e) {
//             console.log(' fail');
//         }



//     });
// }



// function getStatusData(id) {
//     $.ajax({
//         type: "GET",
//         url: "/Enquiry/getStatusData",
//         contentType: "application/json",
//         datatype: "json",
//         data: { id: id },
//         success: function (data) {
//             var data = JSON.parse(data);
//             $('#EnquiryID').val(data[0].ID);
//             $('#Enq_status').val(data[0].Status);
//             $('#Enq_Remarks').val(data[0].Remarks);
//         },
//         error: function (e) {
//             console.log(' fail');
//         }
//     });
// }

// function getAdmData(id) {
//       $('#AdmId').val(id);
//  //   $.ajax({
//  //       type: "GET",
//  //       url: "/Enquiry/getAdmData",
//  //       contentType: "application/json",
//  //       datatype: "json",
//  //       data: { id: id },
//  //       success: function (data) {
//  //           var data = JSON.parse(data);
//  //           $('#AdmId').val(data[0].ID);
//  //       },
//  //       error: function (e) {
//  //           console.log(' fail');
//  //       }
//  //   });
// }

// //function LoadCategory() {
// //    $.ajax({
// //        type: "POST",
// //        url: "/Common/LoadCategory",
// //        contentType: "application/json",
// //        datatype: "json",
// //        success: function (data) {
// //            var data = JSON.parse(data);
// //            var s = '<option value="-1">Please Select a Category</option>';
// //            for (var i = 0; i < data.length; i++) {
// //                s += '<option value="' + data[i].CategoryID + '">' + data[i].CategoryName + '</option>';
// //            }
// //            $("#SCategory").html("");
// //            $("#SCategory").append(s)
// //        },
// //        error: function (e) {
// //            console.log(' fail');
// //        }
// //    });
// //}


// //function loadStream() {
// //    $.ajax({
// //        type: "GET",
// //        url: "/Enquiry/loadStream",
// //        contentType: "application/json",
// //        datatype: "json",
// //        success: function (data) {
// //            var data = JSON.parse(data);
// //            var s = '<option value="-1">Please Select a Stream</option>';
// //            for (var i = 0; i < data.length; i++) {
// //                s += '<option value="' + data[i].StreamID + '">' + data[i].StreamName + '</option>';
// //            }
// //            $("#Stream").html("");
// //            $("#Stream").append(s)
// //        },
// //        error: function (e) {
// //            console.log(' fail');
// //        }
// //    });
// //}
// //function loadStreamReg() {
// //    $.ajax({
// //        type: "GET",
// //        url: "/Enquiry/loadStream",
// //        contentType: "application/json",
// //        datatype: "json",
// //        success: function (data) {
// //            var data = JSON.parse(data);
// //            var s = '<option value="-1">Please Select a Stream</option>';
// //            for (var i = 0; i < data.length; i++) {
// //                s += '<option value="' + data[i].StreamID + '">' + data[i].StreamName + '</option>';
// //            }
// //            $("#AStream").html("");
// //            $("#AStream").append(s)
// //        },
// //        error: function (e) {
// //            console.log(' fail');
// //        }
// //    });
// //}



// //function loadEnqStatus() {
// //    $.ajax({
// //        type: "GET",
// //        url: "/Enquiry/loadEnqStatus",
// //        contentType: "application/json",
// //        datatype: "json",
// //        success: function (data) {
// //            var data = JSON.parse(data);
// //            var s = '<option value="-1">Please Select a Status</option>';
// //            for (var i = 0; i < data.length; i++) {
// //                s += '<option value="' + data[i].ID + '">' + data[i].Status + '</option>';
// //            }
// //            $("#Enq_status").html("");
// //            $("#Enq_status").append(s)
// //        },
// //        error: function (e) {
// //            console.log(' fail');
// //        }
// //    });
// //}

// //function loadRegStatus() {
// //    $.ajax({
// //        type: "GET",
// //        url: "/Enquiry/loadRegStatus",
// //        contentType: "application/json",
// //        datatype: "json",
// //        success: function (data) {
// //            var data = JSON.parse(data);
// //            var s = '<option value="-1">Please Select a Status</option>';
// //            for (var i = 0; i < data.length; i++) {
// //                s += '<option value="' + data[i].ID + '">' + data[i].Status + '</option>';
// //            }
// //            $("#Reg_status").html("");
// //            $("#Reg_status").append(s)
// //        },
// //        error: function (e) {
// //            console.log(' fail');
// //        }
// //    });
// //}

// //function loadOccupation() {
// //    $.ajax({
// //        type: "GET",
// //        url: "/Enquiry/loadOccupation",
// //        contentType: "application/json",
// //        datatype: "json",
// //        success: function (data) {
// //            var data = JSON.parse(data);
// //            var s = '<option value="-1">Please Select a Occupation</option>';
// //            for (var i = 0; i < data.length; i++) {
// //                s += '<option value="' + data[i].OccupationID + '">' + data[i].OccupationName + '</option>';
// //            }
// //            $("#fOccupation").html("");
// //            $("#fOccupation").append(s)

// //            $("#mOccupation").html("");
// //            $("#mOccupation").append(s)

// //            $("#GOccupation").html("");
// //            $("#GOccupation").append(s)
// //        },
// //        error: function (e) {
// //            console.log(' fail');
// //        }
// //    });
// //}
// //function loadQualification() {
// //    $.ajax({
// //        type: "GET",
// //        url: "/Enquiry/loadQualification",
// //        contentType: "application/json",
// //        datatype: "json",
// //        success: function (data) {
// //            var data = JSON.parse(data);
// //            var s = '<option value="-1">Please Select a Qualification</option>';
// //            for (var i = 0; i < data.length; i++) {
// //                s += '<option value="' + data[i].QualificationID + '">' + data[i].QualificationName + '</option>';
// //            }
// //            $("#fQualification").html("");
// //            $("#fQualification").append(s)

// //            $("#mQualification").html("");
// //            $("#mQualification").append(s)

// //            $("#GQualification").html("");
// //            $("#GQualification").append(s)
// //        },
// //        error: function (e) {
// //            console.log(' fail');
// //        }
// //    });
// //}



// $('#SaveStatus').click(function () {
//     var Enq_status = $('#Enq_status').val()
//     var Enq_Remarks = $('#Enq_Remarks').val()
//     var ID = $('#EnquiryID').val()
//     $.ajax({
//         type: "POST",
//         data: {
//             "Enq_status": Enq_status, "ID": ID, "Enq_Remarks": Enq_Remarks
//         },
//         url: "/Enquiry/saveStatus",
//         success: function (data) {
//             swal({
//                 title: "Status Updated",
//                 text: "Status Updated",
//                 icon: "success",
//                 button: "Okk",
//             });
//             $('#AddStatus').modal('hide');
//         }
//     })
// })


// function loadUsers() {
//     $.ajax({
//         type: "GET",
//         url: "/Enquiry/loadEnqUsers",
//         contentType: "application/json",
//         datatype: "json",
//         success: function (data) {
//             var data = JSON.parse(data);
//             var s = '<option value="-1">Please Select a User</option>';
//             for (var i = 0; i < data.length; i++) {
//                 s += '<option value="' + data[i].id + '">' + data[i].UserName + '</option>';
//             }
//             $("#AssignTo").html("");
//             $("#AssignTo").append(s)
//         },
//         error: function (e) {
//             console.log(' fail');
//         }
//     });
// }

// //function loadRegSession() {
// //    $.ajax({
// //        type: "GET",
// //        url: "/SetUp/loadsession",
// //        contentType: "application/json",
// //        datatype: "json",
// //        success: function (data) {
// //            var data = JSON.parse(data);
// //            var s = '<option value="-1">Please Select Session</option>';
// //            for (var i = 0; i < data.length; i++) {
// //                s += '<option value="' + data[i].SessionID + '">' + data[i].SessionName + '</option>';
// //            }
// //            $("#RegSession").html("");
// //            $("#RegSession").append(s)
// //        },
// //        error: function (e) {
// //            console.log(' fail');
// //        }
// //    });
// //}




// var ids = 0;
// function saveAction(id) {
//     var AddActionId = $('#AddActionId').val(id)
//     ids = AddActionId.val();
//     swal({
//         title: 'Are you sure?',
//         text: 'You want to confirm this Enquiry?',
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
//                 url: "/Enquiry/saveActiondata",
//                 type: "POST",
//                 data: { "ids": AddActionId.val() },
//                 // success: function (data) {
//                 //     if (data > 0) {
//                 //         swal({
//                 //             icon: 'success',
//                 //         });
//                 //         loadEnquiryData();
//                 //     }
//                 //     else {
//                 //         swal("Error", "Something went Wrong", 'error');
//                 //     }

//                 // }


//                 success: function (data) {
//     if (data.result > 0) {
//         swal({ icon: 'success' });
//         loadEnquiryData();
//     }
//     else {
//         swal("Error", data.error || "Something went Wrong", 'error');
//     }
// }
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




// $('#DownloadenqPDFform').click(function () {
//     var report = $('#DownloadenqPDFform').val()

//     var url = window.location.origin + "/Enquiry/DownloadenqPDFform?report=" + report
//     var windowName = "popUp";//$(this).attr("name");
//     var windowSize = ["10", "500"]

//     window.open(url, windowName, windowSize);

//     event.preventDefault();
// });

// $('#DownloadenqPDF').click(function () {
//     var ID = $('#EnquiryID').val()
//     var report = $('#DownloadenqPDF').val()

//     var url = window.location.origin + "/Enquiry/Enquirydownload?Id=" + ID + "&report=" + report
//     var windowName = "popUp";//$(this).attr("name");
//     var windowSize = ["10", "500"]

//     window.open(url, windowName, windowSize);

//     event.preventDefault();
// });

// $('#DownloadenqDOC').click(function () {
//     var ID = $('#EnquiryID').val()
//     var report = $('#DownloadenqDOC').val()

//     var url = window.location.origin + "/Enquiry/Enquirydownload?Id=" + ID + "&report=" + report
//     var windowName = "popUp";//$(this).attr("name");
//     var windowSize = ["10", "500"]

//     window.open(url, windowName, windowSize);

//     event.preventDefault();
// });






// function loadEnqFollowUpGrid(id) {
//     showLoader();
//     $.ajax({
//         type: "GET",
//         url: "/Enquiry/loadEnqFollowUpGrid",
//         contentType: "application/json",
//         datatype: "json",
//         data: { id: id },
//         success: function (data) {
//             var data = JSON.parse(data);
//             var tr = "";
//             if (data.length > 0) {
//                 for (var i = 0; i < data.length; i++) {
//                     tr = tr + "<tr>";
//                     tr = tr + "<td>" + data[i].CommunicationType + "</td>";
//                     tr = tr + "<td>" + data[i].Comments + "</td>";
//                     tr = tr + "<td>" + data[i].FollowDate + "</td>";
//                     tr = tr + "<td>" + data[i].CommunicatedBy + "</td>";
//                     if (data[i].ScheduleNC == true) {
//                         tr = tr + "<td>" + "Yes" + "</td>";
//                     }
//                     else {
//                         tr = tr + "<td>" + "No" + "</td>";
//                     }
//                     tr = tr + "<td>" + data[i].Purpose + "</td>";
//                     tr = tr + "<td>" + data[i].AssignTo + "</td>";
//                     tr = tr + "<td>" + data[i].DateAndTime + "</td>";
//                     tr = tr + "</tr>";
//                 }
//             }
//             else {
//                 tr = tr + "<tr style='text-align: center;'><td colspan='5'>No data found</td ></tr >";
//             }
//             $('#EnqFData').html(tr);
//             $('#EnqFollowup').DataTable();
//             hideLoader();

//         },
//         error: function (e) {
//             console.log(' fail');
//             hideLoader();

//         }
//     });
// }

// //function loadsessionAdm() {
// //    $.ajax({
// //        type: "GET",
// //        url: "/SetUp/loadsession",
// //        contentType: "application/json",
// //        datatype: "json",
// //        success: function (data) {
// //            var data = JSON.parse(data);
// //            var s = '<option value="-1">Please Select Session</option>';
// //            for (var i = 0; i < data.length; i++) {
// //                s += '<option value="' + data[i].SessionID + '">' + data[i].SessionName + '</option>';
// //            }
// //            $("#RegSession").html("");
// //            $("#RegSession").append(s)
// //        },
// //        error: function (e) {
// //            console.log(' fail');
// //        }
// //    });
// //}

// //function loadClassFilter() {

// //    $.ajax({
// //        type: "GET",
// //        url: "/SetUp/loadClassData",
// //        contentType: "application/json",
// //        datatype: "json",
// //        success: function (data) {
// //            var data = JSON.parse(data);
// //            var s = '<option value="-1">Please Select a Class</option>';
// //            for (var i = 0; i < data.length; i++) {
// //                s += '<option value="' + data[i].classId + '">' + data[i].ClassName + '</option>';
// //            }
// //            $("#Fclass").html("");
// //            $("#Fclass").append(s)

// //            $("#FFclass").html("");
// //            $("#FFclass").append(s)
// //        },
// //        error: function (e) {
// //            console.log(' fail');
// //        }
// //    });
// //}

// //function loadClassF(id) {
// //    $.ajax({
// //        type: "GET",
// //        url: "/Enquiry/loadEnqClass",
// //        contentType: "application/json",
// //        datatype: "json",
// //        data: { id: id },
// //        success: function (data) {
// //            var data = JSON.parse(data);
// //            var s = '<option value="-1">Please Select a Class</option>';
// //            for (var i = 0; i < data.length; i++) {
// //                s += '<option value="' + data[i].classid + '">' + data[i].ClassName + '</option>';
// //            }
// //            $("#Fclass").html("");
// //            $("#Fclass").append(s)
// //        },
// //        error: function (e) {
// //            console.log(' fail');
// //        }
// //    });
// //}
// //function loadsessionF() {
// //    $.ajax({
// //        type: "GET",
// //        url: "/SetUp/loadsession",
// //        contentType: "application/json",
// //        datatype: "json",
// //        success: function (data) {
// //            var data = JSON.parse(data);
// //            var s = '<option value="-1">Please Select Session</option>';
// //            for (var i = 0; i < data.length; i++) {
// //                s += '<option value="' + data[i].SessionID + '">' + data[i].SessionName + '</option>';
// //            }
// //            $("#FSession").html("");
// //            $("#FSession").append(s)

// //            $("#FFSession").html("");
// //            $("#FFSession").append(s)
// //        },
// //        error: function (e) {
// //            console.log(' fail');
// //        }
// //    });
// //}

// //function loadStatusF() {
// //    $.ajax({
// //        type: "GET",
// //        url: "/Enquiry/loadStatusEnqF",
// //        contentType: "application/json",
// //        datatype: "json",
// //        success: function (data) {
// //            var data = JSON.parse(data);
// //            var s = '<option value="-1">Please Select a Status</option>';
// //            for (var i = 0; i < data.length; i++) {
// //                s += '<option value="' + data[i].ID + '">' + data[i].Status + '</option>';
// //            }
// //            $("#Fstatus").html("");
// //            $("#Fstatus").append(s)
// //        },
// //        error: function (e) {
// //            console.log(' fail');
// //        }
// //    });
// //}

// //function loadStreamF() {
// //    $.ajax({
// //        type: "GET",
// //        url: "/Enquiry/loadStream",
// //        contentType: "application/json",
// //        datatype: "json",
// //        success: function (data) {
// //            var data = JSON.parse(data);
// //            var s = '<option value="-1">Please Select a Stream</option>';
// //            for (var i = 0; i < data.length; i++) {
// //                s += '<option value="' + data[i].StreamID + '">' + data[i].StreamName + '</option>';
// //            }
// //            $("#FStream").html("");
// //            $("#FStream").append(s)

// //            $("#FFStream").html("");
// //            $("#FFStream").append(s)
// //        },
// //        error: function (e) {
// //            console.log(' fail');
// //        }
// //    });
// //}
// //function loadsectionF() {

// //    $.ajax({
// //        type: "POST",
// //        url: "/SetUp/loadsectioData",
// //        contentType: "application/json",
// //        datatype: "json",
// //        success: function (data) {
// //            var data = JSON.parse(data);

// //            var s = '<option value="-1">Please Select a section</option>';
// //            for (var i = 0; i < data.length; i++) {
// //                s += '<option value="' + data[i].SectionID + '">' + data[i].SectionName + '</option>';
// //            }
// //            $("#Fsection").html("");
// //            $("#Fsection").append(s)

// //        },
// //        error: function (e) {
// //            console.log(' fail');
// //        }
// //    });
// //}
// //function loadAdmStatusF() {
// //    $.ajax({
// //        type: "GET",
// //        url: "/Enquiry/loadAdmStatus",
// //        contentType: "application/json",
// //        datatype: "json",
// //        success: function (data) {
// //            var data = JSON.parse(data);
// //            var s = '<option value="-1">Please Select a Status</option>';
// //            for (var i = 0; i < data.length; i++) {
// //                s += '<option value="' + data[i].ID + '">' + data[i].Status + '</option>';
// //            }
// //            $("#FStatus").html("");
// //            $("#FStatus").append(s)
// //        },
// //        error: function (e) {
// //            console.log(' fail');
// //        }
// //    });
// //}
// //function loadSchoolWiseWingF() {
// //    $.ajax({
// //        type: "GET",
// //        url: "/Enquiry/loadWingF",
// //        contentType: "application/json",
// //        datatype: "json",
// //        success: function (data) {
// //            var data = JSON.parse(data);
// //            var s = '<option value="-1">Please Select a wing</option>';
// //            for (var i = 0; i < data.length; i++) {
// //                s += '<option value="' + data[i].id + '">' + data[i].wingName + '</option>';
// //            }
// //            $("#FWing").html("");
// //            $("#FWing").append(s)
// //        },
// //        error: function (e) {
// //            console.log(' fail');
// //        }
// //    });
// //}
// //function loadAdmissionCategory() {
// //    $.ajax({
// //        type: "GET",
// //        url: "/Enquiry/loadAdmissionCategory",
// //        contentType: "application/json",
// //        datatype: "json",
// //        success: function (data) {
// //            var data = JSON.parse(data);
// //            var s = '<option value="-1">Please Select a Status</option>';
// //            for (var i = 0; i < data.length; i++) {
// //                s += '<option value="' + data[i].CategoryID + '">' + data[i].CategoryName + '</option>';
// //            }
// //            $("#AdmissionCategory").html("");
// //            $("#AdmissionCategory").append(s)
// //        },
// //        error: function (e) {
// //            console.log(' fail');
// //        }
// //    });
// //}
// //function loadFAdmissionCategory() {
// //    $.ajax({
// //        type: "GET",
// //        url: "/Enquiry/loadAdmissionCategory",
// //        contentType: "application/json",
// //        datatype: "json",
// //        success: function (data) {
// //            var data = JSON.parse(data);
// //            var s = '<option value="-1">Please Select a Status</option>';
// //            for (var i = 0; i < data.length; i++) {
// //                s += '<option value="' + data[i].CategoryID + '">' + data[i].CategoryName + '</option>';
// //            }
// //            $("#FAdmissionCategory").html("");
// //            $("#FAdmissionCategory").append(s)
// //        },
// //        error: function (e) {
// //            console.log(' fail');
// //        }
// //    });
// //}






// $('#FilterEnq').click(function () {
//     var FSession = $('#FSession').val()
//     var FStream = $('#FStream').val()
//     var Fclass = $('#Fclass').val()
//     var Fstatus = $('#Fstatus').val()
//     var Source = $('#FSource').val()
//     var SubSource = $('#FSubSource').val()
//     var startDate = $('#startDate').val()
//     var endDate = $('#endDate').val()
//     var FEnqType = $('#FEnqType').val()
//     var selectedIds = $("#ddlDynamicColumns").val();
//     var columnIds = (selectedIds && selectedIds.length > 0) ? selectedIds.join(',') : null;
//     if (FSession == -1) {
//         swal("Error", "Please select academic session", 'error');
//     }
//     else {
//         showLoader();
//         $.ajax({
//             type: "POST",
//             data: {
//                 "FSession": FSession, "FStream": FStream, "Fclass": Fclass, "Fstatus": Fstatus, "Source": Source, "SubSource": SubSource, "startDate": startDate, "endDate": endDate, "FEnqType": FEnqType, "selectedColumns": columnIds
//             },
//             url: "/Enquiry/EnquiryFilter",
//             success: function (data1) {
//                 if ($.fn.DataTable.isDataTable('#EnquiryData')) {
//                     $('#EnquiryData').DataTable().clear().destroy();
//                     $('#EnquiryData tbody').empty();   // ✅ yahin clear karo
//                 }

//                 var response = JSON.parse(data1);
//                 var columns = response.Table;  // dataset1
//                 var columnsName = response.Table1;
//                 var data = response.Table2;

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
//                 } else {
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
//                 $("#DynamicGridHeader").html(header);

//                 // --- Build Table Body ---
//                 var body = "";
//                 $.each(data, function (i, row) {
//                     body += "<tr>";
//                     // action column (static icons)
//                     body += `<td>
//                            <i class="fa fa-pencil" onclick="loadEnquiryMasterData('${row.ID}')" title="Edit"></i>&nbsp;
//                            <i class="fa fa-plus" data-bs-toggle="modal" data-bs-target="#AddStatus" onclick="getStatusData('${row.ID}')" title="Status"></i>&nbsp;
//                            <i class="fa fa-check" data-bs-toggle="modal" data-bs-target="#AddAction" onclick="saveAction('${row.ID}')" title="Action"></i><br/>
//                            <i class="fa fa-print" data-bs-toggle="modal" data-bs-target="#DownloadEnq" onclick="getStatusData('${row.ID}')" title="Print Enquiry Form"></i>&nbsp;
//                            <i class="fa fa-tasks" onclick="EnqFollowUp('${row.ID}')" title="Follow Up"></i>
//                          </td>`;

//                     $.each(columnsName, function (j, col) {
//                         body += "<td>" + (row[col.ColumnName] || '') + "</td>";
//                     });

             
//                     body += "</tr>";
//                 });
//                 $("#DynamicGridBody").html(body);

//                 // Initialize DataTable
//                 $('#EnquiryData').DataTable({
//                     scrollY: "400px",        // 👈 Only table data scrolls
//                     scrollCollapse: true,    // collapse empty space if few rows
//                     paging: true,            // keep pagination working
//                     searching: true,         // (optional)
//                     info: true,              // show "Showing 1 to 10 of X entries"
//                     lengthChange: true       // "Show N entries" dropdown
//                 });
//                 $('#EnqFilterForm')[0].reset();
//                 hideLoader();


//             }
//         })
//     }


// })






// // $('#FilterFollowUpEnq').click(function () {
// //     var Fclass = $('#FFclass').val()
// //     var FStream = $('#FFStream').val()
// //     var startDate = $('#FromDate').val()
// //     var endDate = $('#ToDate').val()
// //     showLoader();
// //     $.ajax({
// //         type: "POST",
// //         data: {
// //             "Fclass": Fclass, "FStream": FStream, "startDate": startDate, "endDate": endDate
// //         },
// //         url: "/Enquiry/FilterFollowupEnq",
// //         success: function (data) {
// //             var data = JSON.parse(data);
// //             var tr = "";
// //             if (data.length > 0) {
// //                 for (var i = 0; i < data.length; i++) {
// //                     tr = tr + "<tr class='" + data[i].SNCDatee + "'>";
// //                     tr = tr + "<td>" + data[i].EnquiryNo + "</td>";
// //                     tr = tr + "<td>" + data[i].StudentName + "</td>";
// //                     tr = tr + "<td>" + data[i].SDOB + "</td>";
// //                     tr = tr + "<td>" + data[i].Stu_MobileNo + "</td>";
// //                     tr = tr + "<td>" + data[i].SessionName + "</td>";
// //                     tr = tr + "<td>" + data[i].StreamName + "</td>";
// //                     tr = tr + "<td>" + data[i].ClassName + "</td>";
// //                     tr = tr + "<td>" + data[i].FollowDatee + "</td>";
// //                     tr = tr + "<td>" + data[i].AssignTo + "</td>";
// //                     tr = tr + "<td>" + data[i].Purpose + "</td>";
// //                     tr = tr + "<td>" + data[i].SNCDatee + "</td>";
// //                     //tr = tr + "<td>" + data[i].EnquiryType + "</td>";
// //                     //tr = tr + "<td>" + data[i].enqStatus + "</td>";

                 
// //                     tr = tr + '<td><i class="fa fa-pencil" onclick="getDataFollowUpFEnquiry(\'' + data[i].ID + '\')" aria-hidden="true" title="Edit"   style="cursor:pointer;"></i>';

// //                     tr = tr + "</tr>";
// //                 }
// //             }
// //             else {
// //                 tr = tr + "<tr style='text-align: center;'><td colspan='5'>No data found</td ></tr >";
// //             }
// //             $('#tbEnqFFollowUPE').html(tr);

// //             var now = new Date();
// //             var day = ("0" + now.getDate()).slice(-2);
// //             var month = ("0" + (now.getMonth() + 1)).slice(-2);
// //             var today = now.getFullYear() + "-" + (month) + "-" + (day);

// //             var table = $("#FollowUPFilterE");

// //             var rowLength = $("#FollowUPFilterE tr").length;
// //             var rowNumber = 1;
// //             var columnNumber = 10;
// //             for (var i = 1; i < rowLength; i++) {
// //                 var a = table[0].rows[rowNumber].cells[columnNumber].innerHTML;
// //                 var b = '.' + a;
// //                 if (today > a) {
// //                     //var rowcolor = table[0].rows[rowNumber].cells[columnNumber].parentElement
// //                     //$("" + b + "").css("background-color", "lightpink");
// //                     table[0].rows[rowNumber].cells[columnNumber].parentElement.style.backgroundColor = "lightpink";

// //                 }
// //                 else if (today < a) {
// //                     //var rowcolor = table[0].rows[rowNumber].cells[columnNumber].parentElement
// //                     //$("" + b + "").css("background-color", "green");
// //                     table[0].rows[rowNumber].cells[columnNumber].parentElement.style.backgroundColor = "green";

// //                 }
// //                 else {
// //                     //var rowcolor = table[0].rows[rowNumber].cells[columnNumber].parentElement
// //                     //$("" + b + "").css("background-color", "white");
// //                     table[0].rows[rowNumber].cells[columnNumber].parentElement.style.backgroundColor = "white";

// //                 }
// //                 rowNumber++;
// //             }
// //             $('#FollowUPFilterE').DataTable();
// //             $('#FromDate').val("")
// //             $('#ToDate').val("")
// //             hideLoader();

// //         },
// //         error: function (e) {
// //             console.log(' fail');
// //             hideLoader();

// //         }
// //     })


// // })


// // function loadFollowUpFEnquiry() {
// //     showLoader();
// //     $.ajax({
// //         type: "GET",
// //         url: "/Enquiry/loadFollowUpFEnquiry",
// //         contentType: "application/json",
// //         datatype: "json",
// //         success: function (data) {
// //             var data = JSON.parse(data);
// //             var tr = "";
// //             if (data.length > 0) {
// //                 for (var i = 0; i < data.length; i++) {
// //                     tr = tr + "<tr>";
// //                     tr = tr + "<td>" + (data[i].EnquiryNo || '') + "</td>";
// //                     tr = tr + "<td>" + (data[i].StudentName || '') + "</td>";
// //                     tr = tr + "<td>" + (data[i].SDOB || '') + "</td>";
// //                     tr = tr + "<td>" + (data[i].Stu_MobileNo || '') + "</td>";
// //                     tr = tr + "<td>" + (data[i].SessionName || '') + "</td>";
// //                     tr = tr + "<td>" + (data[i].StreamName || '') + "</td>";
// //                     tr = tr + "<td>" + (data[i].ClassName || '') + "</td>";
// //                     tr = tr + "<td>" + (data[i].FollowDate || '') + "</td>";
// //                     tr = tr + "<td>" + (data[i].AssignTo || '') + "</td>";
// //                     tr = tr + "<td>" + (data[i].Purpose || '') + "</td>";
// //                     tr = tr + "<td>" + (data[i].SNCDate || '') + "</td>";
// //                     tr = tr + '<td><i class="fa fa-pencil" onclick="getDataFollowUpFEnquiry(\'' + data[i].ID + '\')" aria-hidden="true" title="Edit" style="cursor:pointer;"></i></td>';
// //                     tr = tr + "</tr>";
// //                 }
// //             }
// //             // 👇 data.length == 0 case mein KUCH bhi tbody mein mat daalo — DataTable khud "No data available" dikha dega

// //             $('#tbEnqFFollowUPE').html(tr);
// //             $('#FollowUPFilterE').DataTable({
// //                 destroy: true,
// //                 language: {
// //                     emptyTable: "No data found"
// //                 }
// //             });
// //             hideLoader();
// //         },
// //         error: function (e) {
// //             console.log(' fail');
// //             hideLoader();
// //         }
// //     });
// // }



// function loadFollowUpFEnquiry() {
//     showLoader();
//     $.ajax({
//         type: "GET",
//         url: "/Enquiry/loadFollowUpFEnquiry",
//         contentType: "application/json",
//         datatype: "json",
//         success: function (data) {
//             var data = JSON.parse(data);
//             var tr = "";

//             var now = new Date();
//             var day = ("0" + now.getDate()).slice(-2);
//             var month = ("0" + (now.getMonth() + 1)).slice(-2);
//             var today = now.getFullYear() + "-" + (month) + "-" + (day);

//             if (data.length > 0) {
//                 for (var i = 0; i < data.length; i++) {
//                     var status = "";
//                     var followDate = data[i].FollowDate ? data[i].FollowDate.substring(0, 10) : "";
//                     if (followDate) {
//                         if (followDate < today) {
//                             status = "Overdue";
//                         } else if (followDate > today) {
//                             status = "Future";
//                         } else {
//                             status = "Today";
//                         }
//                     }

//                     tr = tr + "<tr data-status='" + status + "'>";
//                     tr = tr + "<td>" + (data[i].EnquiryNo || '') + "</td>";
//                     tr = tr + "<td>" + (data[i].StudentName || '') + "</td>";
//                     tr = tr + "<td>" + (data[i].SDOB || '') + "</td>";
//                     tr = tr + "<td>" + (data[i].Stu_MobileNo || '') + "</td>";
//                     tr = tr + "<td>" + (data[i].SessionName || '') + "</td>";
//                     tr = tr + "<td>" + (data[i].StreamName || '') + "</td>";
//                     tr = tr + "<td>" + (data[i].ClassName || '') + "</td>";
//                     tr = tr + "<td>" + (data[i].FollowDate || '') + "</td>";
//                     tr = tr + "<td>" + (data[i].AssignTo || '') + "</td>";
//                     tr = tr + "<td>" + (data[i].Purpose || '') + "</td>";
//                     tr = tr + "<td>" + (data[i].SNCDate || '') + "</td>";
//                     tr = tr + '<td><i class="fa fa-pencil" onclick="getDataFollowUpFEnquiry(\'' + data[i].ID + '\')" aria-hidden="true" title="Edit" style="cursor:pointer;"></i></td>';
//                     tr = tr + "</tr>";
//                 }
//             }

//             $('#tbEnqFFollowUPE').html(tr);
//             $('#FollowUPFilterE').DataTable({
//                 destroy: true,
//                 language: {
//                     emptyTable: "No data found"
//                 }
//             });
//             hideLoader();
//         },
//         error: function (e) {
//             console.log(' fail');
//             hideLoader();
//         }
//     });
// }




// var activeFollowUpFilter = null;
// var followUpFilterRegistered = false;

// function registerFollowUpFilter() {
//     if (followUpFilterRegistered) return;
//     if (typeof $.fn.dataTable === 'undefined') return; // library abhi load nahi hui, skip karo

//     $.fn.dataTable.ext.search.push(
//         function (settings, data, dataIndex) {
//             if (settings.nTable.id !== 'FollowUPFilterE') {
//                 return true;
//             }
//             if (!activeFollowUpFilter) {
//                 return true;
//             }
//             var row = settings.aoData[dataIndex].nTr;
//             var rowStatus = $(row).attr('data-status');
//             return rowStatus === activeFollowUpFilter;
//         }
//     );

//     followUpFilterRegistered = true;
// }

// $('#badgeOverdue').click(function () {
//     registerFollowUpFilter();
//     activeFollowUpFilter = (activeFollowUpFilter === 'Overdue') ? null : 'Overdue';
//     $('#FollowUPFilterE').DataTable().draw();
//     updateBadgeActiveState();
// });

// $('#badgeToday').click(function () {
//     registerFollowUpFilter();
//     activeFollowUpFilter = (activeFollowUpFilter === 'Today') ? null : 'Today';
//     $('#FollowUPFilterE').DataTable().draw();
//     updateBadgeActiveState();
// });

// $('#badgeFuture').click(function () {
//     registerFollowUpFilter();
//     activeFollowUpFilter = (activeFollowUpFilter === 'Future') ? null : 'Future';
//     $('#FollowUPFilterE').DataTable().draw();
//     updateBadgeActiveState();
// });

// function updateBadgeActiveState() {
//     $('#badgeOverdue, #badgeToday, #badgeFuture').removeClass('badge-active');
//     if (activeFollowUpFilter === 'Overdue') $('#badgeOverdue').addClass('badge-active');
//     if (activeFollowUpFilter === 'Today') $('#badgeToday').addClass('badge-active');
//     if (activeFollowUpFilter === 'Future') $('#badgeFuture').addClass('badge-active');
// }



// $('#FilterFollowUpEnq').click(function () {
//     var Fclass = $('#FFclass').val()
//     var FStream = $('#FFStream').val()
//     var startDate = $('#FromDate').val()
//     var endDate = $('#ToDate').val()
//     showLoader();
//     $.ajax({
//         type: "POST",
//         data: {
//             "Fclass": Fclass, "FStream": FStream, "startDate": startDate, "endDate": endDate
//         },
//         url: "/Enquiry/FilterFollowupEnq",
//         success: function (data) {
//             var data = JSON.parse(data);
//             var tr = "";

//             var now = new Date();
//             var day = ("0" + now.getDate()).slice(-2);
//             var month = ("0" + (now.getMonth() + 1)).slice(-2);
//             var today = now.getFullYear() + "-" + (month) + "-" + (day);

//             if (data.length > 0) {
//                 for (var i = 0; i < data.length; i++) {
//                     var rowStyle = "";
//                     var followDate = data[i].SNCDatee;
//                     if (followDate) {
//                         if (today > followDate) {
//                             rowStyle = "style='background-color:lightpink;'";
//                         } else if (today < followDate) {
//                             rowStyle = "style='background-color:lightgreen;'";
//                         } else {
//                             rowStyle = "style='background-color:white;'";
//                         }
//                     }

//                     tr = tr + "<tr " + rowStyle + ">";
//                     tr = tr + "<td>" + (data[i].EnquiryNo || '') + "</td>";
//                     tr = tr + "<td>" + (data[i].StudentName || '') + "</td>";
//                     tr = tr + "<td>" + (data[i].SDOB || '') + "</td>";
//                     tr = tr + "<td>" + (data[i].Stu_MobileNo || '') + "</td>";
//                     tr = tr + "<td>" + (data[i].SessionName || '') + "</td>";
//                     tr = tr + "<td>" + (data[i].StreamName || '') + "</td>";
//                     tr = tr + "<td>" + (data[i].ClassName || '') + "</td>";
//                     tr = tr + "<td>" + (data[i].FollowDatee || '') + "</td>";
//                     tr = tr + "<td>" + (data[i].AssignTo || '') + "</td>";
//                     tr = tr + "<td>" + (data[i].Purpose || '') + "</td>";
//                     tr = tr + "<td>" + (data[i].SNCDatee || '') + "</td>";
//                     tr = tr + '<td><i class="fa fa-pencil" onclick="getDataFollowUpFEnquiry(\'' + data[i].ID + '\')" aria-hidden="true" title="Edit" style="cursor:pointer;"></i></td>';
//                     tr = tr + "</tr>";
//                 }
//             }
//             // 👇 yahan bhi khali chhodo agar 0 records hon

//             $('#tbEnqFFollowUPE').html(tr);
//             $('#FollowUPFilterE').DataTable({
//                 destroy: true,
//                 language: {
//                     emptyTable: "No data found"
//                 }
//             });
//             $('#FromDate').val("");
//             $('#ToDate').val("");
//             hideLoader();
//         },
//         error: function (e) {
//             console.log(' fail');
//             hideLoader();
//         }
//     });
// });


// function removeTR(e)
// {
//     e.parentElement.parentElement.remove()
// }





// function AllEnquiryGridColumn() {
//     $.ajax({
//         type: "GET",
//         url: "/Enquiry/GetEnquiryGrid",
//         success: function (data) {
//             var s = '';
//             for (var i = 0; i < data.length; i++) {
//                 s += '<option value="' + data[i].columnID + '">' + data[i].columnName + '</option>';
//             }
//             $("#ddlDynamicColumns").html("");
//             $("#ddlDynamicColumns").append(s)

//         },
//         error: function (e) {
//             console.log(' fail');
//         }
//     });
// }


// $('#GridEnq').click(function () {
//     var FSession = $('#FSession').val()
//     var FStream = $('#FStream').val()
//     var Fclass = $('#Fclass').val()
//     var Fstatus = $('#Fstatus').val()
//     var Source = $('#FSource').val()
//     var SubSource = $('#FSubSource').val()
//     var startDate = $('#startDate').val()
//     var endDate = $('#endDate').val()
//     var FEnqType = $('#FEnqType').val()
//     if (FSession == -1) {
//         swal("Error", "Please select academic session", 'error');


//     }
//     else {
//         showLoader();
//         $.ajax({
//             type: "POST",
//             data: {
//                 "FSession": FSession, "FStream": FStream, "Fclass": Fclass, "Fstatus": Fstatus, "Source": Source, "SubSource": SubSource, "startDate": startDate, "endDate": endDate, "FEnqType": FEnqType
//             },
//             url: "/Enquiry/EnquiryFilter",
//             success: function (data) {
//                 var data = JSON.parse(data);
//                 var tr = "";
//                 if (data.length > 0) {
//                     for (var i = 0; i < data.length; i++) {
//                         tr = tr + "<tr>";
//                         tr = tr + "<td>" + data[i].EnqNo + "</td>";
//                         tr = tr + "<td>" + data[i].DateOfEnquiry + "</td>";
//                         tr = tr + "<td>" + data[i].SessionName + "</td>";
//                         tr = tr + "<td>" + data[i].StudentName + "</td>";
//                         tr = tr + "<td>" + data[i].ClassName + "</td>";
//                         tr = tr + "<td>" + data[i].Stu_FName + "</td>";
//                         tr = tr + "<td>" + data[i].Stu_MName + "</td>";
//                         tr = tr + "<td>" + data[i].Stu_MobileNo + "</td>";
//                         tr = tr + "<td>" + data[i].Status + "</td>";
//                         tr = tr + '<td><i class="fa fa-pencil" onclick="loadEnquiryMasterData(\'' + data[i].ID + '\')" aria-hidden="true" title="Edit"   style="cursor:pointer;"></i>&nbsp;&nbsp;&nbsp;&nbsp;<i data-bs-toggle="modal" data-bs-target="#AddStatus" class="fa fa-plus" onclick="getStatusData(\'' + data[i].ID + '\')" style="cursor:pointer;"  aria-hidden="true" title="Status"></i>&nbsp;&nbsp;&nbsp;&nbsp;<i data-bs-toggle="modal" data-bs-target="#AddAction" class="fa fa-check" onclick="saveAction(\'' + data[i].ID + '\')" style="cursor:pointer;"   aria-hidden="true" title="Action"></i><br><i data-bs-toggle="modal" data-bs-target="#DownloadEnq" class="fa fa-print"  onclick="getStatusData(\'' + data[i].ID + '\')"  style="cursor:pointer;" aria-hidden="true" title="Print Enquiry Form"></i>&nbsp;&nbsp;&nbsp;&nbsp;<i class="fa fa-tasks" onclick="EnqFollowUp(\'' + data[i].ID + '\')" aria-hidden="true" title="Follow Up"  style="cursor:pointer;"></i></td>';

//                         tr = tr + "</tr>";
//                     }
//                 }
//                 else {
//                     tr = tr + "<tr style='text-align: center;'><td colspan='5'>No data found</td ></tr >";
//                 }
//                 $('#tbData1').html(tr);

//                 $('#EnquiryData').DataTable({
//                     scrollY: "400px",        // 👈 Only table data scrolls
//                     scrollCollapse: true,    // collapse empty space if few rows
//                     paging: true,            // keep pagination working
//                     searching: true,         // (optional)
//                     info: true,              // show "Showing 1 to 10 of X entries"
//                     lengthChange: true       // "Show N entries" dropdown
//                 });
//                 $('#EnqFilterForm')[0].reset();
//                 hideLoader();

//             }
//         })
//     }


// })



$(document).ready(function () {
    // Set session from topbar cookie
    var cookieSessionId = getCookie('SelectedSessionId');
    if (cookieSessionId && cookieSessionId !== '0') {
        $('#RegSession').val(cookieSessionId);
    }

    //Pace.stop();
    //LoadCountry();
    //LoadCountry1();
    // loadsession();
    // loadBoard();
  //  LoadCategory();
   // loadClass();
    //loadClass1();
    //loadClassS();
  /*  loadsection();*/
    //LoadALLCity1();
    //LoadALLState1();
    //loadStudentTitle();
    //loadRelation();
    //loadAdmissionData();
    /* loadStream();*/
    /*  loadStreamReg()*/
    //loadEnquiryData();
    //loadEnqStatus();
    //loadRegStatus();
    loadEnquiryData();
    loadPaymentMode();

    /*loadOccupation();*/
    //loadQualification();
    // loadClassFilter();
    //loadsessionF();
   /* loadStatusF();*/
    // loadStreamF();
   /* loadSchoolWiseWingF();*/
/*    loadAdmStatusF();*/
    // loadRegSession();
    /*loadsessionAdm();*/
    //loadAdmissionCategory();
    //loadFAdmissionCategory();
/*    loadsectionF();*/
    loadFollowUpFEnquiry();
 //   loadFollowUpFRegistration();
//    loadRegReceipt($('#RegID').val());
 //   loadRegAdvReceipt($('#RegID').val());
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
        // $("#RTEStudentYes").val("YES")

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
    //if (typeof $.fn.select2 === 'undefined') {
    //    $.getScript('/plugins/select2/dist/js/select2.min.js', function () {
    //        $(".multiple-select2").select2({
    //            placeholder: "Select a Grid Column"
    //        });
    //    });
    //} else {
    //    $(".multiple-select2").select2({
    //        placeholder: "Select a Grid Column"
    //    });
    //}
    

    $("#CSVDownloadEnquiry").on("click", function () {
        downloadTableAsCSV("EnquiryData", "EnquiryData.csv");
    });

    $("#ExcelDownloadEnquiry").on("click", function () {
        downloadTableAsExcel("EnquiryData", "EnquiryData.xlsx");
    });

    $("#PDFDownloadEnquiry").on("click", function () {
        downloadTableAsPDF("EnquiryData", "EnquiryData.pdf");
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

    // Click handler for Apply
    $('#applyFilterBtn').click(function () {
        loadEnquiryData();
        // Close modal
        $('#filterModal').modal('hide');
    });
    $('#applyFilterRegBtn').click(function () {
        loadRegistration();
        // Close modal
        $('#filterModal').modal('hide');
    });

})

//$("#Copypaddress").on("click", function () {
//    LoadALLState()
//    LoadALLCity();
//    if (this.checked) {

//        $("#ddlCountry").val($("#ddlCountry1").val());
//        $("#PAddress").val($("#CAddress").val());

//        $("#PPost").val($("#CPost").val());
//        $("#PThana").val($("#CThana").val());
//        $("#PTahsil").val($("#CTahsil").val());
//        $("#PPinCode").val($("#CPinCode").val());

//        $("#PAddress").attr('readonly', 'true');
//        $("#PPost").attr('readonly', 'true');
//        $("#PThana").attr('readonly', 'true');
//        $("#PTahsil").attr('readonly', 'true');
//        $("#PPinCode").attr('readonly', 'true');

//        $("#ddlState").val($("#ddlState1").val());
//        $("#ddlCity").val($("#ddlCity1").val());

//        $("#ddlCountry").prop('disabled', 'disabled');
//        $("#ddlState").prop('disabled', 'disabled');
//        $("#ddlCity").prop('disabled', 'disabled');


//    }
//    else {
//        $("#PAddress").val('');
//        $("#ddlCountry option[value='-1']").attr("selected", "true");
//        $("#ddlState option[value='-1']").attr("selected", "selected");
//        $("#ddlCity option[value='-1']").attr("selected", "selected");
//        $("#PPost").val('');
//        $("#PThana").val('');
//        $("#PTahsil").val('');
//        $("#PPinCode").val('');

//        $("#PAddress").removeAttr("readonly");
//        $("#ddlCountry").removeAttr("disabled");
//        $("#ddlState").removeAttr("disabled");
//        $("#ddlCity").removeAttr("disabled");
//        $("#PPost").removeAttr("readonly");
//        $("#PThana").removeAttr("readonly");
//        $("#PTahsil").removeAttr("readonly");
//        $("#PPinCode").removeAttr("readonly");
//    }
//});

//$('#SCategory').change(function () {
//    var id = $('#SCategory').val();
//    LoadSubCategory(id)
//})

//$('#Stream').change(function () {
//    var id = $('#Stream').val();
//    loadEnqClass(id)
//})
//$('#FStream').change(function () {
//    var id = $('#FStream').val();
//    loadClassF(id)
//})
//$('#FFStream').change(function () {
//    var id = $('#FFStream').val();
//    loadClassF(id)
//})








function UploadBirth() {
    var files = $('#BCertificate').prop("files");
    var url = "/Enquiry/UploadDocumentFile?handler=MyUploader";
    formData = new FormData();
    formData.append("MyUploader", files[0]);
    $.ajax({
        type: 'POST',
        url: url,
        data: formData,
        cache: false,
        contentType: false,
        processData: false,
        beforeSend: function (xhr) {
            xhr.setRequestHeader("XSRF-TOKEN",
                $('input:hidden[name="__RequestVerificationToken"]').val());
        },
        success: function (data) {
            $("#showbirth").show();
            $('#showbirthimage').attr('src', data);
            $('#birthimagea').attr('href', data);
            $("#BirthCertificate").val(data);
        },
        complete: function () {

        }
    });
}
$("#removebirth").click(function () {
    $("#showbirth").hide();
    $('#BCertificate').val(null);
    $("#BirthCertificate").val(null);
});


function UploadCast() {
    var files = $('#CCertificate').prop("files");
    var url = "/Enquiry/UploadDocumentFile?handler=MyUploader";
    formData = new FormData();
    formData.append("MyUploader", files[0]);
    $.ajax({
        type: 'POST',
        url: url,
        data: formData,
        cache: false,
        contentType: false,
        processData: false,
        beforeSend: function (xhr) {
            xhr.setRequestHeader("XSRF-TOKEN",
                $('input:hidden[name="__RequestVerificationToken"]').val());
        },
        success: function (data) {
            $("#showcast").show();
            $('#showcastimage').attr('src', data);
            $('#castimagea').attr('href', data);
            $("#CastCertificate").val(data);
        },
        complete: function () {

        }
    });
}
$("#removecast").click(function () {
    $("#showcast").hide();
    $('#CCertificate').val(null);
    $("#CastCertificate").val(null);
});

function UploadTC() {
    var files = $('#TCfiles').prop("files");
    var url = "/Enquiry/UploadDocumentFile?handler=MyUploader";
    formData = new FormData();
    formData.append("MyUploader", files[0]);
    $.ajax({
        type: 'POST',
        url: url,
        data: formData,
        cache: false,
        contentType: false,
        processData: false,
        beforeSend: function (xhr) {
            xhr.setRequestHeader("XSRF-TOKEN",
                $('input:hidden[name="__RequestVerificationToken"]').val());
        },
        success: function (data) {
            $("#showTC").show();
            $('#showTCimage').attr('src', data);
            $('#TCimagea').attr('href', data);
            $("#TC").val(data);
        },
        complete: function () {

        }
    });
}
$("#removeTC").click(function () {
    $("#showTC").hide();
    $('#TC').val(null);
    $('#TCfiles').val(null);

});

function UploadMarksheet() {
    var files = $('#MCertificate').prop("files");
    var url = "/Enquiry/UploadDocumentFile?handler=MyUploader";
    formData = new FormData();
    formData.append("MyUploader", files[0]);
    $.ajax({
        type: 'POST',
        url: url,
        data: formData,
        cache: false,
        contentType: false,
        processData: false,
        beforeSend: function (xhr) {
            xhr.setRequestHeader("XSRF-TOKEN",
                $('input:hidden[name="__RequestVerificationToken"]').val());
        },
        success: function (data) {
            $("#showMarksheet").show();
            $('#showMarksheetimage').attr('src', data);
            $('#Marksheetimagea').attr('href', data);
            $("#MarkSheet").val(data);
        },
        complete: function () {

        }
    });
}
$("#removeMarksheet").click(function () {
    $('#showMarksheet').hide();
    $('#MCertificate').val(null);
    $("#MarkSheet").val(null);
});

function UploadRForm() {
    var files = $('#RForm').prop("files");
    var url = "/Enquiry/UploadDocumentFile?handler=MyUploader";
    formData = new FormData();
    formData.append("MyUploader", files[0]);
    $.ajax({
        type: 'POST',
        url: url,
        data: formData,
        cache: false,
        contentType: false,
        processData: false,
        beforeSend: function (xhr) {
            xhr.setRequestHeader("XSRF-TOKEN",
                $('input:hidden[name="__RequestVerificationToken"]').val());
        },
        success: function (data) {
            $("#showRForm").show();
            $('#showRFormimage').attr('src', data);
            $('#RFormimagea').attr('href', data);
            $("#RegistrationForm").val(data);
        },
        complete: function () {

        }
    });
}
$("#removeRForm").click(function () {
    $('#showRForm').hide();
    $('#RForm').val(null);
    $("#RegistrationForm").val(null);
});

function UploadStudentPhoto() {
    var files = $('#SPhoto').prop("files");
    var url = "/Enquiry/UploadDocumentFile?handler=MyUploader";
    formData = new FormData();
    formData.append("MyUploader", files[0]);
    $.ajax({
        type: 'POST',
        url: url,
        data: formData,
        cache: false,
        contentType: false,
        processData: false,
        beforeSend: function (xhr) {
            xhr.setRequestHeader("XSRF-TOKEN",
                $('input:hidden[name="__RequestVerificationToken"]').val());
        },
        success: function (data) {
            $("#showSPhoto").show();
            $('#showSPhotoimage').attr('src', data);
            $('#SPhotoimagea').attr('href', data);
            $("#StuPhoto").val(data);
        },
        complete: function () {

        }
    });
}
$("#removeSPhoto").click(function () {
    $('#showSPhoto').hide();
    $('#SPhoto').val(null);
    $("#StuPhoto").val(null);
});
function UploadGPhoto() {
    var files = $('#GPhoto').prop("files");
    var url = "/Enquiry/UploadDocumentFile?handler=MyUploader";
    formData = new FormData();
    formData.append("MyUploader", files[0]);
    $.ajax({
        type: 'POST',
        url: url,
        data: formData,
        cache: false,
        contentType: false,
        processData: false,
        beforeSend: function (xhr) {
            xhr.setRequestHeader("XSRF-TOKEN",
                $('input:hidden[name="__RequestVerificationToken"]').val());
        },
        success: function (data) {
            $("#showGPhoto").show();
            $('#showGPhotoimage').attr('src', data);
            $('#GPhotoimagea').attr('href', data);
            $("#GurPhoto").val(data);
        },
        complete: function () {

        }
    });
}
$("#removeGPhoto").click(function () {
    $('#showGPhoto').hide();
    $('#GPhoto').val(null);
    $("#GurPhoto").val(null);
});

function UploadICCertificate() {
    var files = $('#ICCertificate').prop("files");
    var url = "/Enquiry/UploadDocumentFile?handler=MyUploader";
    formData = new FormData();
    formData.append("MyUploader", files[0]);
    $.ajax({
        type: 'POST',
        url: url,
        data: formData,
        cache: false,
        contentType: false,
        processData: false,
        beforeSend: function (xhr) {
            xhr.setRequestHeader("XSRF-TOKEN",
                $('input:hidden[name="__RequestVerificationToken"]').val());
        },
        success: function (data) {
            $("#showICCertificate").show();
            $('#showICCertificateimage').attr('src', data);
            $('#ICCertificateimagea').attr('href', data);
            $("#IncomeCertificate").val(data);
        },
        complete: function () {

        }
    });
}
$("#removeICCertificate").click(function () {
    $('#showICCertificate').hide();
    $('#ICCertificate').val(null);
    $("#IncomeCertificate").val(null);
});

function UploadDCertificate() {
    var files = $('#DCertificate').prop("files");
    var url = "/Enquiry/UploadDocumentFile?handler=MyUploader";
    formData = new FormData();
    formData.append("MyUploader", files[0]);
    $.ajax({
        type: 'POST',
        url: url,
        data: formData,
        cache: false,
        contentType: false,
        processData: false,
        beforeSend: function (xhr) {
            xhr.setRequestHeader("XSRF-TOKEN",
                $('input:hidden[name="__RequestVerificationToken"]').val());
        },
        success: function (data) {
            $("#showDCertificate").show();
            $('#showDCertificateimage').attr('src', data);
            $('#DCertificateimagea').attr('href', data);
            $("#DomicileCertificate").val(data);
        },
        complete: function () {

        }
    });
}
$("#removeDCertificate").click(function () {
    $('#showDCertificate').hide();
    $('#DCertificate').val(null);
    $("#DomicileCertificate").val(null);
});



//function loadEnqClass(id) {
//    $.ajax({
//        type: "GET",
//        url: "/Enquiry/loadEnqClass",
//        contentType: "application/json",
//        datatype: "json",
//        data: { id: id },
//        success: function (data) {
//            var data = JSON.parse(data);
//            var s = '<option value="-1">Please Select a Class</option>';
//            for (var i = 0; i < data.length; i++) {
//                s += '<option value="' + data[i].classid + '">' + data[i].ClassName + '</option>';
//            }
//            $("#Enqclass").html("");
//            $("#Enqclass").append(s)
//        },
//        error: function (e) {
//            console.log(' fail');
//        }
//    });
//}
//function loadEnqClass() {

//    $.ajax({
//        type: "GET",
//        url: "/SetUp/loadClassData",
//        contentType: "application/json",
//        datatype: "json",
//        success: function (data) {
//            var data = JSON.parse(data);
//            var s = '<option value="-1">Please Select a Class</option>';
//            for (var i = 0; i < data.length; i++) {
//                s += '<option value="' + data[i].classId + '">' + data[i].ClassName + '</option>';
//            }
//            $("#Enqclass").html("");
//            $("#Enqclass").append(s)
//        },
//        error: function (e) {
//            console.log(' fail');
//        }
//    });
//}





//$('#GridFilter').click(function () {
//    // Get selected column IDs as comma-separated string
//    var selectedIds = $("#ddlDynamicColumns").val(); // returns array
//    if (!selectedIds || selectedIds.length === 0) {
//        alert("Please select at least one column.");
//        return;
//    }
   

//    // Call the AJAX function and pass the selected IDs
//    loadEnquiryData();
//});

var enquiryTable = null;

function loadEnquiryData() {
    var selectedIds = $("#ddlDynamicColumns").val();
    var columnIds = (selectedIds && selectedIds.length > 0) ? selectedIds.join(',') : null;
    var filterSessionName = getCookie('SelectedSessionName') || '';
    showLoader();
    $.ajax({
        type: "GET",
        url: "/Enquiry/loadEnquiryData",
        data: { selectedColumns: columnIds },
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            /* ---------- DESTROY DATATABLE BEFORE HTML CHANGE ---------- */
            // DataTables is loaded by the layout after this page's scripts, so it may
            // not be available yet. Rendering the table must never depend on it.
            if ($.fn.DataTable && $.fn.DataTable.isDataTable('#EnquiryData')) {
                $('#EnquiryData').DataTable().clear().destroy();
                $('#EnquiryData tbody').empty();   // ✅ yahin clear karo
            }
            // Response should have 2 datasets
            var response = JSON.parse(data); 
            var columns = response.Table;  // dataset1
            var columnsName = response.Table1;
            var data = response.Table2;       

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
            $("#DynamicGridHeader").html(header);

            // --- Filter data by selected session (topbar) ---
            // SP returns session NAME (e.g. '2018-2020'), so compare against SelectedSessionName cookie
            // Also load data regardless of session filter - show all enquiries
            // if filterSessionName is empty, load all records
            if (filterSessionName && filterSessionName !== '-1') {
                data = data.filter(function (row) {
                    var rowSession = String(row.Session || '').trim();
                    return rowSession === filterSessionName.trim();
                });
            }
            // If no session filter is set (empty or '-1'), load ALL enquiry data without filtering
            // This ensures data shows up even when session cookie not set
            else if (!filterSessionName || filterSessionName === '-1') {
                // Keep all data - no session filtering
            }

            // --- Build Table Body ---
            var body = "";
            $.each(data, function (i, row) {
                body += "<tr>";
                body += `<td>
                           <i class="fa fa-pencil" onclick="loadEnquiryMasterData('${row.ID}')" title="Edit"></i>&nbsp;
                           <i class="fa fa-plus" data-bs-toggle="modal" data-bs-target="#AddStatus" onclick="getStatusData('${row.ID}')" title="Status"></i>&nbsp;
                          <i class="fa fa-check" data-bs-toggle="modal" data-bs-target="#ShareToRegistrationModal" onclick="ShareEnquiryToRegistration('${row.ID}')" title="Send to Registration"></i>&nbsp;
                          <i class="fa fa-share" onclick="ShareEnquiryToRegistration('${row.ID}')" title="Share to Registration"></i>&nbsp;
                           <i class="fa fa-trash" onclick="RequestDeleteEnquiry('${row.ID}')" title="Request Delete (needs admin approval)" style="cursor:pointer;color:red;"></i><br/>
                           <i class="fa fa-print" data-bs-toggle="modal" data-bs-target="#DownloadEnq" onclick="getStatusData('${row.ID}')" title="Print Enquiry Form"></i>&nbsp;
                           <i class="fa fa-tasks" onclick="EnqFollowUp('${row.ID}')" title="Follow Up"></i>
                         </td>`;
                $.each(columnsName, function (j, col) {
                    body += "<td>" + (row[col.ColumnName] || '') + "</td>";
                });

                body += "</tr>";
            });
            $("#DynamicGridBody").html(body);
          

            if ($.fn.DataTable) {
                $('#EnquiryData').DataTable({
                    scrollY: "400px",        // 👈 Only table data scrolls
                    scrollCollapse: true,    // collapse empty space if few rows
                    paging: true,            // keep pagination working
                    searching: true,         // (optional)
                    info: true,              // show "Showing 1 to 10 of X entries"
                    lengthChange: true       // "Show N entries" dropdown
                });
            }
            
            hideLoader();

        },
        error: function (e) {
            console.log(' fail');
            hideLoader();
            var span = $('#DynamicGridHeader th').length || 2;
            $('#DynamicGridBody').html("<tr><td colspan='" + span + "' class='text-center text-danger'>Unable to load the enquiry list. Please refresh the page.</td></tr>");
        }
    });
}


function EnqFollowUp(id) {
    window.location.href = window.location.origin + "/Enquiry/EnqFollowUp?Id=" + id;
}
function getDataFollowUpFEnquiry(id) {
    window.location.href = window.location.origin + "/Enquiry/EnqFollowUp?Id=" + id;
}




function loadEnquiryMasterData(id) {
   // loadEnqClass();
  //  loadStream();
    LoadCountry1();
  //  LoadALLState1()
 //   LoadALLCity1();
    $.ajax({
        type: "GET",
        url: "/Enquiry/loadEnquiryMasterData",
        contentType: "application/json",
        datatype: "json",
        data: { id: id },
        success: function (data) {
            var data = JSON.parse(data);

            loadSchoolSessionWiseClass(data[0].Session)
                .then(() => loadClassWiseStream(data[0].Class, data[0].Session))
                .then(() => LoadState1(data[0].Cor_Country))
                .then(() => LoadCity1(data[0].Cor_State))
                .then(() => {
                    $('#form1').show();
                    $('#grid').hide();
                    $('#addEnquiry').hide();
                    $('#filterEnquiry').hide();
                    $('#ExcelEnquiry').hide();
                    $('#Sheet').hide();

                    $('#ExcelDownloadEnquiry').hide();
                    $('#CSVDownloadEnquiry').hide();
                    $('#PDFDownloadEnquiry').hide();

                    $('#btnSave').text("Update");

                    //loadSchoolSessionWiseClass(data[0].Session)
                    //loadClassWiseStream(data[0].Class, data[0].Session)
                    //LoadState(data[0].Cor_State)
                    //LoadCity1(data[0].Cor_State)

                    $('#ENQ_ID').val(data[0].ID);
                    $('#Stu_FName').val(data[0].Stu_FName);
                    $('#Stu_MName').val(data[0].Stu_MName);
                    $('#Stu_LName').val(data[0].Stu_LName);
                    $('#SDOB').val(data[0].DOB);
                    $('#Gender').val(data[0].Gender);
                    $('#Stu_MobileNo').val(data[0].Stu_Mobile);
                    $('#Stu_Email').val(data[0].Stu_Email);
                    $('#Saadhar').val(data[0].AadharNo);
                    $('#AStream').val(data[0].Stream);
                    $('#Aclass').val(data[0].Class);

                    // Previous School of THIS student (separate entry per child)
                    $('#PrevSchoolName').val(data[0].PrevSchoolName || '');
                    $('#PrevClass').val(data[0].PrevClass || '');
                    $('#Stu_LName').trigger('input');   // refresh "Previous School Details - <student>" heading

                    $('#FTitle').val(data[0].FatherTitle);
                    $('#Fathername').val(data[0].FatherName);
                    $('#fQualification').val(data[0].F_Qualification);
                    $('#fOccupation').val(data[0].F_Occupation);
                    $('#F_ContactNo').val(data[0].F_ContactNo);
                    $('#F_Email').val(data[0].F_Email);

                    $('#MTitle').val(data[0].MotherTitle);
                    $('#MotherName').val(data[0].MotherName);
                    $('#mQualification').val(data[0].M_Qualification);
                    $('#mOccupation').val(data[0].M_Occupation);
                    $('#M_ContactNo').val(data[0].M_ContactNo);
                    $('#M_Email').val(data[0].M_Email);
                    $('#CAddress').val(data[0].Cor_Address);
                    $('#ddlCountry1').val(data[0].Cor_Country);
                    $('#ddlState1').val(data[0].Cor_State);
                    $('#ddlCity1').val(data[0].Cor_City);
                    $('#CPost').val(data[0].Cor_Post);
                    $('#CThana').val(data[0].Cor_Thana);
                    $('#CTahsil').val(data[0].Cor_Tahsil);
                    $('#CPinCode').val(data[0].Cor_Pincode);
                    $('#Source').val(data[0].Source);
                    $('#SubSource').val(data[0].SubSource);
                    $('#Transport').val(data[0].Transport);
                    LoadEnquiryDiscount(data[0].ID);
                    // Session from topbar cookie
                    var cookieSessionId = getCookie('SelectedSessionId');
                    $('#RegSession').val(cookieSessionId || data[0].Session);

                    var a = (data[0].Transport);
                    if (a == true) {
                        $("#TransportYes").prop('checked', true);
                    }
                    else {
                        $("#TransportNo").prop('checked', true);
                    }
                });

      


        },
        error: function (e) {
            console.log(' fail');
        }



    });
}



function getStatusData(id) {
    $.ajax({
        type: "GET",
        url: "/Enquiry/getStatusData",
        contentType: "application/json",
        datatype: "json",
        data: { id: id },
        success: function (data) {
            var data = JSON.parse(data);
            $('#EnquiryID').val(data[0].ID);
            $('#Enq_status').val(data[0].Status);
            $('#Enq_Remarks').val(data[0].Remarks);
        },
        error: function (e) {
            console.log(' fail');
        }
    });
}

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

//function LoadCategory() {
//    $.ajax({
//        type: "POST",
//        url: "/Common/LoadCategory",
//        contentType: "application/json",
//        datatype: "json",
//        success: function (data) {
//            var data = JSON.parse(data);
//            var s = '<option value="-1">Please Select a Category</option>';
//            for (var i = 0; i < data.length; i++) {
//                s += '<option value="' + data[i].CategoryID + '">' + data[i].CategoryName + '</option>';
//            }
//            $("#SCategory").html("");
//            $("#SCategory").append(s)
//        },
//        error: function (e) {
//            console.log(' fail');
//        }
//    });
//}


//function loadStream() {
//    $.ajax({
//        type: "GET",
//        url: "/Enquiry/loadStream",
//        contentType: "application/json",
//        datatype: "json",
//        success: function (data) {
//            var data = JSON.parse(data);
//            var s = '<option value="-1">Please Select a Stream</option>';
//            for (var i = 0; i < data.length; i++) {
//                s += '<option value="' + data[i].StreamID + '">' + data[i].StreamName + '</option>';
//            }
//            $("#Stream").html("");
//            $("#Stream").append(s)
//        },
//        error: function (e) {
//            console.log(' fail');
//        }
//    });
//}
//function loadStreamReg() {
//    $.ajax({
//        type: "GET",
//        url: "/Enquiry/loadStream",
//        contentType: "application/json",
//        datatype: "json",
//        success: function (data) {
//            var data = JSON.parse(data);
//            var s = '<option value="-1">Please Select a Stream</option>';
//            for (var i = 0; i < data.length; i++) {
//                s += '<option value="' + data[i].StreamID + '">' + data[i].StreamName + '</option>';
//            }
//            $("#AStream").html("");
//            $("#AStream").append(s)
//        },
//        error: function (e) {
//            console.log(' fail');
//        }
//    });
//}



//function loadEnqStatus() {
//    $.ajax({
//        type: "GET",
//        url: "/Enquiry/loadEnqStatus",
//        contentType: "application/json",
//        datatype: "json",
//        success: function (data) {
//            var data = JSON.parse(data);
//            var s = '<option value="-1">Please Select a Status</option>';
//            for (var i = 0; i < data.length; i++) {
//                s += '<option value="' + data[i].ID + '">' + data[i].Status + '</option>';
//            }
//            $("#Enq_status").html("");
//            $("#Enq_status").append(s)
//        },
//        error: function (e) {
//            console.log(' fail');
//        }
//    });
//}

//function loadRegStatus() {
//    $.ajax({
//        type: "GET",
//        url: "/Enquiry/loadRegStatus",
//        contentType: "application/json",
//        datatype: "json",
//        success: function (data) {
//            var data = JSON.parse(data);
//            var s = '<option value="-1">Please Select a Status</option>';
//            for (var i = 0; i < data.length; i++) {
//                s += '<option value="' + data[i].ID + '">' + data[i].Status + '</option>';
//            }
//            $("#Reg_status").html("");
//            $("#Reg_status").append(s)
//        },
//        error: function (e) {
//            console.log(' fail');
//        }
//    });
//}

//function loadOccupation() {
//    $.ajax({
//        type: "GET",
//        url: "/Enquiry/loadOccupation",
//        contentType: "application/json",
//        datatype: "json",
//        success: function (data) {
//            var data = JSON.parse(data);
//            var s = '<option value="-1">Please Select a Occupation</option>';
//            for (var i = 0; i < data.length; i++) {
//                s += '<option value="' + data[i].OccupationID + '">' + data[i].OccupationName + '</option>';
//            }
//            $("#fOccupation").html("");
//            $("#fOccupation").append(s)

//            $("#mOccupation").html("");
//            $("#mOccupation").append(s)

//            $("#GOccupation").html("");
//            $("#GOccupation").append(s)
//        },
//        error: function (e) {
//            console.log(' fail');
//        }
//    });
//}
//function loadQualification() {
//    $.ajax({
//        type: "GET",
//        url: "/Enquiry/loadQualification",
//        contentType: "application/json",
//        datatype: "json",
//        success: function (data) {
//            var data = JSON.parse(data);
//            var s = '<option value="-1">Please Select a Qualification</option>';
//            for (var i = 0; i < data.length; i++) {
//                s += '<option value="' + data[i].QualificationID + '">' + data[i].QualificationName + '</option>';
//            }
//            $("#fQualification").html("");
//            $("#fQualification").append(s)

//            $("#mQualification").html("");
//            $("#mQualification").append(s)

//            $("#GQualification").html("");
//            $("#GQualification").append(s)
//        },
//        error: function (e) {
//            console.log(' fail');
//        }
//    });
//}



$('#SaveStatus').click(function () {
    var Enq_status = $('#Enq_status').val()
    var Enq_Remarks = $('#Enq_Remarks').val()
    var ID = $('#EnquiryID').val()
    $.ajax({
        type: "POST",
        data: {
            "Enq_status": Enq_status, "ID": ID, "Enq_Remarks": Enq_Remarks
        },
        url: "/Enquiry/saveStatus",
        success: function (data) {
            swal({
                title: "Status Updated",
                text: "Status Updated",
                icon: "success",
                button: "Okk",
            });
            $('#AddStatus').modal('hide');
        }
    })
})


function loadUsers() {
    $.ajax({
        type: "GET",
        url: "/Enquiry/loadEnqUsers",
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);
            var s = '<option value="-1">Please Select a User</option>';
            for (var i = 0; i < data.length; i++) {
                s += '<option value="' + data[i].id + '">' + data[i].UserName + '</option>';
            }
            $("#AssignTo").html("");
            $("#AssignTo").append(s)
        },
        error: function (e) {
            console.log(' fail');
        }
    });
}

//function loadRegSession() {
//    $.ajax({
//        type: "GET",
//        url: "/SetUp/loadsession",
//        contentType: "application/json",
//        datatype: "json",
//        success: function (data) {
//            var data = JSON.parse(data);
//            var s = '<option value="-1">Please Select Session</option>';
//            for (var i = 0; i < data.length; i++) {
//                s += '<option value="' + data[i].SessionID + '">' + data[i].SessionName + '</option>';
//            }
//            $("#RegSession").html("");
//            $("#RegSession").append(s)
//        },
//        error: function (e) {
//            console.log(' fail');
//        }
//    });
//}




var ids = 0;
function saveAction(id) {
    var AddActionId = $('#AddActionId').val(id)
    ids = AddActionId.val();
    swal({
        title: 'Are you sure?',
        text: 'You want to confirm this Enquiry?',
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
                url: "/Enquiry/saveActiondata",
                type: "POST",
                data: { "ids": AddActionId.val() },
                success: function (data) {
                    // 🔧 UPDATED: controller ab { result, error } object return karta hai
                    // (pehle plain int aata tha). Isliye ab data.result check karo, data nahi.
                    if (data.result > 0) {
                        swal({
                            icon: 'success',
                        });
                        loadEnquiryData();
                    }
                    else {
                        swal("Error", data.error || "Something went Wrong", 'error');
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

// Sends the enquiry data straight to the registration form (same idea as
// sending a registration to the admission form).
function ShareEnquiryToRegistration(id) {
    swal({
        title: 'Share to Registration?',
        text: 'The enquiry details (student, parents, class) will be carried into the registration form so you can enter the registration fee.',
        icon: 'info',
        buttons: {
            confirm: { text: 'Yes, share', value: true, visible: true, className: 'btn btn-primary', closeModal: true },
            cancel: { text: 'Cancel', value: null, visible: true, className: 'btn btn-default', closeModal: true }
        }
    }).then(function (result) {
        if (!result) return;
        $.ajax({
            url: '/Registration/ShareEnquiry',
            type: 'POST',
            data: { enqId: id },
            dataType: 'json',
            success: function (data) {
                if (data && data.regId > 0) {
                    window.location.href = '/Registration/Index?regId=' + data.regId;
                } else {
                    swal('Error', (data && data.error) ? data.error : 'Could not share this enquiry to registration.', 'error');
                }
            },
            error: function () {
                swal('Error', 'Could not share this enquiry to registration.', 'error');
            }
        });
    }).catch(function () { /* popup dismissed */ });
}




$('#DownloadenqPDFform').click(function () {
    var report = $('#DownloadenqPDFform').val()

    var url = window.location.origin + "/Enquiry/DownloadenqPDFform?report=" + report
    var windowName = "popUp";//$(this).attr("name");
    var windowSize = ["10", "500"]

    window.open(url, windowName, windowSize);

    event.preventDefault();
});

$('#DownloadenqPDF').click(function () {
    var ID = $('#EnquiryID').val()
    var report = $('#DownloadenqPDF').val()

    var url = window.location.origin + "/Enquiry/Enquirydownload?Id=" + ID + "&report=" + report
    var windowName = "popUp";//$(this).attr("name");
    var windowSize = ["10", "500"]

    window.open(url, windowName, windowSize);

    event.preventDefault();
});

$('#DownloadenqDOC').click(function () {
    var ID = $('#EnquiryID').val()
    var report = $('#DownloadenqDOC').val()

    var url = window.location.origin + "/Enquiry/Enquirydownload?Id=" + ID + "&report=" + report
    var windowName = "popUp";//$(this).attr("name");
    var windowSize = ["10", "500"]

    window.open(url, windowName, windowSize);

    event.preventDefault();
});






function loadEnqFollowUpGrid(id) {
    showLoader();
    $.ajax({
        type: "GET",
        url: "/Enquiry/loadEnqFollowUpGrid",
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
            $('#EnqFData').html(tr);
            $('#EnqFollowup').DataTable();
            hideLoader();

        },
        error: function (e) {
            console.log(' fail');
            hideLoader();

        }
    });
}

//function loadsessionAdm() {
//    $.ajax({
//        type: "GET",
//        url: "/SetUp/loadsession",
//        contentType: "application/json",
//        datatype: "json",
//        success: function (data) {
//            var data = JSON.parse(data);
//            var s = '<option value="-1">Please Select Session</option>';
//            for (var i = 0; i < data.length; i++) {
//                s += '<option value="' + data[i].SessionID + '">' + data[i].SessionName + '</option>';
//            }
//            $("#RegSession").html("");
//            $("#RegSession").append(s)
//        },
//        error: function (e) {
//            console.log(' fail');
//        }
//    });
//}

//function loadClassFilter() {

//    $.ajax({
//        type: "GET",
//        url: "/SetUp/loadClassData",
//        contentType: "application/json",
//        datatype: "json",
//        success: function (data) {
//            var data = JSON.parse(data);
//            var s = '<option value="-1">Please Select a Class</option>';
//            for (var i = 0; i < data.length; i++) {
//                s += '<option value="' + data[i].classId + '">' + data[i].ClassName + '</option>';
//            }
//            $("#Fclass").html("");
//            $("#Fclass").append(s)

//            $("#FFclass").html("");
//            $("#FFclass").append(s)
//        },
//        error: function (e) {
//            console.log(' fail');
//        }
//    });
//}

//function loadClassF(id) {
//    $.ajax({
//        type: "GET",
//        url: "/Enquiry/loadEnqClass",
//        contentType: "application/json",
//        datatype: "json",
//        data: { id: id },
//        success: function (data) {
//            var data = JSON.parse(data);
//            var s = '<option value="-1">Please Select a Class</option>';
//            for (var i = 0; i < data.length; i++) {
//                s += '<option value="' + data[i].classid + '">' + data[i].ClassName + '</option>';
//            }
//            $("#Fclass").html("");
//            $("#Fclass").append(s)
//        },
//        error: function (e) {
//            console.log(' fail');
//        }
//    });
//}
//function loadsessionF() {
//    $.ajax({
//        type: "GET",
//        url: "/SetUp/loadsession",
//        contentType: "application/json",
//        datatype: "json",
//        success: function (data) {
//            var data = JSON.parse(data);
//            var s = '<option value="-1">Please Select Session</option>';
//            for (var i = 0; i < data.length; i++) {
//                s += '<option value="' + data[i].SessionID + '">' + data[i].SessionName + '</option>';
//            }
//            $("#FSession").html("");
//            $("#FSession").append(s)

//            $("#FFSession").html("");
//            $("#FFSession").append(s)
//        },
//        error: function (e) {
//            console.log(' fail');
//        }
//    });
//}

//function loadStatusF() {
//    $.ajax({
//        type: "GET",
//        url: "/Enquiry/loadStatusEnqF",
//        contentType: "application/json",
//        datatype: "json",
//        success: function (data) {
//            var data = JSON.parse(data);
//            var s = '<option value="-1">Please Select a Status</option>';
//            for (var i = 0; i < data.length; i++) {
//                s += '<option value="' + data[i].ID + '">' + data[i].Status + '</option>';
//            }
//            $("#Fstatus").html("");
//            $("#Fstatus").append(s)
//        },
//        error: function (e) {
//            console.log(' fail');
//        }
//    });
//}

//function loadStreamF() {
//    $.ajax({
//        type: "GET",
//        url: "/Enquiry/loadStream",
//        contentType: "application/json",
//        datatype: "json",
//        success: function (data) {
//            var data = JSON.parse(data);
//            var s = '<option value="-1">Please Select a Stream</option>';
//            for (var i = 0; i < data.length; i++) {
//                s += '<option value="' + data[i].StreamID + '">' + data[i].StreamName + '</option>';
//            }
//            $("#FStream").html("");
//            $("#FStream").append(s)

//            $("#FFStream").html("");
//            $("#FFStream").append(s)
//        },
//        error: function (e) {
//            console.log(' fail');
//        }
//    });
//}
//function loadsectionF() {

//    $.ajax({
//        type: "POST",
//        url: "/SetUp/loadsectioData",
//        contentType: "application/json",
//        datatype: "json",
//        success: function (data) {
//            var data = JSON.parse(data);

//            var s = '<option value="-1">Please Select a section</option>';
//            for (var i = 0; i < data.length; i++) {
//                s += '<option value="' + data[i].SectionID + '">' + data[i].SectionName + '</option>';
//            }
//            $("#Fsection").html("");
//            $("#Fsection").append(s)

//        },
//        error: function (e) {
//            console.log(' fail');
//        }
//    });
//}
//function loadAdmStatusF() {
//    $.ajax({
//        type: "GET",
//        url: "/Enquiry/loadAdmStatus",
//        contentType: "application/json",
//        datatype: "json",
//        success: function (data) {
//            var data = JSON.parse(data);
//            var s = '<option value="-1">Please Select a Status</option>';
//            for (var i = 0; i < data.length; i++) {
//                s += '<option value="' + data[i].ID + '">' + data[i].Status + '</option>';
//            }
//            $("#FStatus").html("");
//            $("#FStatus").append(s)
//        },
//        error: function (e) {
//            console.log(' fail');
//        }
//    });
//}
//function loadSchoolWiseWingF() {
//    $.ajax({
//        type: "GET",
//        url: "/Enquiry/loadWingF",
//        contentType: "application/json",
//        datatype: "json",
//        success: function (data) {
//            var data = JSON.parse(data);
//            var s = '<option value="-1">Please Select a wing</option>';
//            for (var i = 0; i < data.length; i++) {
//                s += '<option value="' + data[i].id + '">' + data[i].wingName + '</option>';
//            }
//            $("#FWing").html("");
//            $("#FWing").append(s)
//        },
//        error: function (e) {
//            console.log(' fail');
//        }
//    });
//}
//function loadAdmissionCategory() {
//    $.ajax({
//        type: "GET",
//        url: "/Enquiry/loadAdmissionCategory",
//        contentType: "application/json",
//        datatype: "json",
//        success: function (data) {
//            var data = JSON.parse(data);
//            var s = '<option value="-1">Please Select a Status</option>';
//            for (var i = 0; i < data.length; i++) {
//                s += '<option value="' + data[i].CategoryID + '">' + data[i].CategoryName + '</option>';
//            }
//            $("#AdmissionCategory").html("");
//            $("#AdmissionCategory").append(s)
//        },
//        error: function (e) {
//            console.log(' fail');
//        }
//    });
//}
//function loadFAdmissionCategory() {
//    $.ajax({
//        type: "GET",
//        url: "/Enquiry/loadAdmissionCategory",
//        contentType: "application/json",
//        datatype: "json",
//        success: function (data) {
//            var data = JSON.parse(data);
//            var s = '<option value="-1">Please Select a Status</option>';
//            for (var i = 0; i < data.length; i++) {
//                s += '<option value="' + data[i].CategoryID + '">' + data[i].CategoryName + '</option>';
//            }
//            $("#FAdmissionCategory").html("");
//            $("#FAdmissionCategory").append(s)
//        },
//        error: function (e) {
//            console.log(' fail');
//        }
//    });
//}






$('#FilterEnq').click(function () {
    var FSession = getCookie('SelectedSessionId') || '0';
    var FStream = $('#FStream').val()
    var Fclass = $('#Fclass').val()
    var Fstatus = $('#Fstatus').val()
    var Source = $('#FSource').val()
    var SubSource = $('#FSubSource').val()
    var startDate = $('#startDate').val()
    var endDate = $('#endDate').val()
    var FEnqType = $('#FEnqType').val()
    var selectedIds = $("#ddlDynamicColumns").val();
    var columnIds = (selectedIds && selectedIds.length > 0) ? selectedIds.join(',') : null;
    showLoader();
    $.ajax({
        type: "POST",
        data: {
            "FSession": FSession, "FStream": FStream, "Fclass": Fclass, "Fstatus": Fstatus, "Source": Source, "SubSource": SubSource, "startDate": startDate, "endDate": endDate, "FEnqType": FEnqType, "selectedColumns": columnIds
        },
        url: "/Enquiry/EnquiryFilter",
            success: function (data1) {
                if ($.fn.DataTable.isDataTable('#EnquiryData')) {
                    $('#EnquiryData').DataTable().clear().destroy();
                    $('#EnquiryData tbody').empty();   // ✅ yahin clear karo
                }

                var response = JSON.parse(data1);
                var columns = response.Table;  // dataset1
                var columnsName = response.Table1;
                var data = response.Table2;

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
                $("#DynamicGridHeader").html(header);

                // --- Build Table Body ---
                var body = "";
                $.each(data, function (i, row) {
                    body += "<tr>";
                    // action column (static icons)
                    body += `<td>
                           <i class="fa fa-pencil" onclick="loadEnquiryMasterData('${row.ID}')" title="Edit"></i>&nbsp;
                           <i class="fa fa-plus" data-bs-toggle="modal" data-bs-target="#AddStatus" onclick="getStatusData('${row.ID}')" title="Status"></i>&nbsp;
                           <i class="fa fa-check" data-bs-toggle="modal" data-bs-target="#AddAction" onclick="saveAction('${row.ID}')" title="Action"></i>&nbsp;
                           <i class="fa fa-trash" onclick="RequestDeleteEnquiry('${row.ID}')" title="Request Delete (needs admin approval)" style="cursor:pointer;color:red;"></i><br/>
                           <i class="fa fa-print" data-bs-toggle="modal" data-bs-target="#DownloadEnq" onclick="getStatusData('${row.ID}')" title="Print Enquiry Form"></i>&nbsp;
                           <i class="fa fa-tasks" onclick="EnqFollowUp('${row.ID}')" title="Follow Up"></i>
                         </td>`;

                    $.each(columnsName, function (j, col) {
                        body += "<td>" + (row[col.ColumnName] || '') + "</td>";
                    });

             
                    body += "</tr>";
                });
                $("#DynamicGridBody").html(body);

                // Initialize DataTable
                $('#EnquiryData').DataTable({
                    scrollY: "400px",        // 👈 Only table data scrolls
                    scrollCollapse: true,    // collapse empty space if few rows
                    paging: true,            // keep pagination working
                    searching: true,         // (optional)
                    info: true,              // show "Showing 1 to 10 of X entries"
                    lengthChange: true       // "Show N entries" dropdown
                });
                $('#EnqFilterForm')[0].reset();
                hideLoader();
            }
        });
    });






// $('#FilterFollowUpEnq').click(function () {
//     var Fclass = $('#FFclass').val()
//     var FStream = $('#FFStream').val()
//     var startDate = $('#FromDate').val()
//     var endDate = $('#ToDate').val()
//     showLoader();
//     $.ajax({
//         type: "POST",
//         data: {
//             "Fclass": Fclass, "FStream": FStream, "startDate": startDate, "endDate": endDate
//         },
//         url: "/Enquiry/FilterFollowupEnq",
//         success: function (data) {
//             var data = JSON.parse(data);
//             var tr = "";
//             if (data.length > 0) {
//                 for (var i = 0; i < data.length; i++) {
//                     tr = tr + "<tr class='" + data[i].SNCDatee + "'>";
//                     tr = tr + "<td>" + data[i].EnquiryNo + "</td>";
//                     tr = tr + "<td>" + data[i].StudentName + "</td>";
//                     tr = tr + "<td>" + data[i].SDOB + "</td>";
//                     tr = tr + "<td>" + data[i].Stu_MobileNo + "</td>";
//                     tr = tr + "<td>" + data[i].SessionName + "</td>";
//                     tr = tr + "<td>" + data[i].StreamName + "</td>";
//                     tr = tr + "<td>" + data[i].ClassName + "</td>";
//                     tr = tr + "<td>" + data[i].FollowDatee + "</td>";
//                     tr = tr + "<td>" + data[i].AssignTo + "</td>";
//                     tr = tr + "<td>" + data[i].Purpose + "</td>";
//                     tr = tr + "<td>" + data[i].SNCDatee + "</td>";
//                     //tr = tr + "<td>" + data[i].EnquiryType + "</td>";
//                     //tr = tr + "<td>" + data[i].enqStatus + "</td>";

                 
//                     tr = tr + '<td><i class="fa fa-pencil" onclick="getDataFollowUpFEnquiry(\'' + data[i].ID + '\')" aria-hidden="true" title="Edit"   style="cursor:pointer;"></i>';

//                     tr = tr + "</tr>";
//                 }
//             }
//             else {
//                 tr = tr + "<tr style='text-align: center;'><td colspan='5'>No data found</td ></tr >";
//             }
//             $('#tbEnqFFollowUPE').html(tr);

//             var now = new Date();
//             var day = ("0" + now.getDate()).slice(-2);
//             var month = ("0" + (now.getMonth() + 1)).slice(-2);
//             var today = now.getFullYear() + "-" + (month) + "-" + (day);

//             var table = $("#FollowUPFilterE");

//             var rowLength = $("#FollowUPFilterE tr").length;
//             var rowNumber = 1;
//             var columnNumber = 10;
//             for (var i = 1; i < rowLength; i++) {
//                 var a = table[0].rows[rowNumber].cells[columnNumber].innerHTML;
//                 var b = '.' + a;
//                 if (today > a) {
//                     //var rowcolor = table[0].rows[rowNumber].cells[columnNumber].parentElement
//                     //$("" + b + "").css("background-color", "lightpink");
//                     table[0].rows[rowNumber].cells[columnNumber].parentElement.style.backgroundColor = "lightpink";

//                 }
//                 else if (today < a) {
//                     //var rowcolor = table[0].rows[rowNumber].cells[columnNumber].parentElement
//                     //$("" + b + "").css("background-color", "green");
//                     table[0].rows[rowNumber].cells[columnNumber].parentElement.style.backgroundColor = "green";

//                 }
//                 else {
//                     //var rowcolor = table[0].rows[rowNumber].cells[columnNumber].parentElement
//                     //$("" + b + "").css("background-color", "white");
//                     table[0].rows[rowNumber].cells[columnNumber].parentElement.style.backgroundColor = "white";

//                 }
//                 rowNumber++;
//             }
//             $('#FollowUPFilterE').DataTable();
//             $('#FromDate').val("")
//             $('#ToDate').val("")
//             hideLoader();

//         },
//         error: function (e) {
//             console.log(' fail');
//             hideLoader();

//         }
//     })


// })


// function loadFollowUpFEnquiry() {
//     showLoader();
//     $.ajax({
//         type: "GET",
//         url: "/Enquiry/loadFollowUpFEnquiry",
//         contentType: "application/json",
//         datatype: "json",
//         success: function (data) {
//             var data = JSON.parse(data);
//             var tr = "";
//             if (data.length > 0) {
//                 for (var i = 0; i < data.length; i++) {
//                     tr = tr + "<tr>";
//                     tr = tr + "<td>" + (data[i].EnquiryNo || '') + "</td>";
//                     tr = tr + "<td>" + (data[i].StudentName || '') + "</td>";
//                     tr = tr + "<td>" + (data[i].SDOB || '') + "</td>";
//                     tr = tr + "<td>" + (data[i].Stu_MobileNo || '') + "</td>";
//                     tr = tr + "<td>" + (data[i].SessionName || '') + "</td>";
//                     tr = tr + "<td>" + (data[i].StreamName || '') + "</td>";
//                     tr = tr + "<td>" + (data[i].ClassName || '') + "</td>";
//                     tr = tr + "<td>" + (data[i].FollowDate || '') + "</td>";
//                     tr = tr + "<td>" + (data[i].AssignTo || '') + "</td>";
//                     tr = tr + "<td>" + (data[i].Purpose || '') + "</td>";
//                     tr = tr + "<td>" + (data[i].SNCDate || '') + "</td>";
//                     tr = tr + '<td><i class="fa fa-pencil" onclick="getDataFollowUpFEnquiry(\'' + data[i].ID + '\')" aria-hidden="true" title="Edit" style="cursor:pointer;"></i></td>';
//                     tr = tr + "</tr>";
//                 }
//             }
//             // 👇 data.length == 0 case mein KUCH bhi tbody mein mat daalo — DataTable khud "No data available" dikha dega

//             $('#tbEnqFFollowUPE').html(tr);
//             $('#FollowUPFilterE').DataTable({
//                 destroy: true,
//                 language: {
//                     emptyTable: "No data found"
//                 }
//             });
//             hideLoader();
//         },
//         error: function (e) {
//             console.log(' fail');
//             hideLoader();
//         }
//     });
// }



function loadFollowUpFEnquiry() {
    showLoader();
    $.ajax({
        type: "GET",
        url: "/Enquiry/loadFollowUpFEnquiry",
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);
            var tr = "";

            var now = new Date();
            var day = ("0" + now.getDate()).slice(-2);
            var month = ("0" + (now.getMonth() + 1)).slice(-2);
            var today = now.getFullYear() + "-" + (month) + "-" + (day);

            if (data.length > 0) {
                for (var i = 0; i < data.length; i++) {
                    var status = "";
                    var followDate = data[i].FollowDate ? data[i].FollowDate.substring(0, 10) : "";
                    if (followDate) {
                        if (followDate < today) {
                            status = "Overdue";
                        } else if (followDate > today) {
                            status = "Future";
                        } else {
                            status = "Today";
                        }
                    }

                    tr = tr + "<tr data-status='" + status + "'>";
                    tr = tr + "<td>" + (data[i].EnquiryNo || '') + "</td>";
                    tr = tr + "<td>" + (data[i].StudentName || '') + "</td>";
                    tr = tr + "<td>" + (data[i].SDOB || '') + "</td>";
                    tr = tr + "<td>" + (data[i].Stu_MobileNo || '') + "</td>";
                    tr = tr + "<td>" + (data[i].SessionName || '') + "</td>";
                    tr = tr + "<td>" + (data[i].StreamName || '') + "</td>";
                    tr = tr + "<td>" + (data[i].ClassName || '') + "</td>";
                    tr = tr + "<td>" + (data[i].FollowDate || '') + "</td>";
                    tr = tr + "<td>" + (data[i].AssignTo || '') + "</td>";
                    tr = tr + "<td>" + (data[i].Purpose || '') + "</td>";
                    tr = tr + "<td>" + (data[i].SNCDate || '') + "</td>";
                    tr = tr + '<td><i class="fa fa-pencil" onclick="getDataFollowUpFEnquiry(\'' + data[i].ID + '\')" aria-hidden="true" title="Edit" style="cursor:pointer;"></i>'
                            + '&nbsp;<i class="fa fa-check" onclick="ShareEnquiryToRegistration(\'' + data[i].ID + '\')" aria-hidden="true" title="Send to Registration" style="cursor:pointer;color:green;"></i>'
                            + '&nbsp;<i class="fa fa-trash" onclick="RequestDeleteEnquiry(\'' + data[i].ID + '\')" aria-hidden="true" title="Delete Enquiry (needs admin permission + reason)" style="cursor:pointer;color:red;"></i></td>';
                    tr = tr + "</tr>";
                }
            }

            $('#tbEnqFFollowUPE').html(tr);
            // DataTables is not loaded on every page that reuses this script.
            if ($.fn.DataTable && $('#FollowUPFilterE').length) {
                $('#FollowUPFilterE').DataTable({
                    destroy: true,
                    language: {
                        emptyTable: "No data found"
                    }
                });
            }
            hideLoader();
        },
        error: function (e) {
            console.log(' fail');
            hideLoader();
        }
    });
}




var activeFollowUpFilter = null;
var followUpFilterRegistered = false;

function registerFollowUpFilter() {
    if (followUpFilterRegistered) return;
    if (typeof $.fn.dataTable === 'undefined') return; // library abhi load nahi hui, skip karo

    $.fn.dataTable.ext.search.push(
        function (settings, data, dataIndex) {
            if (settings.nTable.id !== 'FollowUPFilterE') {
                return true;
            }
            if (!activeFollowUpFilter) {
                return true;
            }
            var row = settings.aoData[dataIndex].nTr;
            var rowStatus = $(row).attr('data-status');
            return rowStatus === activeFollowUpFilter;
        }
    );

    followUpFilterRegistered = true;
}

$('#badgeOverdue').click(function () {
    registerFollowUpFilter();
    activeFollowUpFilter = (activeFollowUpFilter === 'Overdue') ? null : 'Overdue';
    $('#FollowUPFilterE').DataTable().draw();
    updateBadgeActiveState();
});

$('#badgeToday').click(function () {
    registerFollowUpFilter();
    activeFollowUpFilter = (activeFollowUpFilter === 'Today') ? null : 'Today';
    $('#FollowUPFilterE').DataTable().draw();
    updateBadgeActiveState();
});

$('#badgeFuture').click(function () {
    registerFollowUpFilter();
    activeFollowUpFilter = (activeFollowUpFilter === 'Future') ? null : 'Future';
    $('#FollowUPFilterE').DataTable().draw();
    updateBadgeActiveState();
});

function updateBadgeActiveState() {
    $('#badgeOverdue, #badgeToday, #badgeFuture').removeClass('badge-active');
    if (activeFollowUpFilter === 'Overdue') $('#badgeOverdue').addClass('badge-active');
    if (activeFollowUpFilter === 'Today') $('#badgeToday').addClass('badge-active');
    if (activeFollowUpFilter === 'Future') $('#badgeFuture').addClass('badge-active');
}



$('#FilterFollowUpEnq').click(function () {
    var Fclass = $('#FFclass').val()
    var FStream = $('#FFStream').val()
    var startDate = $('#FromDate').val()
    var endDate = $('#ToDate').val()
    showLoader();
    $.ajax({
        type: "POST",
        data: {
            "Fclass": Fclass, "FStream": FStream, "startDate": startDate, "endDate": endDate
        },
        url: "/Enquiry/FilterFollowupEnq",
        success: function (data) {
            var data = JSON.parse(data);
            var tr = "";

            var now = new Date();
            var day = ("0" + now.getDate()).slice(-2);
            var month = ("0" + (now.getMonth() + 1)).slice(-2);
            var today = now.getFullYear() + "-" + (month) + "-" + (day);

            if (data.length > 0) {
                for (var i = 0; i < data.length; i++) {
                    var rowStyle = "";
                    var followDate = data[i].SNCDatee;
                    if (followDate) {
                        if (today > followDate) {
                            rowStyle = "style='background-color:lightpink;'";
                        } else if (today < followDate) {
                            rowStyle = "style='background-color:lightgreen;'";
                        } else {
                            rowStyle = "style='background-color:white;'";
                        }
                    }

                    tr = tr + "<tr " + rowStyle + ">";
                    tr = tr + "<td>" + (data[i].EnquiryNo || '') + "</td>";
                    tr = tr + "<td>" + (data[i].StudentName || '') + "</td>";
                    tr = tr + "<td>" + (data[i].SDOB || '') + "</td>";
                    tr = tr + "<td>" + (data[i].Stu_MobileNo || '') + "</td>";
                    tr = tr + "<td>" + (data[i].SessionName || '') + "</td>";
                    tr = tr + "<td>" + (data[i].StreamName || '') + "</td>";
                    tr = tr + "<td>" + (data[i].ClassName || '') + "</td>";
                    tr = tr + "<td>" + (data[i].FollowDatee || '') + "</td>";
                    tr = tr + "<td>" + (data[i].AssignTo || '') + "</td>";
                    tr = tr + "<td>" + (data[i].Purpose || '') + "</td>";
                    tr = tr + "<td>" + (data[i].SNCDatee || '') + "</td>";
                    tr = tr + '<td><i class="fa fa-pencil" onclick="getDataFollowUpFEnquiry(\'' + data[i].ID + '\')" aria-hidden="true" title="Edit" style="cursor:pointer;"></i>'
                            + '&nbsp;<i class="fa fa-check" onclick="ShareEnquiryToRegistration(\'' + data[i].ID + '\')" aria-hidden="true" title="Send to Registration" style="cursor:pointer;color:green;"></i>'
                            + '&nbsp;<i class="fa fa-trash" onclick="RequestDeleteEnquiry(\'' + data[i].ID + '\')" aria-hidden="true" title="Delete Enquiry (needs admin permission + reason)" style="cursor:pointer;color:red;"></i></td>';
                    tr = tr + "</tr>";
                }
            }
            // 👇 yahan bhi khali chhodo agar 0 records hon

            $('#tbEnqFFollowUPE').html(tr);
            if ($.fn.DataTable && $('#FollowUPFilterE').length) {
                $('#FollowUPFilterE').DataTable({
                    destroy: true,
                    language: {
                        emptyTable: "No data found"
                    }
                });
            }
            $('#FromDate').val("");
            $('#ToDate').val("");
            hideLoader();
        },
        error: function (e) {
            console.log(' fail');
            hideLoader();
        }
    });
});


function removeTR(e)
{
    e.parentElement.parentElement.remove()
}





function AllEnquiryGridColumn() {
    $.ajax({
        type: "GET",
        url: "/Enquiry/GetEnquiryGrid",
        success: function (data) {
            var s = '';
            for (var i = 0; i < data.length; i++) {
                s += '<option value="' + data[i].columnID + '">' + data[i].columnName + '</option>';
            }
            $("#ddlDynamicColumns").html("");
            $("#ddlDynamicColumns").append(s)

        },
        error: function (e) {
            console.log(' fail');
        }
    });
}


$('#GridEnq').click(function () {
    var FSession = getCookie('SelectedSessionId') || '0';
    var FStream = $('#FStream').val()
    var Fclass = $('#Fclass').val()
    var Fstatus = $('#Fstatus').val()
    var Source = $('#FSource').val()
    var SubSource = $('#FSubSource').val()
    var startDate = $('#startDate').val()
    var endDate = $('#endDate').val()
    var FEnqType = $('#FEnqType').val()
    showLoader();
    $.ajax({
        type: "POST",
        data: {
            "FSession": FSession, "FStream": FStream, "Fclass": Fclass, "Fstatus": Fstatus, "Source": Source, "SubSource": SubSource, "startDate": startDate, "endDate": endDate, "FEnqType": FEnqType
        },
        url: "/Enquiry/EnquiryFilter",
            success: function (data) {
                var data = JSON.parse(data);
                var tr = "";
                if (data.length > 0) {
                    for (var i = 0; i < data.length; i++) {
                        tr = tr + "<tr>";
                        tr = tr + "<td>" + data[i].EnqNo + "</td>";
                        tr = tr + "<td>" + data[i].DateOfEnquiry + "</td>";
                        tr = tr + "<td>" + data[i].SessionName + "</td>";
                        tr = tr + "<td>" + data[i].StudentName + "</td>";
                        tr = tr + "<td>" + data[i].ClassName + "</td>";
                        tr = tr + "<td>" + data[i].Stu_FName + "</td>";
                        tr = tr + "<td>" + data[i].Stu_MName + "</td>";
                        tr = tr + "<td>" + data[i].Stu_MobileNo + "</td>";
                        tr = tr + "<td>" + data[i].Status + "</td>";
                        tr = tr + '<td><i class="fa fa-pencil" onclick="loadEnquiryMasterData(\'' + data[i].ID + '\')" aria-hidden="true" title="Edit"   style="cursor:pointer;"></i>&nbsp;&nbsp;&nbsp;&nbsp;<i data-bs-toggle="modal" data-bs-target="#AddStatus" class="fa fa-plus" onclick="getStatusData(\'' + data[i].ID + '\')" style="cursor:pointer;"  aria-hidden="true" title="Status"></i>&nbsp;&nbsp;&nbsp;&nbsp;<i data-bs-toggle="modal" data-bs-target="#AddAction" class="fa fa-check" onclick="saveAction(\'' + data[i].ID + '\')" style="cursor:pointer;"   aria-hidden="true" title="Action"></i><br><i data-bs-toggle="modal" data-bs-target="#DownloadEnq" class="fa fa-print"  onclick="getStatusData(\'' + data[i].ID + '\')"  style="cursor:pointer;" aria-hidden="true" title="Print Enquiry Form"></i>&nbsp;&nbsp;&nbsp;&nbsp;<i class="fa fa-tasks" onclick="EnqFollowUp(\'' + data[i].ID + '\')" aria-hidden="true" title="Follow Up"  style="cursor:pointer;"></i></td>';

                        tr = tr + "</tr>";
                    }
                }
                else {
                    tr = tr + "<tr style='text-align: center;'><td colspan='5'>No data found</td ></tr >";
                }
                $('#tbData1').html(tr);

                $('#EnquiryData').DataTable({
                    scrollY: "400px",        // 👈 Only table data scrolls
                    scrollCollapse: true,    // collapse empty space if few rows
                    paging: true,            // keep pagination working
                    searching: true,         // (optional)
                    info: true,              // show "Showing 1 to 10 of X entries"
                    lengthChange: true       // "Show N entries" dropdown
                });
                $('#EnqFilterForm')[0].reset();
                hideLoader();
            }
        });
    });

/* ============================================================
   ENQUIRY DELETE REQUESTS
   Nobody deletes an enquiry directly any more. The user must give a
   specific reason, the request reaches the admin, and only an admin
   approval actually removes the enquiry (soft delete: IsActive = 0).
   ============================================================ */
function escapeEnqHtml(value) {
    return $('<div>').text(value == null ? '' : value).html();
}

function openEnqBootstrapModal(id) {
    var el = document.getElementById(id);
    if (!el) return;
    if (window.bootstrap && window.bootstrap.Modal) {
        window.bootstrap.Modal.getOrCreateInstance(el).show();
        return;
    }
    if (window.jQuery && $('#'.concat(id)).modal) { $('#' + id).modal('show'); }
}

function closeEnqBootstrapModal(id) {
    var el = document.getElementById(id);
    if (!el) return;
    if (window.bootstrap && window.bootstrap.Modal) {
        window.bootstrap.Modal.getOrCreateInstance(el).hide();
        return;
    }
    if (window.jQuery && $('#'.concat(id)).modal) { $('#' + id).modal('hide'); }
}

// Is the logged-in user allowed to verify/reject requests?
function isEnquiryDeleteAdmin() {
    var flag = $('#btnDeleteRequests').data('admin');
    return flag === true || flag === 'true';
}

// The Enquiry FollowUp grid has to be reloaded after a request is raised or an
// admin approves it, so the deleted enquiry disappears from it.
function RefreshFollowUpGrid() {
    if ($('#tbEnqFFollowUPE').length && typeof loadFollowUpFEnquiry === 'function') {
        loadFollowUpFEnquiry();
    }
}

// Trash icon click - collect the mandatory reason first.
function RequestDeleteEnquiry(id) {
    if (!id) return;

    $('#DeleteRequestEnquiryID').val(id);
    $('#DeleteRequestEnquiryNo').text('#' + id);
    $('#DeleteRequestStudent').text('-');
    $('#DeleteRequestReason').val('');
    $('#DeleteRequestError').hide().text('');
    $('#SubmitDeleteRequest').prop('disabled', false).text('Send Request');

    openEnqBootstrapModal('DeleteRequestModal');

    // Fill in the enquiry no / student name and warn when a request is already pending.
    $.ajax({
        type: 'GET',
        url: '/Enquiry/GetEnquiryDeleteInfo',
        data: { id: id },
        success: function (res) {
            var data = (res && typeof res === 'object') ? res : {};
            if (!data.success) return;
            $('#DeleteRequestEnquiryNo').text(data.enqNo || ('#' + id));
            $('#DeleteRequestStudent').text(data.studentName || '-');
            if (data.hasPendingRequest) {
                $('#DeleteRequestError').text('A delete request for this enquiry is already pending with the admin.').show();
                $('#SubmitDeleteRequest').prop('disabled', true);
            }
        }
    });
}

function SubmitDeleteRequest() {
    var id = $('#DeleteRequestEnquiryID').val();
    var reason = $.trim($('#DeleteRequestReason').val() || '');

    if (!id) return;
    if (reason.length < 10) {
        $('#DeleteRequestError').text('Please enter a specific reason (at least 10 characters).').show();
        $('#DeleteRequestReason').focus();
        return;
    }

    var $btn = $('#SubmitDeleteRequest');
    var original = $btn.text();
    $btn.prop('disabled', true).text('Sending...');
    $('#DeleteRequestError').hide().text('');

    $.ajax({
        type: 'POST',
        url: '/Enquiry/RequestEnquiryDelete',
        data: { id: id, reason: reason },
        success: function (res) {
            var data = (res && typeof res === 'object') ? res : {};
            $btn.prop('disabled', false).text(original);
            if (data.success) {
                closeEnqBootstrapModal('DeleteRequestModal');
                if (typeof swal === 'function') { swal('Request sent', data.message || 'Delete request sent to the admin.', 'success'); }
                else { alert(data.message || 'Delete request sent to the admin.'); }
                if (typeof loadEnquiryData === 'function') loadEnquiryData();
                RefreshFollowUpGrid();
                RefreshDeleteRequestBadge();
            } else {
                $('#DeleteRequestError').text(data.message || 'Unable to send the delete request.').show();
            }
        },
        error: function () {
            $btn.prop('disabled', false).text(original);
            $('#DeleteRequestError').text('Something went wrong while sending the delete request.').show();
        }
    });
}

// "Delete Requests" button - admins verify, everyone sees his own requests.
function OpenDeleteRequests() {
    var admin = isEnquiryDeleteAdmin();
    $('#DeleteRequestsListTitle').text(admin ? 'Enquiry Delete Requests (Admin Verification)' : 'My Enquiry Delete Requests');
    $('#DeleteRequestActionHead').toggle(admin);
    $('#DeleteRequestsBody').html('<tr><td colspan="8" class="text-center">Loading...</td></tr>');
    $('#DeleteRequestsEmpty').hide();
    openEnqBootstrapModal('DeleteRequestsListModal');
    LoadDeleteRequests();
}

function LoadDeleteRequests() {
    $.ajax({
        type: 'GET',
        url: '/Enquiry/GetEnquiryDeleteRequests',
        success: function (res) {
            var data = (res && typeof res === 'object') ? res : {};
            var rows = data.requests || [];
            var admin = data.isAdmin === true || isEnquiryDeleteAdmin();
            RenderDeleteRequests(rows, admin);
            UpdateDeleteRequestBadge(rows);
        },
        error: function () {
            $('#DeleteRequestsBody').html('<tr><td colspan="8" class="text-center text-danger">Unable to load delete requests.</td></tr>');
        }
    });
}

function RenderDeleteRequests(rows, admin) {
    var body = '';
    $.each(rows || [], function (i, r) {
        var status = (r.Status || '').toString();
        var statusLower = status.toLowerCase();
        var statusClass = statusLower === 'pending' ? 'bg-warning text-dark'
            : (statusLower === 'approved' ? 'bg-success' : 'bg-danger');

        // Approve / Reject only exist for an admin on a still pending request.
        var action = '<span class="text-muted">-</span>';
        if (admin && statusLower === 'pending') {
            action = '<button type="button" class="btn btn-xs btn-success me-1" onclick="ReviewDeleteRequest(' + r.RequestID + ', true)"><i class="fa fa-check"></i> Approve</button>' +
                     '<button type="button" class="btn btn-xs btn-danger" onclick="ReviewDeleteRequest(' + r.RequestID + ', false)"><i class="fa fa-times"></i> Reject</button>';
        }

        body += '<tr>';
        body += '<td>' + escapeEnqHtml(r.RecordNo || r.EnqNo || ('#' + r.RecordID)) + '</td>';
        body += '<td>' + escapeEnqHtml(r.StudentName) + '</td>';
        body += '<td>' + escapeEnqHtml(r.ClassName) + '</td>';
        body += '<td>' + escapeEnqHtml(r.RequestedByEmail) + '</td>';
        body += '<td>' + escapeEnqHtml(r.Reason) + '</td>';
        body += '<td>' + escapeEnqHtml(r.RequestedOn) + '</td>';
        body += '<td><span class="badge ' + statusClass + '">' + escapeEnqHtml(status) + '</span>' +
                (r.ReviewRemarks ? '<br/><small class="text-muted">' + escapeEnqHtml(r.ReviewRemarks) + '</small>' : '') +
                (r.ReviewedByEmail ? '<br/><small class="text-muted">by ' + escapeEnqHtml(r.ReviewedByEmail) + '</small>' : '') + '</td>';
        if (admin) body += '<td>' + action + '</td>';
        body += '</tr>';
    });

    if (!body) {
        $('#DeleteRequestsBody').empty();
        $('#DeleteRequestsEmpty').show();
    } else {
        $('#DeleteRequestsEmpty').hide();
        $('#DeleteRequestsBody').html(body);
    }
}

// Admin verification: approve removes the enquiry, reject leaves it untouched.
function ReviewDeleteRequest(requestId, approve) {
    var remarks = window.prompt(approve
        ? 'Approve deletion of this enquiry? Remarks (optional):'
        : 'Please enter the reason for rejecting this delete request:');

    if (remarks === null) return;                 // cancelled
    remarks = $.trim(remarks || '');
    if (!approve && !remarks) { alert('A rejection reason is required.'); return; }
    if (approve && !window.confirm('The enquiry will be removed from the list. Continue?')) return;

    $.ajax({
        type: 'POST',
        url: '/Enquiry/ReviewEnquiryDeleteRequest',
        data: { requestId: requestId, approve: approve, remarks: remarks },
        success: function (res) {
            var data = (res && typeof res === 'object') ? res : {};
            if (data.success) {
                if (typeof swal === 'function') { swal(approve ? 'Approved' : 'Rejected', data.message || '', 'success'); }
                else { alert(data.message || ''); }
                LoadDeleteRequests();
                if (typeof loadEnquiryData === 'function') loadEnquiryData();
                RefreshFollowUpGrid();
            } else {
                alert(data.message || 'Unable to process the delete request.');
            }
        },
        error: function (xhr) {
            var msg = 'Unable to process the delete request.';
            try { if (xhr.responseJSON && xhr.responseJSON.message) msg = xhr.responseJSON.message; } catch (e) { }
            alert(msg);
        }
    });
}

function UpdateDeleteRequestBadge(rows) {
    var $badge = $('#deleteRequestBadge');
    if (!$badge.length) return;

    var pending = 0;
    $.each(rows || [], function (i, r) {
        if ((r.Status || '').toString().toLowerCase() === 'pending') pending++;
    });

    if (pending > 0) { $badge.text(pending).show(); } else { $badge.hide(); }
}

function RefreshDeleteRequestBadge() {
    if (!$('#btnDeleteRequests').length) return;
    $.ajax({
        type: 'GET',
        url: '/Enquiry/GetEnquiryDeleteRequests',
        success: function (res) {
            var data = (res && typeof res === 'object') ? res : {};
            UpdateDeleteRequestBadge(data.requests || []);
        }
    });
}

// Wire the delete-request controls only on the Enquiry page.
$(document).ready(function () {
    if (!$('#btnDeleteRequests').length) return;

    RefreshDeleteRequestBadge();
    $('#btnDeleteRequests').on('click', OpenDeleteRequests);
    $('#SubmitDeleteRequest').on('click', SubmitDeleteRequest);
});

/* ============================================================
   ENQUIRY DISCOUNT
   A discount can be marked allowed and entered on the enquiry form.
   Unless an Admin / Super Admin is saving it, it is stored as Pending and
   must be confirmed from the "Discount Approvals" queue.
   ============================================================ */

// Show / hide the amount and reason fields for Student 1.
function ToggleEnquiryDiscountFields() {
    var on = $('#DiscountAllowed').is(':checked');
    $('#discountAmountWrap, #discountReasonWrap').toggle(on);
}

function RenderEnquiryDiscountStatus(discount) {
    var $info = $('#DiscountStatusInfo');
    if (!$info.length) return;

    if (!discount || !discount.allowDiscount) {
        $info.empty();
        return;
    }

    var status = (discount.status || '').toString();
    var lower = status.toLowerCase();
    var cls = lower === 'approved' ? 'text-success'
        : (lower === 'pending' ? 'text-warning' : 'text-danger');
    var msg = '';

    if (lower === 'approved') {
        msg = 'Discount approved' + (discount.approvedBy ? ' by ' + discount.approvedBy : '') + '.';
    } else if (lower === 'pending') {
        msg = 'Waiting for Admin / Super Admin approval.';
    } else if (lower === 'rejected') {
        msg = 'Discount was rejected' + (discount.approvalRemarks ? ': ' + discount.approvalRemarks : '.') + ' A new request will be sent.';
    }

    $info.removeClass('text-success text-warning text-danger').addClass(cls).text(msg);
}

// Load the saved discount when an enquiry is opened for editing.
function LoadEnquiryDiscount(id) {
    if (!id) return;

    $.ajax({
        type: 'GET',
        url: '/Enquiry/GetEnquiryDiscount',
        data: { id: id },
        success: function (res) {
            var discount = (res && res.discount) ? res.discount : null;

            $('#DiscountAllowed').prop('checked', !!(discount && discount.allowDiscount));
            $('#DiscountAmount').val(discount && discount.allowDiscount ? discount.amount : 0);
            $('#DiscountReason').val(discount && discount.allowDiscount ? (discount.reason || '') : '');
            ToggleEnquiryDiscountFields();
            RenderEnquiryDiscountStatus(discount);
        },
        error: function () {
            $('#DiscountAllowed').prop('checked', false);
            $('#DiscountAmount').val(0);
            $('#DiscountReason').val('');
            ToggleEnquiryDiscountFields();
            RenderEnquiryDiscountStatus(null);
        }
    });
}

// "Discount Approvals" queue (Admin / Super Admin).
function OpenEnquiryDiscountRequests() {
    $('#DiscountRequestsBody').html('<tr><td colspan="8" class="text-center">Loading...</td></tr>');
    $('#DiscountRequestsEmpty').hide();
    openEnqBootstrapModal('DiscountRequestsListModal');
    LoadEnquiryDiscountRequests();
}

function LoadEnquiryDiscountRequests() {
    $.ajax({
        type: 'GET',
        url: '/Enquiry/GetEnquiryDiscountRequests',
        success: function (res) {
            var data = (res && typeof res === 'object') ? res : {};
            RenderEnquiryDiscountRequests(data.requests || []);
            UpdateEnquiryDiscountBadge(data.requests || []);
        },
        error: function () {
            $('#DiscountRequestsBody').html('<tr><td colspan="8" class="text-center text-danger">Unable to load discount requests.</td></tr>');
        }
    });
}

function RenderEnquiryDiscountRequests(rows) {
    var body = '';
    $.each(rows || [], function (i, r) {
        body += '<tr>';
        body += '<td>' + escapeEnqHtml(r.EnqNo || ('#' + r.EnquiryID)) + '</td>';
        body += '<td>' + escapeEnqHtml(r.StudentName) + '</td>';
        body += '<td>' + escapeEnqHtml(r.ClassName) + '</td>';
        body += '<td class="text-end">₹' + Number(r.DiscountAmount || 0).toLocaleString() + '</td>';
        body += '<td>' + escapeEnqHtml(r.Reason) + '</td>';
        body += '<td>' + escapeEnqHtml(r.RequestedBy) + '</td>';
        body += '<td>' + escapeEnqHtml(r.RequestedOn) + '</td>';
        body += '<td class="text-nowrap">' +
                '<button type="button" class="btn btn-xs btn-success me-1" onclick="ReviewEnquiryDiscountRequest(' + r.EnquiryID + ', true)"><i class="fa fa-check"></i> Approve</button>' +
                '<button type="button" class="btn btn-xs btn-danger" onclick="ReviewEnquiryDiscountRequest(' + r.EnquiryID + ', false)"><i class="fa fa-times"></i> Reject</button>' +
                '</td>';
        body += '</tr>';
    });

    if (!body) {
        $('#DiscountRequestsBody').empty();
        $('#DiscountRequestsEmpty').show();
    } else {
        $('#DiscountRequestsEmpty').hide();
        $('#DiscountRequestsBody').html(body);
    }
}

function ReviewEnquiryDiscountRequest(id, approve) {
    var remarks = window.prompt(approve
        ? 'Confirm this discount? Remarks (optional):'
        : 'Why is this discount being refused?', '');
    if (remarks === null) return;
    remarks = $.trim(remarks || '');
    if (!approve && !remarks) { alert('A reason is required to refuse the discount.'); return; }

    $.ajax({
        type: 'POST',
        url: '/Enquiry/ReviewEnquiryDiscount',
        data: { id: id, approve: approve, remarks: remarks },
        success: function (res) {
            var data = (res && typeof res === 'object') ? res : {};
            if (data.success) {
                if (typeof swal === 'function') { swal(approve ? 'Approved' : 'Rejected', data.message || '', 'success'); }
                else { alert(data.message || ''); }
                LoadEnquiryDiscountRequests();
                if (typeof loadEnquiryData === 'function') loadEnquiryData();
            } else {
                alert(data.message || 'Unable to process the discount request.');
            }
        },
        error: function (xhr) {
            var msg = 'Unable to process the discount request.';
            try { if (xhr.responseJSON && xhr.responseJSON.message) msg = xhr.responseJSON.message; } catch (e) { }
            alert(msg);
        }
    });
}

function UpdateEnquiryDiscountBadge(rows) {
    var $badge = $('#discountRequestBadge');
    if (!$badge.length) return;
    var pending = (rows || []).length;
    if (pending > 0) { $badge.text(pending).show(); } else { $badge.hide(); }
}

function RefreshEnquiryDiscountBadge() {
    if (!$('#btnDiscountRequests').length) return;
    $.ajax({
        type: 'GET',
        url: '/Enquiry/GetEnquiryDiscountRequests',
        success: function (res) {
            var data = (res && typeof res === 'object') ? res : {};
            UpdateEnquiryDiscountBadge(data.requests || []);
        }
    });
}

$(document).ready(function () {
    $('#DiscountAllowed').on('change', ToggleEnquiryDiscountFields);
    ToggleEnquiryDiscountFields();

    if ($('#btnDiscountRequests').length) {
        RefreshEnquiryDiscountBadge();
        $('#btnDiscountRequests').on('click', OpenEnquiryDiscountRequests);
    }
});