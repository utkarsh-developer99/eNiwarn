//$('#btnExport').click(function () {

//    if (typeof XLSX === "undefined") {
//        alert("XLSX library not loaded!");
//        return;
//    }

//    var dt = $('#TableData').DataTable();
//    var data = dt.rows({ search: 'applied' }).data().toArray();

//    var finalData = data.map(function (row) {
//        row.pop(); // remove last column
//        return row.map(function (cell) {
//            if (typeof cell === 'string') {
//                return cell.replace(/<br\s*\/?>/gi, " | ").replace(/<[^>]+>/g, "").trim();
//            }
//            return cell;
//        });
//    });

//    var header = [];
//    $('#TableData thead th').each(function (i, th) {
//        if (i < $('#TableData thead th').length - 1) {
//            header.push($(th).text().trim());
//        }
//    });

//    finalData.unshift(header);

//    var ws = XLSX.utils.aoa_to_sheet(finalData);
//    ws['!cols'] = header.map(h => ({ wch: h.length + 20 }));

//    var wb = XLSX.utils.book_new();
//    XLSX.utils.book_append_sheet(wb, ws, 'Applications');

//    XLSX.writeFile(wb, "Applications_" + new Date().toISOString().slice(0, 10) + ".xlsx");
//    $.fn.dataTable.ext.errMode = 'none';

//});
//$('#btnExport').click(function () {
//    var table = $('#TableData').DataTable();
//    var data = table.rows().data().toArray();

//    // Convert <br> to newline for Excel
//    var cleanedData = data.map(function (row) {
//        return row.map(cell => cell.toString().replace(/<br\s*\/?>/gi, '\n'));
//    });

//    // Define header
//    var header = [
//        "Sr No.",
//        "App Code",
//        "Office Name",
//        "App Number",
//        "App Date",
//        "App Type",
//        "App Purpose",
//        "Project Name",
//        "Quantum",
//        "Area Type",
//        "Category",
//        "Current Stage",
//        "Current User",
//        "Current Date",
//        "Actions" // last column if you want to export View links info
//    ];

//    var finalData = [header].concat(cleanedData);

//    var ws = XLSX.utils.aoa_to_sheet(finalData);

//    // Wrap text
//    Object.keys(ws).forEach(function (key) {
//        if (key.startsWith('!')) return;
//        if (!ws[key].s) ws[key].s = {};
//        ws[key].s.alignment = { wrapText: true };
//    });

//    // Auto column width
//    var colWidths = finalData[0].map((_, colIndex) => {
//        let maxLen = 10;
//        finalData.forEach(row => {
//            if (row[colIndex]) {
//                let len = row[colIndex].toString().length;
//                if (len > maxLen) maxLen = len;
//            }
//        });
//        return { wch: maxLen + 2 };
//    });
//    ws['!cols'] = colWidths;

//    var wb = XLSX.utils.book_new();
//    XLSX.utils.book_append_sheet(wb, ws, "Applications");
//    XLSX.writeFile(wb, "Applications_" + new Date().toISOString().slice(0, 10) + ".xlsx");
//    $.fn.dataTable.ext.errMode = 'none';

//});

//$('#btnExport').click(function () {

//    if (typeof XLSX === "undefined") {
//        alert("XLSX library not loaded!");
//        return;
//    }

//    var dt = $('#TableData').DataTable();
//    var data = dt.rows({ search: 'applied' }).data().toArray();

//    var finalData = [];

//    // -----------------------------------------
//    // 1️⃣ Build Header (split by <br>)
//    // -----------------------------------------
//    var header = [];
//    $('#TableData thead th').each(function (i, th) {

//        // skip last Action column
//        if (i === $('#TableData thead th').length - 1) return;

//        let html = $(th).html();

//        let parts = html
//            .split(/<br\s*\/?>/gi)
//            .map(p => p.replace(/<[^>]+>/g, "").trim())
//            .filter(p => p.length > 0);

//        header.push(...parts);
//    });

//    finalData.push(header);

        

//    // -----------------------------------------
//    // 2️⃣ Build Rows (split by <br>)
//    // -----------------------------------------
//    data.forEach(function (row) {

//        row.pop(); // remove Action column

//        let newRow = [];

//        row.forEach(function (cell) {

//            if (typeof cell === "string") {

//                let parts = cell
//                    .split(/<br\s*\/?>/gi)
//                    .map(p => p.replace(/<[^>]+>/g, "").trim());

//                newRow.push(...parts);
//            } else {
//                newRow.push(cell);
//            }
//        });

//        finalData.push(newRow);
//    });


//    // -----------------------------------------
//    // 3️⃣ Create Excel sheet
//    // -----------------------------------------
//    var ws = XLSX.utils.aoa_to_sheet(finalData);
//    var wb = XLSX.utils.book_new();
//    XLSX.utils.book_append_sheet(wb, ws, "Applications");

//    XLSX.writeFile(wb, "Applications_" + new Date().toISOString().slice(0, 10) + ".xlsx");

//    $.fn.dataTable.ext.errMode = 'none';

$('#btnExport').click(function () {

    if (typeof XLSX === "undefined") {
        alert("XLSX library not loaded!");
        return;
    }

    var dt = $('#TableData').DataTable();
    var data = dt.rows({ search: 'applied' }).data().toArray();

    var finalData = [];

    // -----------------------------------------
    // 1️⃣ Build Header (split by <br>)
    // -----------------------------------------
    var header = [];
    $('#TableData thead th').each(function (i, th) {

        // skip last Action column
        if (i === $('#TableData thead th').length - 1) return;

        let html = $(th).html();

        let parts = html
            .split(/<br\s*\/?>/gi)
            .map(p => p.replace(/<[^>]+>/g, "").trim())
            .filter(p => p.length > 0);

        header.push(...parts);
    });

    finalData.push(header);


    // -----------------------------------------
    // 2️⃣ Build Rows (split by <br>)
    // -----------------------------------------
    data.forEach(function (row) {

        row.pop(); // remove Action column

        let newRow = [];

        row.forEach(function (cell) {

            if (typeof cell === "string") {

                let parts = cell
                    .split(/<br\s*\/?>/gi)
                    .map(p => p.replace(/<[^>]+>/g, "").trim());

                newRow.push(...parts);
            } else {
                newRow.push(cell);
            }
        });

        finalData.push(newRow);
    });


    // -----------------------------------------
    // 3️⃣ Create Excel sheet
    // -----------------------------------------
    var ws = XLSX.utils.aoa_to_sheet(finalData);
    var wb = XLSX.utils.book_new();
    XLSX.utils.book_append_sheet(wb, ws, "Applications");

    XLSX.writeFile(wb, "Applications_" + new Date().toISOString().slice(0, 10) + ".xlsx");

    $.fn.dataTable.ext.errMode = 'none';
});
