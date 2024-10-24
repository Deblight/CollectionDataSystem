var charts = {};

// Function that starts when the DOM is loaded
document.addEventListener("DOMContentLoaded", function () {
    if (typeof signalR === 'undefined') {
        console.error("SignalR is not defined.");
        return;
    }

    // Create a SignalR connection to loghub
    const connection = new signalR.HubConnectionBuilder()
        .withUrl("/loghub", {
            transport: signalR.HttpTransportType.WebSockets | signalR.HttpTransportType.LongPolling
        })
        .withAutomaticReconnect()
        .configureLogging(signalR.LogLevel.Information)
        .build();

    // When an update is received from SignalR
    connection.on("ReceiveSystemEventUpdate", function (systemEvent) {
        console.log("Received system event update:", systemEvent);
        Object.keys(charts).forEach(function (canvasId) {
            updateChartWithEvent(canvasId, systemEvent);
        });
    });
    connection.on("ReceiveHistoricalData", function (historicalEvents) {
   console.log("Received historical events:", historicalEvents); // Sørg for at logge dette
});

    // Handle receiving historical data via SignalR
    connection.on("ReceiveHistoricalData", function (historicalEvents) {
        console.log("Received historical data:", historicalEvents);
        Object.keys(charts).forEach(function (canvasId) {
            historicalEvents.forEach(function (event) {
                updateChartWithEvent(canvasId, event);
            });
        });
    });

    // Start SignalR connection
    connection.start().then(function () {
        console.log("SignalR connection started.");
    }).catch(function (err) {
        console.error("Error starting SignalR connection:", err);
    });

    // Listen for changes to event type checkboxes
    document.getElementById('showEvents').addEventListener('change', updateAllCharts);
    document.getElementById('showWarnings').addEventListener('change', updateAllCharts);
    document.getElementById('showErrors').addEventListener('change', updateAllCharts);
});

// Create a new chart
function createChart(type, canvasId, labels, eventData, warningData, errorData, showEvents, showWarnings, showErrors) {
    var ctx = document.getElementById(canvasId);
    if (!ctx) {
        console.error(`Canvas element with ID ${canvasId} not found!`);
        return;
    }

    // Delete the old chart if it already exists
    if (charts[canvasId]) {
        charts[canvasId].destroy();
    }

    var datasets = [];

    // Add datasets for the different event types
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

    // Create the chart with Chart.js
    charts[canvasId] = new Chart(ctx.getContext('2d'), {
        type: type,
        data: {
            labels: labels,
            datasets: datasets
        },
        options: {
            responsive: true,
            scales: type !== 'pie' ? {
                x: { title: { text: 'Time', display: true } },
                y: { title: { text: 'Event Count', display: true }, beginAtZero: true, ticks: { stepSize: 1, min: 0 } }
            } : {}
        }
    });

    console.log(`Chart initialized for canvas ID: ${canvasId} as ${type}`);
}

// Update the chart with new system events from SignalR
function updateChartWithEvent(canvasId, systemEvent) {
    var chart = charts[canvasId];
    if (!chart || !chart.data) {
        console.error("Chart instance or data not found for canvas ID: " + canvasId);
        return;
    }

    var showEvents = document.getElementById('showEvents').checked;
    var showWarnings = document.getElementById('showWarnings').checked;
    var showErrors = document.getElementById('showErrors').checked;

    // Ignore event if the user has deselected the event type
    if ((systemEvent.type === 1 && !showEvents) ||
        (systemEvent.type === 2 && !showWarnings) ||
        (systemEvent.type === 3 && !showErrors)) {
        console.log("Ignored event due to checkbox selection.");
        return;
    }

    console.log("Updating chart with systemEvent: ", systemEvent);

    // Format CreatedDateLocal to time (e.g., "14:30")
    var newLabel = new Date(systemEvent.createdDateLocal);
    var newLabelFormatted = newLabel.toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' });

    var eventCount = systemEvent.type === 1 ? 1 : 0;
    var warningCount = systemEvent.type === 2 ? 1 : 0;
    var errorCount = systemEvent.type === 3 ? 1 : 0;

    // Check if label already exists in the chart
    var existingLabelIndex = chart.data.labels.indexOf(newLabelFormatted);
    if (existingLabelIndex !== -1) {
        // Update existing data points
        chart.data.datasets.forEach(ds => {
            if (ds.label === 'Events') ds.data[existingLabelIndex] += eventCount;
            if (ds.label === 'Warnings') ds.data[existingLabelIndex] += warningCount;
            if (ds.label === 'Errors') ds.data[existingLabelIndex] += errorCount;
        });
    } else {
        // Add new data points
        chart.data.labels.push(newLabelFormatted);
        chart.data.datasets.forEach(ds => {
            if (ds.label === 'Events') ds.data.push(eventCount);
            if (ds.label === 'Warnings') ds.data.push(warningCount);
            if (ds.label === 'Errors') ds.data.push(errorCount);
        });

        // Limit the chart to the last 12 data points
        if (chart.data.labels.length > 12) {
            chart.data.labels.shift();
            chart.data.datasets.forEach(dataset => dataset.data.shift());
        }
    }

    // Update the chart with new data
    chart.update();
}

// Update all charts when the user changes event type checkboxes
function updateAllCharts() {
    Object.keys(charts).forEach(function (canvasId) {
        var chart = charts[canvasId];
        if (!chart) return;

        var showEvents = document.getElementById('showEvents').checked;
        var showWarnings = document.getElementById('showWarnings').checked;
        var showErrors = document.getElementById('showErrors').checked;

        // Hide or show datasets depending on checkbox status
        chart.data.datasets.forEach(dataset => {
            if (dataset.label === 'Events') dataset.hidden = !showEvents;
            if (dataset.label === 'Warnings') dataset.hidden = !showWarnings;
            if (dataset.label === 'Errors') dataset.hidden = !showErrors;
        });

        chart.update();
    });
}
