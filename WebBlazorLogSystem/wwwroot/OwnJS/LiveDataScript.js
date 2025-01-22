var charts = {};
const maxDataPoints = 12; // Maximum number of data points per chart

/**
 * Logs a timestamped message to the console (for debugging).
 */
function logUpdateInfo(message) {
    const timestamp = new Date().toLocaleTimeString();
    console.log(`[${timestamp}] ${message}`);
}

/**
 * Logs the current chart labels & dataset values to the console (for debugging).
 */
function logChartState(canvasId) {
    const chart = charts[canvasId];
    if (!chart) {
        console.error(`[ERROR] Chart with ID='${canvasId}' not found in 'charts' object.`);
        return;
    }

    console.log(`[DEBUG] Chart '${canvasId}' has ${chart.data.labels.length} labels:`, chart.data.labels);
    chart.data.datasets.forEach(ds => {
        // If ds.hidden is never set, it might show undefined; that's normal if we never hide it
        console.log(`   Dataset '${ds.label}' (hidden=${ds.hidden}): ${ds.data}`);
    });
}

/**
 * Creates a new Chart.js instance for the given canvasId, building ONLY
 * the datasets that the user selected (showEvents, showWarnings, showErrors).
 *
 * This is the "Not Created at All" approach:
 *  - If showEvents=false, no 'Events' dataset is even pushed.
 *  - If showWarnings=false, no 'Warnings' dataset is pushed.
 *  - If showErrors=false, no 'Errors' dataset is pushed.
 */
function createChart(
    chartType,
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
        console.error(`[ERROR] Canvas element '${canvasId}' not found in DOM.`);
        return;
    }

    // If there's an existing chart, destroy it before re-creating
    if (charts[canvasId]) {
        charts[canvasId].destroy();
    }

    // Build only the datasets we need
    const datasets = [];
    if (showEvents) {
        datasets.push({
            label: 'Events',
            data: eventData,
            backgroundColor: '#28a745', // green
            borderColor: '#28a745',
            borderWidth: 1,
            fill: false
        });
    }
    if (showWarnings) {
        datasets.push({
            label: 'Warnings',
            data: warningData,
            backgroundColor: '#ffc107', // yellow
            borderColor: '#ffc107',
            borderWidth: 1,
            fill: false
        });
    }
    if (showErrors) {
        datasets.push({
            label: 'Errors',
            data: errorData,
            backgroundColor: '#dc3545', // red
            borderColor: '#dc3545',
            borderWidth: 1,
            fill: false
        });
    }

    // Create the Chart.js instance
    charts[canvasId] = new Chart(ctx.getContext('2d'), {
        type: chartType,
        data: {
            labels: labels,
            datasets: datasets
        },
        options: {
            responsive: true,
            maintainAspectRatio: false,
            scales: {
                x: {
                    title: { text: 'Time', display: true }
                },
                y: {
                    title: { text: 'Event Count', display: true },
                    beginAtZero: true,
                    min: 0
                }
            }
        }
    });

    logUpdateInfo(
        `Chart created for canvas='${canvasId}' (type='${chartType}', interval=${intervalMinutes}min).`
    );
    logChartState(canvasId);
}

/**
 * Deletes (destroys) the chart with the given chartId if it exists
 */
function deleteChart(chartId) {
    if (charts[chartId]) {
        charts[chartId].destroy();
        delete charts[chartId];
        console.log(`[INFO] Chart with ID='${chartId}' has been deleted.`);
    } else {
        console.warn(`[WARN] Attempted to delete chartId='${chartId}' but none was found.`);
    }
}

/**
 * Updates an existing chart with a new data point from SignalR. We look for
 * the correct dataset by label (Events, Warnings, or Errors) if it exists.
 *
 * - If showEvents=false (and the user didn't create that dataset), there's no 'Events' dataset to update.
 * - Same for Warnings/Errors.
 */
function updateChartData(chartId, update, intervalMinutes, showEvents, showWarnings, showErrors) {
    const chart = charts[chartId];
    if (!chart) {
        console.warn(`[WARN] Chart with ID='${chartId}' not found in 'charts' object. Skipping update.`);
        return;
    }

    if (!update || !update.intervalStart) {
        console.error('[ERROR] Update object is missing "intervalStart":', update);
        return;
    }

    // Parse the intervalStart as a Date
    let dt = new Date(update.intervalStart);
    if (isNaN(dt.getTime())) {
        dt = new Date(update.intervalStart + 'Z'); // try appending 'Z' if missing
    }
    if (isNaN(dt.getTime())) {
        console.error(`[ERROR] Unable to parse intervalStart='${update.intervalStart}'.`);
        return;
    }

    // We'll label the X-axis as HH:MM
    const intervalLabel = dt.toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' });

    // See if this label already exists
    let labelIndex = chart.data.labels.indexOf(intervalLabel);
    if (labelIndex === -1) {
        // Add new label, and push 0 for each existing dataset
        chart.data.labels.push(intervalLabel);
        chart.data.datasets.forEach(ds => ds.data.push(0));
        labelIndex = chart.data.labels.length - 1;

        // If we exceed maxDataPoints, remove the oldest data point
        if (chart.data.labels.length > maxDataPoints) {
            console.log(
                `[DEBUG] Removing oldest data point to keep at most ${maxDataPoints} points in chart='${chartId}'.`
            );
            chart.data.labels.shift();
            chart.data.datasets.forEach(ds => ds.data.shift());
            labelIndex = chart.data.labels.indexOf(intervalLabel);
        }
    }

    // Decide which dataset label we want to update
    let datasetLabel = null;
    if (update.type === 1 && showEvents) {
        datasetLabel = 'Events';
    } else if (update.type === 2 && showWarnings) {
        datasetLabel = 'Warnings';
    } else if (update.type === 3 && showErrors) {
        datasetLabel = 'Errors';
    }

    // If we don't have a dataset for that type, skip
    if (!datasetLabel) {
        console.log(`[INFO] Chart='${chartId}' is not configured for type=${update.type}. Skipping update.`);
        return;
    }

    // Find the dataset in the chart by label
    const datasetIndex = chart.data.datasets.findIndex(ds => ds.label === datasetLabel);
    if (datasetIndex === -1) {
        // That dataset does not exist if user didn't create it
        console.log(`[INFO] Chart='${chartId}' has no dataset labeled='${datasetLabel}'. Skipping update.`);
        return;
    }

    // Update the data point
    chart.data.datasets[datasetIndex].data[labelIndex] = update.count;
    chart.update();

    logUpdateInfo(
        `Chart='${chartId}' updated (type=${update.type}, label='${intervalLabel}', count=${update.count}).`
    );
    logChartState(chartId);
}
