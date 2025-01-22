var charts = {};
const maxDataPoints = 12; // Maximum number of data points to keep per chart

/**
 * Simple logger with timestamps
 */
function logUpdateInfo(message) {
    const timestamp = new Date().toLocaleTimeString();
    console.log(`[${timestamp}] ${message}`);
}

/**
 * Logs the chart's current labels & each dataset's data for debugging
 */
function logChartState(canvasId) {
    const chart = charts[canvasId];
    if (!chart) {
        console.error(`[ERROR] Chart with ID='${canvasId}' not found in 'charts' object.`);
        return;
    }
    console.log(`[DEBUG] Chart '${canvasId}' has ${chart.data.labels.length} labels:`, chart.data.labels);
    chart.data.datasets.forEach(ds => {
        console.log(`   Dataset '${ds.label}' (hidden=${ds.hidden}): ${ds.data}`);
    });
}

/**
 * Creates a new (or re-creates an existing) Chart.js instance for the given canvasId.
 *
 * APPROACH C:
 * - Always creates all 3 datasets (Events, Warnings, Errors).
 * - If showEvents=false, we manually hide the "Events" dataset after creation.
 * - Same logic for warnings/errors. That simulates the user having clicked on the legend
 *   to hide that dataset, so no line is visible.
 */
function createChart(
    type,
    canvasId,
    labels,
    eventData,
    warningData,
    errorData,
    showEvents,
    showWarnings,
    showErrors,
    intervalMinutes
) {
    const ctx = document.getElementById(canvasId);
    if (!ctx) {
        console.error(`[ERROR] Canvas '${canvasId}' not found in DOM.`);
        return;
    }

    // Destroy existing chart if it exists
    if (charts[canvasId]) {
        charts[canvasId].destroy();
    }

    // Always build all 3 datasets, so the user can re-enable them if needed
    const datasets = [
        {
            label: 'Events',
            data: eventData,
            backgroundColor: '#28a745', // green
            borderColor: '#28a745',
            borderWidth: 1,
            fill: false
        },
        {
            label: 'Warnings',
            data: warningData,
            backgroundColor: '#ffc107', // yellow
            borderColor: '#ffc107',
            borderWidth: 1,
            fill: false
        },
        {
            label: 'Errors',
            data: errorData,
            backgroundColor: '#dc3545', // red
            borderColor: '#dc3545',
            borderWidth: 1,
            fill: false
        }
    ];

    // Create the chart
    const newChart = new Chart(ctx.getContext('2d'), {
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
                y: { title: { text: 'Event Count', display: true }, beginAtZero: true, min: 0 }
            }
        }
    });

    // Store in our global dictionary
    charts[canvasId] = newChart;

    // Now forcibly "hide" the unwanted datasets (simulating a user legend-click)
    // so the line won't appear.
    // We'll update the chart after each hide toggle.
    if (!showEvents) {
        hideDatasetByLabel(newChart, 'Events');
    }
    if (!showWarnings) {
        hideDatasetByLabel(newChart, 'Warnings');
    }
    if (!showErrors) {
        hideDatasetByLabel(newChart, 'Errors');
    }
    newChart.update();

    logUpdateInfo(`Chart created for canvas='${canvasId}' (interval=${intervalMinutes} min).`);
    logChartState(canvasId);
}

/**
 * A helper function that finds a dataset by label and hides it (like a legend click).
 */
function hideDatasetByLabel(chart, label) {
    const dsIndex = chart.data.datasets.findIndex(ds => ds.label === label);
    if (dsIndex < 0) {
        console.warn(`[WARN] No dataset labeled '${label}' found. Can't hide it.`);
        return;
    }
    // Tells Chart.js to hide this dataset
    chart.getDatasetMeta(dsIndex).hidden = true;
    logUpdateInfo(`[INFO] Forcibly hiding dataset='${label}'.`);
}

/**
 * Deletes/destroys a chart if it exists
 */
function deleteChart(chartId) {
    if (charts[chartId]) {
        charts[chartId].destroy();
        delete charts[chartId];
        console.log(`[INFO] Chart with ID='${chartId}' deleted.`);
    } else {
        console.warn(`[WARN] Attempt to delete chartId='${chartId}' but none was found.`);
    }
}

/**
 * Updates an existing chart with new data from SignalR. We'll only
 * update the dataset if it's not hidden in code (the user can re-show it).
 */
function updateChartData(chartId, update, intervalMinutes, showEvents, showWarnings, showErrors) {
    const chart = charts[chartId];
    if (!chart) {
        console.warn(`[WARN] Chart with ID='${chartId}' not found. Skipping update.`);
        return;
    }

    if (!update || !update.intervalStart) {
        console.error('[ERROR] Update missing "intervalStart":', update);
        return;
    }

    // Parse the date/time
    let dt = new Date(update.intervalStart);
    if (isNaN(dt.getTime())) {
        dt = new Date(update.intervalStart + 'Z');
    }
    if (isNaN(dt.getTime())) {
        console.error(`[ERROR] Can't parse intervalStart='${update.intervalStart}'.`);
        return;
    }

    const intervalLabel = dt.toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' });
    let labelIndex = chart.data.labels.indexOf(intervalLabel);

    // If new label, add it
    if (labelIndex === -1) {
        chart.data.labels.push(intervalLabel);
        chart.data.datasets.forEach(ds => ds.data.push(0));
        labelIndex = chart.data.labels.length - 1;

        // Trim oldest data if we exceed max
        if (chart.data.labels.length > maxDataPoints) {
            chart.data.labels.shift();
            chart.data.datasets.forEach(ds => ds.data.shift());
            labelIndex = chart.data.labels.indexOf(intervalLabel);
        }
    }

    // Decide which dataset label to update
    let datasetLabel = null;
    if (update.type === 1 && showEvents) datasetLabel = 'Events';
    else if (update.type === 2 && showWarnings) datasetLabel = 'Warnings';
    else if (update.type === 3 && showErrors) datasetLabel = 'Errors';

    if (!datasetLabel) {
        console.log(`[INFO] Chart='${chartId}' not configured for type=${update.type}; skipping update.`);
        return;
    }

    // find the dataset by label
    const dsIndex = chart.data.datasets.findIndex(ds => ds.label === datasetLabel);
    if (dsIndex === -1) {
        console.log(`[INFO] Chart='${chartId}' has no dataset labeled='${datasetLabel}'; skipping update.`);
        return;
    }

    // Update the data
    chart.data.datasets[dsIndex].data[labelIndex] = update.count;
    chart.update();

    logUpdateInfo(`Chart='${chartId}' updated (type=${update.type}, label='${intervalLabel}', count=${update.count}).`);
    logChartState(chartId);
}
