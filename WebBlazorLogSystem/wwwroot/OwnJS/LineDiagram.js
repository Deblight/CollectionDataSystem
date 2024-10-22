var charts = {}; // Store chart instances by their canvasId
var existingChart = null; // Track the current chart instance (optional)

// Function to create a new chart
function createChart(type, canvasId, labels, eventData, warningData, errorData) {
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
                            text: 'Time'
                        }
                    },
                    y: {
                        display: true,
                        title: {
                            display: true,
                            text: 'Count'
                        },
                        beginAtZero: true
                    }
                }
            }
        });
        console.log("Chart created successfully.");
    } else {
        console.error("Canvas element with ID " + canvasId + " not found.");
    }
}

// Function to update the chart with new data
function updateChart(canvasId, newLabel, eventData, warningData, errorData, maxDataPoints) {
    var chart = charts[canvasId];
    if (chart) {
        // Add new data to the existing chart
        chart.data.labels.push(newLabel);
        chart.data.datasets[0].data.push(eventData);
        chart.data.datasets[1].data.push(warningData);
        chart.data.datasets[2].data.push(errorData);

        // Limit the chart to showing the last `maxDataPoints` entries
        if (chart.data.labels.length > maxDataPoints) {
            chart.data.labels.shift();
            chart.data.datasets[0].data.shift();
            chart.data.datasets[1].data.shift();
            chart.data.datasets[2].data.shift();
        }

        chart.update();
        console.log("Chart updated with new data.");
    } else {
        console.error("Chart not found for canvas ID: " + canvasId);
    }
}

// Function to clear and destroy a chart
function clearChart(canvasId) {
    if (charts[canvasId]) {
        charts[canvasId].destroy();
        charts[canvasId] = null;
        console.log("Chart cleared for canvas ID: " + canvasId);
    } else {
        console.error("No chart found to clear for canvas ID: " + canvasId);
    }
}

// SignalR connection handling
document.addEventListener("DOMContentLoaded", function () {
    const connection = new signalR.HubConnectionBuilder()
        .withUrl("/loghub")
        .build();

    connection.on("ReceiveSystemEventUpdate", function (systemEventUpdate) {
        // Assuming systemEventUpdate has the necessary fields to update the chart
        let canvasId = "SemiModeChartCanvas";
        let newLabel = new Date(systemEventUpdate.createdDateLocal).toLocaleTimeString();

        let eventCount = systemEventUpdate.type === 1 ? 1 : 0;
        let warningCount = systemEventUpdate.type === 2 ? 1 : 0;
        let errorCount = systemEventUpdate.type === 3 ? 1 : 0;

        // Update the chart with real-time data from SignalR
        updateChart(canvasId, newLabel, eventCount, warningCount, errorCount, 20);
    });

    connection.start()
        .then(function () {
            console.log("SignalR connection established.");
        })
        .catch(function (err) {
            console.error("Error establishing SignalR connection: " + err);
        });
});
