function tableToCsvBlob(tableId) {
    const table = document.getElementById(tableId);
    const rows = table.querySelectorAll('tr');
    const csvData = [];

    rows.forEach(row => {
        const rowData = [];
        const cells = row.querySelectorAll('th, td');
        cells.forEach(cell => {
            let cellText = cell.textContent.trim().replace(/"/g, '""').replace(/\n/g, ' ');
            if (cellText.includes(',') || cellText.includes('\n')) {
                cellText = `"${cellText}"`;
            }
            rowData.push(cellText);
        });
        csvData.push(rowData.join(','));
    });

   const csvString = csvData.join('\n');

    const blob = new Blob([csvString], { type: 'text/csv;charset=utf-8;' });

    return blob;
}
document.getElementById('exportBtn').addEventListener('click', function () {
    let csvContent = "data:text/csv;charset=utf-8,";
    const table = document.getElementById('searchResultsTable');

    const tableId = 'searchResultsTable';
    const csvBlob = tableToCsvBlob(tableId);

    const link = document.createElement('a');
    const url = URL.createObjectURL(csvBlob);
    link.href = url;
    link.download = 'search-result.csv';
    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);
    URL.revokeObjectURL(url);
})