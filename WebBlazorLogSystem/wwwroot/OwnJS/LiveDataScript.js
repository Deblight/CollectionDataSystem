var charts = {};

// Funktion der starter, når DOM'en er indlæst
document.addEventListener("DOMContentLoaded", function () {
    if (typeof signalR === 'undefined') {
        console.error("SignalR is not defined.");
        return;
    }

    // Opret SignalR-forbindelse til loghub
    const connection = new signalR.HubConnectionBuilder()
        .withUrl("/loghub", {
            transport: signalR.HttpTransportType.WebSockets | signalR.HttpTransportType.LongPolling
        })
        .withAutomaticReconnect()
        .configureLogging(signalR.LogLevel.Information)
        .build();

    // Når en opdatering modtages fra SignalR
    connection.on("ReceiveSystemEventUpdate", function (systemEvent) {
        console.log("Received system event update:", systemEvent);
        Object.keys(charts).forEach(function (canvasId) {
            updateChartWithEvent(canvasId, systemEvent);
        });
    });

    // Start SignalR-forbindelse
    connection.start().then(function () {
        console.log("SignalR connection started.");
    }).catch(function (err) {
        console.error("Error starting SignalR connection:", err);
    });

    // Lyt efter ændringer på checkboxe for eventtyper
    document.getElementById('showEvents').addEventListener('change', updateAllCharts);
    document.getElementById('showWarnings').addEventListener('change', updateAllCharts);
    document.getElementById('showErrors').addEventListener('change', updateAllCharts);
});

// Opret en ny graf
function createChart(type, canvasId, labels, eventData, warningData, errorData, showEvents, showWarnings, showErrors) {
    var ctx = document.getElementById(canvasId);
    if (!ctx) {
        console.error(`Canvas element with ID ${canvasId} not found!`);
        return;
    }

    // Slet den gamle graf, hvis den allerede findes
    if (charts[canvasId]) {
        charts[canvasId].destroy();
    }

    var datasets = [];

    // Tilføj datasets til de forskellige eventtyper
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

    // Opret grafen med Chart.js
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

// Opdater grafen med nye systemevents fra SignalR
function updateChartWithEvent(canvasId, systemEvent) {
    var chart = charts[canvasId];
    if (!chart || !chart.data) {
        console.error("Chart instance or data not found for canvas ID: " + canvasId);
        return;
    }

    var showEvents = document.getElementById('showEvents').checked;
    var showWarnings = document.getElementById('showWarnings').checked;
    var showErrors = document.getElementById('showErrors').checked;

    // Ignorer event, hvis brugeren har fravalgt eventtypen
    if ((systemEvent.type === 1 && !showEvents) ||
        (systemEvent.type === 2 && !showWarnings) ||
        (systemEvent.type === 3 && !showErrors)) {
        console.log("Ignored event due to checkbox selection.");
        return;
    }

    console.log("Updating chart with systemEvent: ", systemEvent);

    // Formater CreatedDateLocal til tid (f.eks. "14:30")
    var newLabel = new Date(systemEvent.createdDateLocal);
    var newLabelFormatted = newLabel.toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' });

    var eventCount = systemEvent.type === 1 ? 1 : 0;
    var warningCount = systemEvent.type === 2 ? 1 : 0;
    var errorCount = systemEvent.type === 3 ? 1 : 0;

    // Tjek om label allerede findes i grafen
    var existingLabelIndex = chart.data.labels.indexOf(newLabelFormatted);
    if (existingLabelIndex !== -1) {
        // Opdater eksisterende datapunkter
        chart.data.datasets.forEach(ds => {
            if (ds.label === 'Events') ds.data[existingLabelIndex] += eventCount;
            if (ds.label === 'Warnings') ds.data[existingLabelIndex] += warningCount;
            if (ds.label === 'Errors') ds.data[existingLabelIndex] += errorCount;
        });
    } else {
        // Tilføj nye datapunkter
        chart.data.labels.push(newLabelFormatted);
        chart.data.datasets.forEach(ds => {
            if (ds.label === 'Events') ds.data.push(eventCount);
            if (ds.label === 'Warnings') ds.data.push(warningCount);
            if (ds.label === 'Errors') ds.data.push(errorCount);
        });

        // Begræns grafen til de sidste 12 datapunkter
        if (chart.data.labels.length > 12) {
            chart.data.labels.shift();
            chart.data.datasets.forEach(dataset => dataset.data.shift());
        }
    }

    // Opdater grafen med nye data
    chart.update();
}

// Opdater alle grafer, når brugeren ændrer eventtyper i checkboxe
function updateAllCharts() {
    Object.keys(charts).forEach(function (canvasId) {
        var chart = charts[canvasId];
        if (!chart) return;

        var showEvents = document.getElementById('showEvents').checked;
        var showWarnings = document.getElementById('showWarnings').checked;
        var showErrors = document.getElementById('showErrors').checked;

        // Skjul eller vis datasets afhængigt af checkbox-status
        chart.data.datasets.forEach(dataset => {
            if (dataset.label === 'Events') dataset.hidden = !showEvents;
            if (dataset.label === 'Warnings') dataset.hidden = !showWarnings;
            if (dataset.label === 'Errors') dataset.hidden = !showErrors;
        });

        chart.update();
    });
}
