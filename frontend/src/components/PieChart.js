import '../styles/PieChart.css';
import { Pie } from 'react-chartjs-2';
import { Chart as ChartJS, ArcElement, Tooltip, Legend } from 'chart.js';

ChartJS.register(ArcElement, Tooltip, Legend);

const PieChart = ({ data }) => {
  if (!data || data.length === 0) {
    return <div className="pie-chart-loading">A carregar...</div>;
  }

  const chartData = {
    labels: data.map(item => item.instrument),
    datasets: [
      {
        label: 'Nº de músicos',
        data: data.map(item => item.count),
        backgroundColor: [
          "#E43D12", "#FFB400", "#00A8E8", "#8E44AD", "#2ECC71",
          "#F39C12", "#1ABC9C", "#C0392B", "#3498DB", "#9B59B6",
          "#16A085", "#D35400", "#7F8C8D", "#E74C3C", "#2980B9",
          "#27AE60", "#F1C40F", "#E67E22", "#5DADE2", "#A569BD"
        ],
        borderWidth: 1,
      },
    ],
  };

  const options = {
    plugins: {
      legend: {
        labels: {
          color: 'white',
          boxWidth: 12,
          padding: 15,
        },
        position: 'bottom',
      },
    },
  };

  return (
    <div className="pie-chart-container">
      <Pie data={chartData} options={options} />
    </div>
  );
};

export default PieChart;