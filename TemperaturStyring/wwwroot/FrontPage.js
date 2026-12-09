// Chart initialization
const chartCanvas = document.getElementById("myChart");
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

function renderNotifications(notifications) {
    notificationRooms.innerHTML = "";
    notificationRoomLists.clear();

    if (notifications.length === 0) {
        notificationRooms.innerHTML = '<p class="notification-empty">Ingen vindueshandlinger endnu.</p>';
        return;
    }

    for (const notification of notifications) {
        let notificationList = notificationRoomLists.get(notification.roomName);

        if (!notificationList) {
            const roomSection = document.createElement("section");
            roomSection.className = "notification-room";

            const roomHeading = document.createElement("h3");
            roomHeading.textContent = notification.roomName;

            notificationList = document.createElement("ul");
            notificationList.className = "notification-list";

            roomSection.append(roomHeading, notificationList);
            notificationRooms.append(roomSection);
            notificationRoomLists.set(notification.roomName, notificationList);
        }

        const notificationTime = new Date(notification.time);
        const notificationItem = document.createElement("li");
        notificationItem.className = "notification-item";
        notificationItem.innerHTML = `
            <time datetime="${notificationTime.toISOString()}">
                ${notificationTimeFormat.format(notificationTime)}
            </time>
            <span>Vinduet blev ${notification.action}.</span>
        `;

        notificationList.append(notificationItem);
    }
}

async function loadNotifications() {
    try {
        const response = await fetch("/api/Notification");

        if (response.ok) {
            renderNotifications(await response.json());
        }
    } catch (error) {
        console.error("Could not load notifications:", error);
    }
}

async function addWindowNotification(roomName, action) {
    const response = await fetch("/api/Notification", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ roomName, action })
    });

    if (!response.ok) {
        throw new Error("Notification could not be saved.");
    }

    renderNotifications(await response.json());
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
        await addWindowNotification("Stue", action);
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

            const deleteButton = document.createElement("button");
            deleteButton.className = "delete-room-button";
            deleteButton.type = "button";
            deleteButton.textContent = "🗑";
            deleteButton.title = "Slet rum";
            deleteButton.setAttribute("aria-label", `Slet ${room.name}`);

            deleteButton.addEventListener("click", async () => {
                if (!confirm(`Er du sikker på, at du vil slette ${room.name}?`)) {
                    return;
                }

                try {
                    const response = await fetch(`/api/room/${room.roomId}`, {
                        method: "DELETE"
                    });

                    if (response.status === 409) {
                        alert("Rummet kan ikke slettes, da det har tilknyttede enheder.");
                        return;
                    }

                    if (!response.ok) {
                        alert("Rummet kunne ikke slettes.");
                        return;
                    }

                    await loadRooms();

                } catch (error) {
                    console.error(error);
                    alert("Der opstod en fejl.");
                }
            });

            const roomHeader = document.createElement("div");
            roomHeader.className = "room-header";

            roomHeader.appendChild(heading);
            roomHeader.appendChild(deleteButton);

            roomCard.appendChild(roomHeader);

            const temperature = document.createElement("p");
            temperature.className = "room-temperature";

            temperature.textContent = room.thermometer
                ? `${temperatureFormat.format(room.thermometer.currentTemp)} °C`
                : "-"; 

            roomCard.appendChild(temperature);

            const heaterStatus = document.createElement("p");
            heaterStatus.className = "device-status-item";

            heaterStatus.innerHTML = room.heater
                ? `<span>Varme</span>
       <span class="${room.heater.heaterStatus ? "status-on" : "status-neutral"}">
           ${room.heater.heaterStatus ? "Tændt" : "Slukket"}
       </span>`
                : `<span>Varme</span>
   <span class="status-neutral">-</span>`; 

            const windowStatus = document.createElement("p");
            windowStatus.className = "device-status-item";

            windowStatus.innerHTML = room.window
                ? `<span>Vindue</span>
       <span class="${room.window.windowStatus ? "status-open" : "status-neutral"}">
           ${room.window.windowStatus ? "Åbent" : "Lukket"}
       </span>`
                : `<span>Vindue</span>
   <span class="status-neutral">-</span>`;  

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

let temperatureChart;

if (chartCanvas && typeof Chart !== "undefined") {
    temperatureChart = new Chart(chartCanvas, {
        type: "line",
        data: {
            labels: [],
            datasets: [{
                label: "Indendørs temperatur (°C)",
                data: [],
                borderColor: "#60A5FA",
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
    if (thermometerId == null) return;

    const co2Reading = document.getElementById("co2Reading");
    const co2Status = document.getElementById("co2Status");
    const highThresholdPpm = 1000;

    try {
        const response = await fetch(
            `/api/thermometers/${thermometerId}/readings`
        );

        if (!response.ok) {
            throw new Error(`Readings request failed: ${response.status}`);
        }

        const readings = await response.json();

        if (readings.length === 0) {
            co2Reading.textContent = "No readings yet.";
            co2Status.textContent = "";
            return;
        }

        const latest = readings[readings.length - 1];

        if (latest.co2Ppm == null) {
            co2Reading.textContent = "No CO₂ value in the latest reading.";
            co2Status.textContent = "";
            co2Status.classList.remove("co2-status-high", "co2-status-normal");
        } else {
            const isHigh = latest.co2Ppm > highThresholdPpm;

            co2Reading.textContent =
                `${temperatureFormat.format(latest.co2Ppm)} ppm`;
            co2Status.textContent = isHigh
                ? `Too high (above ${highThresholdPpm} ppm)`
                : "Within normal range";

            co2Status.classList.toggle("co2-status-high", isHigh);
            co2Status.classList.toggle("co2-status-normal", !isHigh);
        }

        if (temperatureChart) {
            temperatureChart.data.labels = readings.map(
                reading => new Date(reading.timestamp).toLocaleString("da-DK")
            );
            temperatureChart.data.datasets[0].data = readings.map(
                reading => reading.temperature
            );
            temperatureChart.update();
        }
    } catch (error) {
        console.error("Could not load readings.", error);
        co2Reading.textContent = "CO₂ reading unavailable.";
        co2Status.textContent = "";
    }
}
// Weather display
async function loadCurrentWeather() {
    try {
        const latitude = 55.6411;   // Roskilde
        const longitude = 12.0795;  // Roskilde

        const response = await fetch(`/api/weather/current?latitude=${latitude}&longitude=${longitude}`);

        if (!response.ok) return;

        const weather = await response.json();

        const weatherContainer = document.getElementById('weatherContainer');
        if (weatherContainer) {
            weatherContainer.innerHTML = `
                <section class="weather-widget">
                    <h2>Vejr i Roskilde: ${weather.description}</h2>
                    <div class="weather-display">
                        <img src="${weather.iconUrl}" alt="${weather.description}" />
                        <div class="weather-details">
                            <p class="temperature">${weather.temperature}°C</p>
                            <p class="humidity">Fugtighed: ${weather.humidity}%</p>
                            <p class="wind">Vindstyrke: ${weather.windSpeed} m/s</p>
                        </div>
                    </div>
                </section>
            `;
        }
    } catch (error) {
        console.error('Could not load weather:', error);
    }
}

// Load weekly weather and add to chart
async function loadWeeklyWeather() {
    if (!temperatureChart) return;

    try {
        const latitude = 55.6411;   // Roskilde
        const longitude = 12.0795;  // Roskilde

        const response = await fetch(`/api/weather/weekly?latitude=${latitude}&longitude=${longitude}`);

        if (!response.ok) return;

        const weeklyData = await response.json();

        if (weeklyData.dailyForecasts && weeklyData.dailyForecasts.length > 0) {
            const weatherLabels = weeklyData.dailyForecasts.map(f =>
                new Date(f.date).toLocaleDateString('da-DK')
            );
            const weatherTemps = weeklyData.dailyForecasts.map(f => f.temperature);

            temperatureChart.data.datasets.push({
                label: 'Vejrtemperatur Roskilde (°C)',
                data: weatherTemps,
                borderColor: 'blue',
                backgroundColor: 'rgba(0, 0, 255, 0.1)',
                tension: 0.3,
                fill: false
            });

            temperatureChart.update();
        }
    } catch (error) {
        console.error('Could not load weekly weather:', error);
    }
}

// Call when page loads
loadCurrentWeather();
loadWeeklyWeather().then(() => loadReadings());

loadThermometer().then(loadReadings);
loadNotifications();
setInterval(loadReadings, 5000);

loadRooms();

setInterval(async () => {
    await loadRooms();

    if (thermometerId == null) {
        return;
    }

    try {
        const response = await fetch(`/api/Thermometer/${thermometerId}`);

        if (response.ok) {
            showHeating(await response.json());
        }
    } catch (error) {
        console.error(error);
    }
}, 60000);

document.getElementById("addRoomButton")?.addEventListener("click", async () => {
    const name = prompt("Indtast rummets navn:");

    if (!name || !name.trim()) {
        return;
    }

    try {
        const response = await fetch("/api/room", {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify({ name: name.trim() })
        });

        if (!response.ok) {
            alert("Rummet kunne ikke oprettes.");
            return;
        }

        await loadRooms();

    } catch (error) {
        console.error(error);
        alert("Der opstod en fejl.");
    }
});