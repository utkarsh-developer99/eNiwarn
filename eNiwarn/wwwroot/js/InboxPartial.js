function InitializeDataTable() {
    $('#tblGrievance').DataTable({
        paging: true,
        searching: true,
        ordering: true,
        pageLength: 10,
        lengthChange: true,
        info: true,
        destroy: true, // allows reinitialization
       
    });


}

function bindInboxEvents() {

    $(document).off('click', '.view-response').on('click', '.view-response', function () {
        var grievRefNumber = $(this).data('griev');
        var actionHistoryID = $(this).data('action');
        $('#responseModalBody').html('<div class="text-center">Loading...</div>');
        $('#responseModal').modal('show');
        $.get('/GrievanceResponse/ResponseDetails', { GrievRefNumber: grievRefNumber, ActionHistoryID: actionHistoryID }, function (data) {
            $('#responseModalBody').html(data);
        });
    });

    $(document).off('click', '.view-track').on('click', '.view-track', function () {
        var grievRefNumber = $(this).data('griev');
        $('#responseModalBody').html('<div class="text-center">Loading...</div>');
        $('#responseModal').modal('show');
        $.get('/GrievanceResponse/Track', { GrievRefNumber: grievRefNumber }, function (data) {
            $('#responseModalBody').html(data);
        });
    });

    $(document).off('click', '.view-history').on('click', '.view-history', function () {
        var grievRefNumber = $(this).data('griev');
        $('#responseModalBody').html('<div class="text-center">Loading...</div>');
        $('#responseModal').modal('show');
        $.get('/GrievanceResponse/MovementHistory', { GrievRefNumber: grievRefNumber }, function (data) {
            $('#responseModalBody').html(data);
        });
    });

    $(document).off('click', '.view-grievance').on('click', '.view-grievance', function () {

        var grievRefNumber = $(this).data('griev');
        $('#responseModalBody').html('<div class="text-center">Loading...</div>');
        $('#responseModal').modal('show');
        $.get('/GrievanceResponse/GrievanceDetails', { GrievRefNumber: grievRefNumber }, function (data) {
            $('#responseModalBody').html(data);
        });
    });

    $(document).off('click', '.view-info').on('click', '.view-info', function () {
        var remarks = $(this).data('remarks') || 'No remarks available';
        $('.remarks-text').text('');
        var $remarksContainer = $(this).closest('.d-flex').find('.remarks-text');
        $remarksContainer.text(remarks);
    });

    $("#btnExportExcel").off('click').on('click', function () {
        const urlParams = new URLSearchParams(window.location.search);
        const filterType = urlParams.get('FilterType');
        window.open('/Internal/GrievanceResponse/ExportToExcel?FilterType=' + filterType, '_blank');
    });

    $("#btnExportGrievance").off('click').on('click', function () {
        const status = this.getAttribute("data-status");
        window.open('/Internal/GrievanceResponse/ExportToGrievance?enumGrievanceStatus=' + status, '_blank');
    });
    $("#btnExportActionTaken").off('click').on('click', function () {
        window.open('/Internal/GrievanceResponse/ExportToActionTaken', '_blank');
    });



    $(document).off('click', '#tblGrievanceInternal .open-pdf').on('click', '#tblGrievanceInternal .open-pdf', function (e) {
        e.preventDefault();
        var baseUrl = $(this).data('url');
        var encryptedPath = $(this).data('path');
        var fileName = $(this).data('filename');
       
        var url = baseUrl + "?fileName=" + encodeURIComponent(encryptedPath) +
            "&externalFileName=" + encodeURIComponent(fileName);

        window.open(url, "_blank");  

       
    });

}
function bindInboxEventsAdmin() {

    $(document).off('click', '.view-response').on('click', '.view-response', function () {
        var grievRefNumber = $(this).data('griev');
        var actionHistoryID = $(this).data('action');
        $('#responseModalBody').html('<div class="text-center">Loading...</div>');
        $('#responseModal').modal('show');
        $.get('/GrievanceResponse/AdminResponseDetails', { GrievRefNumber: grievRefNumber, ActionHistoryID: actionHistoryID }, function (data) {
            $('#responseModalBody').html(data);
        });
    });

    $(document).off('click', '.view-track').on('click', '.view-track', function () {
        var grievRefNumber = $(this).data('griev');
        $('#responseModalBody').html('<div class="text-center">Loading...</div>');
        $('#responseModal').modal('show');
        $.get('/GrievanceResponse/AdminTrack', { GrievRefNumber: grievRefNumber }, function (data) {
            $('#responseModalBody').html(data);
        });
    });

    $(document).off('click', '.view-history').on('click', '.view-history', function () {
        var grievRefNumber = $(this).data('griev');
        $('#responseModalBody').html('<div class="text-center">Loading...</div>');
        $('#responseModal').modal('show');
        $.get('/GrievanceResponse/AdminMovementHistory', { GrievRefNumber: grievRefNumber }, function (data) {
            $('#responseModalBody').html(data);
        });
    });

    $(document).off('click', '.view-grievance').on('click', '.view-grievance', function () {

        var grievRefNumber = $(this).data('griev');
        $('#responseModalBody').html('<div class="text-center">Loading...</div>');
        $('#responseModal').modal('show');
        $.get('/GrievanceResponse/AdminGrievanceDetails', { GrievRefNumber: grievRefNumber }, function (data) {
            $('#responseModalBody').html(data);
        });
    });

    $(document).off('click', '.view-info').on('click', '.view-info', function () {
        var remarks = $(this).data('remarks') || 'No remarks available';
        $('.remarks-text').text('');
        var $remarksContainer = $(this).closest('.d-flex').find('.remarks-text');
        $remarksContainer.text(remarks);
    });

    $("#btnExportExcel").off('click').on('click', function () {
        const urlParams = new URLSearchParams(window.location.search);
        const filterType = urlParams.get('FilterType');
        window.open('/Admin/GrievanceResponse/AdminExportToExcel?FilterType=' + filterType, '_blank');
    });

    $("#btnExportGrievance").off('click').on('click', function () {
        const status = this.getAttribute("data-status");
        window.open('/Admin/GrievanceResponse/AdminExportToGrievance?enumGrievanceStatus=' + status, '_blank');
    });
    $("#btnExportActionTaken").off('click').on('click', function () {
        window.open('/Admin/GrievanceResponse/AdminExportToActionTaken', '_blank');
    });



    $(document).off('click', '#tblGrievanceAdmin .open-pdfAdmin').on('click', '#tblGrievanceAdmin .open-pdfAdmin', function (e) {
        e.preventDefault();
        
        var baseUrl = $(this).data('url');
        var encryptedPath = $(this).data('path');
        var fileName = $(this).data('filename');

        var url = baseUrl + "?fileName=" + encodeURIComponent(encryptedPath) +
            "&externalFileName=" + encodeURIComponent(fileName);

        window.open(url, "_blank");  

    });

}

$(document).ready(function () {
    InitializeDataTable();
    bindInboxEvents();
    bindInboxEventsAdmin();

  
});