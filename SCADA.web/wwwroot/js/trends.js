const colors = [
    "#2563eb",
    "#0891b2",
    "#16a34a",
    "#dc2626",
    "#9333ea",
    "#d97706",
    "#db2777",
    "#64748b",
    "#84cc16"
];

const sensorList = document.getElementById("sensorList");
const period = document.getElementById("period");

let sensors = [];
let requestVersion = 0;

const chart = new Chart(
    document.getElementById("sensorChart"),
    {
        type: "line",
        data: {
            datasets: []
        },
        options: {
            responsive: true,
            maintainAspectRatio: false,
            animation: false,

            interaction: {
                mode: "nearest",
                intersect: false
            },

            scales: {
                x: {
                    type: "linear",

                    title: {
                        display: true,
                        text: "Time"
                    },

                    ticks: {
                        callback: function (value) {
                            return new Date(value)
                                .toLocaleTimeString("uk-UA");
                        }
                    }
                },

                y: {
                    title: {
                        display: true,
                        text: "Value"
                    }
                }
            },

            plugins: {
                legend: {
                    position: "bottom"
                },

                tooltip: {
                    callbacks: {
                        title: function (items) {
                            return new Date(items[0].parsed.x)
                                .toLocaleString("uk-UA");
                        }
                    }
                }
            }
        }
    }
);
function saveSettings() {
    const selected = Array.from(
        sensorList.querySelectorAll("input:checked")
    ).map(input => input.value);

    localStorage.setItem(
        "trendsSelectedSensors",
        JSON.stringify(selected)
    );

    localStorage.setItem(
        "trendsPeriod",
        period.value
    );
}
async function loadSensors() {
    const response = await fetch("/Trends/Sensors");

    if (!response.ok) {
        throw new Error("Cannot load sensors");
    }

    sensors = await response.json();

    const savedSensors = JSON.parse(
        localStorage.getItem("trendsSelectedSensors") || "[]"
    );

    const savedPeriod = localStorage.getItem("trendsPeriod");

    if (savedPeriod) {
        period.value = savedPeriod;
    }

    sensors.forEach((sensor, index) => {
        const label = document.createElement("label");

        label.className = "form-check-label me-3";
        label.style.color = colors[index % colors.length];

        const checkbox = document.createElement("input");

        checkbox.type = "checkbox";
        checkbox.className = "form-check-input me-1";
        checkbox.value = sensor.topic;

        checkbox.checked = savedSensors.includes(sensor.topic);

        checkbox.addEventListener("change", updateChart);

        label.appendChild(checkbox);
        label.appendChild(
            document.createTextNode(sensor.name)
        );

        sensorList.appendChild(label);
    });

    await updateChart();
}

async function updateChart() {
    saveSettings();
    const version = ++requestVersion;

    const selected = Array.from(
        sensorList.querySelectorAll("input:checked")
    ).map(input => input.value);

    const minutes = Number(period.value);

    const now = Date.now();

    chart.options.scales.x.min =
        now - minutes * 60 * 1000;

    chart.options.scales.x.max = now;

    try {
        const datasets = await Promise.all(
            selected.map(async topic => {
                const index = sensors.findIndex(
                    s => s.topic === topic
                );

                const sensor = sensors[index];

                const url =
                    "/Trends/Data?topic=" +
                    encodeURIComponent(topic) +
                    "&minutes=" + minutes;

                const response = await fetch(url);

                if (!response.ok) {
                    throw new Error("Cannot load data");
                }

                const samples = await response.json();

                const unit = samples.length > 0
                    ? samples[0].unit
                    : "";

                return {
                    label: sensor.name +
                        (unit ? " (" + unit + ")" : ""),

                    data: samples.map(sample => ({
                        x: new Date(
                            sample.measuredAtUtc
                        ).getTime(),

                        y: sample.value
                    })),

                    borderColor: colors[index % colors.length],
                    backgroundColor: colors[index % colors.length],

                    borderWidth: 2,
                    pointRadius: 2,
                    pointHoverRadius: 5,

                    tension: 0,
                    fill: false
                };
            })
        );

        if (version !== requestVersion) return;

        chart.data.datasets = datasets;
        chart.update();

    } catch (error) {
        console.error(error);
    }
}

document.getElementById("selectAll")
    .addEventListener("click", () => {
        sensorList.querySelectorAll("input")
            .forEach(input => input.checked = true);

        updateChart();
    });

document.getElementById("clearAll")
    .addEventListener("click", () => {
        sensorList.querySelectorAll("input")
            .forEach(input => input.checked = false);

        updateChart();
    });

period.addEventListener("change", updateChart);

loadSensors().catch(console.error);

setInterval(updateChart, 5000);