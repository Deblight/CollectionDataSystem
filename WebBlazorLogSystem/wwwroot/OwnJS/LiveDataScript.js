var charts = {};
const maxDataPoints = 12; // Maximum number of data points to keep per chart

/**
 * Logs a timestamped message for debugging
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
    console.log(`[DEBUG] Chart '${canvasId}' has ${chart.data.labels.length} labels:`);
    console.log(`   Labels: ${chart.data.labels}`);
    chart.data.datasets.forEach(ds => {
        console.log(`   Dataset '${ds.label}': ${ds.data}`);
    });
}

 
 //* APPROACH A: Omit the dataset entirely if showEvents=false
 //* -------------------------------------------------------
 //* If you ONLY want to create a dataset if the user checked it
 //* at creation time, uncomment this approach and comment out Approach B.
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
        console.error(`[ERROR] Canvas element '${canvasId}' not found in DOM.`);
        return;
    }

    // Destroy existing chart if it exists
    if (charts[canvasId]) {
        charts[canvasId].destroy();
    }

    // Create only the selected datasets
    const datasets = [];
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

    logUpdateInfo(`Chart created (Approach A) for canvas='${canvasId}' (interval=${intervalMinutes} min).`);
    logChartState(canvasId);
}


/* 
 * APPROACH B: Always create all three datasets, but hide them if user unchecks
 * ----------------------------------------------------------------------------
 * If you prefer to keep the dataset in the chart (so it can be toggled on/off
 * without re-creating the chart), comment out Approach A above and use this
 * approach. 
 * 
 * In this approach, "showEvents" just sets "hidden: !showEvents" so the dataset 
 * is either visible or invisible. The user can also hide/unhide by clicking the 
 * dataset label in the legend (Chart.js default behavior). 
// */
//function createChart(
//    type,
//    canvasId,
//    labels,
//    eventData,
//    warningData,
//    errorData,
//    showEvents,
//    showWarnings,
//    showErrors,
//    intervalMinutes
//) {
//    const ctx = document.getElementById(canvasId);
//    if (!ctx) {
//        console.error(`[ERROR] Canvas element '${canvasId}' not found in DOM.`);
//        return;
//    }

//    // Destroy existing chart if it exists
//    if (charts[canvasId]) {
//        charts[canvasId].destroy();
//    }

//    // Always create all 3 datasets, but hide the ones user didn't want
//    const datasets = [
//        {
//            label: 'Events',
//            data: eventData,
//            backgroundColor: '#28a745',
//            borderColor: '#28a745',
//            borderWidth: 1,
//            fill: false,
//            hidden: !showEvents // if showEvents=false, hidden=true
//        },
//        {
//            label: 'Warnings',
//            data: warningData,
//            backgroundColor: '#ffc107',
//            borderColor: '#ffc107',
//            borderWidth: 1,
//            fill: false,
//            hidden: !showWarnings
//        },
//        {
//            label: 'Errors',
//            data: errorData,
//            backgroundColor: '#dc3545',
//            borderColor: '#dc3545',
//            borderWidth: 1,
//            fill: false,
//            hidden: !showErrors
//        }
//    ];

//    charts[canvasId] = new Chart(ctx.getContext('2d'), {
//        type: type,
//        data: {
//            labels: labels,
//            datasets: datasets
//        },
//        options: {
//            responsive: true,
//            maintainAspectRatio: false,
//            scales: {
//                x: {
//                    title: { text: 'Time', display: true }
//                },
//                y: {
//                    title: { text: 'Event Count', display: true },
//                    beginAtZero: true,
//                    min: 0
//                }
//            }
//        }
//    });

//    logUpdateInfo(`Chart created (Approach B) for canvas='${canvasId}' (interval=${intervalMinutes} min).`);
//    logChartState(canvasId);
//}

/**
 * Deletes a chart by canvasId (chartId) if it exists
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
 * Updates an existing chart with new data from SignalR. 
 * We look up the correct dataset by label (Events, Warnings, Errors) 
 * depending on the update.type = 1,2,3. 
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

    // Convert update.intervalStart to a Date
    let dt = new Date(update.intervalStart);
    if (isNaN(dt.getTime())) {
        dt = new Date(update.intervalStart + 'Z'); // try appending 'Z' if missing timezone
    }
    if (isNaN(dt.getTime())) {
        console.error(`[ERROR] Unable to parse intervalStart='${update.intervalStart}'.`);
        return;
    }

    const intervalLabel = dt.toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' });

    // Check if that label is already in the chart
    let labelIndex = chart.data.labels.indexOf(intervalLabel);
    if (labelIndex === -1) {
        // Add a new label and 0 for each dataset
        chart.data.labels.push(intervalLabel);
        chart.data.datasets.forEach(ds => ds.data.push(0));
        labelIndex = chart.data.labels.length - 1;

        // If we exceed our max data points, remove the oldest
        if (chart.data.labels.length > maxDataPoints) {
            console.log(`[DEBUG] Removing oldest data to maintain max ${maxDataPoints} points for chart='${chartId}'.`);
            chart.data.labels.shift();
            chart.data.datasets.forEach(ds => ds.data.shift());
            labelIndex = chart.data.labels.indexOf(intervalLabel);
        }
    }

    // Decide which dataset label we should update
    let datasetLabel = null;
    if (update.type === 1 && showEvents) {
        datasetLabel = 'Events';
    } else if (update.type === 2 && showWarnings) {
        datasetLabel = 'Warnings';
    } else if (update.type === 3 && showErrors) {
        datasetLabel = 'Errors';
    }

    if (!datasetLabel) {
        // If the user didn't select that type or doesn't have that dataset, skip
        console.log(`[INFO] Chart='${chartId}' not configured for type=${update.type}; skipping update.`);
        return;
    }

    // Find the dataset index by label
    const datasetIndex = chart.data.datasets.findIndex(ds => ds.label === datasetLabel);
    if (datasetIndex === -1) {
        console.log(`[INFO] Chart='${chartId}' has no dataset labeled='${datasetLabel}'; skipping update.`);
        return;
    }

    // Update the correct data point
    chart.data.datasets[datasetIndex].data[labelIndex] = update.count;
    chart.update();

    logUpdateInfo(`Chart='${chartId}' updated (type=${update.type}, label='${intervalLabel}', count=${update.count}).`);
    logChartState(chartId);
}
