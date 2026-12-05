// $("#btnSeatSave").click(function () {
//     var Session = $('#Session').val();
//     var Aclass = $('#Aclass').val();
//     var selectedCategories = $('#AdmissionCategory').val();
//     if (Session == -1) {
//         $('#Session').css('border-color', 'red');
//         swal("Error", "Please select session", 'error');
//     }
//     else if (Aclass == -1) {
//         $('#Aclass').css('border-color', 'red');
//         swal("Error", "Please select Class", 'error');
//     } else if (!selectedCategories || selectedCategories.length == 0) {
//         $('#AdmissionCategory').css('border-color', 'red');
//         swal("Error", "Please select Admission Category", 'error');
//     }
//     else {
//         var categoriesStr = selectedCategories.join(",");
//         if ($("#hdnAdmissionCategory").length == 0) {
//             $("#formSeatAllocation").append('<input type="hidden" id="hdnAdmissionCategory" name="hdnAdmissionCategory" />');
//         }
//         $("#hdnAdmissionCategory").val(categoriesStr);
//         $("#formSeatAllocation").submit();
//     }
// })


// function loadSchoolData() {
//     showLoader();
//     $.ajax({
//         type: "GET",
//         url: "/SetUp/loadSchoolData",
//         contentType: "application/json",
//         datatype: "json",
//         success: function (data) {
//             var data = JSON.parse(data);
//             var tr = "";
//             for (var i = 0; i < data.length; i++) {
//                 tr = tr + "<tr>";
//                 tr = tr + '<td><i class="fa fa-pencil" onclick="loadSchoolMasterData(\'' + data[i].schoolid + '\')" aria-hidden="true" title="Edit"   style="cursor: pointer;"></i>&nbsp;&nbsp;&nbsp;&nbsp;<i class="fa fa-cog" onclick="setupSchool(\'' + data[i].schoolid + '\')" aria-hidden="true" title="setup" data-bs-toggle="modal" data-bs-target="#staticBackdrop" style="cursor: pointer;"></i>&nbsp;&nbsp;&nbsp;&nbsp;<i class="fa fa-tasks" onclick="asignUsers(\'' + data[i].schoolid + '\')" aria-hidden="true" title="Asign users to schhol"  style="cursor:pointer;"></i></td>';
//                 tr = tr + "<td>" + data[i].SchoolName + "</td>";
//                 tr = tr + "<td>" + data[i].SchoolAddress1 + "</td>";
//                 tr = tr + "<td>" + data[i].SchoolCode + "</td>";
//                 tr = tr + "<td>" + data[i].BranchName + "</td>";
//                 tr = tr + "</tr>";
//             }
//             $('#tbData').html(tr);
//             $('#schoolDetails').DataTable({
//                 destroy: true,
//                 language: { emptyTable: "No data found" }
//             });
//             hideLoader();
//         },
//         error: function (e) {
//             hideLoader();
//             console.log(' fail');
//         }
//     });
// }


// function setupSchool(setup) {
//     $('#form1').hide();
//     window.location.href = window.location.origin + "/SetUp/schoolsetupExtra?Id=" + setup;
// }


// function loadWing() {
//     var id = $('#SchoolID').val();
//     showLoader();
//     $.ajax({
//         type: "GET",
//         url: "/SetUp/loadWing",
//         data: { schoolid: id },
//         contentType: "application/json",
//         datatype: "json",
//         success: function (data) {
//             var data = JSON.parse(data);
//             var tr = "";
//             for (var i = 0; i < data.length; i++) {
//                 tr = tr + "<tr>";
//                 tr = tr + '<td><i class="fa fa-pencil" onclick="getwingData(\'' + data[i].id + '\')" aria-hidden="true" title="Edit"   style="cursor:pointer;"></i>&nbsp;&nbsp;&nbsp;<i class="fa fa-cog" onclick="getwingSetup(\'' + data[i].id + '\')" aria-hidden="true" title="setup" data-bs-toggle="modal" data-bs-target="#staticBackdrop" style="cursor: pointer;"></i>&nbsp;&nbsp;&nbsp;&nbsp;<i class="fa fa-trash" onclick="deletewingData(\'' + data[i].id + '\')" aria-hidden="true" title="Delete"   style="cursor:pointer;"></i></td>';
//                 tr = tr + "<td>" + data[i].wingName + "</td>";
//                 tr = tr + "<td>" + data[i].board + "</td>";
//                 tr = tr + "</tr>";
//             }
//             $('#tbData').html(tr);
//             $('#WingDetails').DataTable({
//                 destroy: true,
//                 language: { emptyTable: "No data found" }
//             });
//             loadAcademicDetails()
//             hideLoader();
//         },
//         error: function (e) {
//             console.log(' fail');
//             hideLoader();
//         }
//     });
// }

// function deletewingData(id) {
//     $.ajax({
//         type: "GET",
//         url: "/SetUp/deletewingData",
//         data: { id: id },
//         contentType: "application/json",
//         datatype: "json",
//         success: function (data) {
//             if (data == 1) {
//                 $('#deleteWing').show();
//                 setTimeout(function () { $('#deleteWing').fadeOut('fast'); }, 5000);
//             }
//             else if (data == 2) {
//                 $('#ExistsWing').show();
//                 setTimeout(function () { $('#ExistsWing').fadeOut('fast'); }, 5000);
//             }
//             else {
//                 $('#deleteWing').hide();
//             }
//             loadWing();
//         },
//         error: function (e) { console.log(' fail'); }
//     });
// }


// function loadClassData() {
//     showLoader();
//     $.ajax({
//         type: "GET",
//         url: "/SetUp/loadClassData",
//         contentType: "application/json",
//         datatype: "json",
//         success: function (data) {
//             var data = JSON.parse(data);
//             var tr = "";
//             for (var i = 0; i < data.length; i++) {
//                 tr = tr + "<tr>";
//                 tr = tr + '<td><i class="fa fa-pencil" onclick="getClassData(\'' + data[i].classId + '\')" aria-hidden="true" title="Edit"   style="cursor: pointer;"></i><i class="fa fa-trash" onclick="deleteClassData(\'' + data[i].classId + '\')" aria-hidden="true" title="Delete"   style="cursor: pointer;"></i></td>';
//                 tr = tr + "<td>" + data[i].ClassName + "</td>";
//                 tr = tr + "<td>" + data[i].OrderNo + "</td>";
//                 tr = tr + "</tr>";
//             }
//             $('#tbData').html(tr);
//             $('#schoolDetails').DataTable({
//                 destroy: true,
//                 language: { emptyTable: "No data found" }
//             });
//             hideLoader();
//         },
//         error: function (e) { console.log(' fail'); hideLoader(); }
//     });
// }
// function deleteClassData(id) {
//     $.ajax({
//         type: "GET",
//         url: "/SetUp/deleteClassData",
//         data: { id: id },
//         contentType: "application/json",
//         datatype: "json",
//         success: function (data) {
//             if (data > 0) {
//                 $("#showp").show();
//                 $('#ptag').html("Record deleted successfully.");
//                 setTimeout(function () { $("#showp").hide(); }, 2000);
//             }
//             else {
//                 $("#showp").show();
//                 $('#ptag').html("Error!Record is not deleted.");
//                 setTimeout(function () { $("#showp").hide(); }, 2000);
//             }
//             loadClassData();
//         },
//         error: function (e) { console.log(' fail'); }
//     });
// }


// function getwingData(id) {
//     $.ajax({
//         type: "GET",
//         url: "/SetUp/getwingData",
//         data: { id: id },
//         contentType: "application/json",
//         datatype: "json",
//         success: function (data) {
//             var data = JSON.parse(data);
//             $('#WingName').val(data[0].wingName);
//             $('#Board').val(data[0].boardID);
//             $('#wingId').val(id);
//             $('#btnSave').text("Update")
//         },
//         error: function (e) { console.log(' fail'); }
//     });
// }


// function getClassData(id) {
//     $.ajax({
//         type: "GET",
//         url: "/SetUp/getClassData",
//         data: { id: id },
//         contentType: "application/json",
//         datatype: "json",
//         success: function (data) {
//             var data = JSON.parse(data);
//             $('#Class').val(data[0].ClassName);
//             $('#OrderCode').val(data[0].OrderNo);
//             $('#ClassId').val(data[0].classId);
//             $('#btnSave').text("Update")
//         },
//         error: function (e) { console.log(' fail'); }
//     });
// }


// function loadStreameData() {
//     showLoader();
//     $.ajax({
//         type: "GET",
//         url: "/SetUp/loadStreameData",
//         contentType: "application/json",
//         datatype: "json",
//         success: function (data) {
//             var data = JSON.parse(data);
//             var tr = "";
//             for (var i = 0; i < data.length; i++) {
//                 tr = tr + "<tr>";
//                 tr = tr + '<td><i class="fa fa-pencil" onclick="getStreamData(\'' + data[i].streamId + '\')" aria-hidden="true" title="Edit"   style="cursor: pointer;"></i><i class="fa fa-trash" onclick="deleteStreameData(\'' + data[i].streamId + '\')" aria-hidden="true" title="Delete"   style="cursor: pointer;"></i></td>';
//                 tr = tr + "<td>" + data[i].StreamName + "</td>";
//                 tr = tr + "</tr>";
//             }
//             $('#tbData').html(tr);
//             $('#schoolDetails').DataTable({
//                 destroy: true,
//                 language: { emptyTable: "No data found" }
//             });
//             hideLoader();
//         },
//         error: function (e) { console.log(' fail'); }
//     });
// }
// function deleteStreameData(id) {
//     $.ajax({
//         type: "GET",
//         url: "/SetUp/deleteStreameData",
//         data: { id: id },
//         contentType: "application/json",
//         datatype: "json",
//         success: function (data) {
//             if (data > 0) {
//                 $("#showp").show();
//                 $('#ptag').html("Record deleted successfully.");
//                 setTimeout(function () { $("#showp").hide(); }, 10000);
//             }
//             else {
//                 $("#showp").show();
//                 $('#ptag').html("Error!Record is not deleted.");
//                 setTimeout(function () { $("#showp").hide(); }, 10000);
//             }
//             loadStreameData();
//         },
//         error: function (e) { console.log(' fail'); }
//     });
// }
// function getStreamData(id) {
//     $.ajax({
//         type: "GET",
//         url: "/SetUp/getStreamData",
//         data: { id: id },
//         contentType: "application/json",
//         datatype: "json",
//         success: function (data) {
//             var data = JSON.parse(data);
//             $('#StreamId').val(data[0].streamId);
//             $('#Stream').val(data[0].StreamName);
//             $('#btnSave').text("Update")
//         },
//         error: function (e) { console.log(' fail'); }
//     });
// }


// function loadBoardData() {
//     showLoader();
//     $.ajax({
//         type: "GET",
//         url: "/SetUp/loadBoardData",
//         contentType: "application/json",
//         datatype: "json",
//         success: function (data) {
//             var data = JSON.parse(data);
//             var tr = "";
//             for (var i = 0; i < data.length; i++) {
//                 tr = tr + "<tr>";
//                 tr = tr + '<td><i class="fa fa-pencil" onclick="getBoardData(\'' + data[i].BoardID + '\')" aria-hidden="true" title="Edit"   style="cursor: pointer;"></i><i class="fa fa-trash" onclick="deleteboardData(\'' + data[i].BoardID + '\')" aria-hidden="true" title="Delete"   style="cursor: pointer;"></i></td>';
//                 tr = tr + "<td>" + data[i].Board + "</td>";
//                 tr = tr + "<td>" + data[i].BoardCode + "</td>";
//                 tr = tr + "</tr>";
//             }
//             $('#tbData').html(tr);
//             $('#schoolDetails').DataTable({
//                 destroy: true,
//                 language: { emptyTable: "No data found" }
//             });
//             hideLoader();
//         },
//         error: function (e) { console.log(' fail'); }
//     });
// }
// function deleteboardData(id) {
//     $.ajax({
//         type: "GET",
//         url: "/SetUp/deleteboardData",
//         data: { id: id },
//         contentType: "application/json",
//         datatype: "json",
//         success: function (data) {
//             if (data > 0) {
//                 $("#showp").show();
//                 $('#ptag').html("Record deleted successfully.");
//                 setTimeout(function () { $("#showp").hide(); }, 10000);
//             }
//             else {
//                 $("#showp").show();
//                 $('#ptag').html("Error! Record is not deleted.");
//                 setTimeout(function () { $("#showp").hide(); }, 10000);
//             }
//             loadBoardData();
//         },
//         error: function (e) { console.log(' fail'); }
//     });
// }
// function getBoardData(id) {
//     $.ajax({
//         type: "GET",
//         url: "/SetUp/getBoardData",
//         data: { id: id },
//         contentType: "application/json",
//         datatype: "json",
//         success: function (data) {
//             var data = JSON.parse(data);
//             $('#BoardId').val(data[0].BoardID);
//             $('#board').val(data[0].Board);
//             $('#BoardCode').val(data[0].BoardCode);
//             $('#btnSave').text("Update")
//         },
//         error: function (e) { console.log(' fail'); }
//     });
// }

// function loadAcademicSessionData() {
//     showLoader();
//     $.ajax({
//         type: "GET",
//         url: "/SetUp/loadAcademicSessionData",
//         contentType: "application/json",
//         datatype: "json",
//         success: function (data) {
//             var data = JSON.parse(data);
//             var tr = "";
//             for (var i = 0; i < data.length; i++) {
//                 tr = tr + "<tr>";
//                 tr = tr + '<td><i class="fa fa-pencil" onclick="getSessionData(\'' + data[i].sessionID + '\')" aria-hidden="true" title="Edit"   style="cursor: pointer;"></i>&nbsp;&nbsp;<i class="fa fa-trash" onclick="deleteSessionData(\'' + data[i].sessionID + '\')" aria-hidden="true" title="Delete"   style="cursor: pointer;"></i></td>';
//                 tr = tr + "<td>" + data[i].sessionName + "</td>";
//                 tr = tr + "</tr>";
//             }
//             $('#tbData').html(tr);
//             $('#schoolDetails').DataTable({
//                 destroy: true,
//                 language: { emptyTable: "No data found" }
//             });
//             hideLoader();
//         },
//         error: function (e) { console.log(' fail'); hideLoader(); }
//     });
// }
// function deleteSessionData(id) {
//     $.ajax({
//         type: "GET",
//         url: "/SetUp/deleteSessionData",
//         data: { id: id },
//         contentType: "application/json",
//         datatype: "json",
//         success: function (data) {
//             if (data > 0) {
//                 $("#showp").show();
//                 $('#ptag').html("Record deleted successfully.");
//                 $('#SessionName').val();
//                 setTimeout(function () { $("#showp").hide(); }, 2000);
//             }
//             else {
//                 $("#showp").show();
//                 $('#SessionName').val();
//                 $('#ptag').html("Error! Record is not deleted.");
//                 setTimeout(function () { $("#showp").hide(); }, 2000);
//             }
//             loadAcademicSessionData();
//         },
//         error: function (e) { console.log(' fail'); }
//     });
// }

// function getSessionData(id) {
//     $.ajax({
//         type: "GET",
//         url: "/SetUp/getSessionData",
//         data: { id: id },
//         contentType: "application/json",
//         datatype: "json",
//         success: function (data) {
//             var data = JSON.parse(data);
//             $('#SessionId').val(data[0].sessionID);
//             $('#SessionName').val(data[0].sessionName);
//             $('#btnSave').text("Update")
//         },
//         error: function (e) { console.log(' fail'); }
//     });
// }

// function loadSchoolMasterData(id) {
//     LoadALLState()
//     LoadALLCity();
//     $.ajax({
//         type: "GET",
//         url: "/SetUp/loadSchoolMasterData",
//         contentType: "application/json",
//         datatype: "json",
//         data: { id: id },
//         success: function (data) {
//             var data = JSON.parse(data);
//             $('#form1').show();
//             $('#grid').hide();
//             $('#addSchool').hide();
//             $('#btnSave').text("Update");
//             $('#ddlCountry').val(data[0].CountryId);
//             $('#ddlState').val(data[0].StateId);
//             $('#ddlCity').val(data[0].CityId);
//             $('#SchoolName').val(data[0].SchoolName);
//             $('#SchoolId').val(data[0].schoolid);
//             $('#SchoolCode').val(data[0].SchoolCode);
//             $('#BranchCode').val(data[0].BranchCode);
//             $('#BranchName').val(data[0].BranchName);
//             $('#SocietyID').val(data[0].SocietyId);
//             $('#WebSite').val(data[0].Website);
//             $('#ContactName').val(data[0].ContactName);
//             $('#ContactNo').val(data[0].ContactNo);
//             $('#Email').val(data[0].Email);
//             $('#FacebookID').val(data[0].FacebookID);
//             $('#SchoolAddress1').val(data[0].SchoolAddress1);
//             $('#SchoolAddress2').val(data[0].SchoolAddress2);
//             $('#PinCode').val(data[0].PinCode);
//             $('#yearofestablishment').val(data[0].YearofEst);
//             $('#YearOfAffPearson').val(data[0].YearOfAffPearson);
//             $('#NocNo').val(data[0].NocNo);
//             $('#NocIssuingDate').val(data[0].NocIssuingDate);
//             $('#StatusOfAff').val(data[0].StatusOfAff);
//             $('#AffNo').val(data[0].AffNo);
//             $('#ExtOfAffUpTo').val(data[0].ExtOfAffUpTo);
//             $('#NameOfTrust').val(data[0].NameOfTrust);
//             $('#PeriodUpTo').val(data[0].PeriodUpTo);
//             $("#logourl").val(data[0].schoolLogo);
//             $('#showlogo').attr('src', data[0].schoolLogo);
//             $('#logoImage').attr('href', data[0].schoolLogo);
//             $("#SchoolImg").val(data[0].schoolimage);
//             $('#showimage').attr('src', data[0].schoolimage);
//             $('#schoolImage').attr('href', data[0].schoolimage);

//             if (data[0].schoolLogo == 'NULL' || data[0].schoolLogo == '') { $("#showdiv").hide(); }
//             else { $("#showdiv").show(); }

//             if (data[0].schoolimage == 'NULL' || data[0].schoolimage == '') { $("#showdiv2").hide(); }
//             else { $("#showdiv2").show(); }
//         },
//         error: function (e) { console.log(' fail'); }
//     });
// }

// function admissioncategoryData() {
//     showLoader();
//     $.ajax({
//         type: "GET",
//         url: "/SetUp/admissioncategoryData",
//         contentType: "application/json",
//         datatype: "json",
//         success: function (data) {
//             var data = JSON.parse(data);
//             var tr = "";
//             for (var i = 0; i < data.length; i++) {
//                 tr = tr + "<tr>";
//                 tr = tr + '<td><i class="fa fa-pencil" onclick="getAdmissionData(\'' + data[i].CategoryID + '\')" aria-hidden="true" title="Edit"   style="cursor: pointer;"></i><i class="fa fa-trash" onclick="deleteAdmissionData(\'' + data[i].CategoryID + '\')" aria-hidden="true" title="Delete"   style="cursor: pointer;"></i></td>';
//                 tr = tr + "<td>" + data[i].CategoryName + "</td>";
//                 tr = tr + "</tr>";
//             }
//             $('#tbData').html(tr);
//             $('#schoolDetails').DataTable({
//                 destroy: true,
//                 language: { emptyTable: "No data found" }
//             });
//             hideLoader();
//         },
//         error: function (e) { console.log(' fail'); }
//     });
// }
// function deleteAdmissionData(id) {
//     $.ajax({
//         type: "GET",
//         url: "/SetUp/deleteAdmissionData",
//         data: { id: id },
//         contentType: "application/json",
//         datatype: "json",
//         success: function (data) {
//             if (data > 0) {
//                 $("#showp").show();
//                 $('#ptag').html("Record deleted successfully.");
//                 setTimeout(function () { $("#showp").hide(); }, 2000);
//             }
//             else {
//                 $("#showp").show();
//                 $('#ptag').html("Error!Record is not deleted.");
//                 setTimeout(function () { $("#showp").hide(); }, 2000);
//             }
//             admissioncategoryData();
//         },
//         error: function (e) { console.log(' fail'); }
//     });
// }
// function getAdmissionData(id) {
//     $.ajax({
//         type: "GET",
//         url: "/SetUp/getAdmissionData",
//         data: { id: id },
//         contentType: "application/json",
//         datatype: "json",
//         success: function (data) {
//             var data = JSON.parse(data);
//             $('#CategoryID').val(data[0].CategoryID);
//             $('#CategoryName').val(data[0].CategoryName);
//             $('#btnSave').text("Update")
//         },
//         error: function (e) { console.log(' fail'); }
//     });
// }


// function loadsectioData() {
//     $.ajax({
//         type: "GET",
//         url: "/SetUp/loadsectioData",
//         contentType: "application/json",
//         datatype: "json",
//         success: function (data) {
//             var data = JSON.parse(data);
//             var tr = "";
//             for (var i = 0; i < data.length; i++) {
//                 tr = tr + "<tr>";
//                 tr = tr + '<td><i class="fa fa-pencil" onclick="getSectionData(\'' + data[i].SectionID + '\')" aria-hidden="true" title="Edit"   style="cursor: pointer;"></i><i class="fa fa-trash" onclick="deleteSectionData(\'' + data[i].SectionID + '\')" aria-hidden="true" title="Delete"   style="cursor: pointer;"></i></td>';
//                 tr = tr + "<td>" + data[i].SectionName + "</td>";
//                 tr = tr + "<td>" + data[i].OrderNo + "</td>";
//                 tr = tr + "</tr>";
//             }
//             $('#tbData').html(tr);
//             $('#schoolDetails').DataTable({
//                 destroy: true,
//                 language: { emptyTable: "No data found" }
//             });
//         },
//         error: function (e) { console.log(' fail'); }
//     });
// }
// function deleteSectionData(id) {
//     $.ajax({
//         type: "GET",
//         url: "/SetUp/deleteSectionData",
//         data: { id: id },
//         contentType: "application/json",
//         datatype: "json",
//         success: function (data) {
//             if (data > 0) {
//                 $("#showp").show();
//                 $('#ptag').html("Record deleted successfully.");
//                 setTimeout(function () { $("#showp").hide(); }, 2000);
//             }
//             else {
//                 $("#showp").show();
//                 $('#ptag').html("Error!Record is not deleted.");
//                 setTimeout(function () { $("#showp").hide(); }, 2000);
//             }
//             loadsectioData();
//         },
//         error: function (e) { console.log(' fail'); }
//     });
// }
// function getSectionData(id) {
//     $.ajax({
//         type: "GET",
//         url: "/SetUp/getSectionData",
//         data: { id: id },
//         contentType: "application/json",
//         datatype: "json",
//         success: function (data) {
//             var data = JSON.parse(data);
//             $('#SectionId').val(data[0].SectionID);
//             $('#Section').val(data[0].SectionName);
//             $('#SectionOrderNo').val(data[0].OrderNo);
//             $('#btnSave').text("Update")
//         },
//         error: function (e) { console.log(' fail'); }
//     });
// }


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
//             $("#Asection").html("");
//             $("#Asection").append(s)
//         },
//         error: function (e) {
//             console.log(' fail');
//             var s = '<option value="-1">Please Select a section</option>';
//             $("#Asection").html("");
//             $("#Asection").append(s)
//         }
//     });
// }

// function LoadCountry() {
//     $.ajax({
//         type: "POST",
//         url: "/SetUp/LoadCountry",
//         success: function (data) {
//             var s = '<option value="-1">Please Select a Country</option>';
//             for (var i = 0; i < data.length; i++) {
//                 s += '<option value="' + data[i].countryID + '">' + data[i].countryName + '</option>';
//             }
//             $("#ddlCountry").html("");
//             $("#ddlCountry").append(s)
//         },
//         error: function (e) { console.log(' fail'); }
//     });
// }
// function LoadCountry1() {
//     $.ajax({
//         type: "POST",
//         url: "/SetUp/LoadCountry",
//         success: function (data) {
//             var s = '<option value="-1">Please Select a Country</option>';
//             for (var i = 0; i < data.length; i++) {
//                 s += '<option value="' + data[i].countryID + '">' + data[i].countryName + '</option>';
//             }
//             $("#ddlCountry1").html("");
//             $("#ddlCountry1").append(s)
//         },
//         error: function (e) {
//             console.log(' fail');
//             var s = '<option value="-1">Please Select a Country</option>';
//             $("#ddlCountry1").html("");
//             $("#ddlCountry1").append(s)
//         }
//     });
// }
// function LoadState(id) {
//     return new Promise((resolve, reject) => {
//         $.ajax({
//             type: "POST",
//             url: "/SetUp/LoadState",
//             data: { id: id },
//             success: function (data) {
//                 var s = '<option value="-1">Please Select a State</option>';
//                 for (var i = 0; i < data.length; i++) {
//                     s += '<option value="' + data[i].stateID + '">' + data[i].stateName + '</option>';
//                 }
//                 $("#ddlState").html("");
//                 $("#ddlState").append(s)
//                 resolve(data);
//             },
//             error: function (e) {
//                 console.log(' fail');
//                 var s = '<option value="-1">Please Select a State</option>';
//                 $("#ddlState").html("");
//                 $("#ddlState").append(s)
//                 reject(e);
//             }
//         });
//     });
// }

// function LoadState1(id) {
//     return new Promise((resolve, reject) => {
//         $.ajax({
//             type: "POST",
//             url: "/SetUp/LoadState",
//             data: { id: id },
//             success: function (data) {
//                 var s = '<option value="-1">Please Select a State</option>';
//                 for (var i = 0; i < data.length; i++) {
//                     s += '<option value="' + data[i].stateID + '">' + data[i].stateName + '</option>';
//                 }
//                 $("#ddlState1").html("");
//                 $("#ddlState1").append(s)
//                 resolve(data);
//             },
//             error: function (e) {
//                 var s = '<option value="-1">Please Select a State</option>';
//                 $("#ddlState1").html("");
//                 $("#ddlState1").append(s)
//                 console.log(' fail');
//                 reject(e);
//             }
//         });
//     });
// }

// function LoadCity(id) {
//     return new Promise((resolve, reject) => {
//         $.ajax({
//             type: "POST",
//             url: "/SetUp/LoadCity",
//             data: { id: id },
//             success: function (data) {
//                 var s = '<option value="-1">Please Select a City</option>';
//                 for (var i = 0; i < data.length; i++) {
//                     s += '<option value="' + data[i].cityID + '">' + data[i].cityName + '</option>';
//                 }
//                 $("#ddlCity").html("");
//                 $("#ddlCity").append(s)
//                 resolve(data);
//             },
//             error: function (e) {
//                 console.log(' fail');
//                 var s = '<option value="-1">Please Select a City</option>';
//                 $("#ddlCity").html("");
//                 $("#ddlCity").append(s)
//                 reject(e);
//             }
//         });
//     });
// }
// function LoadCity1(id) {
//     return new Promise((resolve, reject) => {
//         $.ajax({
//             type: "POST",
//             url: "/SetUp/LoadCity",
//             data: { id: id },
//             success: function (data) {
//                 var s = '<option value="-1">Please Select a City</option>';
//                 for (var i = 0; i < data.length; i++) {
//                     s += '<option value="' + data[i].cityID + '">' + data[i].cityName + '</option>';
//                 }
//                 $("#ddlCity1").html("");
//                 $("#ddlCity1").append(s)
//                 resolve(data);
//             },
//             error: function (e) {
//                 console.log(' fail');
//                 var s = '<option value="-1">Please Select a City</option>';
//                 $("#ddlCity1").html("");
//                 $("#ddlCity1").append(s);
//                 reject(e);
//             }
//         });
//     });
// }

// function LoadALLState(callback) {
//     $.ajax({
//         type: "POST",
//         url: "/SetUp/LoadALLState",
//         success: function (data) {
//             var s = '<option value="-1">Please Select a State</option>';
//             for (var i = 0; i < data.length; i++) {
//                 s += '<option value="' + data[i].stateID + '">' + data[i].stateName + '</option>';
//             }
//             $("#ddlState").html("");
//             $("#ddlState").append(s);
//             if (callback) callback();
//         },
//         error: function (e) { console.log(' fail'); }
//     });
// }
// function LoadALLCity(callback) {
//     $.ajax({
//         type: "POST",
//         url: "/SetUp/LoadALLCity",
//         success: function (data) {
//             var s = '<option value="-1">Please Select a City</option>';
//             for (var i = 0; i < data.length; i++) {
//                 s += '<option value="' + data[i].cityID + '">' + data[i].cityName + '</option>';
//             }
//             $("#ddlCity").html("");
//             $("#ddlCity").append(s);
//             if (callback) callback();
//         },
//         error: function (e) { console.log(' fail'); }
//     });
// }
// function LoadALLState1() {
//     $.ajax({
//         type: "POST",
//         url: "/SetUp/LoadALLState",
//         success: function (data) {
//             var s = '<option value="-1">Please Select a State</option>';
//             for (var i = 0; i < data.length; i++) {
//                 s += '<option value="' + data[i].stateID + '">' + data[i].stateName + '</option>';
//             }
//             $("#ddlState1").html("");
//             $("#ddlState1").append(s)
//         },
//         error: function (e) { console.log(' fail'); }
//     });
// }
// function LoadALLCity1() {
//     $.ajax({
//         type: "POST",
//         url: "/SetUp/LoadALLCity",
//         success: function (data) {
//             var s = '<option value="-1">Please Select a City</option>';
//             for (var i = 0; i < data.length; i++) {
//                 s += '<option value="' + data[i].cityID + '">' + data[i].cityName + '</option>';
//             }
//             $("#ddlCity1").html("");
//             $("#ddlCity1").append(s)
//         },
//         error: function (e) { console.log(' fail'); }
//     });
// }
// function UploadLogo() {
//     var files = $('#uploadFile').prop("files");
//     var url = "/SetUp/UploadLogoFile?handler=MyUploader";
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
//             xhr.setRequestHeader("XSRF-TOKEN", $('input:hidden[name="__RequestVerificationToken"]').val());
//         },
//         success: function (data) {
//             $("#logourl").val(data);
//             $("#showdiv").show();
//             $('#showlogo').attr('src', data);
//             $('#logoImage').attr('href', data);
//         },
//         complete: function () { }
//     });
// }
// $("#removeimage").click(function () {
//     $("#showdiv").hide();
//     $('#uploadFile').val(null);
// });

// function UploadImage() {
//     var files = $('#uploadFile2').prop("files");
//     var url = "/SetUp/UploadLogoFile?handler=MyUploader";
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
//             xhr.setRequestHeader("XSRF-TOKEN", $('input:hidden[name="__RequestVerificationToken"]').val());
//         },
//         success: function (data) {
//             $("#SchoolImg").val(data);
//             $("#showdiv2").show();
//             $('#showimage').attr('src', data);
//             $('#schoolImage').attr('href', data);
//         },
//         complete: function () { }
//     });
// }
// $("#removeimage2").click(function () {
//     $("#showdiv2").hide();
//     $('#uploadFile2').val(null);
// });

// function loadAcademicDetails() {
//     var id = $('#SchoolID').val();
//     $.ajax({
//         type: "GET",
//         url: "/SetUp/loadAcademicDetails",
//         contentType: "application/json",
//         data: { schoolid: id },
//         datatype: "json",
//         success: function (data) {
//             var data = JSON.parse(data);
//             var tr = "";
//             for (var i = 0; i < data.length; i++) {
//                 tr = tr + "<tr>";
//                 tr = tr + '<td><i class="fa fa-pencil" onclick="getwingSetup(\'' + data[i].id + '\')" aria-hidden="true" title="Edit"   style="cursor:pointer;"></i></td>';
//                 tr = tr + "<td>" + data[i].wingName + "</td>";
//                 tr = tr + "<td>" + data[i].session + "</td>";
//                 tr = tr + "<td>" + data[i].EnquiryStartEndDate + "</td>";
//                 tr = tr + "<td>" + data[i].RegistrationStartEndDate + "</td>";
//                 tr = tr + "<td>" + data[i].AdmissionStartEndDate + "</td>";
//                 tr = tr + "<td>" + data[i].AcademicSessionStartEndDate + "</td>";
//                 tr = tr + "</tr>";
//             }
//             $('#tbData1').html(tr);
//             $('#AcademicDetails').DataTable({
//                 destroy: true,
//                 language: { emptyTable: "No data found" }
//             });
//         },
//         error: function (e) { console.log(' fail'); }
//     });
// }

// // function loadsession() {
// //     $.ajax({
// //         type: "GET",
// //         url: "/SetUp/loadsession",
// //         contentType: "application/json",
// //         datatype: "json",
// //         success: function (data) {
// //             var data = JSON.parse(data);
// //             var s = '<option value="-1">Please Select Session</option>';
// //             for (var i = 0; i < data.length; i++) {
// //                 s += '<option value="' + data[i].SessionID + '">' + data[i].SessionName + '</option>';
// //             }
// //             $("#Session").html("");
// //             $("#Session").append(s)
// //         },
// //         error: function (e) { console.log(' fail'); }
// //     });
// // }



// function loadsession() {
//     $.ajax({
//         type: "GET",
//         url: "/SetUp/loadsession",
//         contentType: "application/json",
//         datatype: "json",
//         success: function (data) {
//             var data = JSON.parse(data);   // 👈 Ye line STRING expect kar rahi hai
//             var s = '<option value="-1">Please Select Session</option>';
//             for (var i = 0; i < data.length; i++) {
//                 s += '<option value="' + data[i].SessionID + '">' + data[i].SessionName + '</option>';
//             }
//             $("#Session").html("");
//             $("#Session").append(s)
//         },
//         error: function (e) { console.log(' fail'); }
//     });
// }

// function getwingSetup(wingID) {
//     var schoolId = $("#SchoolID").val();
//     window.location.href = window.location.origin + "/SetUp/wingSetUp?Id=" + wingID + "&schoolId=" + schoolId;
// }

// function getSchoolWiseWing() {
//     var id = $('#SchoolID').val();
//     $.ajax({
//         type: "GET",
//         url: "/SetUp/getWing",
//         data: { schoolid: id },
//         contentType: "application/json",
//         datatype: "json",
//         success: function (data) {
//             var data = JSON.parse(data);
//             var s = '<option value="-1">Please Select a wing</option>';
//             for (var i = 0; i < data.length; i++) {
//                 s += '<option value="' + data[i].id + '">' + data[i].wingName + '</option>';
//             }
//             $("#Wing").html("");
//             $("#Wing").append(s)
//         },
//         error: function (e) { console.log(' fail'); }
//     });
// }

// function loadAdmissionCategoryDropDown() {
//     var id = $('#SchoolID').val();
//     $.ajax({
//         type: "GET",
//         url: "/SetUp/admissioncategoryData",
//         data: { schoolid: id },
//         contentType: "application/json",
//         datatype: "json",
//         success: function (data) {
//             var data = JSON.parse(data);
//             var s = '';
//             for (var i = 0; i < data.length; i++) {
//                 s += '<option value="' + data[i].CategoryID + '">' + data[i].CategoryName + '</option>';
//             }
//             $("#AdmissionCategory").html("");
//             $("#AdmissionCategory").append(s)
//         },
//         error: function (e) { console.log(' fail'); }
//     });
// }

// function loadSeatAllocation() {
//     var id = $('#SchoolID').val();
//     $.ajax({
//         type: "GET",
//         url: "/SetUp/loadSeatAllocation",
//         contentType: "application/json",
//         data: { schoolid: id },
//         datatype: "json",
//         success: function (data) {
//             var data = JSON.parse(data);
//             var tr = "";
//             for (var i = 0; i < data.length; i++) {
//                 tr = tr + "<tr>";
//                 tr = tr + '<td><i class="fa fa-pencil" onclick="getSeatAllocation(\'' + data[i].id + '\')" aria-hidden="true" title="Edit Seat Allocation"   style="cursor:pointer;"></i><i class="fa fa-trash" onclick="deleteSeatAllocation(\'' + data[i].id + '\')" aria-hidden="true" title="delete Seat Allocation"   style="cursor:pointer;"></i></td>';
//                 tr = tr + "<td>" + data[i].SessionName + "</td>";
//                 tr = tr + "<td>" + data[i].wingName + "</td>";
//                 tr = tr + "<td>" + data[i].className + "</td>";
//                 tr = tr + "<td>" + data[i].StreamName + "</td>";
//                 tr = tr + "<td>" + data[i].capacity + "</td>";
//                 tr = tr + '<td><input type="hidden" id="seatAllocationid" value=' + data[i].id + '>' + data[i].SectionSeat + '<i data-bs-toggle="modal" data-bs-target="#myModal" class="fa fa-plus" style="color:white;background:black;border:1px solid black;cursor:pointer;width:17px;font-size:16px" onclick="addsectionDeatilsInseat(\'' + data[i].id + '\')" aria-hidden="true" title="add"></i></td>';
//                 tr = tr + '<td><input type="hidden" id="admissionCategoryid" value=' + data[i].id + '>' + data[i].AdmissionCategory + '<i data-bs-toggle="modal" data-bs-target="#AddRegistrationModal" class="fa fa-plus" style="color:white;background:black;border:1px solid black;cursor:pointer;width:17px;font-size:16px" onclick="addadmissionCategoryInseat(\'' + data[i].id + '\')" aria-hidden="true" title="add"></i></td>';
//                 tr = tr + "</tr>";
//             }
//             $('#tbData2').html(tr);
//             $('#SeatAllocation').DataTable({
//                 destroy: true,
//                 language: { emptyTable: "No data found" }
//             });
//         },
//         error: function (e) { console.log(' fail'); }
//     });
// }

// function addsectionDeatilsInseat(id) {
//     $('#seatAllocationid').val('');
//     $('#seatAllocationid').val(id);
//     loadSectionList(id);
// }
// function addadmissionCategoryInseat(id) {
//     $('#admissionCategoryid').val('');
//     $('#admissionCategoryid').val(id);
//     $('#AdmCaterogoryAllocationId').val(id);
//     loadAdmCatRegListTable(id);
// }

// function loadSectionList(seatAllocationId) {
//     $.ajax({
//         url: '/Setup/GetSectionAllocList',
//         type: 'GET',
//         data: { seatAllocationId: seatAllocationId },
//         success: function (data) {
//             var data = JSON.parse(data);
//             var html = '';
//             for (var i = 0; i < data.length; i++) {
//                 html += '<tr>';
//                 html += '<td>' + data[i].SectionName + '</td>';
//                 html += '<td>' + data[i].capacity + '</td>';
//                 html += '<td><i class="fa fa-edit" style="cursor:pointer;color:blue" onclick="editSectionAlloc(' + data[i].id + ', \'' + data[i].SectionID + '\',' + data[i].capacity + ')"></i></td>';
//                 html += '<td><i class="fa fa-trash" style="cursor:pointer;color:red" onclick="deleteSection(' + data[i].id + ')"></i></td>';
//                 html += '</tr>';
//             }
//             $('#sectionListTable tbody').html(html);
//         }
//     });
// }


// function loadAdmCatRegListTable(admCatAllocationId) {
//     $.ajax({
//         url: '/Setup/GetAdmCatRegList',
//         type: 'GET',
//         data: { admCatAllocationId: admCatAllocationId },
//         success: function (data) {
//             var data = JSON.parse(data);
//             var html = '';
//             for (var i = 0; i < data.length; i++) {
//                 html += '<tr>';
//                 html += '<td>' + data[i].CategoryName + '</td>';
//                 html += '<td>' + data[i].RegistrationFees + '</td>';
//                 html += '<td><i class="fa fa-edit" style="cursor:pointer;color:blue" onclick="editAdmCatReg(' + data[i].seatAllocationID + ', \'' + data[i].AdmissionCategory + '\',' + data[i].RegistrationFees + ')"></i></td>';
//                 html += '</tr>';
//             }
//             $('#AdmCatRegListTable tbody').html(html);

//             var ddl = $('#AdmCategory');
//             ddl.empty();
//             ddl.append('<option value="-1">Please Select Admission Category</option>');
//             $.each(data, function (i, item) {
//                 ddl.append(`<option value="${item.AdmissionCategory}">${item.CategoryName}</option>`);
//             });
//         }
//     });
// }


// function editSectionAlloc(id, SectionID, capacity) {
//     $('#sectionAllocationId').val(id);
//     $('#Asection').val(SectionID).trigger('change');
//     $('#Sectioncapacity').val(capacity);
// }

// function editAdmCatReg(id, AdmCategoryID, registrationFees) {
//     $('#admissionCategoryid').val(id);
//     $('#AdmCategory').val(AdmCategoryID).trigger('change');
//     $('#RegistrationFees').val(registrationFees);
// }

// function getSeatAllocation(id) {
//     $.ajax({
//         type: "GET",
//         url: "/SetUp/getSeatAllocation",
//         contentType: "application/json",
//         data: { seatAllocationID: id },
//         dataType: "json",
//         success: function (data) {
//             var data = JSON.parse(data);
//             $('#Session').val(data[0].sessionId)
//             $('#Wing').val(data[0].WingID)
//             $('#Stream').val(data[0].StreamID)
//             $('#Aclass').val(data[0].ClassId)
//             $('#capacity').val(data[0].capacity)
//             $('#seatallocationId').val(id)
//             if (data[0].AdmissionCategory) {
//                 var categories = data[0].AdmissionCategory.split(',');
//                 $('#AdmissionCategory').val(categories).trigger('change');
//             }
//             $('#form1').show();
//             $('#btnSeatSave').text('Update')
//         },
//         error: function (e) { console.log(' fail'); }
//     });
// }

// function deleteSeatAllocation(id) {
//     $.ajax({
//         type: "GET",
//         url: "/SetUp/deleteSeatAllocation",
//         contentType: "application/json",
//         data: { seatAllocationID: id },
//         datatype: "json",
//         success: function (data) {
//             if (data == 1) {
//                 $('#deleteWing').show();
//                 setTimeout(function () { $('#deleteWing').fadeOut('fast'); }, 5000);
//             }
//             else if (data == 2) {
//                 $('#ExistsWing').show();
//                 setTimeout(function () { $('#ExistsWing').fadeOut('fast'); }, 5000);
//             }
//             else {
//                 $('#deleteWing').hide();
//             }
//             loadSeatAllocation();
//         },
//         error: function (e) { console.log(' fail'); }
//     });
// }


// function sectionSeatallo() {
//     var seatAllocationId = $('#seatAllocationid').val();
//     var sectionAllocationId = $('#sectionAllocationId').val();
//     var sectionId = $('#Asection').val();
//     var capacity = $('#Sectioncapacity').val();
//     if (Asection == -1) {
//         $('#Asection').css('border-color', 'red');
//         swal("Error", "Please select section", 'error');
//     }
//     else if (capacity == 0 || capacity == null) {
//         $('#Sectioncapacity').css('border-color', 'red');
//         swal("Error", "Please select capacity", 'error');
//     }
//     else {
//         $.ajax({
//             url: '/SetUp/SaveSectionAllocation',
//             type: 'POST',
//             data: {
//                 SectionAllocationId: sectionAllocationId,
//                 SeatAllocationID: seatAllocationId,
//                 SectionID: sectionId,
//                 SectionCapacity: capacity
//             },
//             success: function (response) {
//                 alert(response.message);
//                 $('#sectionAllocationId').val('');
//                 $('#Asection').val('-1');
//                 $('#Sectioncapacity').val('');
//                 loadSectionList(seatAllocationId);
//                 loadSeatAllocation();
//                 if (response.result == 1) {
//                     $('#sectionseatalloc').show();
//                     setTimeout(function () { $('#sectionseatalloc').show() }, 5000);
//                 }
//                 else {
//                     $('#sectionseatallocExcedd').show();
//                     setTimeout(function () { $('#sectionseatallocExcedd').show() }, 5000);
//                 }
//             }
//         });
//     }
// }


// function AdmCatRegfeeallo() {
//     var admissionCategoryid = $('#admissionCategoryid').val();
//     var AdmCategory = $('#AdmCategory').val();
//     var RegistrationFees = $('#RegistrationFees').val();
//     if (AdmCategory == -1) {
//         $('#AdmCategory').css('border-color', 'red');
//         swal("Error", "Please select Admission Category", 'error');
//     }
//     else if (RegistrationFees == 0 || RegistrationFees == null) {
//         $('#RegistrationFees').css('border-color', 'red');
//         swal("Error", "Please Enter Registration Fees", 'error');
//     }
//     else {
//         $.ajax({
//             url: '/SetUp/SaveAdmCatRegfeeAlloocation',
//             type: 'POST',
//             data: {
//                 SeatAllocationID: admissionCategoryid,
//                 AdmCategoryID: AdmCategory,
//                 RegistrationFees: RegistrationFees
//             },
//             success: function (response) {
//                 alert(response.message);
//                 $('#AdmCaterogoryAllocationId').val('');
//                 $('#AdmCategory').val('-1');
//                 $('#RegistrationFees').val('');
//                 loadAdmCatRegListTable(admissionCategoryid);
//                 loadSeatAllocation();
//                 if (response.result == 1) {
//                     $('#RegistrationFeesUpdate').show();
//                     setTimeout(function () { $('#RegistrationFeesUpdate').show() }, 5000);
//                 }
//                 else {
//                     $('#RegistrationFeesUpdateExcedd').show();
//                     setTimeout(function () { $('#RegistrationFeesUpdateExcedd').show() }, 5000);
//                 }
//             }
//         });
//     }
// }
// function deleteSection(id) {
//     if (!confirm("Are you sure?")) return;
//     var seatAllocationId = $('#seatAllocationid').val();
//     $.ajax({
//         url: '/Setup/DeleteSectionAllocation',
//         type: 'POST',
//         data: { id: id },
//         success: function (res) {
//             alert(res.message);
//             loadSectionList(seatAllocationId);
//         }
//     });
// }

// function asignUsers(id) {
//     window.location.href = window.location.origin + "/SetUp/userSetUp?Id=" + id;
// }

// function saveUserSetups() {
//     var SchoolId = $('#schholid').val();
//     var array = [];
//     $(".chkusers").each(function () {
//         if ($(this).is(':checked')) {
//             array.push($(this).val());
//             $('#userids').val(array);
//         }
//     });
//     var Userids = $('#userids').val();
//     if (Userids != "") {
//         $.ajax({
//             type: "POST",
//             url: "/SetUp/saveUserSetup",
//             data: { SchoolId: SchoolId, Userids: Userids },
//             success: function (data) {
//                 if (data == 1) {
//                     $('#usersetu').show();
//                     setTimeout(function () { $('#usersetu').fadeOut('fast'); }, 5000);
//                     $(".chkusers").prop('checked', false);
//                     $("#selectall").prop('checked', false);
//                 }
//                 else {
//                     $('#usersetuserror').show();
//                     setTimeout(function () { $('#usersetuserror').fadeOut('fast'); }, 5000);
//                     $(".chkusers").prop('checked', false);
//                     $("#selectall").prop('checked', false);
//                 }
//             },
//             error: function (e) { console.log(' fail'); }
//         });
//     }
//     else {
//         alert('please select 1 users')
//     }
// }


// $("#selectall").click(function () {
//     if (this.checked) {
//         $('.chkusers').each(function () { $(".chkusers").prop('checked', true); })
//     } else {
//         $('.chkusers').each(function () { $(".chkusers").prop('checked', false); })
//     }
// });

// $('.chkusers').change(function () {
//     checkuserscheck();
// })

// function checkuserscheck() {
//     var array = [];
//     var count = [];
//     $(".chkusers").each(function () {
//         count.push($(this).val());
//         if ($(this).is(':checked')) { array.push($(this).val()); }
//     });
//     if (array.length == count.length) { $("#selectall").prop('checked', true); }
//     else { $("#selectall").prop('checked', false); }
// }

// function getAllUsers() {
//     var SchoolId = $('#schholid').val();
//     $.ajax({
//         type: "GET",
//         url: "/SetUp/getallUserID",
//         data: { SchoolId: SchoolId },
//         success: function (data) {
//             $(".chkusers").each(function () {
//                 if (data.includes($(this).val())) {
//                     $(this).prop('checked', true);
//                     checkuserscheck();
//                 }
//             });
//         },
//         error: function (e) { console.log(' fail'); }
//     });
// }


// function getgetAllRemainUsers() {
//     $.ajax({
//         type: "GET",
//         url: "/SetUp/getgetAllRemainUsers",
//         success: function (data) {
//             $(".chkusers").each(function () {
//                 if (data.includes($(this).val())) {
//                     $(this).prop('disabled', false);
//                     $("#selectall").prop('disabled', true);
//                     checkuserscheck();
//                 }
//                 else {
//                     $(this).prop('disabled', true);
//                 }
//             });
//         },
//         error: function (e) { console.log(' fail'); }
//     });
// }


// function loadRoleData() {
//     $.ajax({
//         type: "GET",
//         url: "/SetUp/loadRoleData",
//         contentType: "application/json",
//         datatype: "json",
//         success: function (data) {
//             var data = JSON.parse(data);
//             var tr = "";
//             for (var i = 0; i < data.length; i++) {
//                 tr = tr + "<tr>";
//                tr = tr + '<td><i class="fa fa-pencil" onclick="getRoleData(\'' + data[i].RoleID + '\')" aria-hidden="true" title="Edit"   style="cursor: pointer;"></i>&nbsp;&nbsp;<i class="fa fa-trash" onclick="deleteRoleData(\'' + data[i].RoleID + '\')" aria-hidden="true" title="Delete"   style="cursor: pointer;"></i></td>';
//                 tr = tr + "<td>" + data[i].RoleName + "</td>";
//                 tr = tr + "</tr>";
//             }
//             $('#tbData').html(tr);
//             $('#RoleMasterDetails').DataTable({
//                 destroy: true,
//                 language: { emptyTable: "No data found" }
//             });
//         },
//         error: function (e) { console.log(' fail'); }
//     });
// }
// function deleteRoleData(id) {
//     $.ajax({
//         type: "GET",
//         url: "/SetUp/deleteRoleData",
//         data: { id: id },
//         contentType: "application/json",
//         datatype: "json",
//         success: function (data) {
//             if (data > 0) {
//                 $("#showp").show();
//                 $('#ptag').html("Record deleted successfully.");
//                 $('#RoleName').val("");
//                 $('#RoleID').val("0");
//                 $('#btnSave').text("Save")
//                 setTimeout(function () { $("#showp").hide(); }, 2000);
//             }
//             else {
//                 $("#showp").show();
//                 $('#RoleName').val("");
//                 $('#RoleID').val("0");
//                 $('#btnSave').text("Save");
//                 $('#ptag').html("Error! Record is not deleted.");
//                 setTimeout(function () { $("#showp").hide(); }, 2000);
//             }
//             loadRoleData();
//         },
//         error: function (e) { console.log(' fail'); }
//     });
// }

// function getRoleData(id) {
//     $.ajax({
//         type: "GET",
//         url: "/SetUp/getRoleData",
//         data: { id: id },
//         contentType: "application/json",
//         datatype: "json",
//         success: function (data) {
//             var data = JSON.parse(data);
//             $('#RoleID').val(data[0].RoleID);
//             $('#RoleName').val(data[0].RoleName);
//             $('#btnSave').text("Update")
//         },
//         error: function (e) { console.log(' fail'); }
//     });
// }

// function AllRoleList() {
//     $.ajax({
//         type: "GET",
//         url: "/SetUp/AllRoleList",
//         success: function (data) {
//             var s = '<option value="-1">Please Select a RoleID</option>';
//             for (var i = 0; i < data.length; i++) {
//                 s += '<option value="' + data[i].roleID + '">' + data[i].roleName + '</option>';
//             }
//             $("#ddlRoleID").html("");
//             $("#ddlRoleID").append(s)
//         },
//         error: function (e) { console.log(' fail'); }
//     });
// }

// function AllTypeList() {
//     $.ajax({
//         type: "GET",
//         url: "/SetUp/AllTypeList",
//         success: function (data) {
//             var s = '<option value="-1">Please Select a GridType</option>';
//             for (var i = 0; i < data.length; i++) {
//                 s += '<option value="' + data[i].gridTypeID + '">' + data[i].gridTypeName + '</option>';
//             }
//             $("#ddlTypeID").html("");
//             $("#ddlTypeID").append(s)
//         },
//         error: function (e) { console.log(' fail'); }
//     });
// }

// function AllPermissionList() {
//     $.ajax({
//         type: "GET",
//         url: "/SetUp/AllPermissionList",
//         success: function (data) {
//             var s = '';
//             for (var i = 0; i < data.length; i++) {
//                 s += '<option value="' + data[i].permissionID + '">' + data[i].permissionName + '</option>';
//             }
//             $("#ddlPermissionID").html("");
//             $("#ddlPermissionID").append(s)
//         },
//         error: function (e) { console.log(' fail'); }
//     });
// }


// function AllEnquiryColumnList(selectedTypeID) {
//     $.ajax({
//         type: "GET",
//         url: `/SetUp/AllEnquiryColumnList?selectedTypeID=${selectedTypeID}`,
//         success: function (data) {
//             var s = '';
//             for (var i = 0; i < data.length; i++) {
//                 s += '<option value="' + data[i].columnID + '">' + data[i].columnName + '</option>';
//             }
//             $("#ddlEnquiryColumn").html("");
//             $("#ddlEnquiryColumn").append(s)
//         },
//         error: function (e) { console.log(' fail'); }
//     });
// }

// function AllPermissionData() {
//     $.ajax({
//         type: "GET",
//         url: "/SetUp/AllPermissionList",
//         success: function (data) {
//             var s = '<option value="">Select Permission Data</option>';
//             for (var i = 0; i < data.length; i++) {
//                 s += '<option value="' + data[i].permissionID + '">' + data[i].permissionName + '</option>';
//             }
//             $("#ddlPermission").html("");
//             $("#ddlPermission").append(s)
//         },
//         error: function (e) { console.log(' fail'); }
//     });
// }

// function GetMainMenus() {
//     $.ajax({
//         type: "GET",
//         url: "/SetUp/GetMainMenus",
//         success: function (data) {
//             $.each(data, function (i, item) {
//                 $('#ddlMainMenu').append(`<option value="${item.controller}" data-controller="${item.controller}">${item.name}</option>`);
//             });
//         },
//         error: function (e) { console.log(' fail'); }
//     });
// }

// function GetSubMainMenu(controller) {
//     $.ajax({
//         type: "GET",
//         url: `/SetUp/GetSubMainMenu?controller=${controller}`,
//         success: function (data) {
//             $('#ddlSubMenu').empty().append('<option value="">-- Select Sub Menu --</option>');
//             $.each(data, function (i, item) {
//                 $('#ddlSubMenu').append(`<option value="${item.id}" data-action="${item.action}" data-controller="${item.controller}">${item.name}</option>`);
//             });
//             $('#ddlSubMenu').prop('disabled', false);
//         },
//         error: function (e) { console.log(' fail'); }
//     });
// }
// function AllRoleListUser() {
//     $.ajax({
//         type: "GET",
//         url: "/SetUp/AllRoleList",
//         success: function (data) {
//             var s = '';
//             for (var i = 0; i < data.length; i++) {
//                 s += '<option value="' + data[i].roleID + '">' + data[i].roleName + '</option>';
//             }
//             $("#ddlRoleID").html("");
//             $("#ddlRoleID").append(s)
//         },
//         error: function (e) { console.log(' fail'); }
//     });
// }
// function loadSchoolUserData() {
//     $.ajax({
//         type: "GET",
//         url: "/SetUp/loadSchoolUserData",
//         contentType: "application/json",
//         datatype: "json",
//         success: function (data) {
//             var data = JSON.parse(data);
//             var tr = "";
//             for (var i = 0; i < data.length; i++) {
//                 tr = tr + "<tr>";
//                 tr = tr + "<td>" + data[i].firstName + "</td>";
//                 tr = tr + "<td>" + data[i].lastName + "</td>";
//                 tr = tr + "<td>" + data[i].emailid + "</td>";
//                 tr = tr + "<td>" + data[i].contactNumber + "</td>";
//                 tr = tr + "<td>" + data[i].gender + "</td>";
//                 tr = tr + "<td>" + data[i].jobtitle + "</td>";
//                 tr = tr + "</tr>";
//             }
//             $('#tbData').html(tr);
//             $('#schoolUser').DataTable({
//                 destroy: true,
//                 language: { emptyTable: "No data found" }
//             });
//         },
//         error: function (e) { console.log(' fail'); }
//     });
// }


// function LoadUsers() {
//     $.ajax({
//         type: "GET",
//         url: "/SetUp/GetUsers",
//         success: function (data) {
//             var s = '<option value="-1">Select User</option>';
//             for (var i = 0; i < data.length; i++) {
//                 s += `<option value="${data[i].userId}">${data[i].userName}</option>`;
//             }
//             $("#UserDropdown").html(s);
//         }
//     });
// }


// function LoadUserRoles(userId) {
//     $.ajax({
//         type: "GET",
//         url: `/SetUp/GetUserRoles?userId=${userId}`,
//         success: function (selectedRoles) {
//             const selectedRoleIds = selectedRoles.map(role => role.roleID);
//             $("#ddlRoleID option").each(function () {
//                 const val = parseInt($(this).val());
//                 $(this).prop("selected", selectedRoleIds.includes(val));
//             });
//             $("#ddlRoleID").trigger("change");
//         }
//     });
// }


// function LoadRolePermission(roleID) {
//     $.ajax({
//         type: "GET",
//         url: `/SetUp/GetRolePermission?roleID=${roleID}`,
//         success: function (selectedPermissionId) {
//             const selectedPermissionIds = selectedPermissionId.map(permission => permission.permissionID);
//             $("#ddlPermissionID option").each(function () {
//                 const val = parseInt($(this).val());
//                 $(this).prop("selected", selectedPermissionIds.includes(val));
//             });
//             $("#ddlPermissionID").trigger("change");
//         }
//     });
// }


// function LoadRoleEnqColumn(roleID, typeID) {
//     $.ajax({
//         type: "GET",
//         url: `/SetUp/GetRoleEnqColumn?roleID=${roleID}&typeID=${typeID}`,
//         success: function (selectedRoleEnqColumnID) {
//             const selectedRoleEnqColumnIDs = selectedRoleEnqColumnID.map(ColumnGridMaster => ColumnGridMaster.columnID);
//             $("#ddlEnquiryColumn option").each(function () {
//                 const val = parseInt($(this).val());
//                 $(this).prop("selected", selectedRoleEnqColumnIDs.includes(val));
//             });
//             $("#ddlEnquiryColumn").trigger("change");
//         }
//     });
// }


// function SaveUserRoles() {
//     const userId = $("#UserDropdown").val();
//     const roleIds = $("#ddlRoleID").val();
//     if (userId === "-1" || !roleIds.length) {
//         alert("Please select user and roles.");
//         return;
//     }
//     $.ajax({
//         type: "POST",
//         url: "/SetUp/SaveUserRoles",
//         contentType: "application/json",
//         data: JSON.stringify({
//             UserID: parseInt(userId),
//             RoleIDs: roleIds.map(Number)
//         }),
//         success: function (res) { alert("Roles saved successfully."); },
//         error: function () { alert("Error saving roles."); }
//     });
// }


// function loadUserRoleMaster() {
//     var id = $('#SchoolID').val();
//     $.ajax({
//         type: "GET",
//         url: "/SetUp/loadUserRoleMaster",
//         contentType: "application/json",
//         data: { schoolid: id },
//         datatype: "json",
//         success: function (data) {
//             var data = JSON.parse(data);
//             var tr = "";
//             for (var i = 0; i < data.length; i++) {
//                 tr = tr + "<tr>";
//                 tr = tr + "<td>" + data[i].userName + "</td>";
//                 tr = tr + "<td>" + data[i].emailid + "</td>";
//                 let roles = data[i].roleName.split(',');
//                 let badges = '';
//                 for (let j = 0; j < roles.length; j++) {
//                     let role = roles[j].trim();
//                     badges += '<span class="badge bg-purple m-1">' + role + '</span> ';
//                 }
//                 tr += "<td class='d-flex flex-wrap'>" + badges + "</td>";
//                 tr = tr + "</tr>";
//             }
//             $('#tbData').html(tr);
//             $('#UserRoleMasterDetails').DataTable({
//                 destroy: true,
//                 language: { emptyTable: "No data found" }
//             });
//         },
//         error: function (e) { console.log(' fail'); }
//     });
// }


// function loadRoleEnqColMaster() {
//     var id = $('#SchoolID').val();
//     $.ajax({
//         type: "GET",
//         url: "/SetUp/loadRoleEnqColMaster",
//         contentType: "application/json",
//         data: { schoolid: id },
//         datatype: "json",
//         success: function (data) {
//             var data = JSON.parse(data);
//             var tr = "";
//             for (var i = 0; i < data.length; i++) {
//                 tr = tr + "<tr>";
//                 tr = tr + "<td>" + data[i].RoleName + "</td>";
//                 tr = tr + "<td>" + data[i].TypeName + "</td>";
//                 let Columns = data[i].DisplayName.split(',');
//                 let badges = '';
//                 for (let j = 0; j < Columns.length; j++) {
//                     let Column = Columns[j].trim();
//                     badges += '<span class="badge bg-purple m-1">' + Column + '</span> ';
//                 }
//                 tr += "<td class='d-flex flex-wrap'>" + badges + "</td>";
//                 tr = tr + "</tr>";
//             }
//             $('#tbData').html(tr);
//             $('#UserRoleEnquiryColumnDetails').DataTable({
//                 destroy: true,
//                 language: { emptyTable: "No data found" }
//             });
//         },
//         error: function (e) { console.log(' fail'); }
//     });
// }


// function loadRolePermissionMaster() {
//     var id = $('#SchoolID').val();
//     $.ajax({
//         type: "GET",
//         url: "/SetUp/loadRolePermissionMaster",
//         contentType: "application/json",
//         data: { schoolid: id },
//         datatype: "json",
//         success: function (data) {
//             var data = JSON.parse(data);
//             var tr = "";
//             for (var i = 0; i < data.length; i++) {
//                 tr = tr + "<tr>";
//                 tr = tr + "<td>" + data[i].RoleName + "</td>";
//                 let permissions = data[i].PermissionName.split(',');
//                 let badges = '';
//                 for (let j = 0; j < permissions.length; j++) {
//                     let permission = permissions[j].trim();
//                     badges += '<span class="badge bg-purple m-1">' + permission + '</span> ';
//                 }
//                 tr += "<td class='d-flex flex-wrap'>" + badges + "</td>";
//                 tr = tr + "</tr>";
//             }
//             $('#tbData').html(tr);
//             $('#UserRolePermissionDetails').DataTable({
//                 destroy: true,
//                 language: { emptyTable: "No data found" }
//             });
//         },
//         error: function (e) { console.log(' fail'); }
//     });
// }


// function loadPermissionData() {
//     $.ajax({
//         type: "GET",
//         url: "/SetUp/loadPermissionData",
//         contentType: "application/json",
//         datatype: "json",
//         success: function (data) {
//             var data = JSON.parse(data);
//             var tr = "";
//             for (var i = 0; i < data.length; i++) {
//                 tr = tr + "<tr>";
//                 tr = tr + '<td><i class="fa fa-pencil" onclick="getPermissionData(\'' + data[i].Id + '\')" aria-hidden="true" title="Edit"   style="cursor: pointer;"></td>';
//                 tr = tr + "<td>" + data[i].PermissionName + "</td>";
//                 tr = tr + "</tr>";
//             }
//             $('#tbData').html(tr);
//             $('#PermissionMasterDetails').DataTable({
//                 destroy: true,
//                 language: { emptyTable: "No data found" }
//             });
//         },
//         error: function (e) { console.log(' fail'); }
//     });
// }

// function getPermissionData(id) {
//     $.ajax({
//         type: "GET",
//         url: "/SetUp/getPermissionData",
//         data: { id: id },
//         contentType: "application/json",
//         datatype: "json",
//         success: function (data) {
//             var data = JSON.parse(data);
//             $('#PermissionID').val(data[0].Id);
//             $('#PermissionName').val(data[0].PermissionName);
//             $('#btnSave').text("Update")
//         },
//         error: function (e) { console.log(' fail'); }
//     });
// }


// function loadSideBarPermission() {
//     $.ajax({
//         type: "GET",
//         url: "/SetUp/loadSideBarPermissionData",
//         contentType: "application/json",
//         datatype: "json",
//         success: function (data) {
//             var data = JSON.parse(data);
//             const baseUrl = window.location.origin + "/";
//             var tr = "";
//             for (var i = 0; i < data.length; i++) {
//                 tr = tr + "<tr>";
//                 tr = tr + "<td>" + data[i].MainMenu + "</td>";
//                 tr = tr + "<td>" + data[i].SubMenuItem + "</td>";
//                 tr = tr + "<td>" + baseUrl + data[i].Controller + "/" + data[i].Action + "</td>";
//                 tr = tr + "<td>" + data[i].PermissionName + "</td>";
//                 tr = tr + "</tr>";
//             }
//             $('#tbData').html(tr);
//             $('#SideBarPermissionDetails').DataTable({
//                 destroy: true,
//                 language: { emptyTable: "No data found" }
//             });
//         },
//         error: function (e) { console.log(' fail'); }
//     });
// }



$("#btnSeatSave").click(function () {
    var Session = $('#Session').val();
    var Aclass = $('#Aclass').val();
    var selectedCategories = $('#AdmissionCategory').val();
    if (Session == -1) {
        $('#Session').css('border-color', 'red');
        swal("Error", "Please select session", 'error');
    }
    else if (Aclass == -1) {
        $('#Aclass').css('border-color', 'red');
        swal("Error", "Please select Class", 'error');
    } else if (!selectedCategories || selectedCategories.length == 0) {
        $('#AdmissionCategory').css('border-color', 'red');
        swal("Error", "Please select Admission Category", 'error');
    }
    else {
        var categoriesStr = selectedCategories.join(",");
        if ($("#hdnAdmissionCategory").length == 0) {
            $("#formSeatAllocation").append('<input type="hidden" id="hdnAdmissionCategory" name="hdnAdmissionCategory" />');
        }
        $("#hdnAdmissionCategory").val(categoriesStr);
        $("#formSeatAllocation").submit();
    }
})


function loadSchoolData() {
    showLoader();
    $.ajax({
        type: "GET",
        url: "/SetUp/loadSchoolData",
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);
            var tr = "";
            for (var i = 0; i < data.length; i++) {
                tr = tr + "<tr>";
                tr = tr + '<td><i class="fa fa-pencil" onclick="loadSchoolMasterData(\'' + data[i].schoolid + '\')" aria-hidden="true" title="Edit"   style="cursor: pointer;"></i>&nbsp;&nbsp;&nbsp;&nbsp;<i class="fa fa-cog" onclick="setupSchool(\'' + data[i].schoolid + '\')" aria-hidden="true" title="setup" data-bs-toggle="modal" data-bs-target="#staticBackdrop" style="cursor: pointer;"></i>&nbsp;&nbsp;&nbsp;&nbsp;<i class="fa fa-tasks" onclick="asignUsers(\'' + data[i].schoolid + '\')" aria-hidden="true" title="Asign users to schhol"  style="cursor:pointer;"></i></td>';
                tr = tr + "<td>" + data[i].schoolid + "</td>";
                tr = tr + "<td>" + data[i].SchoolName + "</td>";
                tr = tr + "<td>" + data[i].SchoolAddress1 + "</td>";
                tr = tr + "<td>" + data[i].SchoolCode + "</td>";
                tr = tr + "<td>" + data[i].BranchName + "</td>";
                var isActive = (data[i].IsActive === true || data[i].IsActive === 'True' || data[i].IsActive === 1 || data[i].IsActive === '1');
                if (isActive) {
                    tr = tr + '<td><span class="badge bg-success">Active</span></td>';
                } else {
                    tr = tr + '<td><button type="button" class="btn btn-sm btn-primary" onclick="activateSchool(' + data[i].schoolid + ')">Activate</button></td>';
                }
                tr = tr + "</tr>";
            }
            $('#tbData').html(tr);
            $('#schoolDetails').DataTable({
                destroy: true,
                language: { emptyTable: "No data found" }
            });
            hideLoader();
        },
        error: function (e) {
            hideLoader();
            console.log(' fail');
        }
    });
}


function setupSchool(setup) {
    $('#form1').hide();
    window.location.href = window.location.origin + "/SetUp/schoolsetupExtra?Id=" + setup;
}

function activateSchool(schoolId) {
    var userEmail = $('body').data('user-email');
    if (!userEmail) {
        // Fall back to the header global (set in _Header.cshtml)
        try { userEmail = window.userEmail; } catch (e) { }
    }
    $.ajax({
        url: '/Home/ChangeSchool',
        type: 'POST',
        data: { schoolId: schoolId, userEmail: userEmail || '' },
        success: function () {
            swal("Success", "School activated. Page is reloading...", "success");
            setTimeout(function () { location.reload(); }, 1200);
        },
        error: function () {
            swal("Error", "Failed to activate the school. Please try again.", "error");
        }
    });
}


function loadWing() {
    var id = $('#SchoolID').val();
    showLoader();
    $.ajax({
        type: "GET",
        url: "/SetUp/loadWing",
        data: { schoolid: id },
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);
            var tr = "";
            for (var i = 0; i < data.length; i++) {
                tr = tr + "<tr>";
                tr = tr + '<td><i class="fa fa-pencil" onclick="getwingData(\'' + data[i].id + '\')" aria-hidden="true" title="Edit"   style="cursor:pointer;"></i>&nbsp;&nbsp;&nbsp;<i class="fa fa-cog" onclick="getwingSetup(\'' + data[i].id + '\')" aria-hidden="true" title="setup" data-bs-toggle="modal" data-bs-target="#staticBackdrop" style="cursor: pointer;"></i>&nbsp;&nbsp;&nbsp;&nbsp;<i class="fa fa-trash" onclick="deletewingData(\'' + data[i].id + '\')" aria-hidden="true" title="Delete"   style="cursor:pointer;"></i></td>';
                tr = tr + "<td>" + data[i].wingName + "</td>";
                tr = tr + "<td>" + data[i].board + "</td>";
                tr = tr + "</tr>";
            }
            $('#tbData').html(tr);
            $('#WingDetails').DataTable({
                destroy: true,
                language: { emptyTable: "No data found" }
            });
            loadAcademicDetails()
            hideLoader();
        },
        error: function (e) {
            console.log(' fail');
            hideLoader();
        }
    });
}

function deletewingData(id) {
    // Confirm before deleting
    if (!confirm('Are you sure you want to delete this wing?')) {
        return;
    }
    $.ajax({
        type: "GET",
        url: "/SetUp/deletewingData",
        data: { id: id },
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            if (data == 1) {
                $('#deleteWing').show();
                setTimeout(function () { $('#deleteWing').fadeOut('fast'); }, 5000);
            }
            else if (data == 2) {
                $('#ExistsWing').show();
                setTimeout(function () { $('#ExistsWing').fadeOut('fast'); }, 5000);
            }
            else {
                $('#deleteWing').hide();
            }
            loadWing();
        },
        error: function (e) { console.log(' fail'); }
    });
}


function loadClassData() {
    showLoader();
    $.ajax({
        type: "GET",
        url: "/SetUp/loadClassData",
        cache: false,
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);
            var tr = "";
            for (var i = 0; i < data.length; i++) {
                tr = tr + "<tr>";
                tr = tr + '<td><i class="fa fa-pencil" onclick="getClassData(\'' + data[i].classId + '\')" aria-hidden="true" title="Edit"   style="cursor: pointer;"></i><i class="fa fa-trash" onclick="deleteClassData(\'' + data[i].classId + '\')" aria-hidden="true" title="Delete"   style="cursor: pointer;"></i></td>';
                tr = tr + "<td>" + data[i].ClassName + "</td>";
                tr = tr + "<td>" + (data[i].SectionName || '') + "</td>";
                tr = tr + "</tr>";
            }
            $('#tbData').html(tr);
            // Show ALL class & section rows on one page (no pagination) so newly added
            // classes are always visible immediately instead of hiding on later pages.
            $('#schoolDetails').DataTable({
                destroy: true,
                paging: false,
                info: false,
                language: { emptyTable: "No data found" }
            });
            hideLoader();
        },
        error: function (e) { console.log(' fail'); hideLoader(); }
    });
}
function deleteClassData(id) {
    // Ask for confirmation before deleting (matches ToggleStudentActive pattern)
    if (typeof swal !== 'function') { doDeleteClassData(id); return; }
    swal({
        title: 'Are you sure?',
        text: 'This class & section will be removed from the active list and kept in the Deleted Records archive. Do you want to continue?',
        icon: 'warning',
        buttons: {
            cancel: { text: 'No, keep it', value: null, visible: true, className: 'btn btn-default', closeModal: true },
            confirm: { text: 'Yes, delete it', value: true, visible: true, className: 'btn btn-danger', closeModal: true }
        }
    }).then(function (confirmed) {
        if (!confirmed) return;
        doDeleteClassData(id);
    }).catch(function () { /* popup dismissed — do nothing */ });
}

function doDeleteClassData(id) {
    $.ajax({
        type: "GET",
        url: "/SetUp/deleteClassData",
        data: { id: id },
        cache: false,
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            if (data > 0) {
                $("#showp").show();
                $('#ptag').html("Record deleted successfully.");
                setTimeout(function () { $("#showp").hide(); }, 2000);
                // Tear down the old DataTable and clear its rows so the deleted
                // class disappears immediately instead of lingering until refresh.
                if ($.fn.DataTable.isDataTable('#schoolDetails')) {
                    $('#schoolDetails').DataTable().destroy();
                }
                $('#tbData').empty();
                loadClassData();
            }
            else {
                $("#showp").show();
                $('#ptag').html("Error!Record is not deleted.");
                setTimeout(function () { $("#showp").hide(); }, 2000);
            }
        },
        error: function (e) { console.log(' fail'); }
    });
}


function getwingData(id) {
    $.ajax({
        type: "GET",
        url: "/SetUp/getwingData",
        data: { id: id },
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);
            $('#WingName').val(data[0].wingName);
            $('#Board').val(data[0].boardID);
            $('#wingId').val(id);
            $('#btnSave').text("Update")
        },
        error: function (e) { console.log(' fail'); }
    });
}


function getClassData(id) {
    $.ajax({
        type: "GET",
        url: "/SetUp/getClassData",
        data: { id: id },
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);
            $('#Class').val(data[0].ClassName);
            $('#Section').val(data[0].SectionName || '');
            $('#ClassId').val(data[0].classId);
            $('#btnSave').text("Update")
        },
        error: function (e) { console.log(' fail'); }
    });
}


function loadStreameData() {
    showLoader();
    $.ajax({
        type: "GET",
        url: "/SetUp/loadStreameData",
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);
            var tr = "";
            for (var i = 0; i < data.length; i++) {
                tr = tr + "<tr>";
                tr = tr + '<td><i class="fa fa-pencil" onclick="getStreamData(\'' + data[i].streamId + '\')" aria-hidden="true" title="Edit"   style="cursor: pointer;"></i><i class="fa fa-trash" onclick="deleteStreameData(\'' + data[i].streamId + '\')" aria-hidden="true" title="Delete"   style="cursor: pointer;"></i></td>';
                tr = tr + "<td>" + data[i].StreamName + "</td>";
                tr = tr + "</tr>";
            }
            $('#tbData').html(tr);
            $('#schoolDetails').DataTable({
                destroy: true,
                language: { emptyTable: "No data found" }
            });
            hideLoader();
        },
        error: function (e) { console.log(' fail'); }
    });
}
function deleteStreameData(id) {
    // Ask for confirmation before deleting (same popup as Class Master).
    // SweetAlert2 is used when it is loaded, otherwise fall back to the
    // browser confirm so the record is never deleted without asking.
    if (typeof swal !== 'function') {
        if (!confirm('Are you sure you want to delete this stream?')) return;
        doDeleteStreameData(id);
        return;
    }
    swal({
        title: 'Are you sure?',
        text: 'This stream will be removed from the active list and kept in the Deleted Records archive. Do you want to continue?',
        icon: 'warning',
        buttons: {
            cancel: { text: 'No, keep it', value: null, visible: true, className: 'btn btn-default', closeModal: true },
            confirm: { text: 'Yes, delete it', value: true, visible: true, className: 'btn btn-danger', closeModal: true }
        }
    }).then(function (confirmed) {
        if (!confirmed) return;
        doDeleteStreameData(id);
    }).catch(function () { /* popup dismissed — do nothing */ });
}

function doDeleteStreameData(id) {
    $.ajax({
        type: "GET",
        url: "/SetUp/deleteStreameData",
        data: { id: id },
        cache: false,
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            if (data > 0) {
                $("#showp").show();
                $('#ptag').html("Record deleted successfully.");
                setTimeout(function () { $("#showp").hide(); }, 10000);
                // Tear down the old DataTable and clear its rows so the deleted
                // stream disappears immediately instead of lingering until refresh.
                if ($.fn.DataTable.isDataTable('#schoolDetails')) {
                    $('#schoolDetails').DataTable().destroy();
                }
                $('#tbData').empty();
                loadStreameData();
            }
            else {
                $("#showp").show();
                $('#ptag').html("Error!Record is not deleted.");
                setTimeout(function () { $("#showp").hide(); }, 10000);
            }
        },
        error: function (e) { console.log(' fail'); }
    });
}
function getStreamData(id) {
    $.ajax({
        type: "GET",
        url: "/SetUp/getStreamData",
        data: { id: id },
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);
            $('#StreamId').val(data[0].streamId);
            $('#Stream').val(data[0].StreamName);
            $('#btnSave').text("Update")
        },
        error: function (e) { console.log(' fail'); }
    });
}


function loadBoardData() {
    showLoader();
    $.ajax({
        type: "GET",
        url: "/SetUp/loadBoardData",
        cache: false,
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);
            var tr = "";
            for (var i = 0; i < data.length; i++) {
                tr = tr + "<tr>";
                tr = tr + '<td><i class="fa fa-pencil" onclick="getBoardData(\'' + data[i].BoardID + '\')" aria-hidden="true" title="Edit"   style="cursor: pointer;"></i><i class="fa fa-trash" onclick="deleteboardData(\'' + data[i].BoardID + '\')" aria-hidden="true" title="Delete"   style="cursor: pointer;"></i></td>';
                tr = tr + "<td>" + data[i].Board + "</td>";
                tr = tr + "<td>" + data[i].BoardCode + "</td>";
                tr = tr + "</tr>";
            }
            $('#tbData').html(tr);
            $('#schoolDetails').DataTable({
                destroy: true,
                language: { emptyTable: "No data found" }
            });
            hideLoader();
        },
        error: function (e) { console.log(' fail'); }
    });
}
function deleteboardData(id) {
    // Ask for confirmation before deleting (matches deleteClassData pattern)
    if (typeof swal !== 'function') {
        if (!confirm('Are you sure you want to delete this board?')) {
            return;
        }
        doDeleteboardData(id);
        return;
    }
    swal({
        title: 'Are you sure?',
        text: 'This board will be removed from the active list and kept in the Deleted Records archive. Do you want to continue?',
        icon: 'warning',
        buttons: {
            cancel: { text: 'No, keep it', value: null, visible: true, className: 'btn btn-default', closeModal: true },
            confirm: { text: 'Yes, delete it', value: true, visible: true, className: 'btn btn-danger', closeModal: true }
        }
    }).then(function (confirmed) {
        if (!confirmed) return;
        doDeleteboardData(id);
    }).catch(function () { /* popup dismissed — do nothing */ });
}

function doDeleteboardData(id) {
    $.ajax({
        type: "GET",
        url: "/SetUp/deleteboardData",
        data: { id: id },
        cache: false,
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            if (data > 0) {
                $("#showp").show();
                $('#ptag').html("Record deleted successfully.");
                setTimeout(function () { $("#showp").hide(); }, 10000);
                // Tear down the old DataTable and clear its rows so the deleted
                // board disappears immediately instead of lingering until refresh.
                if ($.fn.DataTable.isDataTable('#schoolDetails')) {
                    $('#schoolDetails').DataTable().destroy();
                }
                $('#tbData').empty();
                loadBoardData();
            }
            else {
                $("#showp").show();
                $('#ptag').html("Error! Record is not deleted.");
                setTimeout(function () { $("#showp").hide(); }, 10000);
            }
        },
        error: function (e) { console.log(' fail'); }
    });
}
function getBoardData(id) {
    $.ajax({
        type: "GET",
        url: "/SetUp/getBoardData",
        data: { id: id },
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);
            $('#BoardId').val(data[0].BoardID);
            $('#board').val(data[0].Board);
            $('#BoardCode').val(data[0].BoardCode);
            $('#btnSave').text("Update")
        },
        error: function (e) { console.log(' fail'); }
    });
}

function loadAcademicSessionData() {
    showLoader();
    $.ajax({
        type: "GET",
        url: "/SetUp/loadAcademicSessionData",
        cache: false,
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);
            var tr = "";
            for (var i = 0; i < data.length; i++) {
                tr = tr + "<tr>";
                tr = tr + '<td><i class="fa fa-pencil" onclick="getSessionData(\'' + data[i].sessionID + '\')" aria-hidden="true" title="Edit"   style="cursor: pointer;"></i>&nbsp;&nbsp;<i class="fa fa-trash" onclick="deleteSessionData(\'' + data[i].sessionID + '\')" aria-hidden="true" title="Delete"   style="cursor: pointer;"></i></td>';
                tr = tr + "<td>" + data[i].sessionName + "</td>";
                tr = tr + "</tr>";
            }
            $('#tbData').html(tr);
            $('#schoolDetails').DataTable({
                destroy: true,
                language: { emptyTable: "No data found" }
            });
            hideLoader();
        },
        error: function (e) { console.log(' fail'); hideLoader(); }
    });
}
function deleteSessionData(id) {
    // Confirm before deleting
    if (!confirm('Are you sure you want to delete this session?')) {
        return;
    }
    $.ajax({
        type: "GET",
        url: "/SetUp/deleteSessionData",
        data: { id: id },
        cache: false,
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            if (data > 0) {
                $("#showp").show();
                $('#ptag').html("Record deleted successfully.");
                $('#SessionName').val('');
                setTimeout(function () { $("#showp").hide(); }, 2000);
                // Tear down the old DataTable and clear its rows so the deleted
                // session disappears immediately instead of lingering until refresh.
                if ($.fn.DataTable.isDataTable('#schoolDetails')) {
                    $('#schoolDetails').DataTable().destroy();
                }
                $('#tbData').empty();
                loadAcademicSessionData();
            }
            else {
                $("#showp").show();
                $('#SessionName').val('');
                $('#ptag').html("Error! Record is not deleted.");
                setTimeout(function () { $("#showp").hide(); }, 2000);
            }
        },
        error: function (e) { console.log(' fail'); }
    });
}

function getSessionData(id) {
    $.ajax({
        type: "GET",
        url: "/SetUp/getSessionData",
        data: { id: id },
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);
            $('#SessionId').val(data[0].sessionID);
            $('#SessionName').val(data[0].sessionName);
            $('#btnSave').text("Update")
        },
        error: function (e) { console.log(' fail'); }
    });
}

function loadSchoolMasterData(id) {
    LoadALLState()
    LoadALLCity();
    $.ajax({
        type: "GET",
        url: "/SetUp/loadSchoolMasterData",
        contentType: "application/json",
        datatype: "json",
        data: { id: id },
        success: function (data) {
            var data = JSON.parse(data);
            $('#form1').show();
            $('#grid').hide();
            $('#addSchool').hide();
            $('#btnSave').text("Update");
            $('#ddlCountry').val(data[0].CountryId);
            $('#ddlState').val(data[0].StateId);
            $('#ddlCity').val(data[0].CityId);
            $('#SchoolName').val(data[0].SchoolName);
            $('#SchoolId').val(data[0].schoolid);
            $('#SchoolCode').val(data[0].SchoolCode);
            $('#BranchCode').val(data[0].BranchCode);
            $('#BranchName').val(data[0].BranchName);
            $('#SocietyID').val(data[0].SocietyId);
            $('#WebSite').val(data[0].Website);
            $('#ContactName').val(data[0].ContactName);
            $('#ContactNo').val(data[0].ContactNo);
            $('#Email').val(data[0].Email);
            $('#FacebookID').val(data[0].FacebookID);
            $('#SchoolAddress1').val(data[0].SchoolAddress1);
            $('#SchoolAddress2').val(data[0].SchoolAddress2);
            $('#PinCode').val(data[0].PinCode);
            $('#yearofestablishment').val(data[0].YearofEst);
            $('#YearOfAffPearson').val(data[0].YearOfAffPearson);
            $('#NocNo').val(data[0].NocNo);
            $('#NocIssuingDate').val(data[0].NocIssuingDate);
            $('#StatusOfAff').val(data[0].StatusOfAff);
            $('#AffNo').val(data[0].AffNo);
            // Select the saved board from the dropdown (match case-insensitively)
            var savedBoard = data[0].AffWithBoard;
            if (savedBoard) {
                $('#AffWithBoard option').each(function () {
                    if ($(this).val() && $(this).val().toLowerCase() === String(savedBoard).toLowerCase()) {
                        $('#AffWithBoard').val($(this).val());
                        return false;
                    }
                });
            }
            $('#ExtOfAffUpTo').val(data[0].ExtOfAffUpTo);
            $('#NameOfTrust').val(data[0].NameOfTrust);
            $('#PeriodUpTo').val(data[0].PeriodUpTo);
            $("#logourl").val(data[0].schoolLogo);
            $('#showlogo').attr('src', data[0].schoolLogo);
            $('#logoImage').attr('href', data[0].schoolLogo);
            $("#SchoolImg").val(data[0].schoolimage);
            $('#showimage').attr('src', data[0].schoolimage);
            $('#schoolImage').attr('href', data[0].schoolimage);

            if (data[0].schoolLogo == 'NULL' || data[0].schoolLogo == '') { $("#showdiv").hide(); }
            else { $("#showdiv").show(); }

            if (data[0].schoolimage == 'NULL' || data[0].schoolimage == '') { $("#showdiv2").hide(); }
            else { $("#showdiv2").show(); }
        },
        error: function (e) { console.log(' fail'); }
    });
}



function loadsectioData() {
    $.ajax({
        type: "GET",
        url: "/SetUp/loadsectioData",
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);
            var tr = "";
            for (var i = 0; i < data.length; i++) {
                tr = tr + "<tr>";
                tr = tr + '<td><i class="fa fa-pencil" onclick="getSectionData(\'' + data[i].SectionID + '\')" aria-hidden="true" title="Edit"   style="cursor: pointer;"></i><i class="fa fa-trash" onclick="deleteSectionData(\'' + data[i].SectionID + '\')" aria-hidden="true" title="Delete"   style="cursor: pointer;"></i></td>';
                tr = tr + "<td>" + data[i].SectionName + "</td>";
                tr = tr + "<td>" + data[i].OrderNo + "</td>";
                tr = tr + "</tr>";
            }
            $('#tbData').html(tr);
            $('#schoolDetails').DataTable({
                destroy: true,
                language: { emptyTable: "No data found" }
            });
        },
        error: function (e) { console.log(' fail'); }
    });
}
function deleteSectionData(id) {
    // Confirm before deleting
    if (!confirm('Are you sure you want to delete this section?')) {
        return;
    }
    $.ajax({
        type: "GET",
        url: "/SetUp/deleteSectionData",
        data: { id: id },
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            if (data > 0) {
                $("#showp").show();
                $('#ptag').html("Record deleted successfully.");
                setTimeout(function () { $("#showp").hide(); }, 2000);
            }
            else {
                $("#showp").show();
                $('#ptag').html("Error!Record is not deleted.");
                setTimeout(function () { $("#showp").hide(); }, 2000);
            }
            loadsectioData();
        },
        error: function (e) { console.log(' fail'); }
    });
}
function getSectionData(id) {
    $.ajax({
        type: "GET",
        url: "/SetUp/getSectionData",
        data: { id: id },
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);
            $('#SectionId').val(data[0].SectionID);
            $('#Section').val(data[0].SectionName);
            $('#SectionOrderNo').val(data[0].OrderNo);
            $('#btnSave').text("Update")
        },
        error: function (e) { console.log(' fail'); }
    });
}


function loadsection() {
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
            $("#Asection").html("");
            $("#Asection").append(s)
        },
        error: function (e) {
            console.log(' fail');
            var s = '<option value="-1">Please Select a section</option>';
            $("#Asection").html("");
            $("#Asection").append(s)
        }
    });
}

function LoadCountry() {
    $.ajax({
        type: "POST",
        url: "/SetUp/LoadCountry",
        success: function (data) {
            var s = '<option value="-1">Please Select a Country</option>';
            for (var i = 0; i < data.length; i++) {
                s += '<option value="' + data[i].countryID + '">' + data[i].countryName + '</option>';
            }
            $("#ddlCountry").html("");
            $("#ddlCountry").append(s)
        },
        error: function (e) { console.log(' fail'); }
    });
}
function LoadCountry1() {
    $.ajax({
        type: "POST",
        url: "/SetUp/LoadCountry",
        success: function (data) {
            var s = '<option value="-1">Please Select a Country</option>';
            for (var i = 0; i < data.length; i++) {
                s += '<option value="' + data[i].countryID + '">' + data[i].countryName + '</option>';
            }
            $("#ddlCountry1").html("");
            $("#ddlCountry1").append(s)
        },
        error: function (e) {
            console.log(' fail');
            var s = '<option value="-1">Please Select a Country</option>';
            $("#ddlCountry1").html("");
            $("#ddlCountry1").append(s)
        }
    });
}
function LoadState(id) {
    return new Promise((resolve, reject) => {
        $.ajax({
            type: "POST",
            url: "/SetUp/LoadState",
            data: { id: id },
            success: function (data) {
                var s = '<option value="-1">Please Select a State</option>';
                for (var i = 0; i < data.length; i++) {
                    s += '<option value="' + data[i].stateID + '">' + data[i].stateName + '</option>';
                }
                $("#ddlState").html("");
                $("#ddlState").append(s)
                resolve(data);
            },
            error: function (e) {
                console.log(' fail');
                var s = '<option value="-1">Please Select a State</option>';
                $("#ddlState").html("");
                $("#ddlState").append(s)
                reject(e);
            }
        });
    });
}

function LoadState1(id) {
    return new Promise((resolve, reject) => {
        $.ajax({
            type: "POST",
            url: "/SetUp/LoadState",
            data: { id: id },
            success: function (data) {
                var s = '<option value="-1">Please Select a State</option>';
                for (var i = 0; i < data.length; i++) {
                    s += '<option value="' + data[i].stateID + '">' + data[i].stateName + '</option>';
                }
                $("#ddlState1").html("");
                $("#ddlState1").append(s)
                resolve(data);
            },
            error: function (e) {
                var s = '<option value="-1">Please Select a State</option>';
                $("#ddlState1").html("");
                $("#ddlState1").append(s)
                console.log(' fail');
                reject(e);
            }
        });
    });
}

function LoadCity(id) {
    return new Promise((resolve, reject) => {
        $.ajax({
            type: "POST",
            url: "/SetUp/LoadCity",
            data: { id: id },
            success: function (data) {
                var s = '<option value="-1">Please Select a City</option>';
                for (var i = 0; i < data.length; i++) {
                    s += '<option value="' + data[i].cityID + '">' + data[i].cityName + '</option>';
                }
                $("#ddlCity").html("");
                $("#ddlCity").append(s)
                resolve(data);
            },
            error: function (e) {
                console.log(' fail');
                var s = '<option value="-1">Please Select a City</option>';
                $("#ddlCity").html("");
                $("#ddlCity").append(s)
                reject(e);
            }
        });
    });
}
function LoadCity1(id) {
    return new Promise((resolve, reject) => {
        $.ajax({
            type: "POST",
            url: "/SetUp/LoadCity",
            data: { id: id },
            success: function (data) {
                var s = '<option value="-1">Please Select a City</option>';
                for (var i = 0; i < data.length; i++) {
                    s += '<option value="' + data[i].cityID + '">' + data[i].cityName + '</option>';
                }
                $("#ddlCity1").html("");
                $("#ddlCity1").append(s)
                resolve(data);
            },
            error: function (e) {
                console.log(' fail');
                var s = '<option value="-1">Please Select a City</option>';
                $("#ddlCity1").html("");
                $("#ddlCity1").append(s);
                reject(e);
            }
        });
    });
}

function LoadALLState(callback) {
    $.ajax({
        type: "POST",
        url: "/SetUp/LoadALLState",
        success: function (data) {
            var s = '<option value="-1">Please Select a State</option>';
            for (var i = 0; i < data.length; i++) {
                s += '<option value="' + data[i].stateID + '">' + data[i].stateName + '</option>';
            }
            $("#ddlState").html("");
            $("#ddlState").append(s);
            if (callback) callback();
        },
        error: function (e) { console.log(' fail'); }
    });
}
function LoadALLCity(callback) {
    $.ajax({
        type: "POST",
        url: "/SetUp/LoadALLCity",
        success: function (data) {
            var s = '<option value="-1">Please Select a City</option>';
            for (var i = 0; i < data.length; i++) {
                s += '<option value="' + data[i].cityID + '">' + data[i].cityName + '</option>';
            }
            $("#ddlCity").html("");
            $("#ddlCity").append(s);
            if (callback) callback();
        },
        error: function (e) { console.log(' fail'); }
    });
}
function LoadALLState1() {
    $.ajax({
        type: "POST",
        url: "/SetUp/LoadALLState",
        success: function (data) {
            var s = '<option value="-1">Please Select a State</option>';
            for (var i = 0; i < data.length; i++) {
                s += '<option value="' + data[i].stateID + '">' + data[i].stateName + '</option>';
            }
            $("#ddlState1").html("");
            $("#ddlState1").append(s)
        },
        error: function (e) { console.log(' fail'); }
    });
}
function LoadALLCity1() {
    $.ajax({
        type: "POST",
        url: "/SetUp/LoadALLCity",
        success: function (data) {
            var s = '<option value="-1">Please Select a City</option>';
            for (var i = 0; i < data.length; i++) {
                s += '<option value="' + data[i].cityID + '">' + data[i].cityName + '</option>';
            }
            $("#ddlCity1").html("");
            $("#ddlCity1").append(s)
        },
        error: function (e) { console.log(' fail'); }
    });
}
function SchoolUploadPopup(title, msg) {
    if (typeof swal === 'function') { swal(title, msg, 'error'); }
    else { alert(msg); }
}

function ValidateSchoolImageUpload(inputId) {
    var el = $(inputId)[0];
    if (!el || !el.files || el.files.length === 0) return false;
    var file = el.files[0];
    var ext = (file.name.split('.').pop() || '').toLowerCase();
    var allowed = ['png', 'jpg', 'jpeg'];
    if (allowed.indexOf(ext) === -1) {
        SchoolUploadPopup('Invalid File', 'Only PNG, JPG and JPEG image formats are allowed. Please select a valid image file.');
        $(inputId).val('');
        return false;
    }
    if (file.size > 3 * 1024 * 1024) {
        SchoolUploadPopup('File Too Large', 'You can only upload an image smaller than 3 MB. Please select a smaller file.');
        $(inputId).val('');
        return false;
    }
    return true;
}

function LoadBoardOptions() {
    $.ajax({
        type: "GET",
        url: "/SetUp/loadBoardData",
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var parsed = JSON.parse(data);
            var s = '<option value="">Please Select a Board</option>';
            for (var i = 0; i < parsed.length; i++) {
                s += '<option value="' + parsed[i].Board + '">' + parsed[i].Board + '</option>';
            }
            $('#AffWithBoard').html(s);
        },
        error: function (e) { console.log(' fail'); }
    });
}

function UploadLogo() {
    if (!ValidateSchoolImageUpload('#uploadFile')) return;
    var files = $('#uploadFile').prop("files");
    var url = "/SetUp/UploadLogoFile?handler=MyUploader";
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
            xhr.setRequestHeader("XSRF-TOKEN", $('input:hidden[name="__RequestVerificationToken"]').val());
        },
        success: function (data) {
            $("#logourl").val(data);
            $("#showdiv").show();
            $('#showlogo').attr('src', data);
            $('#logoImage').attr('href', data);
        },
        complete: function () { }
    });
}
$("#removeimage").click(function () {
    $("#showdiv").hide();
    $('#uploadFile').val(null);
});

function UploadImage() {
    if (!ValidateSchoolImageUpload('#uploadFile2')) return;
    var files = $('#uploadFile2').prop("files");
    var url = "/SetUp/UploadLogoFile?handler=MyUploader";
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
            xhr.setRequestHeader("XSRF-TOKEN", $('input:hidden[name="__RequestVerificationToken"]').val());
        },
        success: function (data) {
            $("#SchoolImg").val(data);
            $("#showdiv2").show();
            $('#showimage').attr('src', data);
            $('#schoolImage').attr('href', data);
        },
        complete: function () { }
    });
}
$("#removeimage2").click(function () {
    $("#showdiv2").hide();
    $('#uploadFile2').val(null);
});

function loadAcademicDetails() {
    var id = $('#SchoolID').val();
    $.ajax({
        type: "GET",
        url: "/SetUp/loadAcademicDetails",
        contentType: "application/json",
        data: { schoolid: id },
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);
            var tr = "";
            for (var i = 0; i < data.length; i++) {
                tr = tr + "<tr>";
                tr = tr + '<td><i class="fa fa-pencil" onclick="getwingSetup(\'' + data[i].id + '\')" aria-hidden="true" title="Edit"   style="cursor:pointer;"></i></td>';
                tr = tr + "<td>" + data[i].wingName + "</td>";
                tr = tr + "<td>" + data[i].session + "</td>";
                tr = tr + "<td>" + data[i].EnquiryStartEndDate + "</td>";
                tr = tr + "<td>" + data[i].RegistrationStartEndDate + "</td>";
                tr = tr + "<td>" + data[i].AdmissionStartEndDate + "</td>";
                tr = tr + "<td>" + data[i].AcademicSessionStartEndDate + "</td>";
                tr = tr + "</tr>";
            }
            $('#tbData1').html(tr);
            $('#AcademicDetails').DataTable({
                destroy: true,
                language: { emptyTable: "No data found" }
            });
        },
        error: function (e) { console.log(' fail'); }
    });
}

function loadsession() {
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
            $("#Session").html("");
            $("#Session").append(s)
        },
        error: function (e) { console.log(' fail'); }
    });
}

function getwingSetup(wingID) {
    var schoolId = $("#SchoolID").val();
    window.location.href = window.location.origin + "/SetUp/wingSetUp?Id=" + wingID + "&schoolId=" + schoolId;
}

function getSchoolWiseWing() {
    var id = $('#SchoolID').val();
    $.ajax({
        type: "GET",
        url: "/SetUp/getWing",
        data: { schoolid: id },
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);
            var s = '<option value="-1">Please Select a wing</option>';
            for (var i = 0; i < data.length; i++) {
                s += '<option value="' + data[i].id + '">' + data[i].wingName + '</option>';
            }
            $("#Wing").html("");
            $("#Wing").append(s)
        },
        error: function (e) { console.log(' fail'); }
    });
}

function loadAdmissionCategoryDropDown() {
    var id = $('#SchoolID').val();
    $.ajax({
        type: "GET",
        url: "/SetUp/admissioncategoryData",
        data: { schoolid: id },
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);
            var s = '';
            for (var i = 0; i < data.length; i++) {
                s += '<option value="' + data[i].CategoryID + '">' + data[i].CategoryName + '</option>';
            }
            $("#AdmissionCategory").html("");
            $("#AdmissionCategory").append(s)
        },
        error: function (e) { console.log(' fail'); }
    });
}

function loadSeatAllocation() {
    var id = $('#SchoolID').val();
    $.ajax({
        type: "GET",
        url: "/SetUp/loadSeatAllocation",
        contentType: "application/json",
        data: { schoolid: id },
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);
            var tr = "";
            for (var i = 0; i < data.length; i++) {
                tr = tr + "<tr>";
                tr = tr + '<td><i class="fa fa-pencil" onclick="getSeatAllocation(\'' + data[i].id + '\')" aria-hidden="true" title="Edit Seat Allocation"   style="cursor:pointer;"></i><i class="fa fa-trash" onclick="deleteSeatAllocation(\'' + data[i].id + '\')" aria-hidden="true" title="delete Seat Allocation"   style="cursor:pointer;"></i></td>';
                tr = tr + "<td>" + data[i].SessionName + "</td>";
                tr = tr + "<td>" + data[i].wingName + "</td>";
                tr = tr + "<td>" + data[i].className + "</td>";
                tr = tr + "<td>" + data[i].StreamName + "</td>";
                tr = tr + "<td>" + data[i].capacity + "</td>";
                tr = tr + '<td><input type="hidden" id="seatAllocationid" value=' + data[i].id + '>' + data[i].SectionSeat + '<i data-bs-toggle="modal" data-bs-target="#myModal" class="fa fa-plus" style="color:white;background:black;border:1px solid black;cursor:pointer;width:17px;font-size:16px" onclick="addsectionDeatilsInseat(\'' + data[i].id + '\')" aria-hidden="true" title="add"></i></td>';
                tr = tr + '<td><input type="hidden" id="admissionCategoryid" value=' + data[i].id + '>' + data[i].AdmissionCategory + '<i data-bs-toggle="modal" data-bs-target="#AddRegistrationModal" class="fa fa-plus" style="color:white;background:black;border:1px solid black;cursor:pointer;width:17px;font-size:16px" onclick="addadmissionCategoryInseat(\'' + data[i].id + '\')" aria-hidden="true" title="add"></i></td>';
                tr = tr + "</tr>";
            }
            $('#tbData2').html(tr);
            $('#SeatAllocation').DataTable({
                destroy: true,
                language: { emptyTable: "No data found" }
            });
        },
        error: function (e) { console.log(' fail'); }
    });
}

function addsectionDeatilsInseat(id) {
    $('#seatAllocationid').val('');
    $('#seatAllocationid').val(id);
    loadSectionList(id);
}
function addadmissionCategoryInseat(id) {
    $('#admissionCategoryid').val('');
    $('#admissionCategoryid').val(id);
    $('#AdmCaterogoryAllocationId').val(id);
    loadAdmCatRegListTable(id);
}

function loadSectionList(seatAllocationId) {
    $.ajax({
        url: '/Setup/GetSectionAllocList',
        type: 'GET',
        data: { seatAllocationId: seatAllocationId },
        success: function (data) {
            var data = JSON.parse(data);
            var html = '';
            for (var i = 0; i < data.length; i++) {
                html += '<tr>';
                html += '<td>' + data[i].SectionName + '</td>';
                html += '<td>' + data[i].capacity + '</td>';
                html += '<td><i class="fa fa-edit" style="cursor:pointer;color:blue" onclick="editSectionAlloc(' + data[i].id + ', \'' + data[i].SectionID + '\',' + data[i].capacity + ')"></i></td>';
                html += '<td><i class="fa fa-trash" style="cursor:pointer;color:red" onclick="deleteSection(' + data[i].id + ')"></i></td>';
                html += '</tr>';
            }
            $('#sectionListTable tbody').html(html);
        }
    });
}


/* ============================================================
   FIXED FUNCTION
   Pehle: dropdown sirf already-saved entries (GetAdmCatRegList) se
          populate hota tha, isliye jab tak koi entry saved na ho,
          dropdown khaali dikhta tha.
   Ab:    dropdown poori Admission Category Master list
          (/SetUp/admissioncategoryData) se populate hota hai,
          aur table (grid) already-saved entries (GetAdmCatRegList) se.
   ============================================================ */
function loadAdmCatRegListTable(admCatAllocationId) {
    // Dropdown ko poori Admission Category Master list se bharo
    $.ajax({
        url: '/SetUp/admissioncategoryData',
        type: 'GET',
        success: function (catData) {
            var catData = JSON.parse(catData);
            var ddl = $('#AdmCategory');
            ddl.empty();
            ddl.append('<option value="-1">Please Select Admission Category</option>');
            $.each(catData, function (i, item) {
                ddl.append(`<option value="${item.CategoryID}">${item.CategoryName}</option>`);
            });
        },
        error: function (e) { console.log(' fail (admissioncategoryData)'); }
    });

    // Table (grid) ko already-saved entries se bharo
    $.ajax({
        url: '/Setup/GetAdmCatRegList',
        type: 'GET',
        data: { admCatAllocationId: admCatAllocationId },
        success: function (data) {
            var data = JSON.parse(data);
            var html = '';
            for (var i = 0; i < data.length; i++) {
                html += '<tr>';
                html += '<td>' + data[i].CategoryName + '</td>';
                html += '<td>' + data[i].RegistrationFees + '</td>';
                html += '<td><i class="fa fa-edit" style="cursor:pointer;color:blue" onclick="editAdmCatReg(' + data[i].seatAllocationID + ', \'' + data[i].AdmissionCategory + '\',' + data[i].RegistrationFees + ')"></i></td>';
                html += '</tr>';
            }
            $('#AdmCatRegListTable tbody').html(html);
        },
        error: function (e) { console.log(' fail (GetAdmCatRegList)'); }
    });
}


function editSectionAlloc(id, SectionID, capacity) {
    $('#sectionAllocationId').val(id);
    $('#Asection').val(SectionID).trigger('change');
    $('#Sectioncapacity').val(capacity);
}

function editAdmCatReg(id, AdmCategoryID, registrationFees) {
    $('#admissionCategoryid').val(id);
    $('#AdmCategory').val(AdmCategoryID).trigger('change');
    $('#RegistrationFees').val(registrationFees);
}

function getSeatAllocation(id) {
    $.ajax({
        type: "GET",
        url: "/SetUp/getSeatAllocation",
        contentType: "application/json",
        data: { seatAllocationID: id },
        dataType: "json",
        success: function (data) {
            var data = JSON.parse(data);
            $('#Session').val(data[0].sessionId)
            $('#Wing').val(data[0].WingID)
            $('#Stream').val(data[0].StreamID)
            $('#Aclass').val(data[0].ClassId)
            $('#capacity').val(data[0].capacity)
            $('#seatallocationId').val(id)
            if (data[0].AdmissionCategory) {
                var categories = data[0].AdmissionCategory.split(',');
                $('#AdmissionCategory').val(categories).trigger('change');
            }
            $('#form1').show();
            $('#btnSeatSave').text('Update')
        },
        error: function (e) { console.log(' fail'); }
    });
}

function deleteSeatAllocation(id) {
    // Confirm before deleting
    if (!confirm('Are you sure you want to delete this seat allocation?')) {
        return;
    }
    $.ajax({
        type: "GET",
        url: "/SetUp/deleteSeatAllocation",
        contentType: "application/json",
        data: { seatAllocationID: id },
        datatype: "json",
        success: function (data) {
            if (data == 1) {
                $('#deleteWing').show();
                setTimeout(function () { $('#deleteWing').fadeOut('fast'); }, 5000);
            }
            else if (data == 2) {
                $('#ExistsWing').show();
                setTimeout(function () { $('#ExistsWing').fadeOut('fast'); }, 5000);
            }
            else {
                $('#deleteWing').hide();
            }
            loadSeatAllocation();
        },
        error: function (e) { console.log(' fail'); }
    });
}


function sectionSeatallo() {
    var seatAllocationId = $('#seatAllocationid').val();
    var sectionAllocationId = $('#sectionAllocationId').val();
    var sectionId = $('#Asection').val();
    var capacity = $('#Sectioncapacity').val();
    if (Asection == -1) {
        $('#Asection').css('border-color', 'red');
        swal("Error", "Please select section", 'error');
    }
    else if (capacity == 0 || capacity == null) {
        $('#Sectioncapacity').css('border-color', 'red');
        swal("Error", "Please select capacity", 'error');
    }
    else {
        $.ajax({
            url: '/SetUp/SaveSectionAllocation',
            type: 'POST',
            data: {
                SectionAllocationId: sectionAllocationId,
                SeatAllocationID: seatAllocationId,
                SectionID: sectionId,
                SectionCapacity: capacity
            },
            success: function (response) {
                alert(response.message);
                $('#sectionAllocationId').val('');
                $('#Asection').val('-1');
                $('#Sectioncapacity').val('');
                loadSectionList(seatAllocationId);
                loadSeatAllocation();
                if (response.result == 1) {
                    $('#sectionseatalloc').show();
                    setTimeout(function () { $('#sectionseatalloc').show() }, 5000);
                }
                else {
                    $('#sectionseatallocExcedd').show();
                    setTimeout(function () { $('#sectionseatallocExcedd').show() }, 5000);
                }
            }
        });
    }
}


function AdmCatRegfeeallo() {
    var admissionCategoryid = $('#admissionCategoryid').val();
    var AdmCategory = $('#AdmCategory').val();
    var RegistrationFees = $('#RegistrationFees').val();
    if (AdmCategory == -1) {
        $('#AdmCategory').css('border-color', 'red');
        swal("Error", "Please select Admission Category", 'error');
    }
    else if (RegistrationFees == 0 || RegistrationFees == null) {
        $('#RegistrationFees').css('border-color', 'red');
        swal("Error", "Please Enter Registration Fees", 'error');
    }
    else {
        $.ajax({
            url: '/SetUp/SaveAdmCatRegfeeAlloocation',
            type: 'POST',
            data: {
                SeatAllocationID: admissionCategoryid,
                AdmCategoryID: AdmCategory,
                RegistrationFees: RegistrationFees
            },
            success: function (response) {
                alert(response.message);
                $('#AdmCaterogoryAllocationId').val('');
                $('#AdmCategory').val('-1');
                $('#RegistrationFees').val('');
                loadAdmCatRegListTable(admissionCategoryid);
                loadSeatAllocation();
                if (response.result == 1) {
                    $('#RegistrationFeesUpdate').show();
                    setTimeout(function () { $('#RegistrationFeesUpdate').show() }, 5000);
                }
                else {
                    $('#RegistrationFeesUpdateExcedd').show();
                    setTimeout(function () { $('#RegistrationFeesUpdateExcedd').show() }, 5000);
                }
            }
        });
    }
}
function deleteSection(id) {
    if (!confirm("Are you sure?")) return;
    var seatAllocationId = $('#seatAllocationid').val();
    $.ajax({
        url: '/Setup/DeleteSectionAllocation',
        type: 'POST',
        data: { id: id },
        success: function (res) {
            alert(res.message);
            loadSectionList(seatAllocationId);
        }
    });
}

function asignUsers(id) {
    window.location.href = window.location.origin + "/SetUp/userSetUp?Id=" + id;
}

function saveUserSetups() {
    var SchoolId = $('#schholid').val();
    var array = [];
    $(".chkusers").each(function () {
        if ($(this).is(':checked')) {
            array.push($(this).val());
            $('#userids').val(array);
        }
    });
    var Userids = $('#userids').val();
    if (Userids != "") {
        $.ajax({
            type: "POST",
            url: "/SetUp/saveUserSetup",
            data: { SchoolId: SchoolId, Userids: Userids },
            success: function (data) {
                if (data == 1) {
                    $('#usersetu').show();
                    setTimeout(function () { $('#usersetu').fadeOut('fast'); }, 5000);
                    $(".chkusers").prop('checked', false);
                    $("#selectall").prop('checked', false);
                }
                else {
                    $('#usersetuserror').show();
                    setTimeout(function () { $('#usersetuserror').fadeOut('fast'); }, 5000);
                    $(".chkusers").prop('checked', false);
                    $("#selectall").prop('checked', false);
                }
            },
            error: function (e) { console.log(' fail'); }
        });
    }
    else {
        alert('please select 1 users')
    }
}


$("#selectall").click(function () {
    if (this.checked) {
        $('.chkusers').each(function () { $(".chkusers").prop('checked', true); })
    } else {
        $('.chkusers').each(function () { $(".chkusers").prop('checked', false); })
    }
});

$('.chkusers').change(function () {
    checkuserscheck();
})

function checkuserscheck() {
    var array = [];
    var count = [];
    $(".chkusers").each(function () {
        count.push($(this).val());
        if ($(this).is(':checked')) { array.push($(this).val()); }
    });
    if (array.length == count.length) { $("#selectall").prop('checked', true); }
    else { $("#selectall").prop('checked', false); }
}

function getAllUsers() {
    var SchoolId = $('#schholid').val();
    $.ajax({
        type: "GET",
        url: "/SetUp/getallUserID",
        data: { SchoolId: SchoolId },
        success: function (data) {
            $(".chkusers").each(function () {
                if (data.includes($(this).val())) {
                    $(this).prop('checked', true);
                    checkuserscheck();
                }
            });
        },
        error: function (e) { console.log(' fail'); }
    });
}


function getgetAllRemainUsers() {
    $.ajax({
        type: "GET",
        url: "/SetUp/getgetAllRemainUsers",
        success: function (data) {
            $(".chkusers").each(function () {
                if (data.includes($(this).val())) {
                    $(this).prop('disabled', false);
                    $("#selectall").prop('disabled', true);
                    checkuserscheck();
                }
                else {
                    $(this).prop('disabled', true);
                }
            });
        },
        error: function (e) { console.log(' fail'); }
    });
}


function loadRoleData() {
    $.ajax({
        type: "GET",
        url: "/SetUp/loadRoleData",
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);
            var tr = "";
            for (var i = 0; i < data.length; i++) {
                tr = tr + "<tr>";
                tr = tr + '<td><i class="fa fa-pencil" onclick="getRoleData(\'' + data[i].RoleID + '\')" aria-hidden="true" title="Edit"   style="cursor: pointer;"></i>&nbsp;&nbsp;<i class="fa fa-trash" onclick="deleteRoleData(\'' + data[i].RoleID + '\')" aria-hidden="true" title="Delete"   style="cursor: pointer;"></i></td>';
                tr = tr + "<td>" + data[i].RoleName + "</td>";
                tr = tr + "</tr>";
            }
            $('#tbData').html(tr);
            $('#RoleMasterDetails').DataTable({
                destroy: true,
                language: { emptyTable: "No data found" }
            });
        },
        error: function (e) { console.log(' fail'); }
    });
}
function deleteRoleData(id) {
    // Ask for confirmation before deleting (same popup as Class Master).
    // SweetAlert2 is used when it is loaded, otherwise fall back to the
    // browser confirm so the record is never deleted without asking.
    if (typeof swal !== 'function') {
        if (!confirm('Are you sure you want to delete this role?')) return;
        doDeleteRoleData(id);
        return;
    }
    swal({
        title: 'Are you sure?',
        text: 'This role and its user assignments will be removed from the active list and kept in the Deleted Records archive. Do you want to continue?',
        icon: 'warning',
        buttons: {
            cancel: { text: 'No, keep it', value: null, visible: true, className: 'btn btn-default', closeModal: true },
            confirm: { text: 'Yes, delete it', value: true, visible: true, className: 'btn btn-danger', closeModal: true }
        }
    }).then(function (confirmed) {
        if (!confirmed) return;
        doDeleteRoleData(id);
    }).catch(function () { /* popup dismissed — do nothing */ });
}

function doDeleteRoleData(id) {
    $.ajax({
        type: "GET",
        url: "/SetUp/deleteRoleData",
        data: { id: id },
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            if (data > 0) {
                $("#showp").show();
                $('#ptag').html("Record deleted successfully.");
                $('#RoleName').val("");
                $('#RoleID').val("0");
                $('#btnSave').text("Save")
                setTimeout(function () { $("#showp").hide(); }, 2000);
            }
            else {
                $("#showp").show();
                $('#RoleName').val("");
                $('#RoleID').val("0");
                $('#btnSave').text("Save");
                $('#ptag').html("Error! Record is not deleted.");
                setTimeout(function () { $("#showp").hide(); }, 2000);
            }
            loadRoleData();
        },
        error: function (e) { console.log(' fail'); }
    });
}

function getRoleData(id) {
    $.ajax({
        type: "GET",
        url: "/SetUp/getRoleData",
        data: { id: id },
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);
            $('#RoleID').val(data[0].RoleID);
            $('#RoleName').val(data[0].RoleName);
            $('#btnSave').text("Update")
        },
        error: function (e) { console.log(' fail'); }
    });
}

function AllRoleList() {
    $.ajax({
        type: "GET",
        url: "/SetUp/AllRoleList",
        success: function (data) {
            var s = '<option value="-1">Please Select a RoleID</option>';
            for (var i = 0; i < data.length; i++) {
                s += '<option value="' + data[i].roleID + '">' + data[i].roleName + '</option>';
            }
            $("#ddlRoleID").html("");
            $("#ddlRoleID").append(s)
        },
        error: function (e) { console.log(' fail'); }
    });
}

function AllTypeList() {
    $.ajax({
        type: "GET",
        url: "/SetUp/AllTypeList",
        success: function (data) {
            var s = '<option value="-1">Please Select a GridType</option>';
            for (var i = 0; i < data.length; i++) {
                s += '<option value="' + data[i].gridTypeID + '">' + data[i].gridTypeName + '</option>';
            }
            $("#ddlTypeID").html("");
            $("#ddlTypeID").append(s)
        },
        error: function (e) { console.log(' fail'); }
    });
}

function AllPermissionList() {
    $.ajax({
        type: "GET",
        url: "/SetUp/AllPermissionList",
        success: function (data) {
            var s = '';
            for (var i = 0; i < data.length; i++) {
                s += '<option value="' + data[i].permissionID + '">' + data[i].permissionName + '</option>';
            }
            $("#ddlPermissionID").html("");
            $("#ddlPermissionID").append(s)
        },
        error: function (e) { console.log(' fail'); }
    });
}


function AllEnquiryColumnList(selectedTypeID) {
    $.ajax({
        type: "GET",
        url: `/SetUp/AllEnquiryColumnList?selectedTypeID=${selectedTypeID}`,
        success: function (data) {
            var s = '';
            for (var i = 0; i < data.length; i++) {
                s += '<option value="' + data[i].columnID + '">' + data[i].columnName + '</option>';
            }
            $("#ddlEnquiryColumn").html("");
            $("#ddlEnquiryColumn").append(s)
        },
        error: function (e) { console.log(' fail'); }
    });
}

function AllPermissionData() {
    $.ajax({
        type: "GET",
        url: "/SetUp/AllPermissionList",
        success: function (data) {
            var s = '<option value="">Select Permission Data</option>';
            for (var i = 0; i < data.length; i++) {
                s += '<option value="' + data[i].permissionID + '">' + data[i].permissionName + '</option>';
            }
            $("#ddlPermission").html("");
            $("#ddlPermission").append(s)
        },
        error: function (e) { console.log(' fail'); }
    });
}

function GetMainMenus() {
    $.ajax({
        type: "GET",
        url: "/SetUp/GetMainMenus",
        success: function (data) {
            $.each(data, function (i, item) {
                $('#ddlMainMenu').append(`<option value="${item.controller}" data-controller="${item.controller}">${item.name}</option>`);
            });
        },
        error: function (e) { console.log(' fail'); }
    });
}

function GetSubMainMenu(controller) {
    $.ajax({
        type: "GET",
        url: `/SetUp/GetSubMainMenu?controller=${controller}`,
        success: function (data) {
            $('#ddlSubMenu').empty().append('<option value="">-- Select Sub Menu --</option>');
            $.each(data, function (i, item) {
                $('#ddlSubMenu').append(`<option value="${item.id}" data-action="${item.action}" data-controller="${item.controller}">${item.name}</option>`);
            });
            $('#ddlSubMenu').prop('disabled', false);
        },
        error: function (e) { console.log(' fail'); }
    });
}
function AllRoleListUser() {
    $.ajax({
        type: "GET",
        url: "/SetUp/AllRoleList",
        success: function (data) {
            var s = '';
            for (var i = 0; i < data.length; i++) {
                s += '<option value="' + data[i].roleID + '">' + data[i].roleName + '</option>';
            }
            $("#ddlRoleID").html("");
            $("#ddlRoleID").append(s)
        },
        error: function (e) { console.log(' fail'); }
    });
}
function loadSchoolUserData() {
    $.ajax({
        type: "GET",
        url: "/SetUp/loadSchoolUserData",
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);
            var tr = "";
            var canChangeEmail = (window.canChangeSchoolUserEmail === true);
            for (var i = 0; i < data.length; i++) {
                var email = data[i].emailid || '';
                var userId = data[i].userID || '';
                tr = tr + "<tr>";
                tr = tr + "<td>" + (data[i].firstName || '') + "</td>";
                tr = tr + "<td>" + (data[i].lastName || '') + "</td>";
                tr = tr + "<td>" + email + "</td>";
                tr = tr + "<td>" + (data[i].contactNumber || '') + "</td>";
                tr = tr + "<td>" + (data[i].gender || '') + "</td>";
                tr = tr + "<td>" + (data[i].jobtitle || '') + "</td>";
                if (canChangeEmail) {
                    var fullName = ((data[i].firstName || '') + ' ' + (data[i].lastName || '')).trim();
                    tr = tr + '<td class="text-nowrap">' +
                        '<button type="button" class="btn btn-sm btn-outline-primary change-school-user-email"' +
                        ' data-userid="' + userId + '" data-email="' + email + '">' +
                        '<i class="fa fa-envelope"></i> Change Email</button> ' +
                        '<button type="button" class="btn btn-sm btn-outline-danger delete-school-user"' +
                        ' data-userid="' + userId + '" data-email="' + email + '" data-name="' + fullName + '">' +
                        '<i class="fa fa-trash"></i> Delete</button></td>';
                }
                tr = tr + "</tr>";
            }
            $('#tbData').html(tr);
            $('#schoolUser').DataTable({
                destroy: true,
                language: { emptyTable: "No data found" }
            });
        },
        error: function (e) { console.log(' fail'); }
    });
}


function LoadUsers() {
    $.ajax({
        type: "GET",
        url: "/SetUp/GetUsers",
        success: function (data) {
            var s = '<option value="-1">Select User</option>';
            for (var i = 0; i < data.length; i++) {
                s += `<option value="${data[i].userId}">${data[i].userName}</option>`;
            }
            $("#UserDropdown").html(s);
        }
    });
}


function LoadUserRoles(userId) {
    $.ajax({
        type: "GET",
        url: `/SetUp/GetUserRoles?userId=${userId}`,
        success: function (selectedRoles) {
            // Role IDs are GUID strings (AspNetRoles.Id) - compare as strings
            const selectedRoleIds = selectedRoles.map(role => String(role.roleID));
            $("#ddlRoleID option").each(function () {
                const val = $(this).val();
                $(this).prop("selected", selectedRoleIds.includes(val));
            });
            $("#ddlRoleID").trigger("change");
        }
    });
}


function LoadRolePermission(roleID) {
    $.ajax({
        type: "GET",
        url: `/SetUp/GetRolePermission?roleID=${roleID}`,
        success: function (selectedPermissionId) {
            const selectedPermissionIds = selectedPermissionId.map(permission => permission.permissionID);
            $("#ddlPermissionID option").each(function () {
                const val = parseInt($(this).val());
                $(this).prop("selected", selectedPermissionIds.includes(val));
            });
            $("#ddlPermissionID").trigger("change");
        }
    });
}


function LoadRoleEnqColumn(roleID, typeID) {
    $.ajax({
        type: "GET",
        url: `/SetUp/GetRoleEnqColumn?roleID=${roleID}&typeID=${typeID}`,
        success: function (selectedRoleEnqColumnID) {
            const selectedRoleEnqColumnIDs = selectedRoleEnqColumnID.map(ColumnGridMaster => ColumnGridMaster.columnID);
            $("#ddlEnquiryColumn option").each(function () {
                const val = parseInt($(this).val());
                $(this).prop("selected", selectedRoleEnqColumnIDs.includes(val));
            });
            $("#ddlEnquiryColumn").trigger("change");
        }
    });
}


function SaveUserRoles() {
    const userId = $("#UserDropdown").val();
    const roleIds = $("#ddlRoleID").val();
    if (userId === "-1" || !roleIds.length) {
        alert("Please select user and roles.");
        return;
    }
    $.ajax({
        type: "POST",
        url: "/SetUp/SaveUserRoles",
        contentType: "application/json",
        data: JSON.stringify({
            UserID: userId,
            RoleIDs: roleIds
        }),
        success: function (res) { alert("Roles saved successfully."); },
        error: function () { alert("Error saving roles."); }
    });
}


function loadUserRoleMaster() {
    var id = $('#SchoolID').val();
    $.ajax({
        type: "GET",
        url: "/SetUp/loadUserRoleMaster",
        contentType: "application/json",
        data: { schoolid: id },
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);
            var tr = "";
            for (var i = 0; i < data.length; i++) {
                tr = tr + "<tr>";
                tr = tr + "<td>" + data[i].userName + "</td>";
                tr = tr + "<td>" + data[i].emailid + "</td>";
                let roles = data[i].roleName.split(',');
                let badges = '';
                for (let j = 0; j < roles.length; j++) {
                    let role = roles[j].trim();
                    if (role === '') continue;
                    badges += '<span class="badge bg-purple me-1 mb-1">' + role + '</span>';
                }
                // keep the td a real table cell so the column stays aligned with its header
                tr += "<td><div class='d-flex flex-wrap align-items-center'>" + badges + "</div></td>";
                // Admin: edit registered (login) email id
                tr += "<td><a href='javascript:;' class='btn btn-sm btn-warning' onclick=\"EditUserEmail('" + data[i].userID + "', '" + String(data[i].emailid || '').replace(/'/g, "\\'") + "')\" title='Change registered email id'><i class='fa fa-pencil'></i> Edit Email</a></td>";
                tr = tr + "</tr>";
            }
            $('#tbData').html(tr);
            $('#UserRoleMasterDetails').DataTable({
                destroy: true,
                language: { emptyTable: "No data found" }
            });
        },
        error: function (e) { console.log(' fail'); }
    });
}


// Admin: load selected user into the form to change their registered email id
function EditUserEmail(userID, emailid) {
    $("#UserDropdown").val(userID).trigger("change"); // also preselects current roles
    $("#txtEmailID").val(emailid);
    $("html, body").animate({ scrollTop: 0 }, "fast");
    $("#txtEmailID").focus();
}


function loadRoleEnqColMaster() {
    var id = $('#SchoolID').val();
    $.ajax({
        type: "GET",
        url: "/SetUp/loadRoleEnqColMaster",
        contentType: "application/json",
        data: { schoolid: id },
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);
            var tr = "";
            for (var i = 0; i < data.length; i++) {
                tr = tr + "<tr>";
                tr = tr + "<td>" + data[i].RoleName + "</td>";
                tr = tr + "<td>" + data[i].TypeName + "</td>";
                let Columns = data[i].DisplayName.split(',');
                let badges = '';
                for (let j = 0; j < Columns.length; j++) {
                    let Column = Columns[j].trim();
                    badges += '<span class="badge bg-purple m-1">' + Column + '</span> ';
                }
                tr += "<td class='d-flex flex-wrap'>" + badges + "</td>";
                tr = tr + "</tr>";
            }
            $('#tbData').html(tr);
            $('#UserRoleEnquiryColumnDetails').DataTable({
                destroy: true,
                language: { emptyTable: "No data found" }
            });
        },
        error: function (e) { console.log(' fail'); }
    });
}


function loadRolePermissionMaster() {
    var id = $('#SchoolID').val();
    $.ajax({
        type: "GET",
        url: "/SetUp/loadRolePermissionMaster",
        contentType: "application/json",
        data: { schoolid: id },
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);
            var tr = "";
            for (var i = 0; i < data.length; i++) {
                tr = tr + "<tr>";
                tr = tr + "<td>" + data[i].RoleName + "</td>";
                let permissions = data[i].PermissionName.split(',');
                let badges = '';
                for (let j = 0; j < permissions.length; j++) {
                    let permission = permissions[j].trim();
                    badges += '<span class="badge bg-purple m-1">' + permission + '</span> ';
                }
                tr += "<td class='d-flex flex-wrap'>" + badges + "</td>";
                tr = tr + "</tr>";
            }
            $('#tbData').html(tr);
            $('#UserRolePermissionDetails').DataTable({
                destroy: true,
                language: { emptyTable: "No data found" }
            });
        },
        error: function (e) { console.log(' fail'); }
    });
}


function loadPermissionData() {
    $.ajax({
        type: "GET",
        url: "/SetUp/loadPermissionData",
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);
            var tr = "";
            for (var i = 0; i < data.length; i++) {
                tr = tr + "<tr>";
                tr = tr + '<td><i class="fa fa-pencil" onclick="getPermissionData(\'' + data[i].Id + '\')" aria-hidden="true" title="Edit"   style="cursor: pointer;"></td>';
                tr = tr + "<td>" + data[i].PermissionName + "</td>";
                tr = tr + "</tr>";
            }
            $('#tbData').html(tr);
            $('#PermissionMasterDetails').DataTable({
                destroy: true,
                language: { emptyTable: "No data found" }
            });
        },
        error: function (e) { console.log(' fail'); }
    });
}

function getPermissionData(id) {
    $.ajax({
        type: "GET",
        url: "/SetUp/getPermissionData",
        data: { id: id },
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);
            $('#PermissionID').val(data[0].Id);
            $('#PermissionName').val(data[0].PermissionName);
            $('#btnSave').text("Update")
        },
        error: function (e) { console.log(' fail'); }
    });
}


function loadSideBarPermission() {
    $.ajax({
        type: "GET",
        url: "/SetUp/loadSideBarPermissionData",
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);
            const baseUrl = window.location.origin + "/";
            var tr = "";
            for (var i = 0; i < data.length; i++) {
                tr = tr + "<tr>";
                tr = tr + "<td>" + data[i].MainMenu + "</td>";
                tr = tr + "<td>" + data[i].SubMenuItem + "</td>";
                tr = tr + "<td>" + baseUrl + data[i].Controller + "/" + data[i].Action + "</td>";
                tr = tr + "<td>" + data[i].PermissionName + "</td>";
                tr = tr + "</tr>";
            }
            $('#tbData').html(tr);
            $('#SideBarPermissionDetails').DataTable({
                destroy: true,
                language: { emptyTable: "No data found" }
            });
        },
        error: function (e) { console.log(' fail'); }
    });
}