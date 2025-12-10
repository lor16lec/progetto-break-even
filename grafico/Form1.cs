using System;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace grafico
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Dati del problema
            double prezzo = 50;
            double cvu = 30;
            double CF = 40000;
            double MC = prezzo - cvu;
            double BEP = CF / MC;

            // Impostazioni grafico
            chart1.Series.Clear();
            chart1.ChartAreas[0].AxisX.Title = "Quantità";
            chart1.ChartAreas[0].AxisY.Title = "Valori (€)";
            chart1.Titles.Clear();
            chart1.Titles.Add("Analisi Break Even Point");

            // Serie: Ricavi
            Series ricavi = new Series("Ricavi");
            ricavi.ChartType = SeriesChartType.Line;
            ricavi.Color = Color.Green;
            ricavi.BorderWidth = 3;

            // Serie: Costi Totali
            Series costiTot = new Series("Costi Totali");
            costiTot.ChartType = SeriesChartType.Line;
            costiTot.Color = Color.Red;
            costiTot.BorderWidth = 3;

            // Serie: Costi Variabili
            Series costiVar = new Series("Costi Variabili");
            costiVar.ChartType = SeriesChartType.Line;
            costiVar.Color = Color.Orange;
            costiVar.BorderWidth = 2;

            // Serie: Punto di Pareggio
            Series puntoBEP = new Series("Break Even Point");
            puntoBEP.ChartType = SeriesChartType.Point;
            puntoBEP.MarkerStyle = MarkerStyle.Circle;
            puntoBEP.MarkerSize = 10;
            puntoBEP.Color = Color.Blue;

            // Aggiungo punti per quantità 0 → 4000
            for (int q = 0; q <= 4000; q += 250)
            {
                double ric = q * prezzo;
                double cv = q * cvu;
                double ct = CF + cv;

                ricavi.Points.AddXY(q, ric);
                costiTot.Points.AddXY(q, ct);
                costiVar.Points.AddXY(q, cv);
            }

            // Aggiungo il punto BEP
            double ricBEP = BEP * prezzo;
            puntoBEP.Points.AddXY(BEP, ricBEP);

            // Aggiungo le serie al grafico
            chart1.Series.Add(ricavi);
            chart1.Series.Add(costiTot);
            chart1.Series.Add(costiVar);
            chart1.Series.Add(puntoBEP);

            // Legenda
            chart1.Legends[0].Enabled = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // --- Lettura dati utente ---
            double prezzo = double.Parse(textBox1.Text);
            double cvu = double.Parse(textBox2.Text);
            double CF = double.Parse(textBox3.Text);
            int qMax = int.Parse(textBox4.Text);

            // --- Calcoli ---
            double MC = prezzo - cvu;
            double BEP = CF / MC;

            // --- Pulizia grafico ---
            chart1.Series.Clear();
            chart1.Titles.Clear();
            chart1.Titles.Add("Analisi Break Even Point");

            chart1.ChartAreas[0].AxisX.Title = "Quantità";
            chart1.ChartAreas[0].AxisY.Title = "Valori (€)";

            // Serie: Ricavi
            Series ricavi = new Series("Ricavi");
            ricavi.ChartType = SeriesChartType.Line;
            ricavi.Color = Color.Green;
            ricavi.BorderWidth = 3;

            // Serie: Costi Totali
            Series costiTot = new Series("Costi Totali");
            costiTot.ChartType = SeriesChartType.Line;
            costiTot.Color = Color.Red;
            costiTot.BorderWidth = 3;

            // Serie: Costi Variabili
            Series costiVar = new Series("Costi Variabili");
            costiVar.ChartType = SeriesChartType.Line;
            costiVar.Color = Color.Orange;
            costiVar.BorderWidth = 2;

            // Serie: Punto BEP
            Series puntoBEP = new Series("Break Even Point");
            puntoBEP.ChartType = SeriesChartType.Point;
            puntoBEP.MarkerStyle = MarkerStyle.Circle;
            puntoBEP.MarkerSize = 12;
            puntoBEP.Color = Color.Blue;

            // --- Aggiunta punti ---
            for (int q = 0; q <= qMax; q += qMax / 20)  // 20 punti uniformi
            {
                double ric = q * prezzo;
                double cv = q * cvu;
                double ct = CF + cv;

                ricavi.Points.AddXY(q, ric);
                costiTot.Points.AddXY(q, ct);
                costiVar.Points.AddXY(q, cv);
            }

            // --- Punto di pareggio ---
            if (BEP >= 0 && BEP <= qMax)
            {
                double ricBEP = BEP * prezzo;
                puntoBEP.Points.AddXY(BEP, ricBEP);
            }

            // --- Aggiunta serie al grafico ---
            chart1.Series.Add(ricavi);
            chart1.Series.Add(costiTot);
            chart1.Series.Add(costiVar);
            chart1.Series.Add(puntoBEP);

            chart1.Legends[0].Enabled = true;
        }
    }
}
    
