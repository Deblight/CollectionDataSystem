



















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


function getCurrentMinute() {
    const now = new Date();
    return now.getHours() * 60 + now.getMinutes(); // Unique minute identifier (0-1439)
}

function updateChartForNewMinute(chartId, intervalMinutes) {
    const chart = charts[chartId];
    if (chart) {
        const currentMinute = getCurrentMinute();

        // Check if it's the right time based on interval
        if (currentMinute % intervalMinutes !== 0) return;

        const timestamp = new Date().toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' });
        const chartData = eventCounts[chartId];

        chart.data.labels.push(timestamp);
        chart.data.datasets[0]?.data.push(chartData.events);
        chart.data.datasets[1]?.data.push(chartData.warnings);
        chart.data.datasets[2]?.data.push(chartData.errors);

        chartData.events = 0;
        chartData.warnings = 0;
        chartData.errors = 0;
        lastUpdateMinute[chartId] = currentMinute;

        chart.update();
        console.log(`Chart ${chartId} updated at interval: ${intervalMinutes} minutes`);
    } else {
        console.error(`Chart with ID ${chartId} not found for interval update.`);
    }
}

function updateChartData(chartId, update, intervalMinutes, showEvents, showWarnings, showErrors) {
    const chartData = eventCounts[chartId];
    const currentMinute = getCurrentMinute();

    if (update.type === 1 && showEvents) chartData.events++;
    if (update.type === 2 && showWarnings) chartData.warnings++;
    if (update.type === 3 && showErrors) chartData.errors++;

    if ((currentMinute % intervalMinutes === 0) && lastUpdateMinute[chartId] !== currentMinute) {
        updateChartForNewMinute(chartId, intervalMinutes);
    }

    console.log(`Accumulated data for chart ${chartId} with interval: ${intervalMinutes} minutes`, chartData);
}
