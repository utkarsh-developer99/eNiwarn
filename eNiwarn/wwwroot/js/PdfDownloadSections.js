$(document).ready(function () {
    $(".dlPdf").click(function () {
        let ts = $(this);
        let pdfContent = ts.parent().siblings(".PdfDivSection");

        // Ensure the element is in view before generating the PDF
        //$('html, body').animate({
        //    scrollTop: pdfContent.offset().top
        //}, 500, function () {
        //    downloadPdf(pdfContent); // Call the download function after scrolling completes
        //});
        if (pdfContent.length > 0) {
            downloadPdf(pdfContent);
        }
    });
});

function downloadPdf(element) {
    showLoader();

    // Ensure styles are applied correctly
    element.find("table").parent().css("padding", "0px !important");
  //  element.addClass("pdfStyle");
    element.addClass("fontPdff1");
    if ($(".PdfDivSection").hasClass('processingIndexSec1')) {
        element.addClass("processingIndexSec");
    }

    html2pdf()
        .from(element[0])
        .set({
            pagebreak: {
                mode: ['avoid-all', 'css', 'legacy'], // Ensure page breaks don't cut content
                before: '.page' // Break before elements with the class "page"
            },
            margin: [0.2, 0.052, 0.2, 0.052],
            filename: 'generatedPdf.pdf',
            image: { type: 'jpeg', quality: 0.98 },
            html2canvas: {
                scale: 2,
                scrollX: 0, // Reset scroll position
                scrollY: 0  // Reset scroll position
            },
            jsPDF: { unit: 'in', format: 'A4', orientation: 'portrait' }
        })
        .toPdf()
        .get('pdf')
        .then((pdf) => {
            pdf.save('generatedPdf.pdf');
           // element.removeClass("pdfStyle");
            element.removeClass("fontPdff1");
            if ($(".PdfDivSection").hasClass('processingIndexSec1')) {
                element.removeClass("processingIndexSec");
            }
            hideLoader();

            var pdfData = pdf.output('blob');
            var formData = new FormData();
            formData.append('pdf', pdfData, 'generatedPdf.pdf'); // Append the generated PDF
            // formData.append('ApplicationCode', ApplicationCode); // Uncomment if needed
            // formData.append('StateCode', StateCode); // Uncomment if needed
        })
        .catch(err => console.error(err));
}
