


$(document).ready(function () {
   // alert("Naveen Pagal hai")
    ApplicationAttachments();
});

// region Attachement edit
function ApplicationAttachments() {
    var appCode = $('#ApplicationCode').val();

    $.ajax({
        url: '../../Common/GetAllFormAttachments',
        dataType: "json",
        type: "POST",
        data: { "AppCode": appCode },
        contentType: 'application/x-www-form-urlencoded; charset=UTF-8',
        async: true,
        success: function (response) {
            var result = response
            //alert(response);
            //console.table(result);
            $('#AttachmentsFieldsTBody').empty();
            if (result != null) {
                // $.each(result, function (i, appType)
                let index = 1;
                for (const appType of result) {
                    let mField = '';
                    if (appType.requiredFeild === 'Y') {
                        mField = "*";
                    }
                    $('#AttachmentsFieldsTBody').append('<tr><td>' + index + '.)</td><td><label for="' + appType.attachmentShortName + '" class="form-label">' + appType.attachmentName + '<span class="text-danger" id="spanDanger">' + mField + '</span></label></td><td><span class="bg-info text-white span-btn" data-bs-toggle="tooltip" title="' + appType.attachmentInfo + '" id="G Hello" onmouseenter="myTooltip(title);">!</span></td><td class="d-none">' + appType.requiredFeild + '</td><td><textarea  value="" id="Remark' + appType.attachmentShortName + '" name="Remark' + appType.attachmentShortName + '"></textarea></td><td><input class="form-control" type="file" id="' + appType.attachmentShortName + '" name="' + appType.attachmentShortName + '"><input type="hidden" value="" id="oldPath' + appType.attachmentShortName + '" name="oldPath' + appType.attachmentShortName + '"><div class="text-end"><button type="button" id="btnUpload' + appType.attachmentShortName + '" onclick="btnUploadAffidavitFun(`btnUpload' + appType.attachmentShortName + '`)" class="btn btn-success btn-sm">Upload</button></div><p></p></td><td><div class="divImgas" id="ImageSourceWaterAvailability"></div></td></tr>');

                    index++;
                }
                ApplicationAttachmentsByAppCode();
            }

        },
        error: function (errormessage) {
            result = errormessage;
        }
    });
}
    //endregion