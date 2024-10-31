var charts = {};
var lastUpdateMinute = {};
var eventCounts = {}; // Track counts per minute for events, warnings, errors

// Function to create a new chart and initialize it with historical data
function createChart(type, canvasId, labels, eventData, warningData, errorData, showEvents, showWarnings, showErrors) {
    var ctx = document.getElementById(canvasId);
    if (!ctx) {
        console.error(`Canvas element with ID ${canvasId} not found!`);
        return;
    }

    // Destroy the existing chart instance if it exists
    if (charts[canvasId]) {
        charts[canvasId].destroy();
    }

    // Define datasets based on selected visibility
    var datasets = [
        {
            label: 'Events',
            data: eventData,
            backgroundColor: '#28a745',
            borderColor: '#28a745',
            borderWidth: 1,
            fill: false,
            hidden: !showEvents
        },
        {
            label: 'Warnings',
            data: warningData,
            backgroundColor: '#ffc107',
            borderColor: '#ffc107',
            borderWidth: 1,
            fill: false,
            hidden: !showWarnings
        },
        {
            label: 'Errors',
            data: errorData,
            backgroundColor: '#dc3545',
            borderColor: '#dc3545',
            borderWidth: 1,
            fill: false,
            hidden: !showErrors
        }
    ];

    // Create chart instance and store it in charts object
    charts[canvasId] = new Chart(ctx.getContext('2d'), {
        type: type,
        data: {
            labels: labels,
            datasets: datasets
        },
        options: {
            responsive: true,
            scales: {
                x: { title: { text: 'Time', display: true } },
                y: { title: { text: 'Event Count', display: true }, beginAtZero: true, ticks: { stepSize: 1 } }
            }
        }
    });

    lastUpdateMinute[canvasId] = getCurrentMinute();
    eventCounts[canvasId] = { events: 0, warnings: 0, errors: 0, showEvents, showWarnings, showErrors };
    console.log(`Chart initialized for canvas ID: ${canvasId} with type ${type}`);
}

// Helper function to get the current minute of the day
function getCurrentMinute() {
    const now = new Date();
    return now.getHours() * 60 + now.getMinutes();
}

// Update chart for a new minute based on the interval
function updateChartForNewMinute(chartId, intervalMinutes) {
    const chart = charts[chartId];
    if (chart) {
        const currentMinute = getCurrentMinute();

        // Check if it's time to update the chart based on interval
        if (currentMinute % intervalMinutes === 0 && lastUpdateMinute[chartId] !== currentMinute) {
            const timestamp = new Date().toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' });
            const chartData = eventCounts[chartId];

            // Push accumulated data for the interval and reset counts
            chart.data.labels.push(timestamp);
            chart.data.datasets[0].data.push(chartData.events);
            chart.data.datasets[1].data.push(chartData.warnings);
            chart.data.datasets[2].data.push(chartData.errors);

            // Trim to maximum 12 data points
            if (chart.data.labels.length > 12) {
                chart.data.labels.shift();
                chart.data.datasets.forEach(dataset => dataset.data.shift());
            }

            // Reset counts for the next interval
            chartData.events = 0;
            chartData.warnings = 0;
            chartData.errors = 0;
            lastUpdateMinute[chartId] = currentMinute;

            chart.update();
            console.log(`Chart ${chartId} updated for new interval at ${timestamp}`);
        }
    } else {
        console.error(`Chart with ID ${chartId} not found for interval update.`);
    }
}

// Accumulate data and update chart for live updates from SignalR
function updateChartData(chartId, update, intervalMinutes, showEvents, showWarnings, showErrors) {
    const chartData = eventCounts[chartId];

    if (!chartData) {
        console.error(`No event count data found for chart ${chartId}.`);
        return;
    }

    const currentMinute = getCurrentMinute();

    // Accumulate counts based on event type and visibility
    if (update.type === 1 && showEvents) chartData.events++;
    if (update.type === 2 && showWarnings) chartData.warnings++;
    if (update.type === 3 && showErrors) chartData.errors++;

    // Logging to confirm the updated counts
    console.log(`Accumulated data for chart ${chartId}: Events: ${chartData.events}, Warnings: ${chartData.warnings}, Errors: ${chartData.errors}`);

    // Trigger interval update if needed
    if (currentMinute % intervalMinutes === 0 && lastUpdateMinute[chartId] !== currentMinute) {
        updateChartForNewMinute(chartId, intervalMinutes);
    }
}

// Initialize chart with aggregated historical data
function initializeChartWithHistoricalData(chartId, labels, eventData, warningData, errorData) {
    const chart = charts[chartId];
    if (chart) {
        // Debug logs to check data before assignment
        console.log("Initializing chart with data:");
        console.log("Labels:", labels);
        console.log("Events Data:", eventData);
        console.log("Warnings Data:", warningData);
        console.log("Errors Data:", errorData);

        // Check data lengths to ensure they match
        if (labels.length === eventData.length && eventData.length === warningData.length && warningData.length === errorData.length) {
            console.log("Data arrays are of matching length.");
        } else {
            console.error("Data arrays length mismatch:", {
                labels: labels.length,
                events: eventData.length,
                warnings: warningData.length,
                errors: errorData.length
            });
        }

        // Assign data to chart
        chart.data.labels = labels;
        chart.data.datasets[0].data = eventData;
        chart.data.datasets[1].data = warningData;
        chart.data.datasets[2].data = errorData;

        // Update chart and confirm initialization
        chart.update();
        console.log(`Chart ${chartId} initialized with historical data.`);
    } else {
        console.error(`Chart with ID ${chartId} not found for historical data initialization.`);
    }
}
