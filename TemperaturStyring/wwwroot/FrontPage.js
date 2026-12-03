// Chart initialization
const chartCanvas = document.getElementById("myChart");

if (!chartCanvas) {
    console.error("Canvas element #myChart was not found.");
} else if (typeof Chart === "undefined") {
    console.error("Chart.js did not load.");
} else {
    new Chart(chartCanvas, {
        type: "line",
        data: {
            labels: ["Mandag", "Tirsdag", "Onsdag", "Torsdag", "Fredag"],
            datasets: [
                {
                    label: "Indendørs temperatur",
                    data: [20, 21, 22, 21.5, 23],
                    borderColor: "red",
                    backgroundColor: "rgba(255, 0, 0, 0.1)",
                    tension: 0.3
                },
                {
                    label: "Udendørs temperatur",
                    data: [10, 11, 9, 12, 13],
                    borderColor: "blue",
                    backgroundColor: "rgba(0, 0, 255, 0.1)",
                    tension: 0.3
                }
            ]
        },
        options: {
            responsive: true,
            maintainAspectRatio: false
        }
    });
}

const form = document.getElementById("limitsForm");
const minInput = document.getElementById("minTemp");
const maxInput = document.getElementById("maxTemp");
const saveButton = document.getElementById("saveButton");
const message = document.getElementById("message");
const notificationRooms = document.getElementById("notificationRooms");
const temperatureFormat = new Intl.NumberFormat("da-DK", {
    maximumFractionDigits: 20
});
const notificationTimeFormat = new Intl.DateTimeFormat("da-DK", {
    dateStyle: "short",
    timeStyle: "medium"
});
const notificationRoomLists = new Map();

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

function addWindowNotification(roomName, action, clickedAt) {
    notificationRooms.querySelector(".notification-empty")?.remove();

    let notificationList = notificationRoomLists.get(roomName);

    if (!notificationList) {
        const roomSection = document.createElement("section");
        roomSection.className = "notification-room";

        const roomHeading = document.createElement("h3");
        roomHeading.textContent = roomName;

        notificationList = document.createElement("ul");
        notificationList.className = "notification-list";

        roomSection.append(roomHeading, notificationList);
        notificationRooms.append(roomSection);
        notificationRoomLists.set(roomName, notificationList);
    }

    const notification = document.createElement("li");
    notification.className = "notification-item";
    notification.innerHTML = `
        <time datetime="${clickedAt.toISOString()}">
            ${notificationTimeFormat.format(clickedAt)}
        </time>
        <span>Vinduet blev ${action}.</span>
    `;

    notificationList.prepend(notification);

    while (notificationList.children.length > 2) {
        notificationList.lastElementChild.remove();
    }
}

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

async function loadHeaterStatus() {
    try {
        const response = await fetch("/api/heater");

        if (!response.ok) {
            document.getElementById("heaterStatus").textContent =
                "Status kunne ikke hentes";
            return;
        }

        const heater = await response.json();

        document.getElementById("heaterStatus").textContent =
            heater.heaterStatus ? "Tændt" : "Slukket";

    } catch {
        document.getElementById("heaterStatus").textContent =
            "Status kunne ikke hentes";
    }
}

async function loadWindowStatus() {
    try {
        const response = await fetch("/api/window");

        if (!response.ok) {
            document.getElementById("windowStatus").textContent =
                "Status kunne ikke hentes";
            return;
        }

        const window = await response.json();

        document.getElementById("windowStatus").textContent =
            window.windowStatus ? "Åbent" : "Lukket";

    } catch {
        document.getElementById("windowStatus").textContent =
            "Status kunne ikke hentes";
    }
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
    const clickedAt = new Date();
    const action = windowIsOpen ? "lukket" : "åbnet";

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
        addWindowNotification("Stue", action, clickedAt);
        message.textContent = windowIsOpen ? "Vinduet er nu simuleret åbent." : "Vinduet er nu simuleret lukket.";
    } catch {
        message.textContent = "Vinduets status kunne ikke gemmes.";
    } finally {
        setSaving(false);
    }
});

loadThermometer();
loadHeaterStatus();
loadWindowStatus();

setInterval(loadHeaterStatus, 5000);
setInterval(loadWindowStatus, 5000);