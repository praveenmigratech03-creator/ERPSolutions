$(document).ready(function () {
    loadSchoolWiseSessionF();
    loadschoolwiseClassFilter()
    loadAClass(); 
    //loadSchoolWiseStreamF()
    loadReligion()
    LoadCategory()
    loadAdmissionCategory()
    loadAdmissionCategoryAll()
    loadStudentTitle()
    loadQualification()
    loadOccupation();
    // loadsession();

    Pace.stop();
    LoadCountry();
    LoadCountry1();
  //  LoadALLCity1();
  //  LoadALLState1();
    loadStudentHouse()

    loadBoard();

    loadEnqStatus();
  //  loadPaymentMode();
    loadsectionF();
    loadAdmStatusF();
    loadStatusF();
    // Filter Stream dropdowns (Enquiry grid filter + Follow-Up filter) come from the Stream Master list.
    loadStreamF();
    loadReasonData();
    loadDropRoute();
    loadPickupRoute();
    loadEmployeeTypeAll();
    loadSchoolSessionWiseClassAll(null);
    loadClassWiseStreamAll(null, null);
    loadSubjectMaster();
    loadReferredByMaster();
    loadGroupMaster();

})

$('#ddlState').change(function () {
    var id = $('#ddlState').val();
    LoadCity(id)
})

$('#ddlCountry').change(function () {
    var id = $('#ddlCountry').val();
    LoadState(id)
});

$('#ddlState1').change(function () {
    var id1 = $('#ddlState1').val();
    LoadCity1(id1)
})

$('#ddlCountry1').change(function () {
    var id1 = $('#ddlCountry1').val();
    LoadState1(id1)
});

$('#Session').change(function () {
    var id = $('#Session').val();
    loadSchoolSessionWiseClass(id)
})

//$('#FStream').change(function () {
//    var streamid = $('#FStream').val();
//    var sessionID = $('#FSession').val();
//    loadStreamWiseClassF(streamid, sessionID)
//})

$('#Enqclass').change(function () {
    var classID = $('#Enqclass').val();
    var sessionID = $('#Session').val();
    loadClassWiseStream(classID, sessionID)
})



$('#Fclass').change(function () {
    
    var classID = $('#Fclass').val();
    var sessionID = $('#FSession').val();
    loadClassWiseStreamF(classID, sessionID)
    if (classID > -1)
        loadsectionF();
    else {
        $("#Fsection").html("");
        $("#Fsection").append('<option value="-1">Please Select section</option>');
    }
        
        
    
})
//$('#AStream').change(function () {
//    var streamid = $('#AStream').val();
//    var sessionID = $('#RegSession').val();
//    loadStreamWiseClassReg(streamid, sessionID)
//})

//$('#FFStream').change(function () {
//    var streamid = $('#FFStream').val();
//    loadStreamWiseClassData(streamid)
//})


$('#FFclass').change(function () {
    
    var classId = $('#FFclass').val();
    loadClassWiseStreamData(classId)
})

$('#FSession').change(function () {
    var id = $('#FSession').val();
   // loadSchoolSessionWiseStreamF(id)
    loadSchoolSessionWiseClassF(id)
    if (id == -1) {
        $("#Fsection").html("");
        $("#Fsection").append('<option value="-1">Please Select section</option>');
    }
        
})


$('#RegSession').change(function () {
    var id = $('#RegSession').val();
    loadSchoolSessionWiseClassReg(id)
    //loadSchoolSessionWiseStreamReg(id)
})

$('#HomeWorkSession').change(function () {
    var id = $('#HomeWorkSession').val();
    loadSchoolSessionWiseClassReg(id)
    //loadSchoolSessionWiseStreamReg(id)
    LoadStudent();

})

$('#ExamSession').change(function () {
    var id = $('#ExamSession').val();
    loadSchoolSessionWiseClassReg(id)
    //loadSchoolSessionWiseStreamReg(id)
})

$('#SessionId').change(function () {
    var id = $('#SessionId').val();
    loadSchoolSessionWiseClassAll(id)
    //loadSchoolSessionWiseStreamReg(id)
})

$('#AdmSession').change(function () {
    var id = $('#AdmSession').val();
    loadSchoolSessionWiseClassReg(id)
    //loadSchoolSessionWiseStreamReg(id)
})
$('#Aclass').change(function () {
    var classID = $('#Aclass').val();
    var sessionID = $('#RegSession').val();
    loadClassWiseStreamReg(classID, sessionID)

    var AdmSessionID = $('#AdmSession').val();
    loadClassWiseSection(classID, AdmSessionID)

})

$('#Examclass').change(function () {
    var classID = $('#Examclass').val();
    var sessionID = $('#Examclass').val();
    loadClassWiseStreamReg(classID, sessionID)
    loadClassWiseSection(classID, sessionID)

})

$('#HomeWorkclass').change(function () {
    var classID = $('#HomeWorkclass').val();
    var sessionID = $('#HomeWorkSession').val();
    loadClassWiseStreamHomeWork(classID, sessionID)

    loadClassWiseSectionHomeWork(classID, sessionID)
    LoadStudent();

})

$('#HomeWorkStream').change(function () {
    LoadStudent();
});



$('#ClassId').change(function () {
    var classID = $('#ClassId').val();
    var SessionId = $('#SessionId').val();
    loadClassWiseStreamAll(classID, SessionId)
})



$('#SCategory').change(function () {
    var id = $('#SCategory').val();
    LoadSubCategory(id)
})

function loadBoard() {
    $.ajax({
        type: "POST",
        url: "/SetUp/loadBoardData",
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);

            var s = '<option value="-1">Please Select a Board</option>';
            for (var i = 0; i < data.length; i++) {
                s += '<option value="' + data[i].BoardID + '">' + data[i].Board + '</option>';
            }
            $("#Board").html("");
            $("#Board").append(s)

        },
        error: function (e) {
            console.log(' fail');
        }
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
        error: function (e) {
            console.log(' fail');
        }
    });
}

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
            var s = '<option value="-1">Please Select a Class</option>';
          
            $("#Aclass").html("");
            $("#Aclass").append(s)
        }
    });
}
function loadAClass() {
    $.ajax({
        type: "GET",
        url: "/CommonBinder/loadSchoolWiseClassData",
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
            var data = JSON.parse(data);
            var s = '<option value="-1">Please Select a Class</option>';
        
            $("#Aclass").html("");
            $("#Aclass").append(s)
        }
    });
}

function loadEnqClass() {
    $.ajax({
        type: "GET",
        url: "/CommonBinder/loadSchoolWiseClassData",
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);
            var s = '<option value="-1">Please Select a Class</option>';
            for (var i = 0; i < data.length; i++) {
                s += '<option value="' + data[i].classId + '">' + data[i].ClassName + '</option>';
            }
            $("#Enqclass").html("");
            $("#Enqclass").append(s)
        },
        error: function (e) {
            console.log(' fail');
            var data = JSON.parse(data);
            var s = '<option value="-1">Please Select a Class</option>';
          
            $("#Enqclass").html("");
            $("#Enqclass").append(s)
        }
    });
}
function loadStream() {
    $.ajax({
        type: "GET",
        url: "/SetUp/loadStream",
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);
            var s = '<option value="-1">Please Select a Stream</option>';
            for (var i = 0; i < data.length; i++) {
                s += '<option value="' + data[i].StreamID + '">' + data[i].StreamName + '</option>';
            }
            $("#Stream").html("");
            $("#Stream").append(s)
        },
        error: function (e) {
            console.log(' fail');
            var data = JSON.parse(data);
            var s = '<option value="-1">Please Select a Stream</option>';
          
            $("#Stream").html("");
            $("#Stream").append(s)
        }
    });
}

function loadAStream() {
    $.ajax({
        type: "GET",
        url: "/SetUp/loadStream",
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);
            var s = '<option value="-1">Please Select a Stream</option>';
            for (var i = 0; i < data.length; i++) {
                s += '<option value="' + data[i].StreamID + '">' + data[i].StreamName + '</option>';
            }
            $("#AStream").html("");
            $("#AStream").append(s)
        },
        error: function (e) {
            console.log(' fail');
            var data = JSON.parse(data);
            var s = '<option value="-1">Please Select a Stream</option>';
          
            $("#AStream").html("");
            $("#AStream").append(s)
        }
    });
}

function loadSchoolWiseSessionF() {
    $.ajax({
        type: "GET",
        url: "/CommonBinder/loadSchoolWiseSession",
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);
            var s = '<option value="-1">Please Select Session</option>';
            for (var i = 0; i < data.length; i++) {
                s += '<option value="' + data[i].SessionID + '">' + data[i].SessionName + '</option>';
            }

            // Session is now managed from topbar — set hidden field values from cookie
            var cookieSessionId = getCookie('SelectedSessionId') || '0';
            if ($('#FSession').is('select')) {
                $("#FSession").html("");
                $("#FSession").append(s);
            } else {
                $('#FSession').val(cookieSessionId);
            }

            $("#FFSession").html("");
            $("#FFSession").append(s)

            $("#Session").html("");
            $("#Session").append(s)

            if ($('#RegSession').is('select')) {
                $("#RegSession").html("");
                $("#RegSession").append(s);
            } else {
                $('#RegSession').val(cookieSessionId);
            }

            $("#SessionId").html("");
            $("#SessionId").append(s);

            $("#HomeWorkSession").html("");
            $("#HomeWorkSession").append(s)

            $("#ExamSession").html("");
            $("#ExamSession").append(s)
            
        },
        error: function (e) {
            var s = '<option value="-1">Please Select Session</option>';

            if ($('#FSession').is('select')) {
                $("#FSession").html("");
                $("#FSession").append(s);
            }

            $("#FFSession").html("");
            $("#FFSession").append(s)

            $("#Session").html("");
            $("#Session").append(s)

            if ($('#RegSession').is('select')) {
                $("#RegSession").html("");
                $("#RegSession").append(s);
            }


            $("#HomeWorkSession").html("");
            $("#HomeWorkSession").append(s)

            $("#ExamSession").html("");
            $("#ExamSession").append(s)
            console.log(' fail');
        }
    });
}

//function loadSchoolSessionWiseStreamF(id) {
//    $.ajax({
//        type: "GET",
//        url: "/CommonBinder/loadSchoolSessionWiseStream",
//        contentType: "application/json",
//        datatype: "json",
//        data: { id: id },
//        success: function (data) {
//            var data = JSON.parse(data);
//            var s = '<option value="-1">Please Select a Stream</option>';
//            for (var i = 0; i < data.length; i++) {
//                s += '<option value="' + data[i].StreamID + '">' + data[i].StreamName + '</option>';
//            }
//            $("#FStream").html("");
//            $("#FStream").append(s)
//        },
//        error: function (e) {
//            console.log(' fail');
//        }
//    });
//}

//function loadSchoolSessionWiseStream(id) {
//    $.ajax({
//        type: "GET",
//        url: "/CommonBinder/loadSchoolSessionWiseStream",
//        contentType: "application/json",
//        datatype: "json",
//        data: { id: id },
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

function loadSchoolSessionWiseClass(id) {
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
            $("#Enqclass").html("");
            $("#Enqclass").append(s)
            resolve(data);

        },
        error: function (e) {
            console.log(' fail');
            var s = '<option value="-1">Please Select a Class</option>';
          
            $("#Enqclass").html("");
            $("#Enqclass").append(s)
            reject(e);

        }
    });
    });
}

function loadSchoolSessionWiseClassF(id) {
    return new Promise((resolve, reject) => {

    $.ajax({
        type: "GET",
        url: "/CommonBinder/loadSchoolSessionWiseClass",
        contentType: "application/json",
        datatype: "json",
        data: { id: id },
        success: function (data) {
            var data = JSON.parse(data);
            var s = '<option value="-1">Please Select Class</option>';
            for (var i = 0; i < data.length; i++) {
                s += '<option value="' + data[i].classid + '">' + data[i].ClassName + '</option>';
            }
            $("#Fclass").html("");
            $("#Fclass").append(s)
            resolve(data);

        },
        error: function (e) {
            console.log(' fail');
            var s = '<option value="-1">Please Select Class</option>';
          
            $("#Fclass").html("");
            $("#Fclass").append(s)
            reject(e);

        }
    });
        });

}

function loadSchoolSessionWiseClassReg(id) {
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

            $("#HomeWorkclass").html("");
            $("#HomeWorkclass").append(s)

            $("#Examclass").html("");
            $("#Examclass").append(s)
            resolve(data);

        },
        error: function (e) {
            console.log(' fail');
            var s = '<option value="-1">Please Select a Class</option>';
         
            $("#Aclass").html("");
            $("#Aclass").append(s)

            $("#HomeWorkclass").html("");
            $("#HomeWorkclass").append(s)

            $("#Examclass").html("");
            $("#Examclass").append(s)
        }
    });
});
}


function loadSchoolSessionWiseClassAll(id = null) {
    if (id == null) {

    }
    else {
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
                     s += '<option value="">All Class</option>';
                    for (var i = 0; i < data.length; i++) {
                        s += '<option value="' + data[i].classid + '">' + data[i].ClassName + '</option>';
                    }
                    $("#ClassId").html("");
                    $("#ClassId").append(s)
                    resolve(data);

                },
                error: function (e) {
                    console.log(' fail');
                    var s = '<option value="-1">Please Select a Class</option>';

                    $("#ClassId").html("");
                    $("#ClassId").append(s)
                }
            });
        });

    }
}

//function loadSchoolSessionWiseStreamReg(id) {
//    $.ajax({
//        type: "GET",
//        url: "/CommonBinder/loadSchoolSessionWiseStream",
//        contentType: "application/json",
//        datatype: "json",
//        data: { id: id },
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

function loadschoolwiseClassFilter() {
    $.ajax({
        type: "GET",
        url: "/CommonBinder/loadSchoolWiseClassData",
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);
            var s = '<option value="-1">Please Select a Class</option>';
            for (var i = 0; i < data.length; i++) {
                s += '<option value="' + data[i].classId + '">' + data[i].ClassName + '</option>';
            }
            //$("#Enqclass").html("");
            //$("#Enqclass").append(s)

            //$("#Fclass").html("");
            //$("#Fclass").append(s)

            $("#FFclass").html("");
            $("#FFclass").append(s)

            
            //$("#Aclass").html("");
            //$("#Aclass").append(s)

            $("#Lclass").html("");
            $("#Lclass").append(s)

            $("#Sclass").html("");
            $("#Sclass").append(s)
            
        },
        error: function (e) {
            console.log(' fail');
            var s = '<option value="-1">Please Select a Class</option>';
     
            $("#FFclass").html("");
            $("#FFclass").append(s)

            $("#Lclass").html("");
            $("#Lclass").append(s)

            $("#Sclass").html("");
            $("#Sclass").append(s)
        }
    });
}

function loadStreamWiseClassF(streamid, sessionID) {
    $.ajax({
        type: "GET",
        url: "/CommonBinder/loadStreamWiseClass",
        contentType: "application/json",
        datatype: "json",
        data: { streamid: streamid, sessionID: sessionID },
        success: function (data) {
            var data = JSON.parse(data);
            var s = '<option value="-1">Please Select a Class</option>';
            for (var i = 0; i < data.length; i++) {
                s += '<option value="' + data[i].classId + '">' + data[i].ClassName + '</option>';
            }
            $("#Fclass").html("");
            $("#Fclass").append(s)
        },
        error: function (e) {
            console.log(' fail');
            var s = '<option value="-1">Please Select a Class</option>';
          
            $("#Fclass").html("");
            $("#Fclass").append(s)
        }
    });
}

//function loadStreamWiseClass(streamid, sessionID) {
//    $.ajax({
//        type: "GET",
//        url: "/CommonBinder/loadStreamWiseClass",
//        contentType: "application/json",
//        datatype: "json",
//        data: { streamid: streamid, sessionID: sessionID },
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

function loadClassWiseStream(classId, sessionID) {
    // This dropdown always lists the full Stream Master list.
    loadStream();
}

function loadsectionF() {

    $.ajax({
        type: "POST",
        url: "/SetUp/loadsectioData",
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);

            var s = '<option value="-1">Please Select section</option>';
            for (var i = 0; i < data.length; i++) {
                s += '<option value="' + data[i].SectionID + '">' + data[i].SectionName + '</option>';
            }
            $("#Fsection").html("");
            $("#Fsection").append(s)

        },
        error: function (e) {
            console.log(' fail');

            var s = '<option value="-1">Please Select section</option>';
         
            $("#Fsection").html("");
            $("#Fsection").append(s)
        }
    });
}

function loadClassWiseStreamF(classId, sessionID) {
    // Filter Stream dropdown always lists the full Stream Master list.
    loadStreamF();
}
function loadClassWiseStreamReg(classId, sessionID) {
    // Enquiry Form Stream dropdown always lists the full Stream Master list.
    loadAStream();
}
function loadClassWiseStreamHomeWork(classId, sessionID) {
    $.ajax({
        type: "GET",
        url: "/CommonBinder/loadClassWiseStream",
        contentType: "application/json",
        datatype: "json",
        data: { classId: classId, sessionID: sessionID },
        success: function (data) {
            var data = JSON.parse(data);
            var s = '<option value="-1">Please Select a Stream</option>';
            for (var i = 0; i < data.length; i++) {
                s += '<option value="' + data[i].StreamID + '">' + data[i].StreamName + '</option>';
            }
            $("#HomeWorkStream").html("");
            $("#HomeWorkStream").append(s)
        },
        error: function (e) {
            console.log(' fail');
            var s = '<option value="-1">Please Select a Stream</option>';

            $("#HomeWorkStream").html("");
            $("#HomeWorkStream").append(s)
        }
    });
}


function loadClassWiseStreamAll(classId = null, sessionID = null) {
    if (classId == null && sessionID == null) {
        var s = '<option value="-1">Please Select a Stream</option>';
        s += '<option value="">All Stream</option>';
        $("#StreamId").html("");
        $("#StreamId").append(s)
    }
    else {
        $.ajax({
            type: "GET",
            url: "/CommonBinder/loadClassWiseStream",
            contentType: "application/json",
            datatype: "json",
            data: { classId: classId, sessionID: sessionID },
            success: function (data) {
                var data = JSON.parse(data);
                var s = '<option value="-1">Please Select a Stream</option>';
                s += '<option value="">All Stream</option>';
                for (var i = 0; i < data.length; i++) {
                    s += '<option value="' + data[i].StreamID + '">' + data[i].StreamName + '</option>';
                }
                $("#StreamId").html("");
                $("#StreamId").append(s)
            },
            error: function (e) {
                console.log(' fail');
                var s = '<option value="-1">Please Select a Stream</option>';
                s += '<option value="">All Stream</option>';
                $("#StreamId").html("");
                $("#StreamId").append(s)
            }
        });
    }
   
}
function loadClassWiseSection(classId, sessionID) {
    $.ajax({
        type: "GET",
        url: "/CommonBinder/loadClassWiseSection",
        contentType: "application/json",
        datatype: "json",
        data: { classId: classId, sessionID: sessionID },
        success: function (data) {
            var data = JSON.parse(data);
            var s = '<option value="-1">Please Select a Section</option>';
            for (var i = 0; i < data.length; i++) {
                s += '<option value="' + data[i].SectionID + '">' + data[i].SectionName + '</option>';
            }
            $("#Asection").html("");
            $("#Asection").append(s)
        },
        error: function (e) {
            console.log(' fail');
            var s = '<option value="-1">Please Select a Section</option>';

            $("#Asection").html("");
            $("#Asection").append(s)
        }
    });
}


function loadClassWiseSectionHomeWork(classId, sessionID) {
    $.ajax({
        type: "GET",
        url: "/CommonBinder/loadClassWiseSection",
        contentType: "application/json",
        datatype: "json",
        data: { classId: classId, sessionID: sessionID },
        success: function (data) {
            var data = JSON.parse(data);
            var s = '<option value="-1">Please Select a Section</option>';
            for (var i = 0; i < data.length; i++) {
                s += '<option value="' + data[i].SectionID + '">' + data[i].SectionName + '</option>';
            }
            $("#HomeWorkSection").html("");
            $("#HomeWorkSection").append(s)
        },
        error: function (e) {
            console.log(' fail');
            var s = '<option value="-1">Please Select a Section</option>';

            $("#HomeWorkSection").html("");
            $("#HomeWorkSection").append(s)
        }
    });
}


//function loadStreamWiseClassReg(streamid, sessionID) {
//    $.ajax({
//        type: "GET",
//        url: "/CommonBinder/loadStreamWiseClass",
//        contentType: "application/json",
//        datatype: "json",
//        data: { streamid: streamid, sessionID: sessionID },
//        success: function (data) {
//            var data = JSON.parse(data);
//            var s = '<option value="-1">Please Select a Class</option>';
//            for (var i = 0; i < data.length; i++) {
//                s += '<option value="' + data[i].classid + '">' + data[i].ClassName + '</option>';
//            }
//            $("#Aclass").html("");
//            $("#Aclass").append(s)
//        },
//        error: function (e) {
//            console.log(' fail');
//        }
//    });
//}

//function loadSchoolWiseStreamF() {
//    $.ajax({
//        type: "GET",
//        url: "/CommonBinder/loadSchoolWiseStream",
//        contentType: "application/json",
//        datatype: "json",
//        success: function (data) {
//            var data = JSON.parse(data);
//            var s = '<option value="-1">Please Select a Stream</option>';
//            for (var i = 0; i < data.length; i++) {
//                s += '<option value="' + data[i].StreamID + '">' + data[i].StreamName + '</option>';
//            }
//            $("#FFStream").html("");
//            $("#FFStream").append(s)
//        },
//        error: function (e) {
//            console.log(' fail');
//        }
//    });
//}

//function loadStreamWiseClassData(streamid) {
//    $.ajax({
//        type: "GET",
//        url: "/CommonBinder/loadSchoolstreamWiseClass",
//        contentType: "application/json",
//        datatype: "json",
//        data: { id: streamid},
//        success: function (data) {
//            var data = JSON.parse(data);
//            var s = '<option value="-1">Please Select a Class</option>';
//            for (var i = 0; i < data.length; i++) {
//                s += '<option value="' + data[i].classid + '">' + data[i].ClassName + '</option>';
//            }
//            $("#FFclass").html("");
//            $("#FFclass").append(s)
//        },
//        error: function (e) {
//            console.log(' fail');
//        }
//    });
//}

function loadClassWiseStreamData(classId) {
    // Follow-Up filter Stream dropdown always lists the full Stream Master list.
    loadStreamF();
}

// Fill the enquiry/follow-up filter Stream dropdowns from the Stream Master list.
function loadStreamF() {
    var targets = [];
    if ($('#FStream').length) targets.push('#FStream');
    if ($('#FFStream').length) targets.push('#FFStream');
    if (targets.length === 0) return;
    $.ajax({
        type: "GET",
        url: "/SetUp/loadStream",
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var list = (typeof data === 'string') ? JSON.parse(data) : data;
            var s = '<option value="-1">Please Select a Stream</option>';
            for (var i = 0; i < list.length; i++) {
                s += '<option value="' + list[i].StreamID + '">' + list[i].StreamName + '</option>';
            }
            for (var j = 0; j < targets.length; j++) {
                $(targets[j]).html("");
                $(targets[j]).append(s);
            }
        },
        error: function (e) {
            console.log(' loadStreamF fail');
        }
    });
}


function loadReligion() {

    $.ajax({
        type: "GET",
        url: "/Common/loadReligionData",
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);
            var s = '<option value="-1">Please Select a Religion</option>';
            for (var i = 0; i < data.length; i++) {
                s += '<option value="' + data[i].ReligionID + '">' + data[i].ReligionName + '</option>';
            }
            $("#SReligion").html("");
            $("#SReligion").append(s)
        },
        error: function (e) {
            console.log(' fail');
            var s = '<option value="-1">Please Select a Religion</option>';
         
            $("#SReligion").html("");
            $("#SReligion").append(s)
        }
    });
}

function LoadCategory() {
    $.ajax({
        type: "POST",
        url: "/Common/LoadCategory",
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
            var s = '<option value="-1">Please Select a Category</option>';
         
            $("#SCategory").html("");
            $("#SCategory").append(s)
        }
    });
}


function LoadSubCategory(id) {
    return new Promise((resolve, reject) => {

    $.ajax({
        type: "POST",
        url: "/Common/LoadSubCategory",
        data: { id: id },
        success: function (data) {
            var data = JSON.parse(data);
            var s = '<option value="-1">Please Select a SubCategory</option>';
            for (var i = 0; i < data.length; i++) {
                s += '<option value="' + data[i].SubCategoryID + '">' + data[i].SubCategoryname + '</option>';
            }
            $("#SubCategory").html("");
            $("#SubCategory").append(s)
            resolve(data);
        },
        error: function (e) {
            console.log(' fail');
            var s = '<option value="-1">Please Select a SubCategory</option>';
         
            $("#SubCategory").html("");
            $("#SubCategory").append(s)
            reject(error);

        }
    });
    });
}

function LoadAllSubCategory() {
    
    $.ajax({
        type: "POST",
        url: "/Common/LoadAllSubCategory",
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);
            var s = '<option value="-1">Please Select a SubCategory</option>';
            for (var i = 0; i < data.length; i++) {
                s += '<option value="' + data[i].SubcategoryId + '">' + data[i].SubCategoryname + '</option>';
            }
            $("#SubCategory").html("");
            $("#SubCategory").append(s)
        },
        error: function (e) {
            console.log(' fail');
            var s = '<option value="-1">Please Select a SubCategory</option>';
        
            $("#SubCategory").html("");
            $("#SubCategory").append(s)
        }
    });
}


function loadAdmissionCategory(selectedId = null) {
    $.ajax({
        type: "GET",
        url: "/Enquiry/loadAdmissionCategory",
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);
            var s = '<option value="-1">Please Select Admission Category</option>';
            for (var i = 0; i < data.length; i++) {
                s += '<option value="' + data[i].CategoryID + '">' + data[i].CategoryName + '</option>';
            }
            $("#AdmissionCategory").html("");
            $("#AdmissionCategory").append(s)

            $("#FAdmissionCategory").html("");
            $("#FAdmissionCategory").append(s);


            if (selectedId !== null) {
                $("#AdmissionCategory").val(selectedId);
            }
        },
        error: function (e) {
            console.log(' fail');
            var s = '<option value="-1">Please Select Admission Category</option>';
           
            $("#AdmissionCategory").html("");
            $("#AdmissionCategory").append(s)

            $("#FAdmissionCategory").html("");
            $("#FAdmissionCategory").append(s)
        }
    });
}

function loadAdmissionCategoryAll(selectedId = null) {
    $.ajax({
        type: "GET",
        url: "/Enquiry/loadAdmissionCategory",
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);
            var s = '<option value="-1">Please Select Admission Category</option>';
            s += '<option value="">All Admission Category</option>';
            for (var i = 0; i < data.length; i++) {
                s += '<option value="' + data[i].CategoryID + '">' + data[i].CategoryName + '</option>';
            }
            $("#AdmissionCategoryId").html("");
            $("#AdmissionCategoryId").append(s)

            if (selectedId !== null) {
                $("#AdmissionCategoryId").val(selectedId);
            }
        },
        error: function (e) {
            console.log(' fail');
            var s = '<option value="-1">Please Select Admission Category</option>';
            s += '<option value="">All Admission Category</option>';

            $("#AdmissionCategoryId").html("");
            $("#AdmissionCategoryId").append(s)
        }
    });
}




function loadEmployeeType(selectedId = null) {
    $.ajax({
        type: "GET",
        url: "/CommonBinder/loadEmployeeType",
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);
            var s = '<option value="-1">Please Select Employee Type</option>';
            for (var i = 0; i < data.length; i++) {
                s += '<option value="' + data[i].id + '">' + data[i].EmployeeTypeName + '</option>';
            }
            $("#EmployeeType").html("");
            $("#EmployeeType").append(s);
        },
        error: function (e) {
            console.log(' fail');
            var s = '<option value="-1">Please Select Employee Type</option>';

            $("#EmployeeType").html("");
            $("#EmployeeType").append(s);

            if (selectedId !== null) {
                $("#EmployeeType").val(selectedId);
            }
        }
    });
}
function loadEmployeeTypeAll(selectedId = null) {
    $.ajax({
        type: "GET",
        url: "/CommonBinder/loadEmployeeType",
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);
            var s = '<option value="-1">Please Select Employee Type</option>';
             s += '<option value="-99">All Employee Type</option>';
            for (var i = 0; i < data.length; i++) {
                s += '<option value="' + data[i].id + '">' + data[i].EmployeeTypeName + '</option>';
            }
            $("#EmployeeType").html("");
            $("#EmployeeType").append(s);
        },
        error: function (e) {
            console.log(' fail');
            var s = '<option value="-1">Please Select Employee Type</option>';
            s += '<option value="-99">All Employee Type</option>';
            $("#EmployeeType").html("");
            $("#EmployeeType").append(s);

            if (selectedId !== null) {
                $("#EmployeeType").val(selectedId);
            }
        }
    });
}
function loadDocuments(ApplicableFor, selectedDocs = []) {
    $.ajax({
        type: "GET",
        url: "/CommonBinder/loadDocuments",
        contentType: "application/json",
        datatype: "json",
        data: { ApplicableFor: ApplicableFor },
        success: function (data) {
            var data = JSON.parse(data);
            var s = '<option value="-1">Please Select a Documents</option>';
            for (var i = 0; i < data.length; i++) {
                s += '<option value="' + data[i].DocumentTypeID + '">' + data[i].DocumentTypeName + '</option>';
            }
            $("#DocumentTypeIds").html("");
            $("#DocumentTypeIds").append(s);

            if (selectedDocs.length > 0) {
                $("#DocumentTypeIds").val(selectedDocs).trigger("change");
            }
        },
        error: function (e) {
            console.log(' fail');
            var s = '<option value="-1">Please Select a Documents</option>';

            $("#DocumentTypeIds").html("");
            $("#DocumentTypeIds").append(s)
        }
    });
}



function loadStudentTitle() {

    $.ajax({
        type: "GET",
        url: "/Common/loadTitleData",
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);

            var s = '<option value="-1">Please Select a Title</option>';
            for (var i = 0; i < data.length; i++) {
                s += '<option value="' + data[i].TitleID + '">' + data[i].TitleName + '</option>';
            }
            $("#Title").html("");
            $("#Title").append(s)

            $("#FTitle").html("");
            $("#FTitle").append(s)

            $("#MTitle").html("");
            $("#MTitle").append(s)

            $("#GTitle").html("");
            $("#GTitle").append(s)
        },
        error: function (e) {
            console.log(' fail');

            var s = '<option value="-1">Please Select a Title</option>';
         
            $("#Title").html("");
            $("#Title").append(s)

            $("#FTitle").html("");
            $("#FTitle").append(s)

            $("#MTitle").html("");
            $("#MTitle").append(s)

            $("#GTitle").html("");
            $("#GTitle").append(s)
        }
    });
}

function loadQualification() {
    $.ajax({
        type: "GET",
        url: "/Enquiry/loadQualification",
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);
            var s = '<option value="-1">Please Select a Qualification</option>';
            for (var i = 0; i < data.length; i++) {
                s += '<option value="' + data[i].QualificationID + '">' + data[i].QualificationName + '</option>';
            }
            $("#fQualification").html("");
            $("#fQualification").append(s)

            $("#mQualification").html("");
            $("#mQualification").append(s)

            $("#GQualification").html("");
            $("#GQualification").append(s)
        },
        error: function (e) {
            console.log(' fail');
        }
    });
}

function loadOccupation() {
    $.ajax({
        type: "GET",
        url: "/Enquiry/loadOccupation",
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);
            var s = '<option value="-1">Please Select a Occupation</option>';
            for (var i = 0; i < data.length; i++) {
                s += '<option value="' + data[i].OccupationID + '">' + data[i].OccupationName + '</option>';
            }
            $("#fOccupation").html("");
            $("#fOccupation").append(s)

            $("#mOccupation").html("");
            $("#mOccupation").append(s)

            $("#GOccupation").html("");
            $("#GOccupation").append(s)
        },
        error: function (e) {
            console.log(' fail');
        }
    });
}



function loadStudentHouse() {

    $.ajax({
        type: "GET",
        url: "/Common/loadHouseData",
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);

            var s = '<option value="-1">Please Select a House</option>';
            for (var i = 0; i < data.length; i++) {
                s += '<option value="' + data[i].HouseID + '">' + data[i].HouseName + '</option>';
            }
            $("#House").html("");
            $("#House").append(s)

        },
        error: function (e) {
            console.log(' fail');
        }
    });
}



function loadAllStudent() {
    $.ajax({
        type: "GET",
        url: "/CommonBinder/loadAllStudent",
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);
            var s = '<option value="-1">Select One</option>';
            for (var i = 0; i < data.length; i++) {
                s += '<option value="' + data[i].ID + '">' + data[i].StudentName + '</option>';
            }
            $("#StudentId").html("");
            $("#StudentId").append(s)
        },
        error: function (e) {
            console.log(' fail');
        }
    });
}

function loadEnqStatus() {
    $.ajax({
        type: "GET",
        url: "/Enquiry/loadEnqStatus",
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);
            var s = '<option value="-1">Please Select a Status</option>';
            for (var i = 0; i < data.length; i++) {
                s += '<option value="' + data[i].ID + '">' + data[i].Status + '</option>';
            }
            $("#Enq_status").html("");
            $("#Enq_status").append(s)
        },
        error: function (e) {
            console.log(' fail');
        }
    });
}


//function loadPaymentMode() {
//    $.ajax({
//        type: "GET",
//        url: "/Enquiry/loadPaymentMode",
//        contentType: "application/json",
//        datatype: "json",
//        success: function (data) {
//            var data = JSON.parse(data);
//            var s = '<option value="-1">Please Select a Payment Mode</option>';
//            for (var i = 0; i < data.length; i++) {
//                s += '<option value="' + data[i].ID + '">' + data[i].PaymentType + '</option>';
//            }
//            $("#paymentMode").html("");
//            $("#paymentMode").append(s)
//        },
//        error: function (e) {
//            console.log(' fail');
//        }
//    });
//}
function loadsectionF() {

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
            $("#Fsection").html("");
            $("#Fsection").append(s)

        },
        error: function (e) {
            console.log(' fail');
        }
    });
}

function loadAdmStatusF() {
    $.ajax({
        type: "GET",
        url: "/Enquiry/loadAdmStatus",
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);
            var s = '<option value="-1">Please Select a Status</option>';
            for (var i = 0; i < data.length; i++) {
                s += '<option value="' + data[i].ID + '">' + data[i].Status + '</option>';
            }
            $("#FStatus").html("");
            $("#FStatus").append(s)
        },
        error: function (e) {
            console.log(' fail');
        }
    });
}

function loadStatusF() {
    $.ajax({
        type: "GET",
        url: "/Enquiry/loadStatusEnqF",
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);
            var s = '<option value="-1">Please Select a Status</option>';
            for (var i = 0; i < data.length; i++) {
                s += '<option value="' + data[i].ID + '">' + data[i].Status + '</option>';
            }
            $("#Fstatus").html("");
            $("#Fstatus").append(s)
        },
        error: function (e) {
            console.log(' fail');
        }
    });
}

    
function loadReasonData() {
    $.ajax({
        type: "GET",
        url: "/CommonBinder/loadReasonData",
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);
            var s = '<option value="-1">Please Select a Reason</option>';
            for (var i = 0; i < data.length; i++) {
                s += '<option value="' + data[i].reasonid + '">' + data[i].Reason + '</option>';
            }
            $("#Reason").html("");
            $("#Reason").append(s)
        },
        error: function (e) {
            console.log(' fail');
        }
    });
}



function loadPickupRoute() {
    $.ajax({
        type: "GET",
        url: "/CommonBinder/loadRoute",
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);
            var s = '<option value="-1">Please Select a Route</option>';
            for (var i = 0; i < data.length; i++) {
                s += '<option value="' + data[i].RouteID + '">' + data[i].RouteName + '</option>';
            }
            $("#PickupRoute").html("");
            $("#PickupRoute").append(s)
        },
        error: function (e) {
            console.log(' fail');
        }
    });
}

function loadDropRoute() {
    $.ajax({
        type: "GET",
        url: "/CommonBinder/loadRoute",
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);
            var s = '<option value="-1">Please Select a Route</option>';
            for (var i = 0; i < data.length; i++) {
                s += '<option value="' + data[i].RouteID + '">' + data[i].RouteName + '</option>';
            }
            $("#DropRoute").html("");
            $("#DropRoute").append(s)
        },
        error: function (e) {
            console.log(' fail');
        }
    });
}

$('#PickupRoute').change(function () {
    
    var RouteID = $('#PickupRoute').val();
    loadPickupStaopData(RouteID)
})


function loadPickupStaopData(RouteID) {
    $.ajax({
        type: "GET",
        url: "/CommonBinder/loadStaopData",
        contentType: "application/json",
        datatype: "json",
        data: { RouteID: RouteID },
        success: function (data) {
            var data = JSON.parse(data);
            var s = '<option value="-1">Please Select a Stop</option>';
            for (var i = 0; i < data.length; i++) {
                s += '<option value="' + data[i].stopID + '">' + data[i].StopName + '</option>';
            }
            $("#PickupPoint").html("");
            $("#PickupPoint").append(s)
        },
        error: function (e) {
            console.log(' fail');
        }
    });
}

$('#DropRoute').change(function () {
    
    var RouteID = $('#DropRoute').val();
    loadDropStaopData(RouteID)
})


function loadDropStaopData(RouteID) {
    $.ajax({
        type: "GET",
        url: "/CommonBinder/loadStaopData",
        contentType: "application/json",
        datatype: "json",
        data: { RouteID: RouteID },
        success: function (data) {
            var data = JSON.parse(data);
            var s = '<option value="-1">Please Select a Stop</option>';
            for (var i = 0; i < data.length; i++) {
                s += '<option value="' + data[i].stopID + '">' + data[i].StopName + '</option>';
            }
            $("#DropPoint").html("");
            $("#DropPoint").append(s)
        },
        error: function (e) {
            console.log(' fail');
        }
    });
}



function previewFile(input) {

    var file = input.files[0];
    if (!file) return;

    // Max 10MB
    if (file.size > 10 * 1024 * 1024) {
        alert("File size must be less than 10 MB");
        input.value = "";
        return;
    }

    var allowedTypes = ["image/jpeg", "image/png", "image/jpg", "image/gif", "application/pdf"];

    if (!allowedTypes.includes(file.type)) {
        alert("Only Image and PDF files are allowed");
        input.value = "";
        return;
    }

    var previewTd = $(input).closest("tr").find(".preview-cell");
    previewTd.html("");

    // Image
    if (file.type.startsWith("image/")) {
        var reader = new FileReader();
        reader.onload = function (e) {
            previewTd.html(`
                <a href="${e.target.result}">
                    <img src="${e.target.result}" height="50" width="50" style="border:1px solid #ccc;" onclick="openImagePreview(this)" />
                </a>
            `);
        };
        reader.readAsDataURL(file);
    }

    // PDF
    if (file.type === "application/pdf") {
        var reader = new FileReader();
        //reader.onload = function (e) {
        //    previewTd.html(`<a href="${e.target.result}" target="_blank">View PDF</a>`);
        //};
        reader.onload = function (e) {
            previewTd.html(`
            <a href="javascript:void(0)" onclick="openPdfPreview('${e.target.result}', this)">
                View PDF
            </a>
        `);
        };
        reader.readAsDataURL(file);
    }
}

function openPdfPreview(pdfSrc, el) {
    $("#PreviewModalImg").hide();
    $("#PreviewModalPdf").show();

    $("#PreviewModalPdf").attr("src", pdfSrc);

    currentFileInput = $(el).closest("tr").find("input[type='file']")[0];

    $("#ImagePreviewModal").modal("show");
}


var currentFileInput = null;

function openImagePreview(img) {
    $("#PreviewModalPdf").hide();
    $("#PreviewModalImg").show();

    $("#PreviewModalImg").attr("src", img.src);
    currentFileInput = $(img).closest("tr").find("input[type='file']")[0];
    $("#ImagePreviewModal").modal("show");
}

$("#RemovePreviewImage").click(function () {

    if (currentFileInput) {
        currentFileInput.value = "";
        $(currentFileInput).closest("tr").find(".preview-cell").html("");
    }

    $(currentFileInput).closest("tr").find(".preview-cell").html("");
    $("#PreviewModalImg").attr("src", "");
    $("#PreviewModalPdf").attr("src", "");

    $("#ImagePreviewModal").modal("hide");
});


function getExistingPreview(fileUrl) {
    if (fileUrl.toLowerCase().endsWith(".pdf")) {
        return `
            <a href="javascript:void(0)"
               onclick="openPdfPreview('${fileUrl}', this)">
                View PDF
            </a>`;
    } else {
        return `
            <img src="${fileUrl}"
                 height="50"
                 width="50"
                 style="border:1px solid #ccc;cursor:pointer"
                 onclick="openImagePreview(this)" />`;
    }
}


function loadSubjectMaster() {
    $.ajax({
        type: "GET",
        url: "/CommonBinder/loadSubjectMaster",
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);
            var s = '<option value="-1">Please Select a Subject</option>';
            for (var i = 0; i < data.length; i++) {
                s += '<option value="' + data[i].SubjectId + '">' + data[i].SubjectDisplayName + '</option>';
            }
            $("#Subject").html("");
            $("#Subject").append(s)
        },
        error: function (e) {
            console.log(' fail');
            var s = '<option value="-1">Please Select a Subject</option>';

            $("#Subject").html("");
            $("#Subject").append(s)
        }
    });
}


function loadReferredByMaster() {
    $.ajax({
        type: "GET",
        url: "/CommonBinder/loadReferredByMaster",
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);
            var s = '<option value="-1">Please Select a ReferredBy</option>';
            for (var i = 0; i < data.length; i++) {
                s += '<option value="' + data[i].E_Id + '">' + data[i].Emp_Name + '</option>';
            }
            $("#ReferredBy").html("");
            $("#ReferredBy").append(s)
        },
        error: function (e) {
            console.log(' fail');
            var s = '<option value="-1">Please Select a ReferredBy</option>';

            $("#ReferredBy").html("");
            $("#ReferredBy").append(s)
        }
    });
}

function loadGroupMaster() {
    $.ajax({
        type: "GET",
        url: "/CommonBinder/loadGroupMaster",
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);
            var s = '<option value="-1">Please Select a Group Name</option>';
            for (var i = 0; i < data.length; i++) {
                s += '<option value="' + data[i].group_id + '">' + data[i].group_name + '</option>';
            }
            $("#GroupName").html("");
            $("#GroupName").append(s)
        },
        error: function (e) {
            console.log(' fail');
            var s = '<option value="-1">Please Select a Group Name</option>';

            $("#GroupName").html("");
            $("#GroupName").append(s)
        }
    });
}