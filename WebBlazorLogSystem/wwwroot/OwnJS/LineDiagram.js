//var charts = {}; // Store chart instances by their canvasId
//var eventCounts = {}; // Track event visibility settings per chart

//// Function to create a new chart
//function createChart(type, canvasId, labels, eventData, warningData, errorData) {
//    var ctx = document.getElementById(canvasId);
//    if (ctx) {
//        var chartContext = ctx.getContext('2d');

//        // Destroy the existing chart instance if it exists
//        if (charts[canvasId]) {
//            charts[canvasId].destroy();
//        }

//        // Create new datasets for the chart
//        var datasets = [
//            {
//                label: 'Events',
//                data: eventData,
//                backgroundColor: type === 'bar' ? '#28a745' : null,
//                borderColor: type === 'line' ? '#28a745' : null,
//                hoverBackgroundColor: '#28a745',
//                hoverBorderColor: '#28a745',
//                fill: false
//            },
//            {
//                label: 'Warnings',
//                data: warningData,
//                backgroundColor: type === 'bar' ? '#ffc107' : null,
//                borderColor: type === 'line' ? '#ffc107' : null,
//                hoverBackgroundColor: '#ffc107',
//                hoverBorderColor: '#ffc107',
//                fill: false
//            },
//            {
//                label: 'Errors',
//                data: errorData,
//                backgroundColor: type === 'bar' ? '#dc3545' : null,
//                borderColor: type === 'line' ? '#dc3545' : null,
//                hoverBackgroundColor: '#dc3545',
//                hoverBorderColor: '#dc3545',
//                fill: false
//            }
//        ];

//        // Initialize eventCounts for the chart if not already set
//        eventCounts[canvasId] = {
//            events: 0,
//            warnings: 0,
//            errors: 0,
//            showEvents: true,
//            showWarnings: true,
//            showErrors: true
//        };

//        // Create the chart and store the instance
//        charts[canvasId] = new Chart(chartContext, {
//            type: type,
//            data: {
//                labels: labels,
//                datasets: datasets
//            },
//            options: {
//                responsive: true,
//                scales: {
//                    x: {
//                        display: true,
//                        title: {
//                            display: true,
//                            text: 'Time'
//                        }
//                    },
//                    y: {
//                        display: true,
//                        title: {
//                            display: true,
//                            text: 'Count'
//                        },
//                        beginAtZero: true
//                    }
//                }
//            }
//        });
//        console.log("Chart created successfully.");
//    } else {
//        console.error("Canvas element with ID " + canvasId + " not found.");
//    }
//}

//// Function to update the chart with new data
//function updateChart(canvasId, newLabel, eventData, warningData, errorData, maxDataPoints) {
//    var chart = charts[canvasId];
//    var visibility = eventCounts[canvasId];

//    if (chart) {
//        // Tilføj kun data baseret på synlighedsindstillingerne
//        chart.data.labels.push(newLabel);
//        chart.data.datasets[0].data.push(visibility.showEvents ? eventData : null); // Events data
//        chart.data.datasets[1].data.push(visibility.showWarnings ? warningData : null); // Warnings data
//        chart.data.datasets[2].data.push(visibility.showErrors ? errorData : null); // Errors data

//        // Begræns grafen til at vise de sidste `maxDataPoints` indgange
//        if (chart.data.labels.length > maxDataPoints) {
//            chart.data.labels.shift();
//            chart.data.datasets[0].data.shift();
//            chart.data.datasets[1].data.shift();
//            chart.data.datasets[2].data.shift();
//        }

//        chart.update();
//        console.log(`Chart ${canvasId} updated with new data. Errors: ${errorData}, Show Errors: ${visibility.showErrors}`);
//    } else {
//        console.error("Chart not found for canvas ID: " + canvasId);
//    }
//}


//// Function to update chart visibility settings
//function updateVisibilitySettings(chartId, showEvents, showWarnings, showErrors) {
//    if (eventCounts[chartId]) {
//        eventCounts[chartId].showEvents = showEvents;
//        eventCounts[chartId].showWarnings = showWarnings;
//        eventCounts[chartId].showErrors = showErrors;
//        console.log(`Visibility settings updated for chart ${chartId}:`, eventCounts[chartId]);
//    } else {
//        console.error(`Chart with ID ${chartId} not found when updating visibility settings.`);
//    }
//}

//// Checkbox event listeners for visibility settings
//document.getElementById("eventCheckbox").addEventListener("change", function () {
//    updateVisibilitySettings("SemiModeChartCanvas", this.checked, eventCounts["SemiModeChartCanvas"].showWarnings, eventCounts["SemiModeChartCanvas"].showErrors);
//});
//document.getElementById("warningCheckbox").addEventListener("change", function () {
//    updateVisibilitySettings("SemiModeChartCanvas", eventCounts["SemiModeChartCanvas"].showEvents, this.checked, eventCounts["SemiModeChartCanvas"].showErrors);
//});
//document.getElementById("errorCheckbox").addEventListener("change", function () {
//    updateVisibilitySettings("SemiModeChartCanvas", eventCounts["SemiModeChartCanvas"].showEvents, eventCounts["SemiModeChartCanvas"].showWarnings, this.checked);
//});

//// Function to clear and destroy a chart
//function clearChart(canvasId) {
//    if (charts[canvasId]) {
//        charts[canvasId].destroy();
//        charts[canvasId] = null;
//        console.log("Chart cleared for canvas ID: " + canvasId);
//    } else {
//        console.error("No chart found to clear for canvas ID: " + canvasId);
//    }
//}

//// SignalR connection handling
//document.addEventListener("DOMContentLoaded", function () {
//    const connection = new signalR.HubConnectionBuilder()
//        .withUrl("/loghub")
//        .build();

//    connection.on("ReceiveSystemEventUpdate", function (systemEventUpdate) {
//        // Assuming systemEventUpdate has the necessary fields to update the chart
//        let canvasId = "SemiModeChartCanvas";
//        let newLabel = new Date(systemEventUpdate.createdDateLocal).toLocaleTimeString();

//        let eventCount = systemEventUpdate.type === 1 ? 1 : 0;
//        let warningCount = systemEventUpdate.type === 2 ? 1 : 0;
//        let errorCount = systemEventUpdate.type === 3 ? 1 : 0;

//        // Update the chart with real-time data from SignalR
//        updateChart(canvasId, newLabel, eventCount, warningCount, errorCount, 20);
//    });

//    connection.start()
//        .then(function () {
//            console.log("SignalR connection established.");
//        })
//        .catch(function (err) {
//            console.error("Error establishing SignalR connection: " + err);
//        });
//});
