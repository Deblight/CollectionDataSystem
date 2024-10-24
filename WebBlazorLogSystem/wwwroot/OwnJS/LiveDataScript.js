var charts = {};

// Create a new chart
function createChart(type, canvasId, labels, eventData, warningData, errorData, showEvents, showWarnings, showErrors) {
    var ctx = document.getElementById(canvasId);
    if (!ctx) {
        console.error(`Canvas element with ID ${canvasId} not found!`);
        return;
    }

    // Destroy the old chart if it exists
    if (charts[canvasId]) {
        charts[canvasId].destroy();
    }

    var datasets = [];

    // Add datasets for each event type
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

// Function to hide Bootstrap modal
function hideBootstrapModal(modalId) {
    var modalElement = document.getElementById(modalId);
    if (modalElement) {
        var modalInstance = bootstrap.Modal.getInstance(modalElement);
        if (modalInstance) {
            modalInstance.hide();
        } else {
            console.error("Modal instance not found for: " + modalId);
        }
    } else {
        console.error("Modal element not found: " + modalId);
    }
}

// SignalR listener to update charts
function setupSignalRListeners(hubConnection) {
    hubConnection.on("ReceiveSystemEventUpdate", function (systemEvent) {
        console.log("Received event:", systemEvent);

        // Handle the event data and update the appropriate chart
        Object.keys(charts).forEach(function (canvasId) {
            updateChartWithSignalRData(canvasId, systemEvent);
        });
    });
}

// Function to update charts based on real-time SignalR data
function updateChartWithSignalRData(canvasId, systemEvent) {
    var chart = charts[canvasId];
    if (!chart || !chart.data) {
        console.error("Chart instance or data not found for canvas ID: " + canvasId);
        return;
    }

    // Add new data based on the event type
    var labels = chart.data.labels || [];
    var eventCounts = chart.data.datasets[0] ? chart.data.datasets[0].data : [];
    var warningCounts = chart.data.datasets[1] ? chart.data.datasets[1].data : [];
    var errorCounts = chart.data.datasets[2] ? chart.data.datasets[2].data : [];

    // Add a new label for the current time
    labels.push(new Date(systemEvent.CreatedDateLocal).toLocaleTimeString());

    // Increment the appropriate dataset based on the event type
    if (systemEvent.Type === 1) {
        eventCounts.push(1);
    } else if (systemEvent.Type === 2) {
        warningCounts.push(1);
    } else if (systemEvent.Type === 3) {
        errorCounts.push(1);
    }

    // Keep the chart limited to the last N data points (optional)
    if (labels.length > 60) {  // Limit to 60 points (e.g., last 60 minutes)
        labels.shift();
        if (eventCounts.length > 60) eventCounts.shift();
        if (warningCounts.length > 60) warningCounts.shift();
        if (errorCounts.length > 60) errorCounts.shift();
    }

    // Update chart data
    chart.data.labels = labels;
    chart.data.datasets[0].data = eventCounts;
    chart.data.datasets[1].data = warningCounts;
    chart.data.datasets[2].data = errorCounts;

    // Redraw the chart with the new data
    chart.update();
}

// SignalR connection initialization
document.addEventListener("DOMContentLoaded", function () {
    const hubConnection = new signalR.HubConnectionBuilder()
        .withUrl("/loghub")
        .build();

    // Start the connection
    hubConnection.start()
        .then(() => {
            console.log("SignalR connection established.");
            setupSignalRListeners(hubConnection);
        })
        .catch(err => console.error("Error establishing SignalR connection:", err));
});
