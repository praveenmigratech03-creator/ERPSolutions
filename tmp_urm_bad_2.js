
    $(document).ready(function() {
          if (typeof $.fn.select2 === 'undefined') {
            $.getScript('/plugins/select2/dist/js/select2.min.js', function () {
                $(".multiple-select2").select2({
                    placeholder: "Select a role id"
                });
            });
        } else {
            $(".multiple-select2").select2({
                placeholder: "Select a role id"
            });
        }
       LoadUsers();
       AllRoleListUser();
       loadUserRoleMaster();

       // Optional: Load roles on user selection (for update case)
    $("#UserDropdown").change(function () {
        let userId = $(this).val();
        if (userId !== "-1") {
            LoadUserRoles(userId); // Preselect roles for the selected user
        }
    });

    // $("#saveBtn").click(function () {
    //     SaveUserRoles();
    // });       $('#btnSave').on('click', function (e) {
        const userId = $("#UserDropdown").val();
    const roleIds = $("#ddlRoleID").val();
    const emailID = $("#txtEmailID").val();

    if (userId === "-1" || (!roleIds.length && !emailID)) {
        alert("Please select a user, and roles and/or a new email id.");
        e.preventDefault(); // ❌ prevent submit
            return;
    }

     

        // ✅ Set hidden field values
        $('#hdnRoleId').val(roleIds);
        $('#hdnUserID').val(userId);

        // ✅ Form will now submit normally
        // Do NOT call e.preventDefault() here
    });
       $(function() {
            setTimeout(function() {
                $('.TEXTMESAGE').fadeOut('fast');
            }, 2000); // <-- time in milliseconds

        });
    })
