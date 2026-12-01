// Chart initialization
const chartCanvas = document.getElementById("myChart");
let temperatureChart;

if (chartCanvas && typeof Chart !== "undefined") {
    temperatureChart = new Chart(chartCanvas, {
        type: "line",
        data: {
            labels: [],
            datasets: [{
                label: "Indendørs temperatur (°C)",
                data: [],
                borderColor: "red",
                backgroundColor: "rgba(255, 0, 0, 0.1)",
                tension: 0.3
            }]
        },
        options: {
            responsive: true,
            maintainAspectRatio: false
        }
    });
}

async function loadReadings() {
    if (!thermometerId || !temperatureChart) return;

    try {
        const response = await fetch(
            `/api/thermometers/${thermometerId}/readings`
        );
        if (!response.ok) return;

        const readings = await response.json();
        temperatureChart.data.labels = readings.map(
            reading => new Date(reading.timestamp).toLocaleString("da-DK")
        );
        temperatureChart.data.datasets[0].data = readings.map(
            reading => reading.temperature
        );
        temperatureChart.update();
    } catch (error) {
        console.error("Could not load temperature readings.", error);
    }
}



const form = document.getElementById("limitsForm");
const minInput = document.getElementById("minTemp");
const maxInput = document.getElementById("maxTemp");
const saveButton = document.getElementById("saveButton");
const message = document.getElementById("message");
const temperatureFormat = new Intl.NumberFormat("da-DK", {
    maximumFractionDigits: 20
});

const heatingPanel = document.createElement("section");
heatingPanel.className = "us04-heating-panel";
heatingPanel.hidden = true;
heatingPanel.setAttribute("aria-labelledby", "us04-heating-heading");
heatingPanel.innerHTML = `
    <h2 id="us04-heating-heading">Automatisk varme</h2>
    <dl class="heating-readings">
        <div>
            <dt>Aktuel temperatur</dt>
            <dd id="us04-current-temperature"></dd>
        </div>
        <div>
            <dt>Ønsket minimum</dt>
            <dd id="us04-desired-temperature"></dd>
        </div>
    </dl>
    <dl class="heating-status">
        <div>
            <dt>Varme</dt>
            <dd id="us04-heater-state"></dd>
        </div>
        <div>
            <dt>Vindue</dt>
            <dd id="us04-window-state"></dd>
        </div>
    </dl>
    <p class="heating-explanation"></p>
    <button type="button" class="window-button" id="us04-simulate-window"></button>
`;

form.before(heatingPanel);

const currentTemperature = heatingPanel.querySelector("#us04-current-temperature");
const desiredTemperature = heatingPanel.querySelector("#us04-desired-temperature");
const heaterState = heatingPanel.querySelector("#us04-heater-state");
const windowState = heatingPanel.querySelector("#us04-window-state");
const explanation = heatingPanel.querySelector(".heating-explanation");
const simulateWindow = heatingPanel.querySelector("#us04-simulate-window");

let thermometerId;
let windowIsOpen;

function showHeating(thermometer) {
    thermometerId = thermometer.thermometerId;
    windowIsOpen = thermometer.windowOpen;
    currentTemperature.textContent = `${temperatureFormat.format(thermometer.currentTemp)} °C`;
    desiredTemperature.textContent = `${temperatureFormat.format(thermometer.minTemp)} °C`;
    heaterState.textContent = thermometer.heaterOn ? "Tændt" : "Slukket";
    heaterState.classList.toggle("heating-state-active", thermometer.heaterOn);
    windowState.textContent = windowIsOpen ? "Åbent" : "Lukket";
    windowState.classList.toggle("heating-state-active", windowIsOpen);

    if (windowIsOpen) {
        explanation.textContent = "Det åbne vindue holder varmen slukket.";
    } else if (thermometer.heaterOn) {
        explanation.textContent = "Varmen er tændt, fordi temperaturen er under det ønskede minimum.";
    } else {
        explanation.textContent = "Det ønskede minimum er nået.";
    }

    simulateWindow.textContent = windowIsOpen ? "Simulér, at vinduet lukkes" : "Simulér, at vinduet åbnes";
}

function showThermometer(thermometer) {
    showHeating(thermometer);
    minInput.value = thermometer.minTemp;
    maxInput.value = thermometer.maxTemp;
}

function setSaving(isSaving) {
    saveButton.disabled = isSaving;
    simulateWindow.disabled = isSaving;
}


async function loadThermometer() {
    try {
        const response = await fetch("/api/Thermometer");

        if (!response.ok) {
            message.textContent = "Termometeret kunne ikke hentes.";
            return;
        }

        const [thermometer] = await response.json();

        if (!thermometer) {
            message.textContent = "Der er endnu ikke oprettet et termometer.";
            return;
        }

        showThermometer(thermometer);
        heatingPanel.hidden = false;
        form.hidden = false;
        form.style.removeProperty("display");
    } catch {
        message.textContent = "Termometeret kunne ikke hentes.";
    }
}

form.addEventListener("submit", async event => {
    event.preventDefault();

    if (saveButton.disabled) {
        return;
    }

    const minTemp = minInput.valueAsNumber;
    const maxTemp = maxInput.valueAsNumber;

    if (minTemp >= maxTemp) {
        message.textContent = "Den nedre grænse skal være mindre end den øvre.";
        return;
    }

    setSaving(true);
    message.textContent = "";

    try {
        const response = await fetch(`/api/Thermometer/${thermometerId}/limits`, {
            method: "PUT",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({ minTemp, maxTemp })
        });

        if (!response.ok) {
            const contentType = response.headers.get("content-type") ?? "";
            message.textContent =
                response.status === 400 && contentType.startsWith("text/plain")
                    ? await response.text()
                    : "Temperaturgrænserne kunne ikke gemmes.";
            return;
        }

        showThermometer(await response.json());
        message.textContent = "Temperaturgrænserne er gemt.";
    } catch {
        message.textContent = "Temperaturgrænserne kunne ikke gemmes.";
    } finally {
        setSaving(false);
    }
});

simulateWindow.addEventListener("click", async () => {
    setSaving(true);
    message.textContent = "";

    try {
        const response = await fetch(`/api/Thermometer/${thermometerId}/window-status`, {
            method: "PUT",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({ isOpen: !windowIsOpen })
        });

        if (response.status === 401 || response.status === 403) {
            message.textContent = "Log ind igen for at ændre vinduets status.";
            return;
        }

        if (!response.ok) {
            message.textContent = "Vinduets status kunne ikke gemmes.";
            return;
        }

        showHeating(await response.json());
        message.textContent = windowIsOpen ? "Vinduet er nu simuleret åbent." : "Vinduet er nu simuleret lukket.";
    } catch {
        message.textContent = "Vinduets status kunne ikke gemmes.";
    } finally {
        setSaving(false);
    }
});

async function loadRooms() {
    try {
        const response = await fetch("/api/room");

        if (!response.ok) {
            document.getElementById("roomsContainer").textContent =
                "Rummene kunne ikke hentes.";
            return;
        }

        const rooms = await response.json();

        const container = document.getElementById("roomsContainer");

        container.innerHTML = "";

        if (rooms.length === 0) {
            container.textContent = "Der er endnu ikke oprettet nogen rum.";
            return;
        }

        rooms.forEach(room => {
            const roomCard = document.createElement("section");
            roomCard.className = "room-card";

            const heading = document.createElement("h2");
            heading.textContent = room.name;

            roomCard.appendChild(heading);

            const temperature = document.createElement("p");
            temperature.className = "room-temperature";

            temperature.textContent = room.thermometer
                ? `${temperatureFormat.format(room.thermometer.currentTemp)} °C`
                : "Intet termometer tilknyttet";

            roomCard.appendChild(temperature);

            const heaterStatus = document.createElement("p");
            heaterStatus.className = "device-status-item";


            heaterStatus.textContent = room.heater
                ? `Varme: ${room.heater.heaterStatus ? "Tændt" : "Slukket"}`
                : "Intet varmeelement tilknyttet";

            

            const windowStatus = document.createElement("p");
            windowStatus.className = "device-status-item";

            windowStatus.textContent = room.window
                ? `Vindue: ${room.window.windowStatus ? "Åbent" : "Lukket"}`
                : "Intet vindue tilknyttet";

            const statusGrid = document.createElement("div");
            statusGrid.className = "device-status-grid";

            statusGrid.appendChild(heaterStatus);
            statusGrid.appendChild(windowStatus);

            roomCard.appendChild(statusGrid);

            container.appendChild(roomCard);
        }); 

    } catch (error) {
        console.error(error);

        document.getElementById("roomsContainer").textContent =
            "Rummene kunne ikke hentes.";
    } 
}

async function loadReadings() {
    if (!thermometerId || !temperatureChart) return;

    try {
        const response = await fetch(
            `/api/thermometers/${thermometerId}/readings`
        );
        if (!response.ok) return;

        const readings = await response.json();
        temperatureChart.data.labels = readings.map(
            reading => new Date(reading.timestamp).toLocaleString("da-DK")
        );
        temperatureChart.data.datasets[0].data = readings.map(
            reading => reading.temperature
        );
        temperatureChart.update();
    } catch (error) {
        console.error("Could not load temperature readings.", error);
    }
}

loadThermometer().then(loadReadings);
setInterval(loadReadings, 5000);

loadRooms();
setInterval(loadRooms, 5000);