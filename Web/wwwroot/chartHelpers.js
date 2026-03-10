// Chart.js helper functions
window.createChart = function (chartId, chartType, labels, data, backgroundColors, label, title) {
    const ctx = document.getElementById(chartId);
    if (!ctx) return;

    // Destroy existing chart if it exists
    const existingChart = Chart.getChart(chartId);
    if (existingChart) {
        existingChart.destroy();
    }

    const config = {
        type: chartType,
        data: {
            labels: labels,
            datasets: [{
                label: label,
                data: data,
                backgroundColor: backgroundColors,
                borderColor: backgroundColors,
                borderWidth: 1
            }]
        },
        options: {
            responsive: true,
            maintainAspectRatio: false,
            plugins: {
                title: {
                    display: title && title.length > 0,
                    text: title,
                    font: {
                        size: 16
                    }
                },
                legend: {
                    display: chartType === 'doughnut' || chartType === 'pie'
                }
            },
            scales: chartType === 'doughnut' || chartType === 'pie' ? {} : {
                y: {
                    beginAtZero: true
                }
            }
        }
    };

    new Chart(ctx, config);
};

window.updateChart = function (chartId, labels, data, backgroundColors, label) {
    const chart = Chart.getChart(chartId);
    if (!chart) return;

    chart.data.labels = labels;
    chart.data.datasets[0].data = data;
    chart.data.datasets[0].backgroundColor = backgroundColors;
    chart.data.datasets[0].label = label;
    chart.update();
};

