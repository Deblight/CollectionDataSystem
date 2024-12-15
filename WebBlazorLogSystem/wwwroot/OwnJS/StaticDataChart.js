function createChart(type, canvasId, labels, eventData, warningData, errorData, showEvents, showWarnings, showErrors) {
    console.log("Creating chart with data:");
    console.log("Labels (X-Axis):", labels);
    console.log("Event Data (Y-Axis - Events):", eventData);
    console.log("Warning Data (Y-Axis - Warnings):", warningData);
    console.log("Error Data (Y-Axis - Errors):", errorData);

    var ctx = document.getElementById(canvasId);
    console.log(`Canvas element for ID ${canvasId}:`, ctx);

    if (!ctx) {
        console.error(`Canvas element with ID ${canvasId} not found!`);
        return;
    }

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

    charts[canvasId] = new Chart(ctx.getContext('2d'), {
        type: type,
        data: {
            labels: labels,
            datasets: datasets
        },
        options: {
            responsive: true,
            maintainAspectRatio: false,
            scales: {
                x: { title: { text: 'Time', display: true } },
                y: {
                    title: { text: 'Event Count', display: true },
                    beginAtZero: true,
                    min: 0
                }
            }
        }
    });

    console.log(`Chart initialized for canvas ID: ${canvasId}`);
}



function deleteChart(chartId) {
    if (charts[chartId]) {
        charts[chartId].destroy();
        delete charts[chartId];
    }
}
