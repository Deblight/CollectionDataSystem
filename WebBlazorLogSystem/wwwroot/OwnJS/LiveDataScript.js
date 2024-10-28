



















var charts = {};
var lastUpdateMinute = {}; // Track the last update minute for each chart
var eventCounts = {}; // Track counts per minute for events, warnings, errors with visibility settings

// Function to create a new chart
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

    // Create datasets based on initial visibility settings for each chart
    var datasets = [
        {
            label: 'Events',
            data: eventData,
            backgroundColor: '#28a745',
            borderColor: '#28a745',
            borderWidth: 1,
            fill: false,
            hidden: !showEvents // Set visibility based on showEvents
        },
        {
            label: 'Warnings',
            data: warningData,
            backgroundColor: '#ffc107',
            borderColor: '#ffc107',
            borderWidth: 1,
            fill: false,
            hidden: !showWarnings // Set visibility based on showWarnings
        },
        {
            label: 'Errors',
            data: errorData,
            backgroundColor: '#dc3545',
            borderColor: '#dc3545',
            borderWidth: 1,
            fill: false,
            hidden: !showErrors // Set visibility based on showErrors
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
    eventCounts[canvasId] = {
        events: 0,
        warnings: 0,
        errors: 0,
        showEvents: showEvents,
        showWarnings: showWarnings,
        showErrors: showErrors
    };

    console.log(`Chart initialized for canvas ID: ${canvasId} with type ${type}`);
}

// Function to update dataset visibility for a specific chart
function toggleDatasetVisibility(chartId, showEvents, showWarnings, showErrors) {
    const chart = charts[chartId];
    if (!chart) {
        console.error(`Chart with ID ${chartId} not found for updating visibility.`);
        return;
    }

    // Opdater visibility for datasets individuelt baseret på modtagne parametre
    chart.data.datasets.forEach((dataset) => {
        if (dataset.label === 'Events') dataset.hidden = !showEvents;
        if (dataset.label === 'Warnings') dataset.hidden = !showWarnings;
        if (dataset.label === 'Errors') dataset.hidden = !showErrors;
    });

    chart.update();
    console.log(`Visibility updated for chart ${chartId}: Events(${showEvents}), Warnings(${showWarnings}), Errors(${showErrors})`);
}


function getCurrentMinute() {
    const now = new Date();
    return now.getHours() * 60 + now.getMinutes(); // Unique minute identifier (0-1439)
}

function updateChartForNewMinute(chartId) {
    var chart = charts[chartId];
    if (chart) {
        var timestamp = new Date().toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' });

        // Push accumulated data for the past minute to the chart if visible
        const chartData = eventCounts[chartId];
        chart.data.labels.push(timestamp);
        if (chartData.showEvents) chart.data.datasets[0].data.push(chartData.events);
        if (chartData.showWarnings) chart.data.datasets[1].data.push(chartData.warnings);
        if (chartData.showErrors) chart.data.datasets[2].data.push(chartData.errors);

        // Reset counts for the new minute
        chartData.events = 0;
        chartData.warnings = 0;
        chartData.errors = 0;
        lastUpdateMinute[chartId] = getCurrentMinute();

        chart.update();
        console.log(`Chart ${chartId} updated for a new minute.`);
    } else {
        console.error(`Chart with ID ${chartId} not found for new minute update.`);
    }
}

function updateChartData(chartId, update) {
    var chart = charts[chartId];
    if (!chart) {
        console.error(`Chart with ID ${chartId} not found for update.`);
        return;
    }

    // Determine the current minute
    var currentMinute = getCurrentMinute();

    // Retrieve visibility settings for this chart
    const chartData = eventCounts[chartId];
    const { showEvents, showWarnings, showErrors } = chartData;

    // If the update is for the same minute, aggregate data based on chart settings
    if (currentMinute === lastUpdateMinute[chartId]) {
        if (update.type === 1 && showEvents) chartData.events++;
        if (update.type === 2 && showWarnings) chartData.warnings++;
        if (update.type === 3 && showErrors) chartData.errors++;
    } else {
        // Move to a new minute, update the chart, and reset counts for the new minute
        updateChartForNewMinute(chartId);

        // Start counts at 1 for the new minute if the event type matches settings
        if (update.type === 1 && showEvents) chartData.events = 1;
        if (update.type === 2 && showWarnings) chartData.warnings = 1;
        if (update.type === 3 && showErrors) chartData.errors = 1;
    }

    console.log(`Data for chart ${chartId}:`, chartData);
}
