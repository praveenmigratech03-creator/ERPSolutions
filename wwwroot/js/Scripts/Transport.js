// function ListRouteData() {
    
//     $.ajax({
//         type: "GET",
//         url: "/Transport/ListRouteData",
//         contentType: "application/json",
//         datatype: "json",
//         success: function (data) {
            
//             var data = JSON.parse(data);

//             var tr = "";
//             if (data.length > 0) {
//                 for (var i = 0; i < data.length; i++) {
//                     tr = tr + "<tr>";
//                     tr = tr + '<td><i class="fa fa-pencil" onclick="getRoutetData(\'' + data[i].RouteId + '\')" aria-hidden="true" title="Share Reports"   style="cursor: pointer;text-indent: 1em; "></i><i class="fa fa-trash" onclick="DeleteRoutetData(\'' + data[i].RouteId + '\')" aria-hidden="true" title="Delete Data"   style="cursor: pointer;"></i><i class="fa fa-cog" onclick="TransportRoutetData(\'' + data[i].RouteId + '\')" aria-hidden="true" title=""   style="cursor: pointer;text-indent: 1em;"></i></td>';
//                     tr = tr + "<td>" + data[i].RouteName + "</td>";
//                     tr = tr + "</tr>";
//                 }
//             }
//             else {
//                 tr = tr + "<tr style='text-align: center;'><td colspan='5'>No data found</td ></tr >";
//             }
//             $('#tbData').html(tr);
//             $('#RouteDetails').DataTable();
//             Pace.stop();
//         },
//         error: function (e) {
//             console.log(' fail');
//         }
//     });
// }

// function getRoutetData(id) {
//     $.ajax({
//         type: "GET",
//         url: "/Transport/GetRouteData",
//         data: { id: id },
//         contentType: "application/json",
//         datatype: "json",
//         success: function (data) {
//             var data = JSON.parse(data);
//             $('#RouteName').val(data[0].RouteName);
//             $('#RouteId').val(data[0].RouteId)
//             $('#btnSave').text("Update")

//         },
//         error: function (e) {
//             console.log(' fail');
//         }
//     });
// }

// function DeleteRoutetData(id) {
//     $.ajax({
//         type: "Get",
//         url: "/Transport/DeleteRoute",
//         data: { id: id },
//         contentType: "application/json",
//         datatype: "json",
//         success: function (data) {
//             if (data > 0) {
//                 $('#showp').show();
//                 $('#ptag').html('Record removed. It is kept in the Deleted Records archive.');
//                 setTimeout(function () { $('#showp').hide(); }, 2000);
//             }
//             else {
//                 $('#showp').show();
//                 $('#ptag').html('Error!The record has a reference');
//                 setTimeout(function () { $('#showp').hide(); }, 2000);
//             }
//             ListRouteData();

//         },
//         error: function (e) {
//             console.log('DeleteRoutetData');
//         }

//     });
// }

// function ListVehicleData() {
    
//     $.ajax({
//         type: "GET",
//         url: "/Transport/ListVehicleData",
//         contentType: "application/json",
//         datatype: "json",
//         success: function (data) {
            
//             var data = JSON.parse(data);

//             var tr = "";
//             if (data.length > 0) {
//                 for (var i = 0; i < data.length; i++) {
//                     tr = tr + "<tr>";
//                     tr = tr + '<td><i class="fa fa-pencil" onclick="getVehicleData(\'' + data[i].VehicleId + '\')" aria-hidden="true" title="Share Reports"   style="cursor: pointer;text-indent: 1em; "></i><i class="fa fa-trash" onclick="DeleteVehicleData(\'' + data[i].VehicleId + '\')" aria-hidden="true" title="Delete Data"   style="cursor: pointer;"></i></td>';
//                     tr = tr + "<td>" + data[i].VehicleName + "</td>";
//                     tr = tr + "<td>" + data[i].VehicleType + "</td>";
//                     tr = tr + "<td>" + data[i].VehicleNumber + "</td>";
//                     tr = tr + "<td>" + data[i].NoOfSeats + "</td>";
//                     tr = tr + "<td>" + data[i].VehicleCategory + "</td>";
//                     tr = tr + "<td>" + data[i].DriverName + "</td>";
//                     tr = tr + "<td>" + data[i].DriverLicenseNumber + "</td>";
//                     tr = tr + "<td>" + data[i].DriverMobileNo + "</td>";
//                     tr = tr + "<td>" + data[i].DriverAddress + "</td>";
//                     tr = tr + "<td>" + data[i].HelperName + "</td>";
//                     tr = tr + "<td>" + data[i].HelperLicenseNumber + "</td>";
//                     tr = tr + "<td>" + data[i].HelperMobileNo + "</td>";
//                     tr = tr + "<td>" + data[i].HelperAddress + "</td>";
//                     tr = tr + "</tr>";
//                 }
//             }
//             else {
//                 tr = tr + "<tr style='text-align: center;'><td colspan='5'>No data found</td ></tr >";
//             }
//             $('#tbData').html(tr);
//             $('#VehicleDetails').DataTable();
//             Pace.stop();
//         },
//         error: function (e) {
//             console.log(' fail');
//         }
//     });
// }

// function getVehicleData(id) {
    
//     $.ajax({
//         type: "GET",
//         url: "/Transport/GetVehicleData",
//         data: { id: id },
//         contentType: "application/json",
//         datatype: "json",
//         success: function (data) {
            
//             var data = JSON.parse(data);
//             $('#VehicleName').val(data[0].VehicleName);
//             $('#VehicleId').val(data[0].VehicleId);
//             $('#VehicleType').val(data[0].VehicleType)
//             $('#VehicleNumber').val(data[0].VehicleNumber)
//             $('#NoOfSeats').val(data[0].NoOfSeats)
//             if (data[0].VehicleCategory == "Ac") {
//                 $('#VehicleCategoryAC').val(data[0].VehicleCategory)
//                 $('#VehicleCategoryAC').attr('checked', true);
//             }
//             else {
//                 $('#VehicleCategoryNonAC').val(data[0].VehicleCategory)
//                 $('#VehicleCategoryNonAC').attr('checked', true);
//             }

//             $('#DriverName').val(data[0].DriverName)
//             $('#DriverLicenseNumber').val(data[0].DriverLicenseNumber)
//             $('#DriverMobileNo').val(data[0].DriverMobileNo)
//             $('#DriverAddress').val(data[0].DriverAddress)
//             $('#HelperName').val(data[0].HelperName)
//             $('#HelperLicenseNumber').val(data[0].HelperLicenseNumber)
//             $('#HelperMobileNo').val(data[0].HelperMobileNo)
//             $('#HelperAddress').val(data[0].HelperAddress)
//             $('#btnSave').text("Update");

//         },
//         error: function (e) {
//             console.log(' fail');
//         }
//     });
// }

// function DeleteVehicleData(id) {
//     $.ajax({
//         type: "Get",
//         url: "/Transport/DeleteVehicle",
//         data: { id: id },
//         contentType: "application/json",
//         datatype: "json",
//         success: function (data) {
//             if (data > 0) {
//                 $('#showp').show();
//                 $('#ptag').html('Record removed. It is kept in the Deleted Records archive.');
//                 setTimeout(function () { $('#showp').hide(); }, 2000);
//             }
//             else {
//                 $('#showp').show();
//                 $('#ptag').html('Error!The record has a reference');
//                 setTimeout(function () { $('#showp').hide(); }, 2000);
//             }
//             ListVehicleData();

//         },
//         error: function (e) {
//             console.log('DeleteVehicleData');
//         }

//     });
// }

// function ListTransportStopData(routeid) {
    
//     $.ajax({
//         type: "GET",
//         url: "/Transport/ListTransportStopData",
//         contentType: "application/json",
//         datatype: "json",
//         data: { RouteId: routeid },

//         success: function (data) {
           
//             var data = JSON.parse(data);
            
//             var tr = "";
//             if (data.length > 0) {
//                 for (var i = 0; i < data.length; i++) {
//                     tr = tr + "<tr>";
//                     tr = tr + '<td><i class="fa fa-pencil" onclick="getTransportStopData(\'' + data[i].StopId + '\')" aria-hidden="true" title="Share Reports"   style="cursor: pointer;text-indent: 1em; "></i><i class="fa fa-trash" onclick="DeleteTransportStopData(\'' + data[i].StopId + '\')" aria-hidden="true" title="Delete Data"   style="cursor: pointer;"></i><i class="fa fa-cog" onclick="TransportStopAddress(\'' + data[i].StopId + '\')" aria-hidden="true" title=""   style="cursor: pointer;text-indent: 1em;"></i></td>';
//                     tr = tr + "<td>" + data[i].StopName + "</td>";
//                     tr = tr + "<td>" + data[i].GOBAddress + "</td>";
//                     tr = tr + "</tr>";
//                 }
//             }
//             else {
//                 tr = tr + "<tr style='text-align: center;'><td colspan='5'>No data found</td ></tr >";
//             }
//             $('#tbData').html(tr);
//             $('#TransportStopDetails').DataTable();
//             Pace.stop();
//         },
//         error: function (e) {
//             console.log(' fail');
//         }
//     });
// }

// function TransportRoutetData(RouteId) {
//     window.location.href = window.location.origin + "/Transport/TransportStop?RouteId=" + RouteId;
// }


// function getTransportStopData(id) {
//     $.ajax({
//         type: "GET",
//         url: "/Transport/GetTransportStopData",
//         data: { id: id },
//         contentType: "application/json",
//         datatype: "json",
//         success: function (data) {
            
//             var data = JSON.parse(data);
//             $('#StopId').val(data[0].StopId);
//             $('#StopName').val(data[0].StopName);
//             $('#PickupTime').val(data[0].PickupTime)
//             $('#DropTime').val(data[0].DropTime)
//             $('#RouteId').val(data[0].RouteId)
//             $('#btnSave').text("Update");

//         },
//         error: function (e) {
//             console.log(' fail');
//         }
//     });
// }

// function DeleteTransportStopData(id) {
//     $.ajax({
//         type: "Get",
//         url: "/Transport/DeleteTransportStop",
//         data: { id: id },
//         contentType: "application/json",
//         datatype: "json",
//         success: function (data) {
//             if (data > 0) {
//                 $('#showp').show();
//                 $('#ptag').html('Record removed. It is kept in the Deleted Records archive.');
//                 setTimeout(function () { $('#showp').hide(); }, 2000);
//             }
//             else {
//                 $('#showp').show();
//                 $('#ptag').html('Error!The record has a reference');
//                 setTimeout(function () { $('#showp').hide(); }, 2000);
//             }
//             ListTransportStopData();

//         },
//         error: function (e) {
//             console.log('DeleteVehicleData');
//         }

//     });
// }

// function TransportStopAddress(id) {
//     window.location.href = window.location.origin + "/Transport/StopGEOInfo?StopId=" + id;
// }

// function TimeChange() {
    
//     var picktime = $("#PickupTime").val();
//     $("#PickupTime").val(picktime);
//     var droptime = $("#DropTime").val();
//     $("#DropTime").val(droptime);
// }


function ListRouteData() {
    
    $.ajax({
        type: "GET",
        url: "/Transport/ListRouteData",
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            
            var data = JSON.parse(data);

            var tr = "";
            if (data.length > 0) {
                for (var i = 0; i < data.length; i++) {
                    tr = tr + "<tr>";
                    tr = tr + '<td><i class="fa fa-pencil" onclick="getRoutetData(\'' + data[i].RouteId + '\')" aria-hidden="true" title="Share Reports"   style="cursor: pointer;text-indent: 1em; "></i><i class="fa fa-trash" onclick="DeleteRoutetData(\'' + data[i].RouteId + '\')" aria-hidden="true" title="Delete Data"   style="cursor: pointer;"></i></td>';
                    tr = tr + "<td>" + data[i].RouteName + "</td>";
                    tr = tr + "</tr>";
                }
            }
            else {
                tr = tr + "<tr style='text-align: center;'><td colspan='5'>No data found</td ></tr >";
            }
            $('#tbData').html(tr);
            $('#RouteDetails').DataTable();
            Pace.stop();
        },
        error: function (e) {
            console.log(' fail');
        }
    });
}

function getRoutetData(id) {
    $.ajax({
        type: "GET",
        url: "/Transport/GetRouteData",
        data: { id: id },
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);
            $('#RouteName').val(data[0].RouteName);
            $('#RouteId').val(data[0].RouteId)
            $('#btnSave').text("Update")

        },
        error: function (e) {
            console.log(' fail');
        }
    });
}

function DeleteRoutetData(id) {
    // Ask for confirmation before deleting (same popup as Class Master).
    // SweetAlert2 is used when it is loaded, otherwise fall back to the
    // browser confirm so the record is never deleted without asking.
    if (typeof swal !== 'function') {
        if (!confirm('Are you sure you want to delete this route?')) return;
        doDeleteRoutetData(id);
        return;
    }
    swal({
        title: 'Are you sure?',
        text: 'This route will be removed from the active list and kept in the Deleted Records archive. Do you want to continue?',
        icon: 'warning',
        buttons: {
            cancel: { text: 'No, keep it', value: null, visible: true, className: 'btn btn-default', closeModal: true },
            confirm: { text: 'Yes, delete it', value: true, visible: true, className: 'btn btn-danger', closeModal: true }
        }
    }).then(function (confirmed) {
        if (!confirmed) return;
        doDeleteRoutetData(id);
    }).catch(function () { /* popup dismissed — do nothing */ });
}

function doDeleteRoutetData(id) {
    $.ajax({
        type: "Get",
        url: "/Transport/DeleteRoute",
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
            ListRouteData();

        },
        error: function (e) {
            console.log('DeleteRoutetData');
        }

    });
}

function ListVehicleData() {
    $('#vehicleLoadError').hide();
    $('#vehicleExpirySummary').hide();
    // Destroy any existing DataTable before writing the loading row - a
    // colspan row inside an active DataTable breaks its internal cell map.
    if ($.fn.DataTable && $.fn.DataTable.isDataTable('#VehicleDetails')) {
        $('#VehicleDetails').DataTable().destroy();
    }
    $('#tbData').html('<tr style="text-align:center;"><td colspan="13"><i class="fa fa-spinner fa-spin"></i> Loading vehicles...</td></tr>');

    // Vehicles come from Vehicle_Crud (VehicleMaster); document status comes
    // from VehicleDocument_Crud (VehicleDocuments) - the single source of truth
    // for document expiry and uploaded files.
    $.when(
        $.ajax({ type: "GET", url: "/Transport/ListVehicleData", contentType: "application/json", datatype: "json" }),
        $.ajax({ type: "GET", url: "/Transport/ListAllVehicleDocuments", contentType: "application/json", datatype: "json" })
    ).then(function (vehiclesRes, docsRes) {
        var vehicles = [];
        var docs = [];
        try { vehicles = JSON.parse(vehiclesRes[0]); } catch (e) { }
        try { docs = JSON.parse(docsRes[0]); } catch (e) { }
        renderVehicleRows(vehicles, docs);
    }).fail(function () {
        $('#tbData').html('<tr style="text-align:center;"><td colspan="13">Failed to load vehicles from the database.</td></tr>');
        $('#vehicleLoadError').show();
        Pace.stop();
    });
}

function getTopbarSessionId() {
    // Self-contained cookie read: Common.js (global getCookie) is not loaded on
    // every Transport page, and the header's copy is function-scoped.
    var m = document.cookie.match('(^|;) ?SelectedSessionId=([^;]*)(;|$)');
    var v = m ? parseInt(m[2], 10) : NaN;
    return (!isNaN(v) && v > 0) ? v : 0;
}

function filterDocsBySession(docs) {
    var sessionId = getTopbarSessionId();
    if (!sessionId || !docs) return docs || [];
    return docs.filter(function (d) {
        return parseInt(d.AcademicSessionId, 10) === sessionId;
    });
}

function renderVehicleRows(vehicles, docs) {
    var tr = "";
    var upcomingCount = 0;
    var expiredCount = 0;

    // Only show documents belonging to the session selected in the topbar
    docs = filterDocsBySession(docs);

    var docByVehicle = {};
    for (var i = 0; i < docs.length; i++) {
        var key = docs[i].VehicleId;
        if (!docByVehicle[key]) docByVehicle[key] = [];
        docByVehicle[key].push(docs[i]);
    }

    if (vehicles.length > 0) {
        for (var i = 0; i < vehicles.length; i++) {
            var v = vehicles[i];
            var vDocs = docByVehicle[v.VehicleId] || [];
            var docBadges = "";
            var nextExpiry = null;
            for (var d = 0; d < vDocs.length; d++) {
                var badge = ExpiryBadge(vDocs[d].DaysToExpiry, vDocs[d].ExpiryDate);
                if (badge.status === 'upcoming') upcomingCount++;
                if (badge.status === 'expired') expiredCount++;
                if (vDocs[d].ExpiryDate) {
                    var exp = vDocs[d].ExpiryDate.substring(0, 10);
                    if (!nextExpiry || exp < nextExpiry) nextExpiry = exp;
                }
                docBadges += badge.html + " ";
            }
            var docCell = vDocs.length === 0
                ? '<span class="text-muted">-</span>'
                : docBadges + '<br/><small class="text-muted">' + vDocs.length + ' document(s)' + (nextExpiry ? ' - next expiry ' + nextExpiry : '') + '</small>';

            tr += "<tr>";
            tr += '<td>';
            tr += '<i class="fa fa-folder-open" onclick="OpenVehicleDocuments(\'' + v.VehicleId + '\', \'' + (v.BusName || '').replace(/'/g, '') + '\')" title="Documents" style="cursor:pointer;text-indent:1em;color:#0d6efd;"></i>';
            tr += '<i class="fa fa-pencil" onclick="getVehicleData(\'' + v.VehicleId + '\')" title="Edit" style="cursor:pointer;text-indent:1em;"></i>';
            tr += '<i class="fa fa-trash" onclick="DeleteVehicleData(\'' + v.VehicleId + '\')" title="Delete" style="cursor:pointer;"></i>';
            tr += '</td>';
            tr += "<td>" + (v.VehicleNo || "") + (parseInt(v.IsDraft, 10) === 1 ? ' <span class="badge bg-warning text-dark" title="' + (v.DraftReason ? String(v.DraftReason).replace(/"/g, '&quot;') : '') + '">DRAFT</span>' : '') + "</td>";
            tr += "<td>" + (v.BusName || "") + "</td>";
            tr += "<td>" + (v.VehicleModel || "") + "</td>";
            tr += "<td>" + (v.YearModel || "") + "</td>";
            tr += "<td>" + (v.RegistrationNo || "") + "</td>";
            tr += "<td>" + (v.SeatingCapacity || "") + "</td>";
            tr += "<td>" + (v.VehicleType || "") + "</td>";
            tr += "<td>" + (v.DriverName || "") + "</td>";
            tr += "<td>" + (v.DriverContact || "") + "</td>";
            tr += "<td>" + (v.HelperName || "") + "</td>";
            tr += "<td>" + (v.HelperContact || "") + "</td>";
            tr += "<td>" + docCell + "</td>";
            tr += "</tr>";
        }
    } else {
        tr = "<tr style='text-align:center;'><td colspan='13'>No vehicles found. Add a vehicle using the form above.</td></tr>";
    }

    $('#tbData').html(tr);
    if ($.fn.DataTable.isDataTable('#VehicleDetails')) {
        $('#VehicleDetails').DataTable().clear().destroy();
    }
    // Only initialise DataTables when there are real rows. The empty-state
    // row uses a single colspan cell which DataTables cannot map to the
    // 13 columns - initialising on it throws and trips the .fail() handler.
    if (vehicles.length > 0) {
        $('#VehicleDetails').DataTable();
    }

    if (upcomingCount > 0 || expiredCount > 0) {
        var parts = [];
        if (upcomingCount > 0) parts.push(upcomingCount + ' document(s) expiring within 30 days');
        if (expiredCount > 0) parts.push(expiredCount + ' document(s) already expired');
        $('#vehicleExpirySummaryText').text(parts.join(' and ') + '. Click the folder icon on a vehicle row to view or renew its documents.');
        $('#vehicleExpirySummary').show();
    }
    Pace.stop();
}

function ExpiryBadge(days, expiryDate) {
    if (!expiryDate) return { html: '<span class="text-muted">-</span>', status: 'none' };
    var d = (days === null || days === undefined || days === '') ? null : parseInt(days, 10);
    if (d === null || isNaN(d)) {
        var exp = new Date(expiryDate);
        var today = new Date(); today.setHours(0, 0, 0, 0);
        d = Math.round((exp - today) / 86400000);
    }
    if (d < 0) return { html: '<span class="badge bg-danger" title="Expired on ' + expiryDate + '">Expired ' + Math.abs(d) + 'd ago</span>', status: 'expired' };
    if (d <= 30) return { html: '<span class="badge bg-warning text-dark" title="Expires on ' + expiryDate + '">' + d + 'd left</span>', status: 'upcoming' };
    return { html: '<span class="badge bg-success" title="Expires on ' + expiryDate + '">Valid</span>', status: 'valid' };
}

function ExpiryCell(badge, expiryDate) {
    var date = expiryDate ? expiryDate.substring(0, 10) : '';
    return badge.html + (date ? '<br/><small class="text-muted">' + date + '</small>' : '');
}

function getVehicleData(id) {
    $.ajax({
        type: "GET",
        url: "/Transport/GetVehicleData",
        data: { id: id },
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data)[0];
            $('#VehicleId').val(data.VehicleId);
            $('#VehicleNo').val(data.VehicleNo);
            $('#BusName').val(data.BusName);
            $('#VehicleModel').val(data.VehicleModel);
            $('#YearModel').val(data.YearModel);
            $('#RegistrationNo').val(data.RegistrationNo);
            $('#SeatingCapacity').val(data.SeatingCapacity);
            $('#VehicleType').val(data.VehicleType);
            $('#DriverName').val(data.DriverName);
            $('#DriverLicence').val(data.DriverLicence);
            $('#DriverContact').val(data.DriverContact);
            $('#HelperName').val(data.HelperName);
            $('#HelperContact').val(data.HelperContact);

            // Vehicle_Crud returns the file columns as VehiclePhoto / DriverAadhar /
            // HelperAadhar (the 'Path' suffix form is tolerated too).
            setFileLink('VehiclePhoto', data.VehiclePhotoPath || data.VehiclePhoto);
            setFileLink('DriverAadhar', data.DriverAadharPath || data.DriverAadhar);
            setFileLink('DriverLicence', data.DriverLicenceDoc || '');
            setFileLink('HelperAadhar', data.HelperAadharPath || data.HelperAadhar);

            // Fill the Pollution / Fitness / Insurance sections from VehicleDocuments.
            loadVehicleDocumentsForForm(data.VehicleId);

            $('#btnSave').text("Update");
        },
        error: function (e) { console.log('fail'); }
    });
}

function loadVehicleDocumentsForForm(vehicleId) {
    $.ajax({
        type: "GET",
        url: "/Transport/ListVehicleDocuments",
        data: { vehicleId: vehicleId },
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var docs = JSON.parse(data);
            var byType = {};
            for (var i = 0; i < docs.length; i++) {
                var t = docs[i].DocumentType;
                if (!byType[t]) byType[t] = [];
                byType[t].push(docs[i]);
            }
            fillCertSection('Pollution', byType['Pollution Certificate']);
            fillCertSection('Fitness', byType['Fitness Certificate']);
            fillCertSection('Insurance', byType['Insurance Certificate']);
        },
        error: function (e) { }
    });
}

function fillCertSection(prefix, docs) {
    if (!docs || docs.length === 0) {
        $('#' + prefix + 'DocumentId').val(0);
        setFileLink(prefix + 'Certificate', '');
        $('#' + prefix + 'ExpiryDate').val('');
        return;
    }
    var d = docs[0];
    $('#' + prefix + 'DocumentId').val(d.VehicleDocumentId);
    setFileLink(prefix + 'Certificate', d.FilePath || '');
    $('#' + prefix + 'ExpiryDate').val(d.ExpiryDate ? d.ExpiryDate.substring(0, 10) : '');
}

function setFileLink(prefix, path) {
    $('#' + prefix + 'Path').val(path || '');
    if (path) {
        $('#' + prefix + 'Link').attr('href', path).show();
    } else {
        $('#' + prefix + 'Link').hide();
    }
}

function DeleteVehicleData(id) {
    $.ajax({
        type: "Get",
        url: "/Transport/DeleteVehicle",
        data: { id: id },
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            if (data > 0) {
                $('#showp').show();
                $('#ptag').html('Record removed. It is kept in the Deleted Records archive.');
            } else {
                $('#showp').show();
                $('#ptag').html('Error! The record has a reference');
            }
            setTimeout(function () { $('#showp').hide(); }, 2000);
            ListVehicleData();
        },
        error: function (e) { console.log('DeleteVehicleData'); }
    });
}

/* ===================== VEHICLE DOCUMENTS ===================== */

function OpenVehicleDocuments(vehicleId, vehicleNo) {
    $('#docVehicleId').val(vehicleId);
    $('#vehicleDocumentsModalTitle').text('Vehicle Documents - ' + (vehicleNo || ('Vehicle #' + vehicleId)));
    ResetVehicleDocumentForm();
    var modalEl = document.getElementById('vehicleDocumentsModal');
    if (typeof bootstrap !== 'undefined') {
        new bootstrap.Modal(modalEl).show();
    }
    ListVehicleDocuments();
}

function ListVehicleDocuments() {
    var vehicleId = $('#docVehicleId').val();
    if (!vehicleId || parseInt(vehicleId) <= 0) return;

    $('#docTbData').html('<tr style="text-align:center;"><td colspan="7"><i class="fa fa-spinner fa-spin"></i> Loading documents...</td></tr>');
    $.ajax({
        type: "GET",
        url: "/Transport/ListVehicleDocuments",
        data: { vehicleId: vehicleId },
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = filterDocsBySession(JSON.parse(data));
            var tr = "";
            if (data.length > 0) {
                for (var i = 0; i < data.length; i++) {
                    var d = data[i];
                    var badge = ExpiryBadge(d.DaysToExpiry, d.ExpiryDate);
                    tr += "<tr>";
                    tr += '<td><i class="fa fa-pencil" onclick="EditVehicleDocument(\'' + d.VehicleDocumentId + '\')" title="Edit / Replace" style="cursor:pointer;text-indent:1em;"></i><i class="fa fa-trash" onclick="DeleteVehicleDocument(\'' + d.VehicleDocumentId + '\')" title="Delete" style="cursor:pointer;"></i></td>';
                    tr += "<td>" + (d.DocumentType || "") + "</td>";
                    tr += "<td>" + (d.DocumentName || "") + "</td>";
                    tr += "<td>" + (d.IssueDate ? d.IssueDate.substring(0, 10) : "-") + "</td>";
                    tr += "<td>" + (d.ExpiryDate ? d.ExpiryDate.substring(0, 10) : "-") + "</td>";
                    tr += "<td>" + badge.html + "</td>";
                    tr += "<td>" + (d.FilePath ? '<a href="' + d.FilePath + '" target="_blank" title="View"><i class="fa fa-eye"></i></a> <a href="/Transport/DownloadVehicleDocument?id=' + d.VehicleDocumentId + '" title="Download"><i class="fa fa-download"></i></a>' : "-") + "</td>";
                    tr += "</tr>";
                }
            } else {
                tr = "<tr style='text-align:center;'><td colspan='7'>No documents uploaded for this vehicle.</td></tr>";
            }
            $('#docTbData').html(tr);
            if ($.fn.DataTable.isDataTable('#VehicleDocumentsTable')) {
                $('#VehicleDocumentsTable').DataTable().clear().destroy();
            }
            // Same colspan guard as the vehicle table: only initialise when
            // there are real document rows.
            if (data.length > 0) {
                $('#VehicleDocumentsTable').DataTable();
            }
            Pace.stop();
        },
        error: function (e) {
            $('#docTbData').html('<tr style="text-align:center;"><td colspan="7">Failed to load documents.</td></tr>');
            Pace.stop();
        }
    });
}

function SaveVehicleDocument() {
    var vehicleId = $('#docVehicleId').val();
    if (!vehicleId || parseInt(vehicleId) <= 0) { ShowDocError('Please select a vehicle first.'); return; }

    if (!$('#docDocumentType').val()) { ShowDocError('Please select a document type.'); return; }

    var fileInput = $('#docFile')[0];
    var docId = $('#docVehicleDocumentId').val();
    if (fileInput.files.length === 0 && (!docId || parseInt(docId) <= 0)) {
        ShowDocError('Please choose a file to upload.');
        return;
    }
    if (fileInput.files.length > 0) {
        var file = fileInput.files[0];
        var allowed = ['.png', '.jpg', '.jpeg', '.pdf'];
        var name = file.name || '';
        var ext = name.substring(name.lastIndexOf('.')).toLowerCase();
        if (allowed.indexOf(ext) < 0) { ShowDocError('Invalid file type. Only PNG, JPG, JPEG, and PDF files are allowed.'); return; }
        if (file.size > 3 * 1024 * 1024) { ShowDocError('File size must be 3 MB or less. Please select a smaller file.'); return; }
    }
    var issue = $('#docIssueDate').val();
    var expiry = $('#docExpiryDate').val();
    if (issue && expiry && expiry < issue) { ShowDocError('Expiry date cannot be before the issue date.'); return; }

    var fd = new FormData(document.getElementById('vehicleDocumentForm'));
    $.ajax({
        type: "POST",
        url: "/Transport/SaveVehicleDocument",
        data: fd,
        processData: false,
        contentType: false,
        datatype: "json",
        success: function (res) {
            if (res && res.success) {
                ShowDocError(res.message, true);
                ResetVehicleDocumentForm();
                ListVehicleDocuments();
            } else {
                ShowDocError((res && res.message) ? res.message : 'Unable to save the document. Please try again.');
            }
        },
        error: function (e) { ShowDocError('Unable to save the document. Please try again.'); }
    });
}

function EditVehicleDocument(id) {
    $.ajax({
        type: "GET",
        url: "/Transport/GetVehicleDocument",
        data: { id: id },
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var d = JSON.parse(data)[0];
            if (!d) return;
            $('#docVehicleDocumentId').val(d.VehicleDocumentId);
            $('#docVehicleId').val(d.VehicleId);
            $('#docDocumentType').val(d.DocumentType);
            $('#docDocumentName').val(d.DocumentName || '');
            $('#docFilePath').val(d.FilePath || '');
            $('#docIssueDate').val(d.IssueDate ? d.IssueDate.substring(0, 10) : '');
            $('#docExpiryDate').val(d.ExpiryDate ? d.ExpiryDate.substring(0, 10) : '');
            $('#docFile').val('');
        },
        error: function (e) { ShowDocError('Unable to load the document.'); }
    });
}

function DeleteVehicleDocument(id) {
    if (!confirm('Delete this document? The uploaded file will also be removed.')) return;
    $.ajax({
        type: "POST",
        url: "/Transport/DeleteVehicleDocument",
        data: { id: id },
        contentType: "application/json",
        datatype: "json",
        success: function (res) {
            if (res && res.success) {
                ShowDocError(res.message, true);
                ResetVehicleDocumentForm();
            } else {
                ShowDocError((res && res.message) ? res.message : 'Unable to delete the document.');
            }
            ListVehicleDocuments();
        },
        error: function (e) { ShowDocError('Unable to delete the document.'); }
    });
}

function ResetVehicleDocumentForm() {
    $('#docVehicleDocumentId').val(0);
    $('#docDocumentType').val('');
    $('#docDocumentName').val('');
    $('#docFilePath').val('');
    $('#docIssueDate').val('');
    $('#docExpiryDate').val('');
    $('#docFile').val('');
}

function ShowDocError(msg, isSuccess) {
    var $alert = $('#docErrorAlert');
    if (isSuccess) {
        $alert.removeClass('alert-danger').addClass('alert-success');
    } else {
        $alert.removeClass('alert-success').addClass('alert-danger');
    }
    $('#docErrorText').text(msg);
    $alert.show();
    setTimeout(function () { $alert.fadeOut('fast'); }, 5000);
}

/* ===================== PICKUP POINT ===================== */

function LoadRouteDropdownForPickup() {
    $.ajax({
        type: "GET",
        url: "/Transport/ListRouteData",
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);
            var options = '<option value="-1">Please Select a Route</option>';
            for (var i = 0; i < data.length; i++) {
                options += '<option value="' + data[i].RouteId + '">' + data[i].RouteName + '</option>';
            }
            $('#RouteId').html(options);
        },
        error: function (e) {
            console.log('LoadRouteDropdownForPickup fail');
        }
    });
}

function LoadVehicleDropdownForPickup() {
    $.ajax({
        type: "GET",
        url: "/Transport/ListVehicleData",
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);
            var options = '<option value="-1">Please Select a Vehicle</option>';
            for (var i = 0; i < data.length; i++) {
                options += '<option value="' + data[i].VehicleId + '">' + data[i].VehicleNo + ' - ' + (data[i].BusName || data[i].VehicleName) + '</option>';
            }
            $('#VehicleId').html(options);
        },
        error: function (e) {
            console.log('LoadVehicleDropdownForPickup fail');
        }
    });
}

function ListPickupPointData() {
    $.ajax({
        type: "GET",
        url: "/Transport/ListPickupPointData",
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);

            // destroy an existing DataTable so re-rendering never throws
            if ($.fn.DataTable.isDataTable('#PickupPointDetails')) {
                $('#PickupPointDetails').DataTable().destroy();
            }

            var tr = "";
            if (data.length > 0) {
                for (var i = 0; i < data.length; i++) {
                    tr = tr + "<tr>";
                    tr = tr + '<td><i class="fa fa-pencil" onclick="getPickupPointData(\'' + data[i].PickupPointId + '\')" aria-hidden="true" title="Edit"   style="cursor: pointer;text-indent: 1em; "></i><i class="fa fa-trash" onclick="DeletePickupPointData(\'' + data[i].PickupPointId + '\')" aria-hidden="true" title="Delete"   style="cursor: pointer;"></i></td>';
                    tr = tr + "<td>" + data[i].RouteName + "</td>";
                    tr = tr + "<td>" + data[i].PickupPointName + "</td>";
                    tr = tr + "<td>" + (data[i].Address || '') + "</td>";
                    tr = tr + "<td>" + data[i].VehicleName + "</td>";
                    tr = tr + "<td>" + data[i].Distance + "</td>";
                    tr = tr + "<td>" + data[i].PickupTime + "</td>";
                    tr = tr + "<td>" + (data[i].DropTime || '') + "</td>";
                    tr = tr + "<td>" + data[i].TransportFees + "</td>";
                    tr = tr + "</tr>";
                }
            }
            else {
                tr = tr + "<tr style='text-align: center;'><td colspan='9'>No data found</td></tr>";
            }
            $('#tbData').html(tr);
            if (data.length > 0) {
                $('#PickupPointDetails').DataTable();
            }
            Pace.stop();
        },
        error: function (e) {
            console.log(' fail');
        }
    });
}

function getPickupPointData(id) {
    $.ajax({
        type: "GET",
        url: "/Transport/GetPickupPointData",
        data: { id: id },
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);
            $('#PickupPointId').val(data[0].PickupPointId);
            $('#RouteId').val(data[0].RouteId);
            $('#PickupPointName').val(data[0].PickupPointName);
            $('#Address').val(data[0].Address || '');
            $('#Latitude').val(data[0].Latitude);
            $('#Longitude').val(data[0].Longitude);
            $('#VehicleId').val(data[0].VehicleId);
            $('#Distance').val(data[0].Distance);
            $('#TransportFees').val(data[0].TransportFees);
            $('#PickupTime').val(data[0].PickupTime);
            $('#DropTime').val(data[0].DropTime || '');
            $('#btnSave').text("Update");
            LoadPickupPointFees(data[0].PickupPointId);
        },
        error: function (e) {
            console.log(' fail');
        }
    });
}

// Load the saved month-wise fees for a pickup point (edit mode): checks the
// months that have fees and fills their fee inputs.
function LoadPickupPointFees(id) {
    $.ajax({
        type: "GET",
        url: "/Transport/GetPickupPointFees",
        data: { id: id },
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var data = JSON.parse(data);
            $('input[name="FeeMonths"]').prop('checked', false);
            for (var i = 0; i < data.length; i++) {
                $('#chkMonth_' + data[i].FeeMonth).prop('checked', true);
            }
        },
        error: function (e) {
            console.log('LoadPickupPointFees fail');
        }
    });
}

function DeletePickupPointData(id) {
    // Ask for confirmation before deleting (same popup as Route Master).
    // SweetAlert2 is used when it is loaded, otherwise fall back to the
    // browser confirm so the record is never deleted without asking.
    if (typeof swal !== 'function') {
        if (!confirm('Are you sure you want to delete this pickup point?')) return;
        doDeletePickupPointData(id);
        return;
    }
    swal({
        title: 'Are you sure?',
        text: 'This pickup point will be removed from the active list and kept in the Deleted Records archive. Do you want to continue?',
        icon: 'warning',
        buttons: {
            cancel: { text: 'No, keep it', value: null, visible: true, className: 'btn btn-default', closeModal: true },
            confirm: { text: 'Yes, delete it', value: true, visible: true, className: 'btn btn-danger', closeModal: true }
        }
    }).then(function (confirmed) {
        if (!confirmed) return;
        doDeletePickupPointData(id);
    }).catch(function () { /* popup dismissed — do nothing */ });
}

function doDeletePickupPointData(id) {
    $.ajax({
        type: "Get",
        url: "/Transport/DeletePickupPoint",
        data: { id: id },
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            if (data > 0) {
                $('#showp').show();
                $('#ptag').html('Record removed. It is kept in the Deleted Records archive.');
                setTimeout(function () { $('#showp').hide(); }, 3000);
            }
            else {
                $('#showp').show();
                $('#ptag').html('Error!The record has a reference');
                setTimeout(function () { $('#showp').hide(); }, 2000);
            }
            ListPickupPointData();
        },
        error: function (e) {
            console.log('DeletePickupPointData fail');
        }
    });
}

// Vehicle file upload validation: max 3MB, only PNG/JPG/JPEG/PDF
var _vehicleAllowedExts = ['.png', '.jpg', '.jpeg', '.pdf'];
var _vehicleMaxSize = 3 * 1024 * 1024; // 3 MB

function validateVehicleFileInput(inputEl, label) {
    if (!inputEl || !inputEl.files || inputEl.files.length === 0) return true;
    var file = inputEl.files[0];
    var ext = '.' + file.name.split('.').pop().toLowerCase();
    if (_vehicleAllowedExts.indexOf(ext) === -1) {
        swal('Invalid File Type', label + ': Only PNG, JPG, JPEG, and PDF files are allowed.', 'error');
        inputEl.value = '';
        return false;
    }
    if (file.size > _vehicleMaxSize) {
        swal('File Too Large', label + ': File size must be 3 MB or less. Please select a smaller file.', 'error');
        inputEl.value = '';
        return false;
    }
    return true;
}

// Bind validation on change for all vehicle file inputs
$(document).on('change', '#VehiclePhotoFile', function () {
    validateVehicleFileInput(this, 'Vehicle Photo');
});
$(document).on('change', '#DriverAadharFile', function () {
    validateVehicleFileInput(this, 'Driver Aadhar Card');
});
$(document).on('change', '#DriverLicenceFile', function () {
    validateVehicleFileInput(this, 'Driver Licence');
});
$(document).on('change', '#HelperAadharFile', function () {
    validateVehicleFileInput(this, 'Helper Aadhar Card');
});
$(document).on('change', '#PollutionCertificateFile', function () {
    validateVehicleFileInput(this, 'Pollution Certificate');
});
$(document).on('change', '#FitnessCertificateFile', function () {
    validateVehicleFileInput(this, 'Fitness Certificate');
});
$(document).on('change', '#InsuranceCertificateFile', function () {
    validateVehicleFileInput(this, 'Insurance Certificate');
});

// Vehicle form submit validation: browser's native `required` bubble is easy to
// miss (form has novalidate), so show a clear banner listing the missing fields.
$(function () {
    $('#VehicleForm').on('submit', function (e) {
        var missing = [];
        var requiredFields = [
            { id: 'VehicleNo', label: 'Vehicle No' },
            { id: 'BusName', label: 'Bus Name' },
            { id: 'SeatingCapacity', label: 'Seating Capacity' },
            { id: 'VehicleType', label: 'Vehicle Type' },
            { id: 'DriverName', label: 'Driver Name' },
            { id: 'DriverContact', label: 'Driver Contact' },
            { id: 'HelperName', label: 'Helper Name' },
            { id: 'HelperContact', label: 'Helper Contact' }
        ];
        for (var i = 0; i < requiredFields.length; i++) {
            var el = document.getElementById(requiredFields[i].id);
            if (!el || !el.value || String(el.value).trim() === '') {
                missing.push(requiredFields[i].label);
            }
        }
        if (missing.length > 0) {
            e.preventDefault();
            $('#showp').show();
            $('#ptag').html('Please fill these required fields: ' + missing.join(', '));
            $('html, body').animate({ scrollTop: 0 }, 300);
            return false;
        }
    });
});

/* ===================== PER KM CHARGES ===================== */

// The school's active rate per km, cached so Pickup Point Master can price a
// stop as Distance (Km) x Rate per Km without another round trip.
var perKmRate = 0;

function ShowKmRateMessage(msg, isSuccess) {
    var $alert = $('#showp');
    if (!$alert.length) { return; }
    $alert.removeClass('alert-danger').addClass(isSuccess ? 'alert-success' : 'alert-danger');
    $('#ptag').html(msg);
    $alert.show();
    setTimeout(function () { $alert.hide(); }, 4000);
}

function FormatKmAmount(value) {
    var num = parseFloat(value);
    if (isNaN(num)) { return '0.00'; }
    return num.toFixed(2);
}

// Current setting of the school: rate, who entered / modified it and when.
function LoadPerKmRate() {
    $.ajax({
        type: "GET",
        url: "/Transport/GetPerKmRate",
        contentType: "application/json",
        datatype: "json",
        success: function (data) {
            var rows = JSON.parse(data);
            var row = (rows && rows.length > 0) ? rows[0] : null;

            if (row) {
                perKmRate = parseFloat(row.RatePerKm) || 0;
                $('#RatePerKm').val(perKmRate);
                $('#RatePerKmHint').text('Rate last saved on ' + (row.ModifiedDate || row.CreatedDate) + '.');
                $('#tbKmRate').html(
                    '<tr>' +
                        '<td>' + FormatKmAmount(row.RatePerKm) + '</td>' +
                        '<td>' + (row.EnteredBy || '-') + '</td>' +
                        '<td>' + (row.CreatedDate || '-') + '</td>' +
                        '<td>' + (row.ModifyBy || '-') + '</td>' +
                        '<td>' + (row.ModifiedDate || '-') + '</td>' +
                    '</tr>');
            } else {
                perKmRate = 0;
                $('#RatePerKmHint').text('No rate set for this school yet.');
                $('#tbKmRate').html('<tr><td colspan="5" style="text-align:center;">No rate set yet</td></tr>');
            }

            RenderKmPreview();
            ApplyPerKmRateToPickupForm();
        },
        error: function (e) {
            console.log('LoadPerKmRate fail');
        }
    });
}

// Admin saves the rate used by the whole school.
function SavePerKmRate() {
    var raw = $.trim($('#RatePerKm').val());
    if (raw === '' || isNaN(raw)) {
        ShowKmRateMessage('Please enter a rate per km.', false);
        $('#RatePerKm').focus();
        return;
    }

    var rate = parseFloat(raw);
    if (rate < 0) {
        ShowKmRateMessage('Rate per km cannot be negative.', false);
        return;
    }

    var $btn = $('#btnSaveKmRate');
    $btn.prop('disabled', true);

    $.ajax({
        type: "POST",
        url: "/Transport/SavePerKmRate",
        data: { ratePerKm: rate },
        datatype: "json",
        success: function (res) {
            $btn.prop('disabled', false);
            if (res && res.success) {
                perKmRate = rate;
                ShowKmRateMessage(res.message || 'Rate per km saved successfully.', true);
                LoadPerKmRate();
                // Refresh pickup point data to show updated transport fees
                ListPickupPointData();
            } else {
                ShowKmRateMessage((res && res.message) ? res.message : 'Unable to save the rate per km.', false);
            }
        },
        error: function () {
            $btn.prop('disabled', false);
            ShowKmRateMessage('Unable to save the rate per km. Please try again.', false);
        }
    });
}

// Small calculator on the Per Km Charges page: distance x rate.
function RenderKmPreview() {
    var distance = parseFloat($('#KmPreviewDistance').val());
    if (isNaN(distance) || distance <= 0 || perKmRate <= 0) {
        $('#KmPreviewFee').val('');
        return;
    }
    $('#KmPreviewFee').val(FormatKmAmount(distance * perKmRate));
}

/* ---- Pickup Point Master uses the same rate ---- */

// Show the school rate next to the fees field so the admin knows how the fee
// was calculated.
function ApplyPerKmRateToPickupForm() {
    var $hint = $('#perKmRateHint');
    if (!$hint.length) { return; }

    if (perKmRate > 0) {
        $hint.text('Calculated as Distance (Km) × ₹' + FormatKmAmount(perKmRate) + ' per km. You can still override the fee.');
    } else {
        $hint.text('No per km rate is set. Set it in Transport → Per Km Charges to calculate the fee automatically.');
    }
}

// Distance changed: Transport Fees = Distance x Rate per Km.
function RecalculateTransportFee() {
    var distance = parseFloat($('#Distance').val());
    if (isNaN(distance) || distance <= 0 || perKmRate <= 0) { return; }
    $('#TransportFees').val(FormatKmAmount(distance * perKmRate));
}

// Pickup Point Master loads the rate once, then keeps the form in sync.
function LoadPickupPointPerKmRate() {
    if (!$('#TransportFees').length) { return; }
    LoadPerKmRate();
}
