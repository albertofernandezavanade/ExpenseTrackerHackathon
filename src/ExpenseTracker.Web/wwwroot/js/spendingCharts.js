const categories = [
    { name: "Food", color: "#22a06b" },
    { name: "Transport", color: "#3984e8" },
    { name: "Entertainment", color: "#8b5cf6" },
    { name: "Shopping", color: "#f28c28" },
    { name: "Bills", color: "#e05252" }
];

const activeCharts = new WeakMap();
const amountFormatter = new Intl.NumberFormat(undefined, {
    minimumFractionDigits: 2,
    maximumFractionDigits: 2
});

function formatAmount(value) {
    return amountFormatter.format(Number(value) || 0);
}

function destroyChart(canvas) {
    if (!canvas) {
        return;
    }

    const chart = activeCharts.get(canvas) ?? globalThis.Chart?.getChart(canvas);
    chart?.destroy();
    activeCharts.delete(canvas);
}

function getChartConstructor() {
    if (!globalThis.Chart) {
        throw new Error("Chart.js did not load. Check the browser connection and reload the page.");
    }

    return globalThis.Chart;
}

export function renderCategoryChart(canvas, categoryTotals) {
    destroyChart(canvas);

    const entries = categories
        .map(category => ({
            ...category,
            amount: Number(categoryTotals?.[category.name]) || 0
        }))
        .filter(category => category.amount > 0);

    if (entries.length === 0) {
        return false;
    }

    const Chart = getChartConstructor();
    const chart = new Chart(canvas, {
        type: "doughnut",
        data: {
            labels: entries.map(category => category.name),
            datasets: [{
                data: entries.map(category => category.amount),
                backgroundColor: entries.map(category => category.color),
                borderColor: "#ffffff",
                borderWidth: 3,
                hoverOffset: 6
            }]
        },
        options: {
            responsive: true,
            maintainAspectRatio: false,
            cutout: "66%",
            plugins: {
                title: {
                    display: true,
                    text: "Spending by Category",
                    color: "#33433a",
                    font: { size: 14, weight: "600" },
                    padding: { bottom: 14 }
                },
                legend: {
                    position: "bottom",
                    labels: {
                        usePointStyle: true,
                        pointStyle: "circle",
                        boxWidth: 8,
                        boxHeight: 8,
                        padding: 16,
                        color: "#68756d",
                        font: { size: 11 }
                    }
                },
                tooltip: {
                    callbacks: {
                        label: context =>
                            `${context.label}: ${formatAmount(context.raw)}`
                    }
                }
            }
        }
    });

    activeCharts.set(canvas, chart);
    return true;
}

export function renderDailyTrendChart(canvas, expenses) {
    destroyChart(canvas);

    const now = new Date();
    const year = now.getFullYear();
    const month = now.getMonth();
    const daysInMonth = new Date(year, month + 1, 0).getDate();
    const dailyTotals = Array(daysInMonth).fill(0);

    for (const expense of expenses ?? []) {
        const dateText = typeof expense.date === "string"
            ? expense.date.slice(0, 10)
            : "";
        const dateParts = /^(\d{4})-(\d{2})-(\d{2})$/.exec(dateText);

        if (!dateParts) {
            continue;
        }

        const expenseYear = Number(dateParts[1]);
        const expenseMonth = Number(dateParts[2]) - 1;
        const expenseDay = Number(dateParts[3]);

        if (expenseYear !== year || expenseMonth !== month ||
            expenseDay < 1 || expenseDay > daysInMonth) {
            continue;
        }

        const amount = Number(expense.amount);
        if (Number.isFinite(amount) && amount > 0) {
            const index = expenseDay - 1;
            dailyTotals[index] = Math.round(
                (dailyTotals[index] + amount + Number.EPSILON) * 100
            ) / 100;
        }
    }

    if (!dailyTotals.some(amount => amount > 0)) {
        return false;
    }

    const Chart = getChartConstructor();
    const chart = new Chart(canvas, {
        type: "line",
        data: {
            labels: dailyTotals.map((_, index) => String(index + 1)),
            datasets: [{
                label: "Daily spending",
                data: dailyTotals,
                borderColor: "#17865b",
                backgroundColor: "rgba(23, 134, 91, 0.12)",
                pointBackgroundColor: "#17865b",
                pointBorderColor: "#ffffff",
                pointBorderWidth: 2,
                pointRadius: 3,
                pointHoverRadius: 5,
                borderWidth: 2,
                fill: true,
                tension: 0.32
            }]
        },
        options: {
            responsive: true,
            maintainAspectRatio: false,
            interaction: {
                intersect: false,
                mode: "index"
            },
            plugins: {
                title: {
                    display: true,
                    text: "Daily Spending Trend",
                    color: "#33433a",
                    font: { size: 14, weight: "600" },
                    padding: { bottom: 14 }
                },
                legend: {
                    display: false
                },
                tooltip: {
                    callbacks: {
                        label: context => formatAmount(context.parsed.y)
                    }
                }
            },
            scales: {
                x: {
                    grid: { display: false },
                    ticks: {
                        color: "#86928a",
                        maxTicksLimit: 10
                    },
                    title: {
                        display: true,
                        text: "Day of month",
                        color: "#78847c",
                        font: { size: 10 }
                    }
                },
                y: {
                    beginAtZero: true,
                    grid: { color: "rgba(124, 143, 131, 0.12)" },
                    ticks: {
                        color: "#86928a",
                        callback: value => formatAmount(value)
                    }
                }
            }
        }
    });

    activeCharts.set(canvas, chart);
    return true;
}

export function destroyCharts(categoryCanvas, dailyCanvas) {
    destroyChart(categoryCanvas);
    destroyChart(dailyCanvas);
}
