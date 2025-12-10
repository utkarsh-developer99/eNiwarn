$(document).ready(function () {
    const $eacSelect = $("#EAC_TypeCode");
    const $fileInput = $("#MOMAttachments");
    const $errorMsg = $("#fileUploadError");

    // Toggle file input and required attribute based on dropdown
    $eacSelect.on("change", function () {
        const selectedValue = $(this).val();
        const selectedText = $(this).find("option:selected").text();
        const currentText = $("#CurrentEAC").val().trim(); // Get the current EAC type text
        const currentValue = $("#CurrentEACCode").val().trim(); // Get the current EAC type text
        $("#NewEACType").val(selectedText);

        if (selectedValue === currentValue) { // "Not Applicable"
            $('#eacTypeError').removeClass('d-none');
            $('#submitBtn').prop('disabled', true);
        } else {
            $('#eacTypeError').addClass('d-none');
            $('#submitBtn').prop('disabled', false);
        }
    });

    $("#eacForm").on("submit", function (e) {
        e.preventDefault();

        Swal.fire({
            title: 'Are you sure you want to modify the EAC?',
            text: 'Once submitted, the changes cannot be undone. Please ensure all details are correct.',
            icon: 'warning',
            showCancelButton: true,
            confirmButtonColor: '#DD6B55',
            confirmButtonText: 'Yes, I am sure!',
            cancelButtonText: 'No, cancel it!'
        }).then((result) => {
            if (result.isConfirmed) {
                // Optional: Keep Bootstrap modal open
                setTimeout(() => {
                    $('#myModal').modal('show');
                }, 300);

                $("#eacForm")[0].submit(); // Native form submission
            } else {
                // Cancel clicked — do nothing
                console.log("Submission cancelled by user.");
            }
        }).catch((error) => {
            console.error("SweetAlert2 error:", error);
        });
    });

    $("#eacModifyForm").on("submit", function (e) {
        e.preventDefault();

        Swal.fire({
            title: 'Are you sure you want to modify the EAC?',
            text: 'Once submitted, the changes cannot be undone. Please ensure all details are correct.',
            icon: 'warning',
            showCancelButton: true,
            confirmButtonColor: '#DD6B55',
            confirmButtonText: 'Yes, I am sure!',
            cancelButtonText: 'No, cancel it!'
        }).then((result) => {
            if (result.isConfirmed) {
                // Optional: Keep Bootstrap modal open
                setTimeout(() => {
                    $('#myModal').modal('show');
                }, 300);

                $("#eacModifyForm")[0].submit(); // Native form submission
            } else {
                // Cancel clicked — do nothing
                console.log("Submission cancelled by user.");
            }
        }).catch((error) => {
            console.error("SweetAlert2 error:", error);
        });
    });
});

function Process(ApplicationCode) {
    const myModal = new bootstrap.Modal(document.getElementById('myModal'));
    myModal.show();
    $("#ApplicationCode").val(ApplicationCode);
}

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
        window.open('/Admin/OrgDashboard/OpenViewFile?fileName=' + encodeURIComponent(filePath), '_blank');
    }
}

function openEncryptedFile(encryptedFilePath) {
    const url = "/Internal/EACModification/ViewFile?fileName=" + encodeURIComponent(encryptedFilePath);
    window.open(url, '_blank'); // Open in new tab
}




function CheckEAC_Count() {
    var meetingType = $("#Meeting_Mode").val();
    var onlineCount = parseInt($("#EAC_OnLine").val(), 10) || 0;
    var offlineCount = parseInt($("#EAC_OffLine").val(), 10) || 0;

    // Reset error message
    $("#meetingTypeError").addClass("d-none").text("");

    if (meetingType === "1") { // Online selected
        if (onlineCount > 0) {
            $("#meetingTypeError")
                .removeClass("d-none")
                .text("You cannot increase the count. Online EAC already exists.");
            $("#Meeting_Mode").val("0"); // Reset dropdown
            $('#submitBtn').prop('disabled', true);
        }
        else {
            $('#submitBtn').prop('disabled', false);
        }

    } else if (meetingType === "2") { // Offline selected
        if (offlineCount > 0) {
            $("#meetingTypeError")
                .removeClass("d-none")
                .text("You cannot increase the count. Offline EAC already exists.");
            $("#Meeting_Mode").val("0"); // Reset dropdown
            $('#submitBtn').prop('disabled', true);
        }
        else {
            $('#submitBtn').prop('disabled', false);
        }
    }
}




