var printWindow = window.open('', '_blank', 'width=1200,height=1600');
if (printWindow) {
		var style = '<style>' +
			'body { font-family: Arial, sans-serif; margin: 20px; }' +
			'table { border-collapse: collapse; width: 100%; }' +
			'th, td { border: 1px solid #000; padding: 8px; text-align: left; }' +
			'.printSec { width: 100%; }' +
			'</style>';
     	var printContent = $('.printSec').clone().prop('outerHTML');
		printWindow.document.open();
		printWindow.document.write('<!DOCTYPE html><html><head><title>Print Preview</title>'
			+ style +
			'</head><body>' + printContent + '</body></html>');
		printWindow.document.close();
		 new Promise(resolve => {
			printWindow.onload = function () {
				printWindow.focus();
				printWindow.print();
				printWindow.close();
				resolve();
			};
		});
	} else {
		alert('Please allow pop-ups for this website to print.');
	}
