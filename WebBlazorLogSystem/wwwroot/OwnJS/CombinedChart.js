var charts = {}; // Object to store chart instances by their canvasId

function createChart(type, canvasId, labels, eventData, warningData, errorData) {
    var retryAttempts = 10;
    var retryDelay = 200;

    function tryCreateOrUpdateChart() {
        var ctx = document.getElementById(canvasId);
        if (ctx) {
            var chartContext = ctx.getContext('2d');

            // Destroy the existing chart instance if it exists
            if (charts[canvasId]) {
                charts[canvasId].destroy();
            }

            // Create new datasets for the chart
            var datasets = [
                {
                    label: 'Events',
                    data: eventData,
                    backgroundColor: type === 'bar' ? '#28a745' : 'rgba(40, 167, 69, 0.2)',
                    borderColor: type === 'line' ? '#28a745' : 'rgba(40, 167, 69, 1)',
                    hoverBackgroundColor: '#28a745',
                    hoverBorderColor: '#28a745',
                    fill: type === 'line' ? false : true
                },
                {
                    label: 'Warnings',
                    data: warningData,
                    backgroundColor: type === 'bar' ? '#ffc107' : 'rgba(255, 193, 7, 0.2)',
                    borderColor: type === 'line' ? '#ffc107' : 'rgba(255, 193, 7, 1)',
                    hoverBackgroundColor: '#ffc107',
                    hoverBorderColor: '#ffc107',
                    fill: type === 'line' ? false : true
                },
                {
                    label: 'Errors',
                    data: errorData,
                    backgroundColor: type === 'bar' ? '#dc3545' : 'rgba(220, 53, 69, 0.2)',
                    borderColor: type === 'line' ? '#dc3545' : 'rgba(220, 53, 69, 1)',
                    hoverBackgroundColor: '#dc3545',
                    hoverBorderColor: '#dc3545',
                    fill: type === 'line' ? false : true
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
                            display: type !== 'pie',
                            title: {
                                display: type !== 'pie',
                                text: 'Date'
                            }
                        },
                        y: {
                            display: type !== 'pie',
                            title: {
                                display: type !== 'pie',
                                text: 'Count'
                            }
                        }
                    }
                }
            });
        } else if (retryAttempts > 0) {
            retryAttempts--;
            setTimeout(tryCreateOrUpdateChart, retryDelay);
        } else {
            console.error("Canvas element not found after multiple attempts!");
        }
    }

    tryCreateOrUpdateChart(); // Try to create or update the chart
}

function createPieChart(canvasId, labels, data) {
    var ctx = document.getElementById(canvasId);
    if (ctx) {
        var chartContext = ctx.getContext('2d');

        // Destroy the existing chart instance if it exists
        if (charts[canvasId]) {
            charts[canvasId].destroy();
        }

        // Create the pie chart and store the instance
        charts[canvasId] = new Chart(chartContext, {
            type: 'pie',
            data: {
                labels: labels,
                datasets: [{
                    data: data,
                    backgroundColor: ['#28a745', '#ffc107', '#dc3545'],
                    hoverBackgroundColor: ['#28a745', '#ffc107', '#dc3545']
                }]
            },
            options: {
                responsive: true,
                plugins: {
                    legend: {
                        display: true
                    }
                }
            }
        });
    } else {
        console.error("Canvas element not found!");
    }
}

function updatePiePercentageBox(canvasId, eventPercentage, warningPercentage, errorPercentage) {
    var percentageBox = document.getElementById(`pie-percentage-box-${canvasId}`);
    if (percentageBox) {
        percentageBox.innerHTML = `
            <strong>Events:</strong> ${eventPercentage.toFixed(2)}%<br>
            <strong>Warnings:</strong> ${warningPercentage.toFixed(2)}%<br>
            <strong>Errors:</strong> ${errorPercentage.toFixed(2)}%<br>
        `;
    } else {
        console.error("Percentage box element not found!");
    }
}

function updateChart(canvasId, newLabel, eventData, warningData, errorData) {
    var chart = charts[canvasId];
    if (chart) {
        if (chart.config.type === 'pie') {
            updatePieChart(canvasId, eventData, warningData, errorData);
        } else {
            // Tilføj nye data til grafen (for bar/line)
            chart.data.labels.push(newLabel);  // Add new label (x-axis)
            chart.data.datasets[0].data.push(eventData);  // Add new event data
            chart.data.datasets[1].data.push(warningData);  // Add new warning data
            chart.data.datasets[2].data.push(errorData);  // Add new error data

            // Begræns grafen til at vise de sidste 20 datapunkter
            if (chart.data.labels.length > 20) {
                chart.data.labels.shift();  // Fjern ældste datapunkt
                chart.data.datasets[0].data.shift();  // Fjern ældste events datapunkt
                chart.data.datasets[1].data.shift();  // Fjern ældste warnings datapunkt
                chart.data.datasets[2].data.shift();  // Fjern ældste errors datapunkt
            }

            chart.update();  // Opdater grafen
        }
    } else {
        console.error("Chart not found!");
    }
}

function updatePieChart(canvasId, eventData, warningData, errorData) {
    var chart = charts[canvasId];
    if (chart) {
        var totalLogs = eventData + warningData + errorData;

        if (totalLogs > 0) {
            chart.data.datasets[0].data = [eventData, warningData, errorData];
        } else {
            chart.data.datasets[0].data = [0, 0, 0];
        }

        chart.update();
    }
}

// Function to retrieve the current labels from a chart instance
function getChartLabels(canvasId) {
    var chart = charts[canvasId];
    if (chart) {
        return chart.data.labels;  // Return the current labels from the chart
    }
    return [];
}

function clearChart(canvasId) {
    if (charts[canvasId]) {
        charts[canvasId].destroy();
        charts[canvasId] = null;
    }
}
