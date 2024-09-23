var charts = {}; // Store chart instances by their canvasId
var existingChart = null; // Track the current chart instance (optional)

function createChart(type, canvasId, labels, eventData, warningData, errorData) {
    var ctx = document.getElementById(canvasId);
    if (ctx) {
        var chartContext = ctx.getContext('2d');

        // Destroy the existing chart instance if it exists
        if (charts[canvasId]) {
            charts[canvasId].destroy();
        }

        // Assign the existing chart to the global tracker (optional)
        existingChart = charts[canvasId];

        // Create new datasets for the chart
        var datasets = [
            {
                label: 'Events',
                data: eventData,
                backgroundColor: type === 'bar' ? '#28a745' : null,
                borderColor: type === 'line' ? '#28a745' : null,
                hoverBackgroundColor: '#28a745',
                hoverBorderColor: '#28a745',
                fill: false
            },
            {
                label: 'Warnings',
                data: warningData,
                backgroundColor: type === 'bar' ? '#ffc107' : null,
                borderColor: type === 'line' ? '#ffc107' : null,
                hoverBackgroundColor: '#ffc107',
                hoverBorderColor: '#ffc107',
                fill: false
            },
            {
                label: 'Errors',
                data: errorData,
                backgroundColor: type === 'bar' ? '#dc3545' : null,
                borderColor: type === 'line' ? '#dc3545' : null,
                hoverBackgroundColor: '#dc3545',
                hoverBorderColor: '#dc3545',
                fill: false
            }
        ];

        // Create the chart and store the instance
        charts[canvasId] = new Chart(chartContext, {
            type: type,
            data: {
                labels: labels,
                datasets: datasets
            },
            options: {
                responsive: true,
                scales: {
                    x: {
                        display: true,
                        title: {
                            display: true,
                            text: 'Date'
                        }
                    },
                    y: {
                        display: true,
                        title: {
                            display: true,
                            text: 'Count'
                        }
                    }
                }
            }
        });
    }
}

function updateChart(canvasId, newLabel, eventData, warningData, errorData) {
    var chart = charts[canvasId];
    if (chart) {
        // Add new data to the existing chart
        chart.data.labels.push(newLabel);
        chart.data.datasets[0].data.push(eventData);
        chart.data.datasets[1].data.push(warningData);
        chart.data.datasets[2].data.push(errorData);

        // Limit the chart to showing the last 20 entries
        if (chart.data.labels.length > 20) {
            chart.data.labels.shift();
            chart.data.datasets[0].data.shift();
            chart.data.datasets[1].data.shift();
            chart.data.datasets[2].data.shift();
        }

        chart.update();
    } else {
        console.error("Chart not found!");
    }
}

function clearChart(canvasId) {
    // Clear and destroy the chart instance if it exists
    if (charts[canvasId]) {
        charts[canvasId].destroy();
        charts[canvasId] = null;
    }
}
