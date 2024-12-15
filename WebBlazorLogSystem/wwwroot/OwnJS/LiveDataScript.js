var charts = {};
const maxDataPoints = 12; // Maks antal datapunkter på grafen

function logUpdateInfo(message) {
    const timestamp = new Date().toLocaleTimeString();
    console.log(`[${timestamp}] ${message}`);
}

function logChartState(canvasId) {
    const chart = charts[canvasId];
    if (!chart) {
        console.error(`[ERROR] Chart with ID ${canvasId} not found.`);
        return;
    }

    console.log(`[DEBUG] Current chart state for canvasId=${canvasId}:`);
    console.log(`- Total Labels: ${chart.data.labels.length}`);
    console.log(`- Labels: ${chart.data.labels}`);
    console.log(`- Events Data: ${chart.data.datasets[0].data}`);
    console.log(`- Warnings Data: ${chart.data.datasets[1].data}`);
    console.log(`- Errors Data: ${chart.data.datasets[2].data}`);
}

/**
 * Opretter en ny Chart.js graf baseret på historiske data.
 * Parametre:
 *  - type: f.eks. 'line'
 *  - canvasId: ID på canvas elementet
 *  - labels: Liste af tidslabels (f.eks. ["01:30","01:31",...])
 *  - eventData, warningData, errorData: Arrays med historiske datapunkter
 *  - showEvents, showWarnings, showErrors: boolean for om de enkelte typer skal vises
 *  - intervalMinutes: Hvilket interval data repræsenterer (til debugging/logging)
 */
function createChart(type, canvasId, labels, eventData, warningData, errorData, showEvents, showWarnings, showErrors, intervalMinutes) {
    var ctx = document.getElementById(canvasId);
    if (!ctx) {
        console.error(`Canvas element with ID ${canvasId} not found!`);
        return;
    }

    // Hvis der allerede findes et chart med dette ID, ødelæg det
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
            hidden: !showEvents // Styr synligheden baseret på showEvents
        },
        {
            label: 'Warnings',
            data: warningData,
            backgroundColor: '#ffc107',
            borderColor: '#ffc107',
            borderWidth: 1,
            fill: false,
            hidden: !showWarnings // Styr synligheden baseret på showWarnings
        },
        {
            label: 'Errors',
            data: errorData,
            backgroundColor: '#dc3545',
            borderColor: '#dc3545',
            borderWidth: 1,
            fill: false,
            hidden: !showErrors // Styr synligheden baseret på showErrors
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

    logUpdateInfo(`Chart initialized for canvas ID: ${canvasId} with type ${type} and interval ${intervalMinutes} minutes`);
    logChartState(canvasId);
}

function deleteChart(chartId) {
    if (charts[chartId]) {
        charts[chartId].destroy();
        delete charts[chartId];
    }
}

/**
 * Opdaterer chart data med nye SignalR-opdateringer.
 * Parametre:
 *  - chartId: ID på canvas-elementet hvor chartet er placeret.
 *  - update: Objekt indeholdende bl.a. intervalStart (string med ISO-dato), type (int), count (int)
 *  - intervalMinutes: det interval der arbejdes med (bruges evt. til logging)
 *  - showEvents, showWarnings, showErrors: boolske værdier der afgør om datasettene er synlige.
 *
 * Denne funktion:
 * 1. Parser intervalStart til en dato.
 * 2. Genererer en label (HH:mm) baseret på datoen.
 * 3. Hvis label ikke findes, tilføjes en ny label + 0 til alle datasets.
 * 4. Opdaterer det relevante dataset med den nye count.
 * 5. Begrænser antallet af datapunkter til maxDataPoints.
 * 6. Opdaterer chartet.
 * 
 * Bemærk: Vi ændrer ikke hidden-status her, da det styres ved oprettelse.
 * Hvis du vil ændre visningen dynamisk undervejs, skal du kalde createChart igen 
 * eller tilføje en separat funktion, der opdaterer hidden-egenskaben på datasets.
 */
function updateChartData(chartId, update, intervalMinutes, showEvents, showWarnings, showErrors) {
    console.log('updateChartData called with:', update); // Debug

    const chart = charts[chartId];
    if (!chart) {
        console.warn(`[WARN] Chart with ID ${chartId} not found. Skipping update.`);
        return;
    }

    if (!update || !update.intervalStart) {
        console.error('[ERROR] Update object is missing intervalStart or is undefined:', update);
        return;
    }

    let dt = new Date(update.intervalStart);
    if (isNaN(dt.getTime())) {
        // Prøv med 'Z' hvis parsing fejler
        dt = new Date(update.intervalStart + 'Z');
    }

    if (isNaN(dt.getTime())) {
        console.error(`[ERROR] Unable to parse intervalStart='${update.intervalStart}' as a valid date.`);
        return;
    }

    const intervalLabel = dt.toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' });

    let labelIndex = chart.data.labels.indexOf(intervalLabel);
    if (labelIndex === -1) {
        // Tilføj ny label og 0 for alle datasets
        chart.data.labels.push(intervalLabel);
        labelIndex = chart.data.labels.length - 1;
        chart.data.datasets[0].data.push(0); // Events
        chart.data.datasets[1].data.push(0); // Warnings
        chart.data.datasets[2].data.push(0); // Errors

        // Fjern ældste data hvis vi har for mange datapunkter
        if (chart.data.labels.length > maxDataPoints) {
            console.log(`[DEBUG] Removing oldest data point for chartId=${chartId} to maintain max of ${maxDataPoints} points.`);
            chart.data.labels.shift();
            chart.data.datasets.forEach(dataset => dataset.data.shift());
            // Opdater labelIndex efter shift
            labelIndex = chart.data.labels.indexOf(intervalLabel);
        }
    }

    // Opdater dataset baseret på typen
    if (update.type === 1 && showEvents) {
        chart.data.datasets[0].data[labelIndex] = update.count;
    } else if (update.type === 2 && showWarnings) {
        chart.data.datasets[1].data[labelIndex] = update.count;
    } else if (update.type === 3 && showErrors) {
        chart.data.datasets[2].data[labelIndex] = update.count;
    }

    chart.update();
    logUpdateInfo(`Chart ${chartId} updated with new data for ${intervalLabel}.`);
    logChartState(chartId);
}
