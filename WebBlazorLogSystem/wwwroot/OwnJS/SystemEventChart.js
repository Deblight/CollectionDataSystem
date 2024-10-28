//var charts = {}; // Object to store chart instances by their canvasId
//var semiModeIntervals = {}; // Object to store interval timers for semi mode
//var semiModeData = {}; // To hold the accumulated data per chart during semi mode

//// Initialize SignalR connection for real-time updates
//document.addEventListener("DOMContentLoaded", function () {
//    if (typeof signalR === 'undefined') {
//        console.error("SignalR is not defined. Ensure the SignalR library is included.");
//        return;
//    }

//    const connection = new signalR.HubConnectionBuilder()
//        .withUrl("/loghub", {
//            transport: signalR.HttpTransportType.WebSockets | signalR.HttpTransportType.LongPolling
//        })
//        .withAutomaticReconnect()
//        .configureLogging(signalR.LogLevel.Information)
//        .build();

//    // Modtag system event opdateringer og opdater alle charts
//    connection.on("ReceiveSystemEventUpdate", function (systemEvent) {
//        console.log("Received system event update:", systemEvent);

//        // Gennemgå alle charts og opdater dem med den modtagede event
//        Object.keys(charts).forEach(function (canvasId) {
//            updateChartWithEvent(canvasId, systemEvent);
//        });
//    });

//    // Start SignalR-forbindelsen
//    connection.start()
//        .then(function () {
//            console.log("SignalR connection started successfully.");
//        })
//        .catch(function (err) {
//            console.error("Error while starting SignalR connection:", err);
//        });
//});


//// Create or update charts
//function createChart(type, canvasId, labels, eventData, warningData, errorData) {
//    var ctx = document.getElementById(canvasId);
//    if (ctx) {
//        var chartContext = ctx.getContext('2d');

//        if (charts[canvasId]) {
//            charts[canvasId].destroy();
//        }

//        var datasets = [
//            {
//                label: 'Events',
//                data: eventData,
//                backgroundColor: '#28a745',
//                borderColor: '#28a745',
//                fill: false
//            },
//            {
//                label: 'Warnings',
//                data: warningData,
//                backgroundColor: '#ffc107',
//                borderColor: '#ffc107',
//                fill: false
//            },
//            {
//                label: 'Errors',
//                data: errorData,
//                backgroundColor: '#dc3545',
//                borderColor: '#dc3545',
//                fill: false
//            }
//        ];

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
//                        title: {
//                            text: 'Time',
//                            display: true
//                        }
//                    },
//                    y: {
//                        title: {
//                            text: 'Event Count',
//                            display: true
//                        },
//                        beginAtZero: true,
//                        ticks: {
//                            stepSize: 1,
//                            min: 0
//                        }
//                    }
//                }
//            }
//        });

//        console.log(`Chart initialized for canvas ID: ${canvasId}`);
//    } else {
//        console.error(`Canvas element with ID ${canvasId} not found!`);
//    }
//}

//// Update chart based on SignalR data
//function updateChartWithEvent(canvasId, systemEvent) {
//    var chart = charts[canvasId];
//    if (chart) {
//        var newLabel = new Date(systemEvent.createdDateLocal).toLocaleTimeString();

//        var eventCount = systemEvent.type === 1 ? 1 : 0;
//        var warningCount = systemEvent.type === 2 ? 1 : 0;
//        var errorCount = systemEvent.type === 3 ? 1 : 0;

//        chart.data.labels.push(newLabel);
//        chart.data.datasets[0].data.push(eventCount);
//        chart.data.datasets[1].data.push(warningCount);
//        chart.data.datasets[2].data.push(errorCount);

//        if (chart.data.labels.length > 12) {
//            chart.data.labels.shift();
//            chart.data.datasets.forEach(dataset => dataset.data.shift());
//        }

//        chart.update();
//        console.log("Chart updated with new data.");
//    } else {
//        console.error("Chart instance not found for canvas ID: " + canvasId);
//    }
//}

//// Start semi mode
//function startSemiMode(chartId, interval) {
//    if (semiModeIntervals[chartId]) {
//        clearInterval(semiModeIntervals[chartId]);
//    }

//    semiModeData[chartId] = {
//        eventCount: 0,
//        warningCount: 0,
//        errorCount: 0
//    };

//    semiModeIntervals[chartId] = setInterval(function () {
//        var newLabel = new Date().toLocaleTimeString();
//        updateChart(chartId, newLabel, semiModeData[chartId].eventCount, semiModeData[chartId].warningCount, semiModeData[chartId].errorCount, 12);

//        semiModeData[chartId].eventCount = 0;
//        semiModeData[chartId].warningCount = 0;
//        semiModeData[chartId].errorCount = 0;

//    }, interval * 60 * 1000);
//}

//// Update chart for semi mode
//function updateChart(canvasId, newLabel, eventCount, warningCount, errorCount, maxDataPoints) {
//    var chart = charts[canvasId];
//    if (chart) {
//        // Add new data
//        chart.data.labels.push(newLabel);
//        chart.data.datasets[0].data.push(eventCount);
//        chart.data.datasets[1].data.push(warningCount);
//        chart.data.datasets[2].data.push(errorCount);

//        // Check if we exceed maxDataPoints and remove the oldest data point if necessary
//        if (chart.data.labels.length > maxDataPoints) {
//            // Remove the first (oldest) label and all associated data points
//            chart.data.labels.shift(); // Remove the first (oldest) label (time)
//            chart.data.datasets[0].data.shift(); // Remove the first (oldest) event count
//            chart.data.datasets[1].data.shift(); // Remove the first (oldest) warning count
//            chart.data.datasets[2].data.shift(); // Remove the first (oldest) error count
//        }

//        // Update the chart with new data
//        chart.update();
//        console.log(`Chart updated. Current data points: ${chart.data.labels.length}`);
//    } else {
//        console.error(`Chart instance not found for canvas ID: ${canvasId}`);
//    }
//}

//// Trim chart data to fit within the max number of data points
//function trimChartData(chart, maxDataPoints) {
//    if (chart.data.labels.length > maxDataPoints) {
//        chart.data.labels.splice(0, chart.data.labels.length - maxDataPoints); // Remove oldest labels
//        chart.data.datasets.forEach(dataset => {
//            dataset.data.splice(0, dataset.data.length - maxDataPoints); // Remove oldest data points
//        });
//        console.log(`Chart data trimmed to max ${maxDataPoints} points.`);
//    }
//}

//// Clear the chart
//function clearChart(canvasId) {
//    if (charts[canvasId]) {
//        charts[canvasId].destroy();
//        delete charts[canvasId];
//        console.log(`Chart cleared for canvas ID: ${canvasId}`);
//    }
//}
