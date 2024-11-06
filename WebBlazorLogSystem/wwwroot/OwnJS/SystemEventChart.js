var staticCharts = {};

function createStaticChart(chartType, canvasId, labels, eventCounts, warningCounts, errorCounts) {
    const ctx = document.getElementById(canvasId);
    if (!ctx) {
        console.error(`Canvas element with ID ${canvasId} not found!`);
        return;
    }

    // Destroy the existing chart instance if it exists
    if (staticCharts[canvasId]) {
        staticCharts[canvasId].destroy();
    }

    // Create the static chart instance with different types of data
    staticCharts[canvasId] = new Chart(ctx.getContext('2d'), {
        type: chartType,
        data: {
            labels: labels,
            datasets: [
                {
                    label: 'Events',
                    data: eventCounts,
                    borderColor: 'green',
                    backgroundColor: 'rgba(0, 128, 0, 0.5)',
                    fill: chartType === 'line' ? false : true,
                },
                {
                    label: 'Warnings',
                    data: warningCounts,
                    borderColor: 'orange',
                    backgroundColor: 'rgba(255, 165, 0, 0.5)',
                    fill: chartType === 'line' ? false : true,
                },
                {
                    label: 'Errors',
                    data: errorCounts,
                    borderColor: 'red',
                    backgroundColor: 'rgba(255, 0, 0, 0.5)',
                    fill: chartType === 'line' ? false : true,
                }
            ]
        },
        options: {
            responsive: true,
            scales: {
                x: {
                    title: { text: 'Date', display: true },
                    type: 'time',
                    time: { unit: 'day' }
                },
                y: {
                    title: { text: 'Count', display: true },
                    beginAtZero: true,
                    ticks: { stepSize: 1 }
                }
            }
        }
    });

    console.log(`Static chart created for canvas ID: ${canvasId} with type ${chartType}`);
}

// Example usage in Blazor:
// Call this function from Blazor with relevant data
// createStaticChart('line', 'myChartCanvas', labels, eventCounts, warningCounts, errorCounts);
