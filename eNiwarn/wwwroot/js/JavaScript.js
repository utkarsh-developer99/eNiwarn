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

   



    $(document).off('click', '#tblGrievance .open-pdf').on('click', '#tblGrievance .open-pdf', function (e) {
        e.preventDefault();


        var url = '@Url.Action("ViewFile", "GrievanceResponse", new { area = "Internal" })';
        var encryptedPath = $(this).data('path');
        var fileName = $(this).data('filename');
        url += "?fileName=" + encodeURIComponent(encryptedPath) + "&externalFileName=" + encodeURIComponent(fileName);

        window.open(url, "_blank");

    });

}
function bindInboxEventsAdmin() {

 


    $(document).off('click', '#tblGrievance .open-pdfAdmin').on('click', '#tblGrievance .open-pdfAdmin', function (e) {
        e.preventDefault();
        var url = '@Url.Action("AdminViewFile", "GrievanceResponse", new { area = "Admin" })';
        var encryptedPath = $(this).data('path');
        var fileName = $(this).data('filename');
        url += "?fileName=" + encodeURIComponent(encryptedPath) + "&externalFileName=" + encodeURIComponent(fileName);
        alert(url)
        window.open(url, "_blank");

    });

}

$(document).ready(function () {
    InitializeDataTable();
    bindInboxEvents();
    bindInboxEventsAdmin();


});