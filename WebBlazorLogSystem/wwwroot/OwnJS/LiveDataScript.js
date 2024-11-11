var charts = {};
var lastUpdateMinute = {};
var eventCounts = {}; // Track counts per minute for events, warnings, errors

// Debug function to log update information
function logUpdateInfo(message) {
    const timestamp = new Date().toLocaleTimeString();
    console.log(`[${timestamp}] ${message}`);
}

// Function to create a new chart and initialize it with historical data
function createChart(type, canvasId, labels, eventData, warningData, errorData, showEvents, showWarnings, showErrors, intervalMinutes) {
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
            maintainAspectRatio: false, // Fylder hele containerens højde og bredde
            scales: {
                x: { title: { text: 'Time', display: true } },
                y: { title: { text: 'Event Count', display: true }, beginAtZero: true, ticks: { stepSize: 1 } }
            }
        }
    });

    lastUpdateMinute[canvasId] = getCurrentMinute();
    eventCounts[canvasId] = { events: 0, warnings: 0, errors: 0, showEvents, showWarnings, showErrors, intervalMinutes };
    logUpdateInfo(`Chart initialized for canvas ID: ${canvasId} with type ${type} and interval ${intervalMinutes} minutes`);

    // Start the timer for updating the chart at the specified interval
    setInitialInterval(canvasId, intervalMinutes);
}


function deleteChart(chartId) {
    if (charts[chartId]) {
        charts[chartId].destroy(); // Ødelæg Chart.js instansen
        delete charts[chartId]; // Fjern grafen fra charts-objektet
    }
}

// Helper function to get the current minute of the day
function getCurrentMinute() {
    const now = new Date();
    return now.getHours() * 60 + now.getMinutes();
}

// Function to set up initial delay and ensure updates align with the start of each interval
function setInitialInterval(chartId, intervalMinutes) {
    const now = new Date();
    const currentMinute = now.getMinutes();
    const minutesToNextInterval = intervalMinutes - (currentMinute % intervalMinutes);
    const secondsToNextInterval = (minutesToNextInterval * 60) - now.getSeconds();

    logUpdateInfo(`Initial interval set for chart ${chartId} with interval ${intervalMinutes} minutes. Next update in ${secondsToNextInterval} seconds.`);

    setTimeout(() => {
        logUpdateInfo(`Initial update triggered for chart ${chartId} at the interval of ${intervalMinutes} minutes.`);
        updateChartForNewMinute(chartId, intervalMinutes);
        setInterval(() => updateChartForNewMinute(chartId, intervalMinutes), intervalMinutes * 60000);
    }, secondsToNextInterval * 1000);
}


// Kald denne funktion, når et diagram tilføjes eller fjernes


// Update chart for a new interval and trim older data
function updateChartForNewMinute(chartId, intervalMinutes) {
    const chart = charts[chartId];
    if (chart) {
        const now = new Date();
        const currentMinute = now.getHours() * 60 + now.getMinutes();

        // Check if it's time for the next interval update
        if ((currentMinute % intervalMinutes === 0) && (lastUpdateMinute[chartId] !== currentMinute)) {
            const timestamp = now.toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' });
            const chartData = eventCounts[chartId];

            // Log update details
            logUpdateInfo(`Updating chart ${chartId} for new interval at ${timestamp}`);

            // Add new data point
            chart.data.labels.push(timestamp);
            chart.data.datasets[0]?.data.push(chartData.events);
            chart.data.datasets[1]?.data.push(chartData.warnings);
            chart.data.datasets[2]?.data.push(chartData.errors);

            // Remove old data if necessary
            const maxDataPoints = 12;
            if (chart.data.labels.length > maxDataPoints) {
                chart.data.labels.shift();
                chart.data.datasets.forEach(dataset => dataset.data.shift());
            }

            // Reset event counts
            chartData.events = 0;
            chartData.warnings = 0;
            chartData.errors = 0;
            lastUpdateMinute[chartId] = currentMinute;

            // Update chart visually
            chart.update();
            logUpdateInfo(`Chart ${chartId} successfully updated at ${timestamp}`);
        } else {
            logUpdateInfo(`Skipping update for chart ${chartId} as it is not time yet.`);
        }
    } else {
        console.error(`Chart with ID ${chartId} not found for interval update.`);
    }
}



// Accumulate data and update chart for live updates from SignalR
function updateChartData(canvasId, update, intervalMinutes, showEvents, showWarnings, showErrors) {
    const chartData = eventCounts[canvasId];

    if (!chartData) {
        console.error(`No event count data found for chart ${canvasId}.`);
        return;
    }

    const currentMinute = getCurrentMinute();

    // Accumulate counts based on event type and visibility
    if (update.type === 1 && showEvents) chartData.events++;
    if (update.type === 2 && showWarnings) chartData.warnings++;
    if (update.type === 3 && showErrors) chartData.errors++;

    // Log each update
    logUpdateInfo(`Accumulated data for chart ${canvasId}: Events: ${chartData.events}, Warnings: ${chartData.warnings}, Errors: ${chartData.errors}`);

    // Trigger interval update if needed
    if (currentMinute % intervalMinutes === 0 && lastUpdateMinute[canvasId] !== currentMinute) {
        updateChartForNewMinute(canvasId, intervalMinutes);
    }
}

// Initialize chart with aggregated historical data
function initializeChartWithHistoricalData(canvasId, labels, eventData, warningData, errorData) {
    const chart = charts[canvasId];
    if (chart) {
        logUpdateInfo(`Initializing chart ${canvasId} with historical data.`);
        chart.data.labels = labels;
        chart.data.datasets[0].data = eventData;
        chart.data.datasets[1].data = warningData;
        chart.data.datasets[2].data = errorData;
        chart.update();
        logUpdateInfo(`Chart ${canvasId} initialized with historical data.`);
    } else {
        console.error(`Chart with ID ${canvasId} not found for historical data initialization.`);
    }
}
