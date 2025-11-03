document.getElementById('exportBtn').addEventListener('click', function () {
    alert('Start forming');
    var table = document.getElementById('searchResultsTable');
    var rows = table.querySelectorAll('tr');
    var csv = [];
    for (var i = 1; i < rows.length; i++) {
        var row = [], cols = rows[i].querySelectorAll('td,th');
        for (var j = 0; j < cols.length; j++) {
            if (i == 0 && cols[j].hasAttribute('data-skip')) continue;
            if (i != 0 && rows[0].children[j].hasAttribute('data-skip')) continue;
            row.push(cols[j].innerText);
        }
        csv.push(row.join(','));
    }
    var csvString = csv.join('\n');
    var blob = new Blob([csvString], { type: 'text/csv' });
    var link = document.createElement('a');
    link.href = URL.createObjectURL(blob);
    link.download = 'search-result.csv';
    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);
})