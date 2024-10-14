function loadBarChart() {
    var ctx = document.getElementById('barChart').getContext('2d');
    var barChart = new Chart(ctx, {
        type: 'bar',
        data: {
            labels: ['January', 'February', 'March', 'April', 'May'],
            datasets: [
                {
                    label: 'Customer Service',
                    data: [10, 20, 30, 40, 50],
                    backgroundColor: '#409DBF'
                },
                {
                    label: 'New Customer',
                    data: [20, 40, 44, 4, 100],
                    backgroundColor: '#45ba97'
                },
                {
                    label: 'Sales',
                    data: [304, 267, 104, 47, 405],
                    backgroundColor: '#2B12ED'
                }
            ]
        },
        options: {
            responsive: true,
            scales: {
                y: {
                    beginAtZero: true
                }
            }
        }
    });
}

function loadPieChart() {
    var ctx = document.getElementById('pieChart').getContext('2d');
    var pieChart = new Chart(ctx, {
        type: 'pie',
        data: {
            labels: ['Caravan', 'Cars', 'Trailer'],
            datasets: [{
                data: [55, 25, 20],
                backgroundColor: ['#29c5d6', '#ffcc00', '#cc3333']
            }]
        },
        options: {
            responsive: true
        }
    });
}

// Line Chart Function
function loadLineChart() {
    var ctx = document.getElementById('lineChart').getContext('2d');
    var lineChart = new Chart(ctx, {
        type: 'line',
        data: {
            labels: ['Monday', 'Tuesday', 'Wednesday', 'Thursday', 'Friday'],
            datasets: [{
                label: 'Website Visits',
                data: [120, 150, 180, 100, 90],
                borderColor: '#3e95cd',
                fill: false
            },
            {
                label: 'Website Error',
                data: [3, 40, 20, 37, 99],
                borderColor: '#afdf20',
                fill: false
            },
            {
                label: 'Check Out',
                data: [30, 55, 120, 200, 63],
                borderColor: '#ff0003',
                fill: false
            }
            ]
        },
        options: {
            responsive: true,
            scales: {
                y: {
                    beginAtZero: true
                }
            }
        }
    });
}
