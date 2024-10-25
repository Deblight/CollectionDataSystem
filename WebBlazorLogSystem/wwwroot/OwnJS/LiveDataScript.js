var charts = {};
var lastUpdateMinute = {}; // Track the last update minute for each chart
var eventCounts = {};       // Track counts per minute for events, warnings, errors with visibility settings

function createChart(type, canvasId, labels, eventData, warningData, errorData, showEvents, showWarnings, showErrors) {
    var ctx = document.getElementById(canvasId);
    if (!ctx) {
        console.error(`Canvas element with ID ${canvasId} not found!`);
        return;
    }

    if (charts[canvasId]) {
        charts[canvasId].destroy();
    }

    var datasets = [];
    if (showEvents) {
        datasets.push({
            label: 'Events',
            data: eventData,
            backgroundColor: '#28a745',
            borderColor: '#28a745',
            borderWidth: 1,
            fill: false
        });
    }
    if (showWarnings) {
        datasets.push({
            label: 'Warnings',
            data: warningData,
            backgroundColor: '#ffc107',
            borderColor: '#ffc107',
            borderWidth: 1,
            fill: false
        });
    }
    if (showErrors) {
        datasets.push({
            label: 'Errors',
            data: errorData,
            backgroundColor: '#dc3545',
            borderColor: '#dc3545',
            borderWidth: 1,
            fill: false
        });
    }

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

    console.log(`Chart initialized for canvas ID: ${canvasId} as ${type}`);
}

function getCurrentMinute() {
    const now = new Date();
    return now.getHours() * 60 + now.getMinutes(); // Unique minute identifier (0-1439)
}

function updateChartForNewMinute(chartId) {
    var chart = charts[chartId];
    if (chart) {
        var timestamp = new Date().toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' });

        // Push accumulated data for the past minute to the chart
        chart.data.labels.push(timestamp);
        chart.data.datasets[0]?.data.push(eventCounts[chartId].events);
        chart.data.datasets[1]?.data.push(eventCounts[chartId].warnings);
        chart.data.datasets[2]?.data.push(eventCounts[chartId].errors);

        // Reset counts for the new minute
        eventCounts[chartId].events = 0;
        eventCounts[chartId].warnings = 0;
        eventCounts[chartId].errors = 0;
        lastUpdateMinute[chartId] = getCurrentMinute();

        chart.update();
    } else {
        console.error(`Chart with ID ${chartId} not found for new minute update.`);
    }
}

function updateChartData(chartId, update) {
    var chart = charts[chartId];
    if (!chart) {
        console.error(`Chart with ID ${chartId} not found`);
        return;
    }

    var eventDate = new Date(update.createdDateLocal);
    var currentMinute = getCurrentMinute();

    // Retrieve chart-specific visibility settings
    const { showEvents, showWarnings, showErrors } = eventCounts[chartId];

    // Only aggregate data if the event type matches the chart settings
    if (currentMinute === lastUpdateMinute[chartId]) {
        if (update.type === 1 && showEvents) {
            eventCounts[chartId].events++;
        } else if (update.type === 2 && showWarnings) {
            eventCounts[chartId].warnings++;
        } else if (update.type === 3 && showErrors) {
            eventCounts[chartId].errors++;
        }
    } else {
        // Update chart for the new minute, then aggregate for this new minute if the event type matches
        updateChartForNewMinute(chartId);
        if (update.type === 1 && showEvents) {
            eventCounts[chartId].events = 1;
        } else if (update.type === 2 && showWarnings) {
            eventCounts[chartId].warnings = 1;
        } else if (update.type === 3 && showErrors) {
            eventCounts[chartId].errors = 1;
        }
    }
}
