//var charts = {}; // Object to store chart instances by their canvasId

//// Function to initialize charts from saved data
//function initializeSavedCharts(savedCharts) {
//    if (!savedCharts || savedCharts.length === 0) {
//        console.warn("No saved charts to initialize.");
//        return;
//    }

//    savedCharts.forEach(chart => {
//        if (chart.chartType === "pie") {
//            createPieChart(chart.chartId, chart.labels, chart.data);
//        } else {
//            createChart(chart.chartType, chart.chartId, chart.labels, chart.eventData, chart.warningData, chart.errorData);
//        }
//    });
//}

//// Create or update line/bar charts
//function createChart(type, canvasId, labels, eventData, warningData, errorData) {
//    var retryAttempts = 10;
//    var retryDelay = 500; // Increased retry delay for slow-rendering canvases

//    function tryCreateOrUpdateChart() {
//        var ctx = document.getElementById(canvasId);
//        if (ctx) {
//            var chartContext = ctx.getContext('2d');

//            // Destroy the existing chart instance if it exists
//            if (charts[canvasId]) {
//                charts[canvasId].destroy();
//            }

//            // Create new datasets for the chart
//            var datasets = [
//                {
//                    label: 'Events',
//                    data: eventData,
//                    backgroundColor: type === 'bar' ? '#28a745' : 'rgba(40, 167, 69, 0.2)',
//                    borderColor: type === 'line' ? '#28a745' : 'rgba(40, 167, 69, 1)',
//                    hoverBackgroundColor: '#28a745',
//                    hoverBorderColor: '#28a745',
//                    fill: type !== 'line'
//                },
//                {
//                    label: 'Warnings',
//                    data: warningData,
//                    backgroundColor: type === 'bar' ? '#ffc107' : 'rgba(255, 193, 7, 0.2)',
//                    borderColor: type === 'line' ? '#ffc107' : 'rgba(255, 193, 7, 1)',
//                    hoverBackgroundColor: '#ffc107',
//                    hoverBorderColor: '#ffc107',
//                    fill: type !== 'line'
//                },
//                {
//                    label: 'Errors',
//                    data: errorData,
//                    backgroundColor: type === 'bar' ? '#dc3545' : 'rgba(220, 53, 69, 0.2)',
//                    borderColor: type === 'line' ? '#dc3545' : 'rgba(220, 53, 69, 1)',
//                    hoverBackgroundColor: '#dc3545',
//                    hoverBorderColor: '#dc3545',
//                    fill: type !== 'line'
//                }
//            ];

//            // Create the chart and store the instance
//            charts[canvasId] = new Chart(chartContext, {
//                type: type,
//                data: {
//                    labels: labels.map(label => label.toString()), // Ensure labels are strings
//                    datasets: datasets
//                },
//                options: {
//                    responsive: true,
//                    scales: {
//                        x: {
//                            display: type !== 'pie',
//                            title: {
//                                display: type !== 'pie',
//                                text: 'Date'
//                            }
//                        },
//                        y: {
//                            display: type !== 'pie',
//                            title: {
//                                display: type !== 'pie',
//                                text: 'Count'
//                            }
//                        }
//                    }
//                }
//            });
//            console.log(`Chart initialized for canvas ID: ${canvasId}`);
//        } else if (retryAttempts > 0) {
//            console.warn(`Retrying to find canvas with ID: ${canvasId}. Attempts left: ${retryAttempts}`);
//            retryAttempts--;
//            setTimeout(tryCreateOrUpdateChart, retryDelay);
//        } else {
//            console.error(`Canvas element with ID ${canvasId} not found after multiple attempts!`);
//        }
//    }

//    tryCreateOrUpdateChart(); // Try to create or update the chart
//}

//// Create or update pie charts
//function createPieChart(canvasId, labels, data) {
//    var retryAttempts = 10;
//    var retryDelay = 500;

//    function tryCreatePieChart() {
//        var ctx = document.getElementById(canvasId);
//        if (ctx) {
//            var chartContext = ctx.getContext('2d');

//            // Destroy the existing chart instance if it exists
//            if (charts[canvasId]) {
//                charts[canvasId].destroy();
//            }

//            // Create the pie chart and store the instance
//            charts[canvasId] = new Chart(chartContext, {
//                type: 'pie',
//                data: {
//                    labels: labels.map(label => label.toString()), // Ensure labels are strings
//                    datasets: [{
//                        data: data,
//                        backgroundColor: ['#28a745', '#ffc107', '#dc3545'],
//                        hoverBackgroundColor: ['#28a745', '#ffc107', '#dc3545']
//                    }]
//                },
//                options: {
//                    responsive: true,
//                    plugins: {
//                        legend: {
//                            display: true
//                        }
//                    }
//                }
//            });
//            console.log(`Pie chart initialized for canvas ID: ${canvasId}`);
//        } else if (retryAttempts > 0) {
//            console.warn(`Retrying to find pie chart canvas with ID: ${canvasId}. Attempts left: ${retryAttempts}`);
//            retryAttempts--;
//            setTimeout(tryCreatePieChart, retryDelay);
//        } else {
//            console.error(`Canvas element with ID ${canvasId} not found after multiple attempts!`);
//        }
//    }

//    tryCreatePieChart(); // Try to create the pie chart
//}

//// Function to update percentage box for pie charts
//function updatePiePercentageBox(canvasId, eventPercentage, warningPercentage, errorPercentage) {
//    var percentageBox = document.getElementById(`pie-percentage-box-${canvasId}`);
//    if (percentageBox) {
//        percentageBox.innerHTML = `
//            <strong>Events:</strong> ${eventPercentage.toFixed(2)}%<br>
//            <strong>Warnings:</strong> ${warningPercentage.toFixed(2)}%<br>
//            <strong>Errors:</strong> ${errorPercentage.toFixed(2)}%<br>
//        `;
//    } else {
//        console.error(`Percentage box element for canvas ID ${canvasId} not found!`);
//    }
//}

//// Function to update bar/line charts with new data
//function updateChart(canvasId, newLabel, eventData, warningData, errorData) {
//    var chart = charts[canvasId];
//    if (chart) {
//        if (chart.config.type === 'pie') {
//            updatePieChart(canvasId, eventData, warningData, errorData);
//        } else {
//            chart.data.labels.push(newLabel.toString());  // Add new label (x-axis)
//            chart.data.datasets[0].data.push(eventData);  // Add new event data
//            chart.data.datasets[1].data.push(warningData);  // Add new warning data
//            chart.data.datasets[2].data.push(errorData);  // Add new error data

//            if (chart.data.labels.length > 20) {
//                chart.data.labels.shift();
//                chart.data.datasets[0].data.shift();
//                chart.data.datasets[1].data.shift();
//                chart.data.datasets[2].data.shift();
//            }

//            chart.update();  // Update the chart
//        }
//    } else {
//        console.error(`Chart instance for canvas ID ${canvasId} not found!`);
//    }
//}

//// Function to update pie charts with new data
//function updatePieChart(canvasId, eventData, warningData, errorData) {
//    var chart = charts[canvasId];
//    if (chart) {
//        var totalLogs = eventData + warningData + errorData;

//        if (totalLogs > 0) {
//            chart.data.datasets[0].data = [eventData, warningData, errorData];
//        } else {
//            chart.data.datasets[0].data = [0, 0, 0];
//        }

//        chart.update();
//    } else {
//        console.error(`Pie chart instance for canvas ID ${canvasId} not found!`);
//    }
//}

//// Function to retrieve the current labels from a chart instance
//function getChartLabels(canvasId) {
//    var chart = charts[canvasId];
//    if (chart) {
//        return chart.data.labels.map(label => label.toString()); // Ensure labels are returned as strings
//    }
//    return [];
//}

//// Function to clear a chart from the canvas
//function clearChart(canvasId) {
//    if (charts[canvasId]) {
//        charts[canvasId].destroy();
//        charts[canvasId] = null;
//        console.log(`Chart for canvas ID ${canvasId} has been cleared.`);
//    } else {
//        console.error(`No chart found to clear for canvas ID ${canvasId}!`);
//    }
//}
