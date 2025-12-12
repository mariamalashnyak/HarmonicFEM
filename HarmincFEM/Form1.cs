using HarmonicFEM.Classes;
using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using ZedGraph;

namespace HarmonicFEM
{

    public partial class MCE : Form
    {
        static int N = 4;
        ChisquareAproksimation square;
        QubicAproksimation qubic; 
        LinealAproksimation linear;
        Stopwatch linearW = new Stopwatch();
        Stopwatch squareW = new Stopwatch();
        Stopwatch qubicW = new Stopwatch();


        public MCE()
        {
            InitializeComponent();

            formDataGrid();
            linearW.Start();
            linear = new LinealAproksimation(N);
            linearW.Stop();
            drawLinear();

            squareW.Start();
            square = new ChisquareAproksimation(N);
            squareW.Stop();
            drawSquare();

            qubicW.Start();
            qubic = new QubicAproksimation(N);
     
            qubicW.Stop();
            drawQubic();

        }

        private void drawLinear()
        {
            GraphPane pane = zedGraphControl5.GraphPane;
            zedGraphControl5.GraphPane.CurveList.Clear();
            zedGraphControl5.Refresh();

            GraphPane mistakePane = zedGraphControl6.GraphPane;
            zedGraphControl6.GraphPane.CurveList.Clear();
            zedGraphControl6.Refresh();

            pane.Title.Text = "Апроксимація";
            mistakePane.Title.Text = "Поелементна відносна похибка";

            Color clr = Color.DarkGreen;

            string title = "N = " + (linear.N).ToString();

            LineItem myCurve1 = new LineItem(title, linear.getXi(), linear.getQ(), clr, SymbolType.Circle);
            myCurve1.Symbol.Fill.Color = clr;
            myCurve1.Symbol.Size = 5;

            pane.XAxis.Title.Text = "xi";
            pane.YAxis.Title.Text = "uh(x)";

            pane.CurveList.Add(myCurve1);
            var ceh = linear.getAllCeh();

            LineItem mistakecurve = new LineItem("", ceh.Item2, ceh.Item1, clr, SymbolType.Diamond);

            mistakePane.CurveList.Add(mistakecurve);
            mistakePane.XAxis.Title.Text = "Вузол";
            mistakePane.YAxis.Title.Text = "Відносна похибка";

            zedGraphControl5.Refresh();
            zedGraphControl6.Refresh();
            zedGraphControl5.RestoreScale(pane);
            zedGraphControl6.RestoreScale(mistakePane);

        }


        private void drawSquare()
        {
            GraphPane pane = zedGraphControl1.GraphPane;
            zedGraphControl1.GraphPane.CurveList.Clear();
            zedGraphControl1.Refresh();

            GraphPane mistakePane = zedGraphControl2.GraphPane;
            zedGraphControl2.GraphPane.CurveList.Clear();
            zedGraphControl2.Refresh();

            pane.Title.Text = "Апроксимація";
            mistakePane.Title.Text = "Поелементна відносна похибка";

            Color clr = Color.DarkGreen;

            string title = "N = " + (square.N).ToString();

            LineItem myCurve1 = new LineItem(title, square.returnX(), square.returnQ(), clr, SymbolType.None);
            myCurve1.Line.IsSmooth = true;

            LineItem myCurve = pane.AddCurve("", square.getXi(), square.getQ(), Color.Black, SymbolType.Circle);
            myCurve.Symbol.Fill.Color = clr;
            myCurve.Symbol.Size = 5; ;
            myCurve1.Symbol.Fill.Color = clr;
            myCurve1.Symbol.Size = 5; ;

            myCurve.Line.IsVisible = false;

            myCurve.Symbol.Size = 5;
            myCurve1.Symbol.Fill.Color = clr;
            pane.XAxis.Title.Text = "xi";
            pane.YAxis.Title.Text = "uh(x)";
            pane.CurveList.Add(myCurve1);

            var ceh = square.getAllCeh();

            LineItem mistakecurve = new LineItem("", ceh.Item2, ceh.Item1, clr, SymbolType.Diamond);
            mistakePane.CurveList.Add(mistakecurve);
            mistakePane.XAxis.Title.Text = "Вузол";
            mistakePane.YAxis.Title.Text = "Відносна похибка";

            zedGraphControl1.Refresh();
            zedGraphControl2.Refresh();
            zedGraphControl1.RestoreScale(pane);
            zedGraphControl2.RestoreScale(mistakePane);
        }


        private void drawQubic()
        {
            GraphPane pane = zedGraphControl3.GraphPane;
            zedGraphControl3.GraphPane.CurveList.Clear();
            zedGraphControl3.Refresh();

            GraphPane mistakePane = zedGraphControl4.GraphPane;
            zedGraphControl4.GraphPane.CurveList.Clear();
            zedGraphControl4.Refresh();

            pane.Title.Text = "Апроксимація";
            mistakePane.Title.Text = "Поелементна відносна похибка";

            Color clr = Color.DarkGreen;

            string title = "N = " + (qubic.N).ToString();

            LineItem myCurve1 = new LineItem(title, qubic.getXi(), qubic.getQ(), clr, SymbolType.Circle);
            myCurve1.Symbol.Fill.Color = clr;
            myCurve1.Symbol.Size = 5;

            myCurve1.Symbol.Fill.Color = clr;
            myCurve1.Line.IsSmooth = true;
            pane.XAxis.Title.Text = "xi";
            pane.YAxis.Title.Text = "uh(x)";
            pane.CurveList.Add(myCurve1);
            var ceh = qubic.getAllCeh();

            LineItem mistakecurve = new LineItem("", ceh.Item2, ceh.Item1, clr, SymbolType.Diamond);
            mistakePane.CurveList.Add(mistakecurve);
            mistakePane.XAxis.Title.Text = "Вузол";
            mistakePane.YAxis.Title.Text = "Відносна похибка";

            zedGraphControl3.Refresh();
            zedGraphControl4.Refresh();
            zedGraphControl3.RestoreScale(pane);
            zedGraphControl4.RestoreScale(mistakePane);

        }

        private void nextBtn_Click(object sender, EventArgs e)
        {
            square.nextstep();

            var f = square.getNorms();
            var s = square.getVars();

            DataGridViewRow row = (DataGridViewRow)dataGridViewSquare.Rows[0].Clone();
            row.Cells[0].Value = square.prevN;
            row.Cells[1].Value = square.getMinLeght().ToString("g6");
            row.Cells[2].Value = f.Item1.ToString("g6");
            row.Cells[3].Value = f.Item2.ToString("g6");
            row.Cells[4].Value =s.Item1.ToString("f2");
            row.Cells[5].Value =s.Item2.ToString("g6");   
            row.Cells[6].Value = square.getGlobalMistake().ToString("e4");

            if (s.Item2 < Functions.accuracy)
            {
                nextBtn.Enabled = false;
            }


            dataGridViewSquare.Rows.Add(row);

            drawSquare();
        }

        private void qubicNxtBtm_Click(object sender, EventArgs e)
        {    
            var f = qubic.getNorms();
            var s = qubic.getVars();

            DataGridViewRow row = (DataGridViewRow)dataGridViewQubic.Rows[0].Clone();
            row.Cells[0].Value = qubic.N;
            row.Cells[1].Value = qubic.getMinLeght().ToString("g6");
            row.Cells[2].Value = f.Item1.ToString("g6");
            row.Cells[3].Value = f.Item2.ToString("g6");
            row.Cells[4].Value = s.Item1.ToString("f2");
            row.Cells[5].Value = s.Item2.ToString("g6");
            row.Cells[6].Value = qubic.getGlobalMistake().ToString("e4");

            if (s.Item2 < Functions.accuracy)
            {
                qubicNxtBtm.Enabled = false;
            }


            dataGridViewQubic.Rows.Add(row);
            qubic.nextStep();
            drawQubic();
        }

        private void formDataGrid()
        {
            
            var column1 = new DataGridViewColumn();
            column1.HeaderText = "N";
            column1.ReadOnly = true;
            column1.Name = "n";
            column1.Frozen = true;
            column1.Width = 40;
            column1.CellTemplate = new DataGridViewTextBoxCell();

            var column2 = new DataGridViewColumn();
            column2.HeaderText = "min(h)";
            column2.ReadOnly = true;
            column2.Name = "mh";
            column2.Width = 80;
            column2.Frozen = true;
            column2.CellTemplate = new DataGridViewTextBoxCell();
            var column21 = new DataGridViewColumn();
            column21.HeaderText = "||Еh||";
            column21.ReadOnly = true;
            column21.Width = 80;
            column21.Name = "ev";
            column21.Frozen = true;
            column21.CellTemplate = new DataGridViewTextBoxCell();

            var column3 = new DataGridViewColumn();
            column3.HeaderText = "||Uh||";
            column3.ReadOnly = true;
            column3.Name = "uv";
            column3.Frozen = true;
            column3.Width = 70;
            column3.CellTemplate = new DataGridViewTextBoxCell();

            var column4 = new DataGridViewColumn();
            column4.HeaderText = "p";
            column4.ReadOnly = true;
            column4.Name = "p";
            column4.Frozen = true;
            column4.Width = 40;
            column4.CellTemplate = new DataGridViewTextBoxCell();

            var column5 = new DataGridViewColumn();
            column5.HeaderText = "Max відносна похибка";
            column5.ReadOnly = true;
            column5.Name = "max";
            column5.Frozen = true;
            column5.Width =90;
            column5.CellTemplate = new DataGridViewTextBoxCell();

            var column6 = new DataGridViewColumn();
            column6.HeaderText = "Глобальна похибка";
            column6.ReadOnly = true;
            column6.Name = "globp";
            column6.Width = 100;
            column6.Frozen = true;
            column6.CellTemplate = new DataGridViewTextBoxCell();


            var column1q = new DataGridViewColumn();
            column1q.HeaderText = "N";
            column1q.ReadOnly = true;
            column1q.Name = "nq";
            column1q.Frozen = true;
            column1q.Width = 40;
            column1q.CellTemplate = new DataGridViewTextBoxCell();

            var column2q = new DataGridViewColumn();
            column2q.HeaderText = "min(h)";
            column2q.ReadOnly = true;
            column2q.Name = "mh";
            column2q.Frozen = true;
            column2q.Width = 80;
            column2q.CellTemplate = new DataGridViewTextBoxCell();
            var column21q = new DataGridViewColumn();
            column21q.HeaderText = "||Еh||";
            column21q.ReadOnly = true;
            column21q.Name = "ev";
            column21q.Frozen = true;
            column21q.Width = 80;
            column21q.CellTemplate = new DataGridViewTextBoxCell();
            var column3q = new DataGridViewColumn();
            column3q.HeaderText = "||Uh||";
            column3q.ReadOnly = true;
            column3q.Name = "uvq";
            column3q.Width = 70;
            column3q.Frozen = true;
            column3q.CellTemplate = new DataGridViewTextBoxCell();
            
            var column4q = new DataGridViewColumn();
            column4q.HeaderText = "p";
            column4q.ReadOnly = true;
            column4q.Name = "pq";
            column4q.Width = 40;
            column4q.Frozen = true;
            column4q.CellTemplate = new DataGridViewTextBoxCell();

            var column5q = new DataGridViewColumn();
            column5q.HeaderText = "Max відносна похибка";
            column5q.ReadOnly = true;
            column5q.Name = "maxq";
            column5q.Width = 70;
            column5q.Frozen = true;
            column5q.CellTemplate = new DataGridViewTextBoxCell();

            var column6q = new DataGridViewColumn();
            column6q.HeaderText = "Глобальна похибка";
            column6q.ReadOnly = true;
            column6q.Name = "globpq";
            column6q.Frozen = true;
            column6q.Width = 100;
            column6q.CellTemplate = new DataGridViewTextBoxCell();
            
            var column1l = new DataGridViewColumn();
            column1l.HeaderText = "N";
            column1l.ReadOnly = true;
            column1l.Name = "nl";
            column1l.Width = 40;
            column1l.CellTemplate = new DataGridViewTextBoxCell();

            var column2l = new DataGridViewColumn();
            column2l.HeaderText = "min(h)";
            column2l.ReadOnly = true;
            column2l.Name = "mh";
            column2l.Width = 80;
            column2l.CellTemplate = new DataGridViewTextBoxCell();

            var column21l = new DataGridViewColumn();
            column21l.HeaderText = "||Еh||";
            column21l.ReadOnly = true;
            column21l.Name = "evl";
            column21l.Width = 80;
            column21l.CellTemplate = new DataGridViewTextBoxCell();

            var column3l = new DataGridViewColumn();
            column3l.HeaderText = "||Uh||";
            column3l.ReadOnly = true;
            column3l.Name = "uhl";
            column3l.Width = 70;
            column3l.CellTemplate = new DataGridViewTextBoxCell();          

            var column4l = new DataGridViewColumn();
            column4l.HeaderText = "p";
            column4l.ReadOnly = true;
            column4l.Name = "pl";
            column4l.Width = 50;
            column4l.CellTemplate = new DataGridViewTextBoxCell();

            var column5l = new DataGridViewColumn();
            column5l.HeaderText = "Max відносна похибка";
            column5l.ReadOnly = true;
            column5l.Name = "maxl";
            column5l.Width = 90;
            column5l.CellTemplate = new DataGridViewTextBoxCell();

            var column6l = new DataGridViewColumn();
            column6l.HeaderText = "Глобальна похибка";
            column6l.ReadOnly = true;
            column6l.Name = "globpl";
            column6l.Width = 100;
            column6l.CellTemplate = new DataGridViewTextBoxCell();

            dataGridViewSquare.Columns.Add(column1);
            dataGridViewSquare.Columns.Add(column2);
            dataGridViewSquare.Columns.Add(column21);
            dataGridViewSquare.Columns.Add(column3);
            dataGridViewSquare.Columns.Add(column4);
            dataGridViewSquare.Columns.Add(column5);
            dataGridViewSquare.Columns.Add(column6);


            dataGridViewQubic.Columns.Add(column1q);
            dataGridViewQubic.Columns.Add(column2q);
            dataGridViewQubic.Columns.Add(column21q);
            dataGridViewQubic.Columns.Add(column3q);
            dataGridViewQubic.Columns.Add(column4q);
            dataGridViewQubic.Columns.Add(column5q);
            dataGridViewQubic.Columns.Add(column6q);

            dataGridViewLinear.Columns.Add(column1l);
            dataGridViewLinear.Columns.Add(column2l);
            dataGridViewLinear.Columns.Add(column21l);
            dataGridViewLinear.Columns.Add(column3l);
            dataGridViewLinear.Columns.Add(column4l);
            dataGridViewLinear.Columns.Add(column5l);
            dataGridViewLinear.Columns.Add(column6l);
        }
        private void button1_Click(object sender, EventArgs e)
        {
      

            linear.nextstep();

            var f = linear.getNorms();
            var s = linear.getVars();
            DataGridViewRow row = (DataGridViewRow)dataGridViewSquare.Rows[0].Clone();
            row.Cells[0].Value = linear.prevN;
            row.Cells[1].Value = linear.getMinLeght();
            row.Cells[2].Value = f.Item1.ToString("g6");
            row.Cells[3].Value = f.Item2.ToString("g6"); 
            row.Cells[4].Value = s.Item1.ToString("f2");
            row.Cells[5].Value = s.Item2.ToString("g6");
            row.Cells[6].Value = linear.getGlobalMistake().ToString("e4");

            if (s.Item2 < Functions.accuracy)
            {
                linNextBtn.Enabled = false;

            }

            dataGridViewLinear.Rows.Add(row);

            drawLinear();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (Functions.omega == 0)
            {
                linear.normarRoh1();
                var data = calculateNormaRohData();

                drawNormaRohGraph(data.omegas, data.normaRhos);
            }
            else
            {
                Console.WriteLine("Омега має бути 0");
            }
        }
        private (double[] omegas, double[] normaRhos) calculateNormaRohData()
        {
            var norms = linear.getNorms();

            int count = 200;
            double[] omegas = new double[count];
            double[] normaRhos = new double[count];

            for (int i = 0; i < count; i++)
            {
                double om = i * 1.0;
                double normaRoh = linear.normaUv() * linear.normaUv() - om * om * linear.normaUh() * linear.normaUh();

                omegas[i] = om;
                normaRhos[i] = normaRoh;
            }

            return (omegas, normaRhos);
        }

        private void drawNormaRohGraph(double[] omegas, double[] normaRhos)
        {
            GraphPane pane = zedGraphControl5.GraphPane;
            pane.CurveList.Clear();
            zedGraphControl5.Refresh();
            PointPairList list = new PointPairList(omegas, normaRhos);

            LineItem myCurve = pane.AddCurve("NormaRoh(ω)", list, Color.Red, SymbolType.Circle);
            myCurve.Symbol.Size = 3;
            myCurve.Line.Width = 2;

            pane.AxisChange();
            zedGraphControl5.Invalidate();
        }

        private void linFirst_Click(object sender, EventArgs e)
        {

            dataGridViewLinear.Rows.Clear();
            N = Int32.Parse(textBox1.Text);
            double accuracy = double.Parse(textBox2.Text);
            Functions.accuracy = accuracy;
            double omega = double.Parse(textBox3.Text);
            Functions.omega = omega;
            linear = new LinealAproksimation(N);
            linNextBtn.Enabled = true;
            drawLinear();
        }

        private void squareFirst_Click(object sender, EventArgs e)
        {
            dataGridViewSquare.Rows.Clear();
            N = Int32.Parse(textBox6.Text);
            double accuracy = double.Parse(textBox5.Text);
            Functions.accuracy = accuracy;
            double omega = double.Parse(textBox4.Text);
            Functions.omega = omega;
            square = new ChisquareAproksimation(N);
            nextBtn.Enabled = true;
            drawSquare();
        }

        private void qubicFirst_Click(object sender, EventArgs e)
        {
            dataGridViewQubic.Rows.Clear();
            N = Int32.Parse(textBox9.Text);
            double accuracy = double.Parse(textBox8.Text);
            Functions.accuracy = accuracy;
            double omega = double.Parse(textBox7.Text);
            Functions.omega = omega;
            qubic = new QubicAproksimation(N);
            qubicNxtBtm.Enabled = true;
            drawQubic();
        }

        private void MCE_Load(object sender, EventArgs e)
        {

        }

        private void zedGraphControl6_Load(object sender, EventArgs e)
        {

        }
    }
}
