using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Assign12
{
    public partial class Form1 : Form
    {
        double[,] Q =
{
    { -10, 4.5, 5.5 },
    {  3, -7, 4   },
    {  2,  6, -8  }
};
        double[] Dur = new double[3];
        double time = 0;
        Random rnd = new Random();
        double T = 20;


        // 1 = Clear, 2= Cloudy, 3 = Overcast
        public Form1()
        {
            InitializeComponent();

            chart1.Series.Clear();

            chart1.ChartAreas[0].AxisX.Title = "Time";
            chart1.ChartAreas[0].AxisY.Title = "State";

            chart1.Series.Add("CTMC");
            chart1.Series["CTMC"].ChartType =
                System.Windows.Forms.DataVisualization.Charting.SeriesChartType.StepLine;
        }

        private void Start_Click(object sender, EventArgs e)
        {
            simulate();
        }

        public void simulate()
        {
            int i = 0;


            chart1.Series["CTMC"].Points.Clear();


            chart1.Series["CTMC"].Points.AddXY(time, i);

            while (time < T)
            {

                double lambda = -Q[i, i];


                double alpha = rnd.NextDouble();
                double theta = -Math.Log(alpha) / lambda;


                Dur[i] += theta;


                time += theta;

                chart1.Series["CTMC"].Points.AddXY(time, i);

                double beta = rnd.NextDouble();
                double cumulative = 0;

                for (int j = 0; j < 3; j++)
                {
                    if (j == i)
                        continue;

                    cumulative += Q[i, j] / lambda;

                    if (beta < cumulative)
                    {
                        i = j;
                        break;
                    }
                }
            }

            MessageBox.Show(
        $"Clear: {Dur[0]:F2}\n" +
        $"Cloudy: {Dur[1]:F2}\n" +
        $"Overcast: {Dur[2]:F2}"
    );
        }
    }
}
