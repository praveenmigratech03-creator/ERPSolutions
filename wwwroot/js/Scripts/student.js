


$(document).ready(function () {
    loadHomework();
    loadNoticeData();
    loadExams();
    $(document).on("click", ".homework-item", function () {
        let homeworkID = $(this).data("id");
        LoadHomeworkDetails(homeworkID);
    });
    $(document).on("click", ".notice-item", function () {
        let noticeID = $(this).data("id");
        LoadNoticeDetails(noticeID);
    });

    $("#submitHomework").click(function () {

        let homeworkID = $(this).data("id");
        let text = $("#studentText").val();
        let files = $("#studentFiles")[0].files;

        if (!text && files.length === 0) {
            alert("Please enter description or upload file.");
            return;
        }

        let formData = new FormData();
        formData.append("homeworkID", homeworkID);
        formData.append("description", text);

        for (let i = 0; i < files.length; i++) {
            formData.append("files", files[i]);
        }
        SubmitHomework(formData);

    });

});

function LoadHomeworkDetails(homeworkID) {
    $.ajax({
        url: '/StudentDashboard/LoadHomeworkDetails',
        type: 'GET',
        data: { homeworkID: homeworkID },
        success: function (response) {

            if (!response || response.length === 0) {
                alert("Homework details not found.");
                return;
            }

            let homeworkArray = response.data;

            let hw = homeworkArray[0];
            if (hw.is_submission_required) {
                $("#submissionSection").show();
                $("#submitHomework").prop("disabled", false);
            } else {
                $("#submissionSection").hide();
                $("#submitHomework").prop("disabled", true);
            }
            let fileSection = hw.fileLink
                ? `<p>
                         <a href="${hw.fileLink}" 
                            download 
                            class="btn btn-success btn-sm">
                            Download File
                         </a>
                       </p>`
                : `<p class="text-muted">No file attached</p>`;

            $("#modalContent").html(`
                    <h4>${hw.title}</h4>
                    <p>${hw.description}</p>
                    <p><strong>Submit Date:</strong> ${hw.activeTo}</p>
                    ${fileSection}
                `);

            // Store homeworkID in hidden field
            $("#submitHomework").data("id", homeworkID);

            let modal = new bootstrap.Modal(
                document.getElementById('homeworkModal')
            );
            modal.show();
            loadHomework();
        },
        error: function () {
            alert("Error loading homework details.");
        }
    });

}
function LoadNoticeDetails(noticeID) {
    $.ajax({
        url: '/StudentDashboard/LoadNoticeDetails',
        type: 'GET',
        data: { noticeID: noticeID },
        success: function (response) {

            if (!response || response.length === 0) {
                alert("Notice details not found.");
                return;
            }

            let noticeArray = response.data;

            let hw = noticeArray[0];

            let fileSection = hw.fileLink
                ? `<p>
                         <a href="${hw.fileLink}" 
                            download 
                            class="btn btn-success btn-sm">
                            Download File
                         </a>
                       </p>`
                : `<p class="text-muted">No file attached</p>`;

            $("#noticeModalContent").html(`
                    <h4>${hw.title}</h4>
                    <p>${hw.description}</p>
                    <p><strong>Submit Date:</strong> ${hw.activeTo}</p>
                    ${fileSection}
                `);


            let modal = new bootstrap.Modal(
                document.getElementById('noticeModal')
            );
            modal.show();
            loadNoticeData();
        },
        error: function () {
            alert("Error loading notice details.");
        }
    });

}

function loadHomework() {

    $.ajax({
        url: '/StudentDashboard/LoadHomework',
        type: 'GET',
        dataType: 'json',
        success: function (response) {

            let $homeworkList = $("#homeworkList");
            $homeworkList.empty();

            let homeworkArray = response.data;

            if (!homeworkArray || homeworkArray.length === 0) {
                $homeworkList.append("<p>No homework found.</p>");
                return;
            }

            $.each(homeworkArray, function (index, hw) {
                let badgeHtml = "";
                let readBadge = "";

                if (hw.readlog == 0) {
                    readBadge = `<span class="badge bg-primary me-2">New</span>`;
                } else {
                    readBadge = `<span class="badge bg-secondary me-2">Read</span>`;
                }

                if (hw.is_submission_required) {
                    badgeHtml = hw.isSubmitted
                        ? `<span class="badge bg-success float-end">Submitted</span>`
                        : `<span class="badge bg-danger float-end">Pending</span>`;
                }


                let $item = $(`
                        <div class="homework-item" data-id="${hw.id}">
                         ${readBadge}
                            <strong>${hw.title}</strong><br>
                            <small>${hw.activeTo}</small>
                                    ${badgeHtml}
                        </div>
                    `);

                $homeworkList.append($item);
            });

        },
        error: function () {
            alert("Error loading homework list.");
        }
    });
}
function loadNoticeData() {

    $.ajax({
        url: '/StudentDashboard/LoadNoticeData',
        type: 'GET',
        dataType: 'json',
        success: function (response) {

            let $NoticeList = $("#NoticeList");
            $NoticeList.empty();

            let noticeArray = response.data;

            if (!noticeArray || noticeArray.length === 0) {
                $NoticeList.append("<p>No Notice found.</p>");
                return;
            }

            $.each(noticeArray, function (index, hw) {
                let badgeHtml = "";
                let readBadge = "";

                if (hw.readlog == 0) {
                    readBadge = `<span class="badge bg-primary me-2">New</span>`;
                } else {
                    readBadge = `<span class="badge bg-secondary me-2">Read</span>`;
                }

                let $item = $(`
                        <div class="notice-item" data-id="${hw.id}">
                         ${readBadge}
                            <strong>${hw.title}</strong><br>
                            <small>${hw.activeTo}</small>
                        </div>
                    `);

                $NoticeList.append($item);
            });

        },
        error: function () {
            alert("Error loading Notice list.");
        }
    });
}

function loadExams() {
    $.ajax({
        url: '/StudentDashboard/LoadExams',
        type: 'GET',
        dataType: 'json',
        success: function (response) {
            $('#upcomingExams').empty();
            $('#completedExams').empty();

            if (!response.data || response.data.length === 0) {
                $('#upcomingExams').append('<p>No exams scheduled.</p>');
                $('#completedExams').append('<p>No completed exams.</p>');
                return;
            }

            let today = new Date();
            today.setHours(0, 0, 0, 0);
            response.data.forEach(function (exam) {
                let examFrom = new Date(exam.activeFrom);
                let examTo = new Date(exam.activeTo);
                let today = new Date();

                let completedSubjects = exam.subjects.filter(s => new Date(s.date) < today);
                let upcomingSubjects = exam.subjects.filter(s => new Date(s.date) >= today);

                if (completedSubjects.length > 0) {
                    let completedHtml = `
                           <div class="exam-card completed">
                               <h6>${exam.examName}</h6>
                               <ul class="subject-list">  ${completedSubjects.map(s => `<li>${s.name} (${s.date})</li>`).join('')}  </ul>
                               <p class="exam-date">From: ${exam.activeFrom} To: ${exam.activeTo}</p>
                           </div> `;
                    $('#completedExams').append(completedHtml);
                }

                if (upcomingSubjects.length > 0) {
                    let upcomingHtml = `
                             <div class="exam-card">
                                 <h6>${exam.examName}</h6>
                                 <ul class="subject-list">
                                  ${upcomingSubjects.map(s => {

                        let d = new Date(s.date);
                        d.setHours(0, 0, 0, 0);

                        let today = new Date();
                        today.setHours(0, 0, 0, 0);

                        let badge = (d.getTime() === today.getTime()) ? `<span class="today-badge">Today</span>` : "";

                        return `<li>${s.name} (${s.date}) ${badge}</li>`;

                    }).join('')}
                                 </ul>
                                 <p class="exam-date">From: ${exam.activeFrom} To: ${exam.activeTo}</p>
                             </div>`;
                    $('#upcomingExams').append(upcomingHtml);
                }
            });
        },
        error: function () {
            alert("Error loading exams.");
        }
    });
}
function SubmitHomework(formData) {
    $.ajax({
        url: '/StudentDashboard/SubmitHomework',
        type: 'POST',
        data: formData,
        contentType: false,
        processData: false,
        beforeSend: function () {
            $("#submitHomework").prop("disabled", true);
        },
        success: function (response) {
            $("#submitHomework").prop("disabled", false);
            alert("Homework submitted successfully!");

            $("#studentText").val("");
            $("#studentFiles").val("");

            let modalElement = document.getElementById('homeworkModal');
            let modal = bootstrap.Modal.getInstance(modalElement);
            modal.hide();

            loadHomework();
        },
        error: function () {
            $("#submitHomework").prop("disabled", false);
            alert("Error submitting homework.");
        }
    });

}
$('#mainCall').on('click', function () {

    $('#FeesDiv').hide(200);
    $('#MainDiv').show(200);
});

$('#FeesDivCall').on('click', function () {

    $('#FeesDiv').show(200);
    $('#MainDiv').hide(200);
    getFeesDetails();
});
function getFeesDetails() {

    $.ajax({
        url: '/StudentDashboard/getFeesDetails',
        type: 'GET',
        dataType: 'json',
        success: function (response) {

            let feeArray = response.data || response;
            let $container = $("#FeeListDiv");
            $container.empty();

            if (!feeArray || feeArray.length === 0) {
                $container.append("<p>No fees found.</p>");
                return;
            }

            // Build table with Select All checkbox
            let $table = $(`
                <table class="table table-striped table-sm" id="feesTable">
                    <thead>
                        <tr>
                            <th style="width:40px;">
                                <input type="checkbox" id="selectAllFees" aria-label="Select all fees" />
                            </th>
                            <th>Invoice ID</th>
                            <th>Installment Date</th>
                            <th class="text-end">Amount</th>
                        </tr>
                    </thead>
                    <tbody></tbody>
                </table>
            `);

            let $tbody = $table.find("tbody");

            feeArray.forEach(function (fee) {
                // tolerant property lookup
                let invoiceId = fee.InvoiceID ?? fee.InvoiceId ?? fee.invoiceID ?? fee.Invoiceid ?? "";
                let rawDate = fee.installmentDate;
               

                let amountVal = fee.amount;
                let amountText = (typeof amountVal === "number") ? amountVal.toFixed(2) : amountVal;

                let $row = $(`
                    <tr>
                        <td>
                            <input type="checkbox" class="fee-checkbox" id="fee_${invoiceId}" name="selectedFees" value="${invoiceId}" />
                        </td>
                        <td>${invoiceId}</td>
                        <td>${rawDate}</td>
                        <td class="text-end">${amountText}</td>
                    </tr>
                `);

                $tbody.append($row);
            });

            $container.append($table);

            // Select All handler
            $(document).off("change", "#selectAllFees").on("change", "#selectAllFees", function () {
                $(".fee-checkbox").prop("checked", $(this).prop("checked"));
            });
        },
        error: function () {
            alert("Error loading fees.");
        }
    });
}


function StartPayment() {
    // Collect selected invoice IDs from checkboxes
    let selected = $(".fee-checkbox:checked").map(function () {
        return $(this).val();
    }).get();

    if (!selected || selected.length === 0) {
        alert("Please select at least one invoice to pay.");
        return;
    }

    // Build comma-separated InvoiceId string
    let invoiceIds = selected.join(",");

    // Redirect to controller action which accepts comma-separated InvoiceId
    // Controller: OnlinePaymentController.PayNow(string InvoiceId)
    window.location.href = '/OnlinePayment/PayNow?InvoiceId=' + encodeURIComponent(invoiceIds);
}




//$(document).ready(function () {

//    // ==============================
//    // Sample Homework Data
//    // ==============================
//    let homeworkData = [
//        { id: 1, title: "Math Assignment", description: "Complete chapter 5 exercises.", submittedDate: "10 Feb 2026", fileUrl: "https://example.com/sample.pdf" },
//        { id: 2, title: "Science Project", description: "Prepare a model of solar system.", submittedDate: "12 Feb 2026", fileUrl: "" },
//        { id: 3, title: "English Essay", description: "Write essay on Environment.", submittedDate: "15 Feb 2026", fileUrl: "https://example.com/sample.pdf" },
//        { id: 4, title: "History Assignment", description: "Chapter 2 questions.", submittedDate: "18 Feb 2026", fileUrl: "" },
//        { id: 5, title: "Art Project", description: "Draw a landscape painting.", submittedDate: "20 Feb 2026", fileUrl: "https://example.com/art.pdf" }
//    ];

//    // ==============================
//    // Cache Panels
//    // ==============================
//    let $calendarPanel = $(".panel:contains('Calendar')");
//    let $noticePanel = $(".panel:contains('Notice Board')");
//    let $homeworkPanel = $(".panel:contains('Homework')");
//    let $homeworkDetailsPanel = $(".panel:contains('Homework Details')");

//    // ==============================
//    // Render All Homework (Dashboard)
//    // ==============================
//    function renderHomework() {

//        let $homeworkList = $("#homeworkList");
//        $homeworkList.empty();

//        $.each(homeworkData, function (index, hw) {

//            let $item = $(`
//                <div class="homework-item">
//                    <strong>${hw.title}</strong><br>
//                    <small>${hw.submittedDate}</small>
//                </div>
//            `);

//            // Homework Click → Open Modal
//            $item.click(function () {

//                let fileSection = hw.fileUrl
//                    ? `<p>
//                         <a href="${hw.fileUrl}" download
//                            class="btn btn-sm btn-success">
//                            Download File
//                         </a>
//                       </p>`
//                    : `<p class="text-muted">No file available</p>`;

//                $("#modalContent").html(`
//                    <h4>${hw.title}</h4>
//                    <p>${hw.description}</p>
//                    <p><strong>Date:</strong> ${hw.submittedDate}</p>
//                    ${fileSection}
//                `);

//                let modal = new bootstrap.Modal(
//                    document.getElementById('homeworkModal')
//                );
//                modal.show();
//            });

//            $homeworkList.append($item);
//        });
//    }

//    // ==============================
//    // Default Dashboard Load
//    // ==============================
//    $calendarPanel.show();
//    $noticePanel.show();
//    $homeworkPanel.show();
//    $homeworkDetailsPanel.hide();

//    renderHomework();

//    // ==============================
//    // Dashboard Menu Click
//    // ==============================
//    $(".menu a:contains('Dashboard')").click(function (e) {
//        e.preventDefault();

//        $calendarPanel.show();
//        $noticePanel.show();
//        $homeworkPanel.show();
//        $homeworkDetailsPanel.hide();

//        $(".menu a").removeClass("active");
//        $(this).addClass("active");
//    });

//    // ==============================
//    // Submit Homework
//    // ==============================
//    $("#submitHomework").click(function () {

//        let text = $("#studentText").val();
//        let files = $("#studentFiles")[0].files;

//        if (!text && files.length === 0) {
//            alert("Please enter description or upload file.");
//            return;
//        }

//        // Here you can add AJAX call

//        alert("Homework submitted successfully!");

//        $("#studentText").val("");
//        $("#studentFiles").val("");

//        let modalElement = document.getElementById('homeworkModal');
//        let modal = bootstrap.Modal.getInstance(modalElement);
//        modal.hide();
//    });

//});
