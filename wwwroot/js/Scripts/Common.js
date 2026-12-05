function getCookie(name) {
    var v = document.cookie.match('(^|;) ?' + name + '=([^;]*)(;|$)');
    return v ? v[2] : null;
}
function setCookie(name, value, days) {
    var d = new Date();
    d.setTime(d.getTime() + (days * 24 * 60 * 60 * 1000));
    document.cookie = name + '=' + value + ';expires=' + d.toUTCString() + ';path=/';
}

function loadPaymentMode() {
    $.ajax({
        type: "GET",
        url: "/Enquiry/loadPaymentMode",
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);
            var s = '<option value="-1">Please Select a Payment Mode</option>';
            for (var i = 0; i < data.length; i++) {
                s += '<option value="' + data[i].ID + '">' + data[i].PaymentType + '</option>';
            }
            $("#paymentMode").html("");
            $("#paymentMode").append(s)
        },
        error: function (e) {
            console.log(' fail');
        }
    });
}


$("#Copypaddress").on("click", function () {
    LoadALLState()
    LoadALLCity();
    if (this.checked) {

        $("#ddlCountry").val($("#ddlCountry1").val());
        // Load states first then set value
        LoadALLState(function () {
            $("#ddlState").val($("#ddlState1").val());

            // After state loaded, load cities
            LoadALLCity(function () {
                $("#ddlCity").val($("#ddlCity1").val());
            });
        });
        //$("#ddlState").val($("#ddlState1").val());
        //$("#ddlCity").val($("#ddlCity1").val());

        $("#PAddress").val($("#CAddress").val());

        $("#PPost").val($("#CPost").val());
        $("#PThana").val($("#CThana").val());
        $("#PTahsil").val($("#CTahsil").val());
        $("#PPinCode").val($("#CPinCode").val());

        $("#PAddress").attr('readonly', 'true');
        $("#PPost").attr('readonly', 'true');
        $("#PThana").attr('readonly', 'true');
        $("#PTahsil").attr('readonly', 'true');
        $("#PPinCode").attr('readonly', 'true');


        $("#ddlCountry").prop('disabled', 'disabled');
        $("#ddlState").prop('disabled', 'disabled');
        $("#ddlCity").prop('disabled', 'disabled');


    }
    else {
        $("#PAddress").val('');
        $("#ddlCountry option[value='-1']").attr("selected", "true");
        $("#ddlState option[value='-1']").attr("selected", "selected");
        $("#ddlCity option[value='-1']").attr("selected", "selected");
        // Clear state and city options completely
        $("#ddlState").empty().append('<option value="-1">Please Select a State</option>');
        $("#ddlCity").empty().append('<option value="-1">Please Select a City</option>');
        $("#PPost").val('');
        $("#PThana").val('');
        $("#PTahsil").val('');
        $("#PPinCode").val('');

        $("#PAddress").removeAttr("readonly");
        $("#ddlCountry").removeAttr("disabled");
        $("#ddlState").removeAttr("disabled");
        $("#ddlCity").removeAttr("disabled");
        $("#PPost").removeAttr("readonly");
        $("#PThana").removeAttr("readonly");
        $("#PTahsil").removeAttr("readonly");
        $("#PPinCode").removeAttr("readonly");
    }
});


function deleteBloodGroup(id) {
    // Confirm before deleting
    if (!confirm('Are you sure you want to delete this blood group?')) {
        return;
    }
    $.ajax({
        type: "GET",
        url: "/Common/deleteBloodGroup",
        data: { id: id },
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            if (data > 0) {
                $('#showp').show();
                $('#ptag').html('Record removed. It is kept in the Deleted Records archive.');
                setTimeout(function () { $('#showp').hide(); }, 2000);
            }
            else {
                $('#showp').show();
                $('#ptag').html('Error!The record has a reference');
                setTimeout(function () { $('#showp').hide(); }, 2000);
            }
            ListBloodGroupData();
        },
        error: function (e) {
            console.log('Error in DeleteProfessionData');
        }

    });
}

function ListBloodGroupData() {

    $.ajax({
        type: "GET",
        url: "/Common/ListBloodGroupData",
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);

            var tr = "";
            if (data.length > 0) {
                for (var i = 0; i < data.length; i++) {
                    tr = tr + "<tr>";
                    tr = tr + '<td><i class="fa fa-pencil" onclick="getBloodGroupData(\'' + data[i].BloodGroupID + '\')" aria-hidden="true" title="Edit"   style="cursor: pointer;text-indent: 1em; "></i><i class="fa fa-trash" onclick="deleteBloodGroup(\'' + data[i].BloodGroupID + '\')" aria-hidden="true" title="Delete"  style="cursor: pointer;"></i></td>';
                    tr = tr + "<td>" + data[i].BloodGroupName + "</td>";
                    tr = tr + "</tr>";
                }
            }
            else {
                tr = tr + "<tr style='text-align: center;'><td colspan='5'>No data found</td ></tr >";
            }
            $('#tbData').html(tr);
            $('#BloodGroupNameDetails').DataTable();
            Pace.stop();
        },
        error: function (e) {
            console.log(' fail');
        }
    });
}

function getBloodGroupData(id) {
    $.ajax({
        type: "GET",
        url: "/Common/getBloodGroupData",
        data: { id: id },
        contentType: "application/json",
        datatype: "json",
        success: function (data) {

            var data = JSON.parse(data);
            $('#BloodGroupName').val(data[0].BloodGroupName);
            $('#BloodGroupID').val(data[0].BloodGroupID)
            $('#btnSave').text("Update")

        },
        error: function (e) {
            console.log(' fail');
        }
    });
}





function ListQualificationData() {

    $.ajax({
        type: "GET",
        url: "/Common/ListQualificationData",
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);

            var tr = "";
            if (data.length > 0) {
                for (var i = 0; i < data.length; i++) {
                    tr = tr + "<tr>";
                    tr = tr + '<td><i class="fa fa-pencil" onclick="getQualificationData(\'' + data[i].QualificationID + '\')" aria-hidden="true" title="Edit"   style="cursor: pointer;"></i><i class="fa fa-trash" onclick="DeleteQualificationData(\'' + data[i].QualificationID + '\')" aria-hidden="true" title="Delete"   style="cursor: pointer;"></i></td>';
                    tr = tr + "<td>" + data[i].QualificationName + "</td>";
                    tr = tr + "</tr>";
                }
            }
            else {
                tr = tr + "<tr style='text-align: center;'><td colspan='5'>No data found</td ></tr >";
            }
            $('#tbData').html(tr);
            $('#QualificationDetails').DataTable();
        },
        error: function (e) {
            console.log(' fail');
        }
    });
}

function ListCountry() {

    $.ajax({
        type: "GET",
        url: "/Common/ListCountry",
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);

            var tr = "";
            if (data.length > 0) {
                for (var i = 0; i < data.length; i++) {
                    tr = tr + "<tr>";
                    tr = tr + '<td><i class="fa fa-pencil" onclick="getCountryData(\'' + data[i].CountryId + '\')" aria-hidden="true" title="Edit"   style="cursor: pointer;"></i><i class="fa fa-trash" onclick="DeleteCountryMaster(\'' + data[i].CountryId + '\')" aria-hidden="true" title="Delete"   style="cursor: pointer;"></i></td>';
                   tr = tr + "<td>" + data[i].CountryName + "</td>";
                    tr = tr + "</tr>";
                }
            }
            else {
                tr = tr + "<tr style='text-align: center;'><td colspan='5'>No data found</td ></tr >";
            }
            $('#tbData').html(tr);
            $('#CountryDetails').DataTable();
        },
        error: function (e) {
            console.log(' fail');
        }
    });
}


function ListCategory() {

    $.ajax({
        type: "GET",
        url: "/Common/ListCategory",
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);

            var s = '<option value="-1">Please Select a Category</option>';
            for (var i = 0; i < data.length; i++) {
                s += '<option value="' + data[i].CategoryID + '">' + data[i].CategoryName + '</option>';
            }
            $("#SCategory").html("");
            $("#SCategory").append(s)
        },
        error: function (e) {
            console.log(' fail');
        }
    });
}

function ListOccupationData() {

    $.ajax({
        type: "GET",
        url: "/Common/ListOccupationData",
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);

            var tr = "";
            if (data.length > 0) {
                for (var i = 0; i < data.length; i++) {
                    tr = tr + "<tr>";
                    tr = tr + '<td><i class="fa fa-pencil" onclick="getOccupation(\'' + data[i].OccupationID + '\')" aria-hidden="true" title="Edit"   style="cursor: pointer;"></i><i class="fa fa-trash" onclick="DeleteOccupation(\'' + data[i].OccupationID + '\')" aria-hidden="true" title="Delete"   style="cursor: pointer;"></i></td>';
                    tr = tr + "<td>" + data[i].OccupationName + "</td>";
                    tr = tr + "</tr>";
                }
            }
            else {
                tr = tr + "<tr style='text-align: center;'><td colspan='5'>No data found</td ></tr >";
            }
            $('#tbData').html(tr);
            $('#OccupationDetails').DataTable();
        },
        error: function (e) {
            console.log(' fail');
        }
    });
}

function getOccupation(id) {
    $.ajax({
        type: "GET",
        url: "/Common/getOccupation",
        data: { id: id },
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);
            $('#OccupationName').val(data[0].OccupationName);
            $('#OccupationID').val(data[0].OccupationID)
            $('#btnSave').text("Update")

        },
        error: function (e) {
            console.log(' fail');
        }
    });
}

function LoadCategoryData() {

    $.ajax({
        type: "GET",
        url: "/Common/ListCategory",
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);

            var tr = "";
            if (data.length > 0) {
                for (var i = 0; i < data.length; i++) {
                    tr = tr + "<tr>";
                    tr = tr + '<td><i class="fa fa-pencil" onclick="getCategoryData(\'' + data[i].CategoryID + '\')" aria-hidden="true" title="Edit"   style="cursor: pointer;"></i><i class="fa fa-trash" onclick="DeleteCategoryData(\'' + data[i].CategoryID + '\')" aria-hidden="true" title="Delete"   style="cursor: pointer;"></i></td>';
                    tr = tr + "<td>" + data[i].CategoryName + "</td>";
                    tr = tr + "</tr>";
                }
            }
            else {
                tr = tr + "<tr style='text-align: center;'><td colspan='5'>No data found</td ></tr >";
            }
            $('#tbData').html(tr);
            $('#CategoryDetails').DataTable();
        },
        error: function (e) {
            console.log(' fail');
        }
    });
}

function ListDocumentType() {

    $.ajax({
        type: "GET",
        url: "/Common/ListDocumentType",
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);

            var tr = "";
            if (data.length > 0) {
                for (var i = 0; i < data.length; i++) {
                    tr = tr + "<tr>";
                    tr = tr + '<td><i class="fa fa-pencil" onclick="getDocumentTypeData(\'' + data[i].DocumentTypeID + '\')" aria-hidden="true" title="Edit"   style="cursor: pointer;text-indent: 1em; "><i class="fa fa-trash" onclick="DeleteDocument(\'' + data[i].DocumentTypeID + '\')" aria-hidden="true" title="Delete"  style="cursor: pointer;"></td>';
                    tr = tr + "<td>" + data[i].DocumentTypeName + "</td>";
                    tr = tr + "<td>" + data[i].DocumentTypeCode + "</td>";
                    tr = tr + "<td>" + data[i].ForStaff + "</td>";
                    tr = tr + "<td>" + data[i].ForStudent + "</td>";
                    tr = tr + "</tr>";
                }
            }
            else {
                tr = tr + "<tr style='text-align: center;'><td colspan='5'>No data found</td ></tr >";
            }
            $('#tbData').html(tr);
            $('#DocumentTypeDetails').DataTable();
        },
        error: function (e) {
            console.log(' fail');
        }
    });
}

function ListDocumentConfigType() {
    $.ajax({
        type: "GET",
        url: "/Common/ListDocumentConfigType",
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);

            var tr = "";
            if (data.length > 0) {
                for (var i = 0; i < data.length; i++) {
                    var applicableFor = data[i].ApplicableFor == 1 ? "Student" : "Staff";
                    var requirement = data[i].RequirementType == 1 ? "Mandatory" : "Optional";

                    tr = tr + "<tr>";
                    tr = tr + '<td><i class="fa fa-pencil" onclick="getDocumentConfigType(\'' + data[i].DocumentConfigID + '\')" aria-hidden="true" title="Edit"   style="cursor: pointer;text-indent: 1em; "><i class="fa fa-trash" onclick="DeleteDocumentConfigType(\'' + data[i].DocumentConfigID + '\')" aria-hidden="true" title="Delete"  style="cursor: pointer;"></td>';
                    tr = tr + "<td>" + applicableFor + "</td>";
                    tr = tr + "<td>" + data[i].CategoryName + "</td>";
                    tr = tr + "<td>" + data[i].EmployeeTypeName + "</td>";
                    tr = tr + "<td>" + data[i].Documents + "</td>";
                    tr = tr + "<td>" + requirement + "</td>";
                    tr = tr + "</tr>";
                }
            }
            else {
                tr = tr + "<tr style='text-align: center;'><td colspan='5'>No data found</td ></tr >";
            }
            $('#tbData').html(tr);
            $('#DocumentConfigDetails').DataTable();
        },
        error: function (e) {
            console.log(' fail');
        }
    });
}

function ListCity() {

    $.ajax({
        type: "GET",
        url: "/Common/ListCity",
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);

            var tr = "";
            if (data.length > 0) {
                for (var i = 0; i < data.length; i++) {
                    tr = tr + "<tr>";
                    tr = tr + '<td><i class="fa fa-pencil" onclick="getCityData(\'' + data[i].CityID + '\')" aria-hidden="true" title="Edit"   style="cursor: pointer;"></i><i class="fa fa-trash" onclick="DeleteCity(\'' + data[i].CityID + '\')" aria-hidden="true" title="Delete"   style="cursor: pointer;"></i></td>';
                    tr = tr + "<td>" + data[i].CountryName + "</td>";
                    tr = tr + "<td>" + data[i].StateName + "</td>";
                    tr = tr + "<td>" + data[i].CityName + "</td>";
                    tr = tr + "</tr>";
                }
            }
            else {
                tr = tr + "<tr style='text-align: center;'><td colspan='5'>No data found</td ></tr >";
            }
            $('#tbData').html(tr);
            $('#CityDetails').DataTable();
        },
        error: function (e) {
            console.log(' fail');
        }
    });
}

function LoadCountry() {
    return new Promise(function (resolve, reject) {
        $.ajax({
            type: "POST",
            url: "/SetUp/LoadCountry",
            success: function (data) {
                var s = '<option value="-1">Please Select a Country</option>';
                for (var i = 0; i < data.length; i++) {
                    s += '<option value="' + data[i].countryID + '">' + data[i].countryName + '</option>';
                }
                $("#ddlCountry").html("");
                $("#ddlCountry").append(s);
                resolve();
            },
            error: function (e) {
                reject(e);
                console.log(' fail');
            }
        });
    });
}
function LoadState(id) {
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
        },
        error: function (e) {
            console.log(' fail');
        }
    });
}
function LoadStateAsync(countryId) {
    return new Promise(function (resolve, reject) {
        $.ajax({
            type: "POST",
            url: "/SetUp/LoadState",
            data: { id: countryId },
            success: function (data) {
                var s = '<option value="-1">Please Select a State</option>';
                for (var i = 0; i < data.length; i++) {
                    s += '<option value="' + data[i].stateID + '">' + data[i].stateName + '</option>';
                }
                $("#ddlState").html(s);
                resolve();
            },
            error: function (e) {
                reject(e);
            }
        });
    });
}
function ListState() {

    $.ajax({
        type: "GET",
        url: "/Common/ListState",
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);
            var tr = "";
            if (data.length > 0) {
                for (var i = 0; i < data.length; i++) {
                    tr = tr + "<tr>";
                    tr = tr + '<td><i class="fa fa-pencil" onclick="getStateData(\'' + data[i].StateID + '\')" aria-hidden="true" title="Edit"   style="cursor: pointer;"></i><i class="fa fa-trash" onclick="DeleteState(\'' + data[i].StateID + '\')" aria-hidden="true" title="Delete"   style="cursor: pointer;"></i></td>';
                    tr = tr + "<td>" + data[i].countryName + "</td>";
                    tr = tr + "<td>" + data[i].StateName + "</td>";
                    tr = tr + "</tr>";
                }
            }
            else {
                tr = tr + "<tr style='text-align: center;'><td colspan='5'>No data found</td ></tr >";
            }
            $('#tbData').html(tr);
            $('#StateDetails').DataTable();
        },
        error: function (e) {
            console.log(' fail');
        }
    });
}


function loadTitleData() {

    $.ajax({
        type: "GET",
        url: "/Common/loadTitleData",
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);

            var tr = "";
            if (data.length > 0) {
                for (var i = 0; i < data.length; i++) {
                    tr = tr + "<tr>";
                    tr = tr + '<td><i class="fa fa-pencil" onclick="getTitleData(\'' + data[i].TitleID + '\')" aria-hidden="true" title="Edit"   style="cursor: pointer;"></i><i class="fa fa-trash" onclick="DeleteTitle(\'' + data[i].TitleID + '\')" aria-hidden="true" title="Delete"   style="cursor: pointer;"></i></td>';
                    tr = tr + "<td>" + data[i].TitleName + "</td>";
                    tr = tr + "</tr>";
                }
            }
            else {
                tr = tr + "<tr style='text-align: center;'><td colspan='5'>No data found</td ></tr >";
            }
            $('#tbData').html(tr);
            $('#schoolDetails').DataTable();
        },
        error: function (e) {
            console.log(' fail');
        }
    });
}

function loadHouseData() {

    $.ajax({
        type: "GET",
        url: "/Common/loadHouseData",
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);

            var tr = "";
            if (data.length > 0) {
                for (var i = 0; i < data.length; i++) {
                    tr = tr + "<tr>";
                    tr = tr + '<td><i class="fa fa-pencil" onclick="getHouseData(\'' + data[i].HouseID + '\')" aria-hidden="true" title="Edit"   style="cursor: pointer;"></i><i class="fa fa-trash" onclick="DeleteHouse(\'' + data[i].HouseID + '\')" aria-hidden="true" title="Delete Data"   style="cursor: pointer;"></i></td>';
                    tr = tr + "<td>" + data[i].HouseName + "</td>";
                    tr = tr + "</tr>";
                }
            }
            else {
                tr = tr + "<tr style='text-align: center;'><td colspan='5'>No data found</td ></tr >";
            }
            $('#tbData').html(tr);
            $('#schoolDetails').DataTable();
        },
        error: function (e) {
            console.log(' fail');
        }
    });
}


function loadReligionData() {

    $.ajax({
        type: "GET",
        url: "/Common/loadReligionData",
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);

            var tr = "";
            if (data.length > 0) {
                for (var i = 0; i < data.length; i++) {
                    tr = tr + "<tr>";
                    tr = tr + '<td><i class="fa fa-pencil" onclick="getReligionData(\'' + data[i].ReligionID + '\')" aria-hidden="true" title="Edit"   style="cursor: pointer;"></i><i class="fa fa-trash" onclick="DeleteReligon(\'' + data[i].ReligionID + '\')" aria-hidden="true" title="Delete"   style="cursor: pointer;"></i></td>';
                     tr = tr + "<td>" + data[i].ReligionName + "</td>";
                    tr = tr + "</tr>";
                }
            }
            else {
                tr = tr + "<tr style='text-align: center;'><td colspan='5'>No data found</td ></tr >";
            }
            $('#tbData').html(tr);
            $('#schoolDetails').DataTable();
        },
        error: function (e) {
            console.log(' fail');
        }
    });
}
//function loadStudentTitle() {

//    $.ajax({
//        type: "GET",
//        url: "/Common/loadTitleData",
//        contentType: "application/json",
//        datatype: "json",
//        success: function (data) {
//            var data = JSON.parse(data);

//            var s = '<option value="-1">Please Select a Title</option>';
//            for (var i = 0; i < data.length; i++) {
//                s += '<option value="' + data[i].TitleID + '">' + data[i].TitleName + '</option>';
//            }
//            $("#Title").html("");
//            $("#Title").append(s)

//            $("#FTitle").html("");
//            $("#FTitle").append(s)

//            $("#MTitle").html("");
//            $("#MTitle").append(s)

//                   $("#GTitle").html("");
//            $("#GTitle").append(s)
//        },
//        error: function (e) {
//            console.log(' fail');
//        }
//    });
//}

//function loadReligion() {

//    $.ajax({
//        type: "GET",
//        url: "/Common/loadReligionData",
//        contentType: "application/json",
//        datatype: "json",
//        success: function (data) {
//            var data = JSON.parse(data);
//            var s = '<option value="-1">Please Select a Religion</option>';
//            for (var i = 0; i < data.length; i++) {
//                s += '<option value="' + data[i].ReligionID + '">' + data[i].ReligionName + '</option>';
//            }
//            $("#SReligion").html("");
//            $("#SReligion").append(s)
//        },
//        error: function (e) {
//            console.log(' fail');
//        }
//    });
//}
//function loadRelation() {

//    $.ajax({
//        type: "GET",
//        url: "/Common/loadRelationData",
//        contentType: "application/json",
//        datatype: "json",
//        success: function (data) {
//            var data = JSON.parse(data);
//            var s = '<option value="-1">Please Select a Relation</option>';
//            for (var i = 0; i < data.length; i++) {
//                s += '<option value="' + data[i].RelationID + '">' + data[i].RelationName + '</option>';
//            }
//            $("#SRelation").html("");
//            $("#SRelation").append(s)
//        },
//        error: function (e) {
//            console.log(' fail');
//        }
//    });
//}



function getQualificationData(id) {
    $.ajax({
        type: "GET",
        url: "/Common/getQualification",
        data: { id: id },
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);
            $('#QualificationName').val(data[0].QualificationName);
            $('#QualificationID').val(data[0].QualificationID)
            $('#btnSave').text("Update")

        },
        error: function (e) {
            console.log(' fail');
        }
    });
}

function getCategoryData(id) {
    $.ajax({
        type: "GET",
        url: "/Common/getCategory",
        data: { id: id },
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);
            $('#CategoryName').val(data[0].CategoryName);
            $('#CategoryID').val(data[0].CategoryID)
            $('#btnSave').text("Update")

        },
        error: function (e) {
            console.log(' fail');
        }
    });
}

function getCountryData(id) {
    $.ajax({
        type: "GET",
        url: "/Common/getCountry",
        data: { id: id },
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);
            $('#CountryName').val(data[0].CountryName);
            $('#CountryId').val(data[0].CountryId)
            $('#btnSave').text("Update")

        },
        error: function (e) {
            console.log(' fail');
        }
    });
}

//function getStateData(id) {
//    LoadCountry();
//    $.ajax({
//        type: "GET",
//        url: "/Common/getState",
//        data: { id: id },
//        contentType: "application/json",
//        datatype: "json",
//        success: function (data) {
//            var data = JSON.parse(data);
//            $('#StateName').val(data[0].StateName);
//            $('#ddlCountry').val(data[0].CountryID)
//            $('#btnSave').text("Update")

//        },
//        error: function (e) {
//            console.log(' fail');
//        }
//    });
//}


function LoadCountryAsync() {
    return new Promise(function (resolve, reject) {
        $.ajax({
            type: "POST",
            url: "/SetUp/LoadCountry",
            success: function (data) {
                var s = '<option value="-1">Please Select a Country</option>';
                for (var i = 0; i < data.length; i++) {
                    s += '<option value="' + data[i].countryID + '">' + data[i].countryName + '</option>';
                }
                $("#ddlCountry").html(s);
                resolve();
            },
            error: function (e) {
                reject(e);
            }
        });
    });
}

function getStateData(id) {
    LoadCountryAsync().then(function () {
        return $.ajax({
            type: "GET",
            url: "/Common/getState",
            data: { id: id },
            contentType: "application/json",
            datatype: "json"
        });
    }).then(function (data) {
        data = JSON.parse(data);
        $('#StateName').val(data[0].StateName);
        $('#ddlCountry').val(data[0].CountryID);
        $('#btnSave').text("Update");
    }).catch(console.log);
}


//function getCityData(id) {
//    LoadALLState();
//    LoadCountry();
//    $.ajax({
//        type: "GET",
//        url: "/Common/getCity",
//        data: { id: id },
//        contentType: "application/json",
//        datatype: "json",
//        success: function (data) {
//            var data = JSON.parse(data);
//            $('#CityName').val(data[0].CityName);
//            $('#ddlCountry').val(data[0].CountryID);
//            $('#ddlState').val(data[0].StateId);
//            $('#CityID').val(data[0].CityID)
//            $('#btnSave').text("Update")

//        },
//        error: function (e) {
//            console.log(' fail');
//        }
//    });
//}
async function getCityData(id) {

    // 1. Load countries first
    await LoadCountryAsync();

    // 2. Load state dropdown based on country ID from database
    const cityInfo = await $.ajax({
        type: "GET",
        url: "/Common/getCity",
        data: { id: id },
        contentType: "application/json",
        datatype: "json"
    });

    const data = JSON.parse(cityInfo);

    $('#CityName').val(data[0].CityName);
    $('#ddlCountry').val(data[0].CountryID);
    $('#CityID').val(data[0].CityID);

    // 3. NOW load states for selected country
    await LoadStateAsync(data[0].CountryID);

    // 4. NOW set the state value — THIS WILL ALWAYS WORK NOW
    $('#ddlState').val(data[0].StateId);

    $('#btnSave').text("Update");
}

function getDocumentTypeData(id) {
    $.ajax({
        type: "GET",
        url: "/Common/getDocumentType",
        data: { id: id },
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);
            $('#DocumentTypeName').val(data[0].DocumentTypeName);
            $('#DocumentTypeCode').val(data[0].DocumentTypeCode);
            $('#DocumentTypeID').val(data[0].DocumentTypeID)
            if (data[0].ForStaff == true) {
                $('#ForStaff').attr("checked", true)
            }
            if (data[0].ForStudent == true) {
                $('#ForStudent').attr("checked", true)
            }
            $('#btnSave').text("Update")

        },
        error: function (e) {
            console.log(' fail');
        }
    });
}

function getDocumentConfigType(id) {
    $.ajax({
        type: "GET",
        url: "/Common/getDocumentConfigType",
        data: { id: id },
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);
            var docArr = data[0].DocumentTypeID.split(",").map(x => x.trim());
            loadDocuments(data[0].ApplicableFor, docArr);
            toggleSection(data[0].ApplicableFor);
            $("input[name='ApplicableFor'][value='" + data[0].ApplicableFor + "']").prop("checked", true);
            $("input[name='RequirementType'][value='" + data[0].RequirementType + "']").prop("checked", true);
            $('#RequirementType').val(data[0].RequirementType);
            $('#EmployeeType').val(data[0].EmployeeType);
            $('#AdmissionCategory').val(data[0].AdmissionCategory);
            $('#btnSave').text("Update");
        },
        error: function (e) {
            console.log(' fail');
        }
    });
}
function toggleSection(value) {

    if (value == "1") {
        $("#ShowStudentData").show();
        $("#ShowEmployeeType").hide();
        $("#EmployeeType").val("-1");

    }
    else if (value == "2") { // Staff
        $("#ShowStudentData").hide();
        $("#ShowEmployeeType").show();
        $("#AdmissionCategory").val("-1");
    }
}


//function toggleSectionBind(value, data) {

//    if (value == "1") { // Student
//        $("#ShowStudentData").show();
//        $("#ShowEmployeeType").hide();
//        $("#EmployeeType").val("-1");

//        loadAdmissionCategory(function () {
//            $('#AdmissionCategory').val(data.AdmissionCategory);
//        });
//    }
//    else if (value == "2") { // Staff
//        $("#ShowStudentData").hide();
//        $("#ShowEmployeeType").show();
//        $("#AdmissionCategory").val("-1");

//        loadEmployeeType(function () {
//            $('#EmployeeType').val(data.EmployeeType);
//        });
//    }
//}


function getReligionData(id) {
    $.ajax({
        type: "GET",
        url: "/Common/getReligion",
        data: { id: id },
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);
            $('#ReligionName').val(data[0].ReligionName);
            $('#ReligionID').val(data[0].ReligionID)
            $('#btnSave').text("Update")

        },
        error: function (e) {
            console.log(' fail');
        }
    });
}


function getTitleData(id) {
    $.ajax({
        type: "GET",
        url: "/Common/getTitle",
        data: { id: id },
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);
            $('#TitleName').val(data[0].TitleName);
            $('#TitleID').val(data[0].TitleID)
            $('#btnSave').text("Update")

        },
        error: function (e) {
            console.log(' fail');
        }
    });
}


function getHouseData(id) {
    $.ajax({
        type: "GET",
        url: "/Common/getHouse",
        data: { id: id },
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);
            $('#HouseName').val(data[0].HouseName);
            $('#HouseID').val(data[0].HouseID)
            $('#btnSave').text("Update")

        },
        error: function (e) {
            console.log(' fail');
        }
    });
}


function DeleteQualificationData(id) {
    swal({
        title: 'Are you sure?',
        text: 'This qualification will be removed from the active list and kept in the Deleted Records archive. Do you want to continue?',
        icon: 'warning',
        buttons: {
            cancel: { text: 'No, keep it', value: null, visible: true, className: 'btn btn-default', closeModal: true },
            confirm: { text: 'Yes, delete it', value: true, visible: true, className: 'btn btn-danger', closeModal: true }
        }
    }).then(function (confirmed) {
        if (!confirmed) return;
        $.ajax({
            type: "Get",
            url: "/Common/DeleteQualification",
            data: { id: id },
            contentType: "application/json",
            datatype: "json",
            success: function (data) {
                if (data > 0) {
                    $('#showp').show();
                    $('#ptag').html('Record removed. It is kept in the Deleted Records archive.');
                    setTimeout(function () { $('#showp').hide(); }, 2000);
                }
                else {
                    $('#showp').show();
                    $('#ptag').html('Error!The record has a reference');
                    setTimeout(function () { $('#showp').hide(); }, 2000);
                }
                ListQualificationData();
            },
            error: function (e) {
                console.log('DeleteQualification');
            }
        });
    }).catch(function () { });
}

function DeleteCategoryData(id) {
    // SweetAlert confirmation like ClassMaster
    swal({
        title: 'Are you sure?',
        text: 'This category will be removed from the active list and kept in the Deleted Records archive. Do you want to continue?',
        icon: 'warning',
        buttons: {
            cancel: { text: 'No, keep it', value: null, visible: true, className: 'btn btn-default', closeModal: true },
            confirm: { text: 'Yes, delete it', value: true, visible: true, className: 'btn btn-danger', closeModal: true }
        }
    }).then(function (confirmed) {
        if (!confirmed) return;
        
        $.ajax({
            type: "GET",
            url: "/Common/DeleteCategory",
            data: { id: id },
            contentType: "application/json",
            datatype: "json",
            success: function (data) {
                if (data > 0) {
                    $('#showp').show();
                    $('#ptag').html('Record removed. It is kept in the Deleted Records archive.');
                    setTimeout(function () { $('#showp').hide() }, 2000);
                }
                else {
                    $('#showp').show();
                    $('#ptag').html('Error!The record has a reference');
                    setTimeout(function () { $('#showp').hide(); }, 2000);
                }
                ListCategory();
                LoadCategoryData()
            },
            error: function (e) { console.log('Error in DeleteCategoryData'); }
        });
    }).catch(function () { /* popup dismissed */ });
}

function DeleteOccupation(id) {
    swal({
        title: 'Are you sure?',
        text: 'This occupation will be removed from the active list and kept in the Deleted Records archive. Do you want to continue?',
        icon: 'warning',
        buttons: {
            cancel: { text: 'No, keep it', value: null, visible: true, className: 'btn btn-default', closeModal: true },
            confirm: { text: 'Yes, delete it', value: true, visible: true, className: 'btn btn-danger', closeModal: true }
        }
    }).then(function (confirmed) {
        if (!confirmed) return;
        $.ajax({
            type: "GET",
            url: "/Common/DeleteOccupation",
            data: { id: id },
            contentType: "application/json",
            datatype: "json",
            success: function (data) {
                if (data > 0) {
                    $('#showp').show();
                    $('#ptag').html('Record removed. It is kept in the Deleted Records archive.');
                    setTimeout(function () { $('#showp').hide(); }, 2000);
                }
                else {
                    $('#showp').show();
                    $('#ptag').html('Error!The record has a reference');
                    setTimeout(function () { $('#showp').hide(); }, 2000);
                }
                ListOccupationData()
            },
            error: function (e) {
                console.log('error in DeleteOccupation');
            }
        });
    }).catch(function () { });
}


function DeleteCountryMaster(id) {
    swal({
        title: 'Are you sure?',
        text: 'This country will be removed from the active list and kept in the Deleted Records archive. Do you want to continue?',
        icon: 'warning',
        buttons: {
            cancel: { text: 'No, keep it', value: null, visible: true, className: 'btn btn-default', closeModal: true },
            confirm: { text: 'Yes, delete it', value: true, visible: true, className: 'btn btn-danger', closeModal: true }
        }
    }).then(function (confirmed) {
        if (!confirmed) return;
        $.ajax({
            type: "GET",
            url: "/Common/DeleteCountryMaster",
            data: { id: id },
            contentType: "application/json",
            datatype: "json",
            success: function (data) {
                if (data > 0) {
                    $('#showp').show();
                    $('#ptag').html('Record removed. It is kept in the Deleted Records archive.');
                    setTimeout(function () { $('#showp').hide(); }, 2000);
                }
                else {
                    $('#showp').show();
                    $('#ptag').html('Error!The record has a reference');
                    setTimeout(function () { $('#showp').hide(); }, 2000);
                }
                ListCountry();
            },
            error: function (e) {
                console.log('delete in DeleteCountryMaster');
            }
        });
    }).catch(function () { });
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

function LoadSubCategoryData() {

    $.ajax({
        type: "GET",
        url: "/Common/LoadSubCategoryData",
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);

            var tr = "";
            if (data.length > 0) {
                for (var i = 0; i < data.length; i++) {
                    tr = tr + "<tr>";
                    tr = tr + '<td><i class="fa fa-pencil" onclick="getSubCategoryData(\'' + data[i].SubcategoryId + '\')" aria-hidden="true" title="Edit"   style="cursor: pointer;text-indent: 1em; "></i><i class="fa fa-trash" onclick="DeleteSubCategoryData(\'' + data[i].SubcategoryId + '\')" aria-hidden="true" title="Delete"  style="cursor: pointer;"></i></td>';
                    tr = tr + "<td>" + data[i].CategoryName + "</td>";
                    tr = tr + "<td>" + data[i].SubCategoryname + "</td>";
                    tr = tr + "</tr>";
                }
            }
            else {
                tr = tr + "<tr style='text-align: center;'><td colspan='5'>No data found</td ></tr >";
            }
            $('#tbData').html(tr);
            $('#SubcategoryDetails').DataTable();
            Pace.stop();
        },
        error: function (e) {
            console.log(' fail');
        }
    });
}

//function LoadSubCategory(id) {
//    $.ajax({
//        type: "POST",
//        url: "/Common/LoadSubCategory",
//        data: { id: id },
//        success: function (data) {
//            var data = JSON.parse(data);
//            var s = '<option value="-1">Please Select a SubCategory</option>';
//            for (var i = 0; i < data.length; i++) {
//                s += '<option value="' + data[i].SubCategoryID + '">' + data[i].SubCategoryname + '</option>';
//            }
//            $("#SubCategory").html("");
//            $("#SubCategory").append(s)
//        },
//        error: function (e) {
//            console.log(' fail');
//        }
//    });
//}

//function LoadAllSubCategory() {

//    $.ajax({
//        type: "POST",
//        url: "/Common/LoadAllSubCategory",
//        contentType: "application/json",
//        datatype: "json",
//        success: function (data) {
//            var data = JSON.parse(data);
//            var s = '<option value="-1">Please Select a SubCategory</option>';
//            for (var i = 0; i < data.length; i++) {
//                s += '<option value="' + data[i].SubcategoryId + '">' + data[i].SubCategoryname + '</option>';
//            }
//            $("#SubCategory").html("");
//            $("#SubCategory").append(s)
//        },
//        error: function (e) {
//            console.log(' fail');
//        }
//    });
//}
function DeleteSubCategoryData(id) {
    swal({
        title: 'Are you sure?',
        text: 'This sub-category will be removed from the active list and kept in the Deleted Records archive. Do you want to continue?',
        icon: 'warning',
        buttons: {
            cancel: { text: 'No, keep it', value: null, visible: true, className: 'btn btn-default', closeModal: true },
            confirm: { text: 'Yes, delete it', value: true, visible: true, className: 'btn btn-danger', closeModal: true }
        }
    }).then(function (confirmed) {
        if (!confirmed) return;
        $.ajax({
            type: "Get",
            url: "/Common/DeleteSubCategory",
            data: { id: id },
            contentType: "application/json",
            datatype: "json",
            success: function (data) {
                if (data > 0) {
                    $('#showp').show();
                    $('#ptag').html('Record removed. It is kept in the Deleted Records archive.');
                    setTimeout(function () { $('#showp').hide(); }, 2000);
                }
                else {
                    $('#showp').show();
                    $('#ptag').html('Error!The record has a reference');
                    setTimeout(function () { $('#showp').hide(); }, 2000);
                }
                LoadSubCategoryData()
            },
            error: function (e) {
                console.log('DeleteQualification');
            }
        });
    }).catch(function () { });
}

function getSubCategoryData(id) {
    $.ajax({
        type: "GET",
        url: "/Common/getSubCategoryData",
        data: { id: id },
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);
            $('#subcategoryId').val(data[0].SubcategoryId)
            $('#SCategory').val(data[0].CategoryId);
            $('#SubcategoryName').val(data[0].SubCategoryname)
            $('#btnSave').text("Update")

        },
        error: function (e) {
            console.log(' fail');
        }
    });
}

function DeleteState(id) {
    swal({
        title: 'Are you sure?',
        text: 'This state will be removed from the active list and kept in the Deleted Records archive. Do you want to continue?',
        icon: 'warning',
        buttons: {
            cancel: { text: 'No, keep it', value: null, visible: true, className: 'btn btn-default', closeModal: true },
            confirm: { text: 'Yes, delete it', value: true, visible: true, className: 'btn btn-danger', closeModal: true }
        }
    }).then(function (confirmed) {
        if (!confirmed) return;
        $.ajax({
            type: "GET",
            url: "/Common/DeleteState",
            data: { id: id },
            contentType: "application/json",
            datatype: "json",
            success: function (data) {
                if (data > 0) {
                    $('#showp').show();
                    $('#ptag').html('Record removed. It is kept in the Deleted Records archive.');
                    setTimeout(function () { $('#showp').hide() }, 2000);
                }
                else {
                    $('#showp').show();
                    $('#ptag').html('Error!The record has a reference');
                    setTimeout(function () { $('#showp').hide(); }, 2000);
                }
                ListState();
            },
            error: function (e) {
                console.log('Error DeleteState');
            }
        });
    }).catch(function () { });
}

function DeleteCity(id) {
    swal({
        title: 'Are you sure?',
        text: 'This city will be removed from the active list and kept in the Deleted Records archive. Do you want to continue?',
        icon: 'warning',
        buttons: {
            cancel: { text: 'No, keep it', value: null, visible: true, className: 'btn btn-default', closeModal: true },
            confirm: { text: 'Yes, delete it', value: true, visible: true, className: 'btn btn-danger', closeModal: true }
        }
    }).then(function (confirmed) {
        if (!confirmed) return;
        $.ajax({
            type: "GET",
            url: "/Common/DeleteCity",
            data: { id: id },
            contentType: "application/json",
            datatype: "json",
            success: function (data) {
                if (data > 0) {
                    $('#showp').show();
                    $('#ptag').html('Record removed. It is kept in the Deleted Records archive.');
                    setTimeout(function () { $('#showp').hide() }, 2000);
                }
                else {
                    $('#showp').show();
                    $('#ptag').html('Error!The record has a reference');
                    setTimeout(function () { $('#showp').hide(); }, 2000);
                }
                ListCity();
            },
            error: function (e) {
                console.log('Error DeleteCity');
            }
        });
    }).catch(function () { });
}

function DeleteTitle(id) {
    swal({
        title: 'Are you sure?',
        text: 'This title will be removed from the active list and kept in the Deleted Records archive. Do you want to continue?',
        icon: 'warning',
        buttons: {
            cancel: { text: 'No, keep it', value: null, visible: true, className: 'btn btn-default', closeModal: true },
            confirm: { text: 'Yes, delete it', value: true, visible: true, className: 'btn btn-danger', closeModal: true }
        }
    }).then(function (confirmed) {
        if (!confirmed) return;
        $.ajax({
            type: "GET",
            url: "/Common/DeleteTitle",
            data: { id: id },
            contentType: "application/json",
            datatype: "json",
            success: function (data) {
                if (data > 0) {
                    $('#showp').show();
                    $('#ptag').html('Record removed. It is kept in the Deleted Records archive.');
                    setTimeout(function () { $('#showp').hide() }, 1000);
                }
                else {
                    $('#showp').show();
                    $('#ptag').html('Error!The record has a reference');
                    setTimeout(function () { $('#showp').hide(); }, 1000);
                }
                loadTitleData();
            },
            error: function (e) {
                console.log('Error DeleteCity');
            }
        });
    }).catch(function () { });
}

function DeleteHouse(id) {
    swal({
        title: 'Are you sure?',
        text: 'This house will be removed from the active list and kept in the Deleted Records archive. Do you want to continue?',
        icon: 'warning',
        buttons: {
            cancel: { text: 'No, keep it', value: null, visible: true, className: 'btn btn-default', closeModal: true },
            confirm: { text: 'Yes, delete it', value: true, visible: true, className: 'btn btn-danger', closeModal: true }
        }
    }).then(function (confirmed) {
        if (!confirmed) return;
        $.ajax({
            type: "GET",
            url: "/Common/DeleteHouse",
            data: { id: id },
            contentType: "application/json",
            datatype: "json",
            success: function (data) {
                if (data > 0) {
                    $('#showp').show();
                    $('#ptag').html('Record removed. It is kept in the Deleted Records archive.');
                    setTimeout(function () { $('#showp').hide() }, 1000);
                }
                else {
                    $('#showp').show();
                    $('#ptag').html('Error!The record has a reference');
                    setTimeout(function () { $('#showp').hide(); }, 1000);
                }
                loadHouseData();
            },
            error: function (e) {
                console.log('Error DeleteCity');
            }
        });
    }).catch(function () { });
}


function DeleteReligon(id) {
    swal({
        title: 'Are you sure?',
        text: 'This religion will be removed from the active list and kept in the Deleted Records archive. Do you want to continue?',
        icon: 'warning',
        buttons: {
            cancel: { text: 'No, keep it', value: null, visible: true, className: 'btn btn-default', closeModal: true },
            confirm: { text: 'Yes, delete it', value: true, visible: true, className: 'btn btn-danger', closeModal: true }
        }
    }).then(function (confirmed) {
        if (!confirmed) return;
        $.ajax({
            type: "GET",
            url: "/Common/DeleteReligon",
            data: { id: id },
            contentType: "application/json",
            datatype: "json",
            success: function (data) {
                if (data > 0) {
                    $('#showp').show();
                    $('#ptag').html('Record removed. It is kept in the Deleted Records archive.');
                    setTimeout(function () { $('#showp').hide() }, 2000);
                }
                else {
                    $('#showp').show();
                    $('#ptag').html('Error!The record has a reference');
                    setTimeout(function () { $('#showp').hide(); }, 2000);
                }
                loadReligionData();
            },
            error: function (e) {
                console.log('Error DeleteReligon');
            }
        });
    }).catch(function () { });
}

function DeleteDocument(id) {
    swal({
        title: 'Are you sure?',
        text: 'This document will be removed from the active list and kept in the Deleted Records archive. Do you want to continue?',
        icon: 'warning',
        buttons: {
            cancel: { text: 'No, keep it', value: null, visible: true, className: 'btn btn-default', closeModal: true },
            confirm: { text: 'Yes, delete it', value: true, visible: true, className: 'btn btn-danger', closeModal: true }
        }
    }).then(function (confirmed) {
        if (!confirmed) return;
        $.ajax({
            type: "GET",
            url: "/Common/DeleteDocument",
            data: { id: id },
            contentType: "application/json",
            datatype: "json",
            success: function (data) {
                if (data > 0) {
                    $('#showp').show();
                    $('#ptag').html('Record removed. It is kept in the Deleted Records archive.');
                    setTimeout(function () { $('#showp').hide() }, 2000);
                }
                else {
                    $('#showp').show();
                    $('#ptag').html('Error!The record has a reference');
                    setTimeout(function () { $('#showp').hide(); }, 2000);
                }
                $('#DocumentTypeName').val('');
                $('#DocumentTypeCode').val('');
                ListDocumentType();
            },
            error: function (e) {
                console.log('Error DeleteDocument');
            }
        });
    }).catch(function () { });
}

function DeleteDocumentConfigType(id) {
    swal({
        title: 'Are you sure?',
        text: 'This document config will be removed from the active list and kept in the Deleted Records archive. Do you want to continue?',
        icon: 'warning',
        buttons: {
            cancel: { text: 'No, keep it', value: null, visible: true, className: 'btn btn-default', closeModal: true },
            confirm: { text: 'Yes, delete it', value: true, visible: true, className: 'btn btn-danger', closeModal: true }
        }
    }).then(function (confirmed) {
        if (!confirmed) return;
        $.ajax({
            type: "GET",
            url: "/Common/DeleteDocumentConfig",
            data: { id: id },
            contentType: "application/json",
            datatype: "json",
            success: function (data) {
                if (data > 0) {
                    $('#showp').show();
                    $('#ptag').html('Record removed. It is kept in the Deleted Records archive.');
                    setTimeout(function () { $('#showp').hide() }, 2000);
                }
                else {
                    $('#showp').show();
                    $('#ptag').html('Error!The record has a reference');
                    setTimeout(function () { $('#showp').hide(); }, 2000);
                }
                $('#DocumentConfigurationID').val('');
                $("#AdmissionCategory").val("-1");
                $("#EmployeeType").val("-1");
                ListDocumentConfigType();
            },
            error: function (e) {
                console.log('Error DeleteDocumentConfig');
            }
        });
    }).catch(function () { });
}



function TemplateGrid() {

    $.ajax({
        type: "GET",
        url: "/Common/TemplateGridData",
        contentType: "application/json",
        dataType: "json",
        success: function (data) {
            var data = JSON.parse(data);
            var tr = "";

            if (data.length > 0) {

                for (var i = 0; i < data.length; i++) {
                    tr += "<tr>";
                    tr += `
                        <td>

                                <button class="btn btn-sm btn-warning"
                                        onclick="editTemplateData(${data[i].TemplateId})">
                                    Edit</i>
                                </button>

                                <button class="btn btn-sm btn-danger"
                                        onclick="DeleteTemplateData(${data[i].TemplateId})">
                                    Delete</i>
                                </button>
                        </td>`;

                    tr += `<td>${data[i].TemplateName}</td>`;

                    tr += `<td>`;

                    if (data[i].Status === true) {
                        tr += `
                            <button class="btn btn-success btn-sm"
                                style="cursor:pointer;">
                                Active
                            </button>`;
                    } else {
                        tr += `
                            <button class="btn btn-danger btn-sm"
                                style="cursor:pointer;">
                                InActive
                            </button>`;
                    }
                    tr += `</td>`;
                    tr += "</tr>";
                }

            } else {
                tr += "<tr><td colspan='3' class='text-center'>No data found</td></tr>";
            }

            $('#templateData').html(tr);

            if (!$.fn.DataTable.isDataTable('#TemplateDetails')) {
                $('#TemplateDetails').DataTable();
            }
        },
        error: function () {
            console.log('Failed to load template data');
        }
    });
}

function editTemplateData(id) {
    window.location.href = '/Common/Template?id=' + id;
}

function DeleteTemplateData(id) {
    $.ajax({
        type: "GET",
        url: "/Common/DeleteTemplate",
        data: { id: id },
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            if (data > 0) {
                $('#showp').show();
                $('#ptag').html('Record removed. It is kept in the Deleted Records archive.');
                setTimeout(function () { $('#showp').hide(); }, 2000);

            }
            else {
                $('#showp').show();
                $('#ptag').html('Error!The record has a reference');
                setTimeout(function () { $('#showp').hide(); }, 2000);
            }
            TemplateGrid();
        },
        error: function (e) {
            console.log('error in DeleteTemplateData');
        }

    });
}

// CSV Export
function getTableData(tableId) {
    var headers = [];
    var rows = [];
    var hasDataTables = (typeof $.fn.DataTable !== 'undefined' && $.fn.DataTable.isDataTable('#' + tableId));

    if (hasDataTables) {
        // Use DataTables API — get ALL rows (including filtered/paginated)
        var dt = $('#' + tableId).DataTable();
        var colCount = dt.columns().count();
        // Skip first column (Action) — headers
        for (var c = 1; c < colCount; c++) {
            headers.push($(dt.column(c).header()).text().trim());
        }
        // Skip first column (Action) — row data from ALL pages
        dt.rows().every(function () {
            var rowData = [];
            var cellData = this.data();
            for (var i = 1; i < cellData.length; i++) {
                var tmp = document.createElement('div');
                tmp.innerHTML = cellData[i];
                rowData.push(tmp.textContent || tmp.innerText || '');
            }
            rows.push(rowData);
        });
    } else {
        // Fallback to DOM — skip first column (Action)
        var table = document.getElementById(tableId);
        if (!table) return { headers: [], rows: [] };
        table.querySelectorAll('thead th').forEach(function (th, idx) {
            if (idx > 0) headers.push(th.innerText.trim());
        });
        table.querySelectorAll('tbody tr').forEach(function (tr) {
            var rowData = [];
            tr.querySelectorAll('td').forEach(function (td, idx) {
                if (idx > 0) rowData.push(td.innerText.trim());
            });
            rows.push(rowData);
        });
    }
    return { headers: headers, rows: rows };
}

function downloadTableAsCSV(tableId, filename = 'export.csv') {
    var data = getTableData(tableId);
    if (data.rows.length === 0) { alert('No data to export'); return; }
    var csv = [];
    if (data.headers.length > 0) csv.push(data.headers.map(function (h) { return '"' + h.replace(/"/g, '""') + '"'; }).join(','));
    data.rows.forEach(function (row) {
        csv.push(row.map(function (cell) { return '"' + cell.replace(/"/g, '""') + '"'; }).join(','));
    });
    var blob = new Blob([csv.join('\n')], { type: 'text/csv' });
    var link = document.createElement('a');
    link.href = URL.createObjectURL(blob);
    link.download = filename;
    link.click();
}

function downloadTableAsExcel(tableId, filename = 'export.xlsx') {
    var data = getTableData(tableId);
    if (data.rows.length === 0) { alert('No data to export'); return; }
    var wsData = [data.headers].concat(data.rows);
    var ws = XLSX.utils.aoa_to_sheet(wsData);
    var wb = XLSX.utils.book_new();
    XLSX.utils.book_append_sheet(wb, ws, 'Sheet1');
    XLSX.writeFile(wb, filename);
}

function downloadTableAsPDF(tableId, filename = 'export.pdf') {
    var data = getTableData(tableId);
    if (data.rows.length === 0) { alert('No data to export'); return; }
    var doc = new jspdf.jsPDF({ orientation: 'landscape', unit: 'pt', format: 'a4' });
    doc.autoTable({ head: [data.headers], body: data.rows });
    doc.save(filename);
}

function printTable(tableId) {
    var data = getTableData(tableId);
    if (data.rows.length === 0) { alert('No data to print'); return; }
    var html = '<html><head><title>Print</title><style>';
    html += 'body { font-family: Arial, sans-serif; padding: 20px; }';
    html += 'table { width: 100%; border-collapse: collapse; }';
    html += 'th, td { border: 1px solid #333; padding: 6px 10px; text-align: left; font-size: 11px; }';
    html += 'th { background-color: #1a237e; color: #fff; font-weight: bold; }';
    html += 'tr:nth-child(even) { background-color: #f2f2f2; }';
    html += 'h3 { text-align: center; margin-bottom: 10px; }';
    html += '</style></head><body><h3>Student Details</h3><table><thead><tr>';
    data.headers.forEach(function (h) { html += '<th>' + h + '</th>'; });
    html += '</tr></thead><tbody>';
    data.rows.forEach(function (row) {
        html += '<tr>';
        row.forEach(function (cell) { html += '<td>' + cell + '</td>'; });
        html += '</tr>';
    });
    html += '</tbody></table></body></html>';
    var printWin = window.open('', '', 'width=1200,height=800');
    printWin.document.write(html);
    printWin.document.close();
    printWin.focus();
    setTimeout(function () { printWin.print(); printWin.close(); }, 500);
}


function onMaxMarksChange() {
    let maxMarks = parseInt(document.getElementById("MMarks").value);
    let passInput = document.getElementById("PMarks");

    if (!isNaN(maxMarks) && maxMarks > 0) {
        passInput.disabled = false;
    } else {
        passInput.disabled = true;
        passInput.value = "";
        document.getElementById("Percentage").value = "";
        document.getElementById("passError").classList.add("d-none");
    }
}

function allowPassMarks(e) {
    let key = e.key;

    // Allow control keys
    if (["Backspace", "Delete", "ArrowLeft", "ArrowRight", "Tab"].includes(key)) {
        return true;
    }

    // Allow only digits
    if (!/^\d$/.test(key)) {
        return false;
    }

    let passInput = document.getElementById("PMarks");
    let maxMarks = parseInt(document.getElementById("MMarks").value || 0);

    let newValue = passInput.value + key;

    if (parseInt(newValue) > maxMarks) {
        document.getElementById("passError").classList.remove("d-none");
        return false; // ❌ block keypress
    }

    document.getElementById("passError").classList.add("d-none");
    return true;
}

function calculatePercentage() {
    let maxMarks = parseFloat(document.getElementById("MMarks").value);
    let passMarks = parseFloat(document.getElementById("PMarks").value);

    if (!isNaN(maxMarks) && !isNaN(passMarks) && maxMarks > 0) {
        let percentage = (passMarks / maxMarks) * 100;
        document.getElementById("Percentage").value = percentage.toFixed(2);
    } else {
        document.getElementById("Percentage").value = "";
    }
}





$("#btnDownloadSample").click(function () {

    var id = $("#ddlMasterType").val();

    if (id == "") {
        swal("Warning!", "Please select master type", "warning");
        return;
    }

    window.location.href = "/Common/DownloadSample?id=" + id;
});