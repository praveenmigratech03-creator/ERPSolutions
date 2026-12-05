// ============ FILE UPLOAD VALIDATION: max 3MB, only png/jpg/jpeg/pdf ============
var allowedFileExts = ['.png', '.jpg', '.jpeg', '.pdf'];
var allowedFileTypes = ['image/png', 'image/jpeg', 'application/pdf'];
var maxFileSizeMB = 3;

function validateAdmissionFiles() {
    var fileInputs = ['StudentPhoto', 'RTEIncomeCertificate', 'FatherPhoto', 'MotherPhoto',
        'DocAadharCard', 'DocParentsAadhar', 'DocPan', 'DocCC', 'DocTC', 'DocPrevResult'];
    for (var i = 0; i < fileInputs.length; i++) {
        var el = document.getElementById(fileInputs[i]);
        if (!el || !el.files || el.files.length === 0) continue;
        var file = el.files[0];
        var ext = '.' + file.name.split('.').pop().toLowerCase();
        if (allowedFileExts.indexOf(ext) === -1) {
            swal('Invalid File', 'Only PNG, JPG, JPEG and PDF files are allowed.\n\nFile: ' + file.name, 'error');
            el.value = '';
            return false;
        }
        if (file.size > maxFileSizeMB * 1024 * 1024) {
            swal('File Too Large', 'File size must be less than ' + maxFileSizeMB + 'MB.\n\nFile: ' + file.name + ' (' + (file.size / 1024 / 1024).toFixed(2) + ' MB)', 'error');
            el.value = '';
            return false;
        }
    }
    return true;
}

// Bind validation to all file inputs on change (except Excel/CSV import)
$(document).on('change', 'input[type=file]', function () {
    var el = this;
    // Skip validation for Excel/CSV import file inputs
    if (el.id === 'excelFileInput') return;
    if (!el.files || el.files.length === 0) return;
    var file = el.files[0];
    var ext = '.' + file.name.split('.').pop().toLowerCase();
    if (allowedFileExts.indexOf(ext) === -1) {
        swal('Invalid File', 'Only PNG, JPG, JPEG and PDF files are allowed.\n\nFile: ' + file.name, 'error');
        el.value = '';
        return;
    }
    if (file.size > maxFileSizeMB * 1024 * 1024) {
        swal('File Too Large', 'File size must be less than ' + maxFileSizeMB + 'MB.\n\nFile: ' + file.name + ' (' + (file.size / 1024 / 1024).toFixed(2) + ' MB)', 'error');
        el.value = '';
        return;
    }
});
