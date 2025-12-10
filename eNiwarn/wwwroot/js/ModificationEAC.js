//const pathParts = window.location.pathname.split('/');
//const basePath = pathParts[1] ? `/${pathParts[1]}` : '';

$("#RR_EAC_MoM_FilePath:file").change(function () {
    let originalFileURL = "";
    let originalFile = this.files[0];
    let reader = new FileReader();
    reader.readAsDataURL(originalFile);
    reader.onload = () => {
        let json = JSON.stringify({ dataURL: reader.result });
        // View the file
        let fileURL = JSON.parse(json).dataURL;
        originalFileURL = URL.createObjectURL(originalFile);
    };
    let files = $('#RR_EAC_MoM_FilePath').prop('files');
    let FileNameCheck = '';

    var attachment = new FormData();
    for (var i = 0; i < files.length; i++) {
        attachment.append("FileName", files[i]);
        FileNameCheck = files[i];
    }
    if (FileNameCheck != '') {
        $.ajax({
            url: "../../EACNEW/CheckedPDF",
            type: "POST",
            data: attachment,
            processData: false,
            contentType: false,
            success: function (response) {
                if (response.result == 'true') {
                    // Set PdfFilePath
                    $("#hdnPdfFilePathBeforeSubmit").val(originalFileURL);
                    $("#hrfBeforeSubmit").removeClass("d-none");
                    $("#FileNameCheckFileIsPdf").removeClass("d-none");
                    $('#FileNameCheckFileIsPdf').html(response.mesg).css({ "color": "green", "margin-bottom": "0px", "font-size": "14px" });
                }
                else {
                    $('#FileNameCheckFileIsPdf').html(response.mesg).css({ "color": "red", "margin-bottom": "0px", "font-size": "14px" });
                }
            },
            error: function (xhr, status, error) {
                $('#FileNameCheckFileIsPdf').html("Something went wrong" + status).css({ "color": "red", "margin-bottom": "0px", "font-size": "14px" });
            }
        });
    }
    else {
        $('#FileNameCheckFileIsPdf').html("Please attached pdf only").css({ "color": "red", "margin-bottom": "0px", "font-size": "14px" });
    }
});

function handleFileUpload(fileId, iconId, messageId, hiddenFieldId) {
    const fileInput = document.getElementById(fileId);
    const file = fileInput.files[0];
    const successMessage = document.getElementById(messageId);
    const pdfIcon = document.getElementById(iconId);
    const hiddenFilePath = document.getElementById(hiddenFieldId);

    // Clear previous blob URL if any
    if (hiddenFilePath.dataset.blobUrl) {
        URL.revokeObjectURL(hiddenFilePath.dataset.blobUrl);
        hiddenFilePath.removeAttribute('data-blob-url');
    }

    if (file) {
        if (file.type === 'application/pdf') {
            const blobUrl = URL.createObjectURL(file);

            // Update UI
            pdfIcon.classList.remove('d-none');
            pdfIcon.setAttribute('href', blobUrl);
            pdfIcon.setAttribute('target', '_blank');

            // Set success message
            successMessage.classList.remove('d-none');
            successMessage.innerText = "PDF file uploaded successfully";
            successMessage.style.color = "green";
            successMessage.style.marginBottom = "0px";
            successMessage.style.fontSize = "14px";

            // Save blob URL in hidden field (if needed for other logic)
            hiddenFilePath.value = ""; // Reset stored server path
            hiddenFilePath.dataset.blobUrl = blobUrl; // Store blobUrl for cleanup

        } else {
            // Not a valid PDF
            alert('Please upload a valid PDF file.');
            pdfIcon.classList.add('d-none');
            successMessage.classList.add('d-none');
            hiddenFilePath.value = '';
        }
    }
}

// Function to open the PDF in a new tab
function OpenUrl(hiddenFilePathId) {
    const filePath = document.getElementById(hiddenFilePathId).value;
    if (filePath) {
        window.open('/Internal/EACNEW/OpenViewFile?fileName=' + encodeURIComponent(filePath), '_blank');
    }
}

