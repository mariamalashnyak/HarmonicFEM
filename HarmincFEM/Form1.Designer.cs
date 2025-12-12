using System.Windows.Forms;

namespace HarmonicFEM
{
    partial class MCE
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.button3 = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.dataGridViewLinear = new System.Windows.Forms.DataGridView();
            this.zedGraphControl6 = new ZedGraph.ZedGraphControl();
            this.linNextBtn = new System.Windows.Forms.Button();
            this.zedGraphControl5 = new ZedGraph.ZedGraphControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.button4 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.textBox4 = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.textBox5 = new System.Windows.Forms.TextBox();
            this.textBox6 = new System.Windows.Forms.TextBox();
            this.dataGridViewSquare = new System.Windows.Forms.DataGridView();
            this.nextBtn = new System.Windows.Forms.Button();
            this.zedGraphControl2 = new ZedGraph.ZedGraphControl();
            this.zedGraphControl1 = new ZedGraph.ZedGraphControl();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.button5 = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.textBox7 = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.textBox8 = new System.Windows.Forms.TextBox();
            this.textBox9 = new System.Windows.Forms.TextBox();
            this.dataGridViewQubic = new System.Windows.Forms.DataGridView();
            this.qubicNxtBtm = new System.Windows.Forms.Button();
            this.zedGraphControl4 = new ZedGraph.ZedGraphControl();
            this.zedGraphControl3 = new ZedGraph.ZedGraphControl();
            this.button2 = new System.Windows.Forms.Button();
            this.tabControl1.SuspendLayout();
            this.tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewLinear)).BeginInit();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewSquare)).BeginInit();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewQubic)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Location = new System.Drawing.Point(24, 24);
            this.tabControl1.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(2100, 1312);
            this.tabControl1.TabIndex = 3;
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.button3);
            this.tabPage3.Controls.Add(this.label2);
            this.tabPage3.Controls.Add(this.textBox3);
            this.tabPage3.Controls.Add(this.label8);
            this.tabPage3.Controls.Add(this.label7);
            this.tabPage3.Controls.Add(this.textBox2);
            this.tabPage3.Controls.Add(this.textBox1);
            this.tabPage3.Controls.Add(this.dataGridViewLinear);
            this.tabPage3.Controls.Add(this.zedGraphControl6);
            this.tabPage3.Controls.Add(this.linNextBtn);
            this.tabPage3.Controls.Add(this.zedGraphControl5);
            this.tabPage3.Location = new System.Drawing.Point(8, 39);
            this.tabPage3.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.tabPage3.Size = new System.Drawing.Size(2084, 1265);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "Лінійна апроксимація";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(12, 622);
            this.button3.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(908, 92);
            this.button3.TabIndex = 27;
            this.button3.Text = "Перший крок";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.linFirst_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 1212);
            this.label2.Margin = new System.Windows.Forms.Padding(12, 0, 12, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(192, 25);
            this.label2.TabIndex = 26;
            this.label2.Text = "Частота коливань";
            // 
            // textBox3
            // 
            this.textBox3.Location = new System.Drawing.Point(496, 1212);
            this.textBox3.Margin = new System.Windows.Forms.Padding(12, 12, 12, 12);
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(420, 31);
            this.textBox3.TabIndex = 25;
            this.textBox3.Text = "0";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(12, 1076);
            this.label8.Margin = new System.Windows.Forms.Padding(12, 0, 12, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(325, 25);
            this.label8.TabIndex = 24;
            this.label8.Text = "Рівень допустимої похибки в %";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(8, 956);
            this.label7.Margin = new System.Windows.Forms.Padding(12, 0, 12, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(433, 25);
            this.label7.TabIndex = 23;
            this.label7.Text = "Початкова кількість скінченних елементів";
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(496, 1076);
            this.textBox2.Margin = new System.Windows.Forms.Padding(12, 12, 12, 12);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(420, 31);
            this.textBox2.TabIndex = 22;
            this.textBox2.Text = "1";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(496, 946);
            this.textBox1.Margin = new System.Windows.Forms.Padding(12, 12, 12, 12);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(420, 31);
            this.textBox1.TabIndex = 21;
            this.textBox1.Text = "4";
            // 
            // dataGridViewLinear
            // 
            this.dataGridViewLinear.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewLinear.Location = new System.Drawing.Point(926, 616);
            this.dataGridViewLinear.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.dataGridViewLinear.Name = "dataGridViewLinear";
            this.dataGridViewLinear.RowHeadersWidth = 82;
            this.dataGridViewLinear.Size = new System.Drawing.Size(1146, 640);
            this.dataGridViewLinear.TabIndex = 7;
            // 
            // zedGraphControl6
            // 
            this.zedGraphControl6.Location = new System.Drawing.Point(1048, 12);
            this.zedGraphControl6.Margin = new System.Windows.Forms.Padding(12, 12, 12, 12);
            this.zedGraphControl6.Name = "zedGraphControl6";
            this.zedGraphControl6.ScrollGrace = 0D;
            this.zedGraphControl6.ScrollMaxX = 0D;
            this.zedGraphControl6.ScrollMaxY = 0D;
            this.zedGraphControl6.ScrollMaxY2 = 0D;
            this.zedGraphControl6.ScrollMinX = 0D;
            this.zedGraphControl6.ScrollMinY = 0D;
            this.zedGraphControl6.ScrollMinY2 = 0D;
            this.zedGraphControl6.Size = new System.Drawing.Size(1024, 592);
            this.zedGraphControl6.TabIndex = 6;
            this.zedGraphControl6.UseExtendedPrintDialog = true;
            this.zedGraphControl6.Load += new System.EventHandler(this.zedGraphControl6_Load);
            // 
            // linNextBtn
            // 
            this.linNextBtn.Location = new System.Drawing.Point(12, 788);
            this.linNextBtn.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.linNextBtn.Name = "linNextBtn";
            this.linNextBtn.Size = new System.Drawing.Size(908, 92);
            this.linNextBtn.TabIndex = 5;
            this.linNextBtn.Text = "Наступний крок";
            this.linNextBtn.UseVisualStyleBackColor = true;
            this.linNextBtn.Click += new System.EventHandler(this.button1_Click);
            // 
            // zedGraphControl5
            // 
            this.zedGraphControl5.Location = new System.Drawing.Point(12, 12);
            this.zedGraphControl5.Margin = new System.Windows.Forms.Padding(12, 12, 12, 12);
            this.zedGraphControl5.Name = "zedGraphControl5";
            this.zedGraphControl5.ScrollGrace = 0D;
            this.zedGraphControl5.ScrollMaxX = 0D;
            this.zedGraphControl5.ScrollMaxY = 0D;
            this.zedGraphControl5.ScrollMaxY2 = 0D;
            this.zedGraphControl5.ScrollMinX = 0D;
            this.zedGraphControl5.ScrollMinY = 0D;
            this.zedGraphControl5.ScrollMinY2 = 0D;
            this.zedGraphControl5.Size = new System.Drawing.Size(1024, 592);
            this.zedGraphControl5.TabIndex = 2;
            this.zedGraphControl5.UseExtendedPrintDialog = true;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.button4);
            this.tabPage1.Controls.Add(this.label1);
            this.tabPage1.Controls.Add(this.textBox4);
            this.tabPage1.Controls.Add(this.label3);
            this.tabPage1.Controls.Add(this.label4);
            this.tabPage1.Controls.Add(this.textBox5);
            this.tabPage1.Controls.Add(this.textBox6);
            this.tabPage1.Controls.Add(this.dataGridViewSquare);
            this.tabPage1.Controls.Add(this.nextBtn);
            this.tabPage1.Controls.Add(this.zedGraphControl2);
            this.tabPage1.Controls.Add(this.zedGraphControl1);
            this.tabPage1.Location = new System.Drawing.Point(8, 39);
            this.tabPage1.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.tabPage1.Size = new System.Drawing.Size(2084, 1265);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Квадратна апроксимація";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // button4
            // 
            this.button4.Location = new System.Drawing.Point(12, 616);
            this.button4.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(912, 92);
            this.button4.TabIndex = 33;
            this.button4.Text = "Перший крок";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.squareFirst_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 1214);
            this.label1.Margin = new System.Windows.Forms.Padding(12, 0, 12, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(192, 25);
            this.label1.TabIndex = 32;
            this.label1.Text = "Частота коливань";
            // 
            // textBox4
            // 
            this.textBox4.Location = new System.Drawing.Point(496, 1214);
            this.textBox4.Margin = new System.Windows.Forms.Padding(12, 12, 12, 12);
            this.textBox4.Name = "textBox4";
            this.textBox4.Size = new System.Drawing.Size(426, 31);
            this.textBox4.TabIndex = 31;
            this.textBox4.Text = "0";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 1078);
            this.label3.Margin = new System.Windows.Forms.Padding(12, 0, 12, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(325, 25);
            this.label3.TabIndex = 30;
            this.label3.Text = "Рівень допустимої похибки в %";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(8, 960);
            this.label4.Margin = new System.Windows.Forms.Padding(12, 0, 12, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(433, 25);
            this.label4.TabIndex = 29;
            this.label4.Text = "Початкова кількість скінченних елементів";
            // 
            // textBox5
            // 
            this.textBox5.Location = new System.Drawing.Point(496, 1078);
            this.textBox5.Margin = new System.Windows.Forms.Padding(12, 12, 12, 12);
            this.textBox5.Name = "textBox5";
            this.textBox5.Size = new System.Drawing.Size(426, 31);
            this.textBox5.TabIndex = 28;
            this.textBox5.Text = "1";
            // 
            // textBox6
            // 
            this.textBox6.Location = new System.Drawing.Point(496, 950);
            this.textBox6.Margin = new System.Windows.Forms.Padding(12, 12, 12, 12);
            this.textBox6.Name = "textBox6";
            this.textBox6.Size = new System.Drawing.Size(426, 31);
            this.textBox6.TabIndex = 27;
            this.textBox6.Text = "4";
            // 
            // dataGridViewSquare
            // 
            this.dataGridViewSquare.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewSquare.Location = new System.Drawing.Point(928, 616);
            this.dataGridViewSquare.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.dataGridViewSquare.Name = "dataGridViewSquare";
            this.dataGridViewSquare.RowHeadersWidth = 82;
            this.dataGridViewSquare.Size = new System.Drawing.Size(1144, 628);
            this.dataGridViewSquare.TabIndex = 5;
            // 
            // nextBtn
            // 
            this.nextBtn.Location = new System.Drawing.Point(12, 782);
            this.nextBtn.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.nextBtn.Name = "nextBtn";
            this.nextBtn.Size = new System.Drawing.Size(912, 92);
            this.nextBtn.TabIndex = 4;
            this.nextBtn.Text = "Наступний крок";
            this.nextBtn.UseVisualStyleBackColor = true;
            this.nextBtn.Click += new System.EventHandler(this.nextBtn_Click);
            // 
            // zedGraphControl2
            // 
            this.zedGraphControl2.Location = new System.Drawing.Point(1046, 12);
            this.zedGraphControl2.Margin = new System.Windows.Forms.Padding(12, 12, 12, 12);
            this.zedGraphControl2.Name = "zedGraphControl2";
            this.zedGraphControl2.ScrollGrace = 0D;
            this.zedGraphControl2.ScrollMaxX = 0D;
            this.zedGraphControl2.ScrollMaxY = 0D;
            this.zedGraphControl2.ScrollMaxY2 = 0D;
            this.zedGraphControl2.ScrollMinX = 0D;
            this.zedGraphControl2.ScrollMinY = 0D;
            this.zedGraphControl2.ScrollMinY2 = 0D;
            this.zedGraphControl2.Size = new System.Drawing.Size(1024, 592);
            this.zedGraphControl2.TabIndex = 3;
            this.zedGraphControl2.UseExtendedPrintDialog = true;
            // 
            // zedGraphControl1
            // 
            this.zedGraphControl1.Location = new System.Drawing.Point(12, 12);
            this.zedGraphControl1.Margin = new System.Windows.Forms.Padding(12, 12, 12, 12);
            this.zedGraphControl1.Name = "zedGraphControl1";
            this.zedGraphControl1.ScrollGrace = 0D;
            this.zedGraphControl1.ScrollMaxX = 0D;
            this.zedGraphControl1.ScrollMaxY = 0D;
            this.zedGraphControl1.ScrollMaxY2 = 0D;
            this.zedGraphControl1.ScrollMinX = 0D;
            this.zedGraphControl1.ScrollMinY = 0D;
            this.zedGraphControl1.ScrollMinY2 = 0D;
            this.zedGraphControl1.Size = new System.Drawing.Size(1024, 592);
            this.zedGraphControl1.TabIndex = 1;
            this.zedGraphControl1.UseExtendedPrintDialog = true;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.button5);
            this.tabPage2.Controls.Add(this.label5);
            this.tabPage2.Controls.Add(this.textBox7);
            this.tabPage2.Controls.Add(this.label6);
            this.tabPage2.Controls.Add(this.label9);
            this.tabPage2.Controls.Add(this.textBox8);
            this.tabPage2.Controls.Add(this.textBox9);
            this.tabPage2.Controls.Add(this.dataGridViewQubic);
            this.tabPage2.Controls.Add(this.qubicNxtBtm);
            this.tabPage2.Controls.Add(this.zedGraphControl4);
            this.tabPage2.Controls.Add(this.zedGraphControl3);
            this.tabPage2.Location = new System.Drawing.Point(8, 39);
            this.tabPage2.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.tabPage2.Size = new System.Drawing.Size(2084, 1265);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Кубічна апроксимація";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // button5
            // 
            this.button5.Location = new System.Drawing.Point(12, 622);
            this.button5.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(904, 92);
            this.button5.TabIndex = 33;
            this.button5.Text = "Перший крок";
            this.button5.UseVisualStyleBackColor = true;
            this.button5.Click += new System.EventHandler(this.qubicFirst_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(12, 1212);
            this.label5.Margin = new System.Windows.Forms.Padding(12, 0, 12, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(192, 25);
            this.label5.TabIndex = 32;
            this.label5.Text = "Частота коливань";
            // 
            // textBox7
            // 
            this.textBox7.Location = new System.Drawing.Point(496, 1212);
            this.textBox7.Margin = new System.Windows.Forms.Padding(12, 12, 12, 12);
            this.textBox7.Name = "textBox7";
            this.textBox7.Size = new System.Drawing.Size(416, 31);
            this.textBox7.TabIndex = 31;
            this.textBox7.Text = "0";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(12, 1076);
            this.label6.Margin = new System.Windows.Forms.Padding(12, 0, 12, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(325, 25);
            this.label6.TabIndex = 30;
            this.label6.Text = "Рівень допустимої похибки в %";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(8, 958);
            this.label9.Margin = new System.Windows.Forms.Padding(12, 0, 12, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(433, 25);
            this.label9.TabIndex = 29;
            this.label9.Text = "Початкова кількість скінченних елементів";
            // 
            // textBox8
            // 
            this.textBox8.Location = new System.Drawing.Point(496, 1076);
            this.textBox8.Margin = new System.Windows.Forms.Padding(12, 12, 12, 12);
            this.textBox8.Name = "textBox8";
            this.textBox8.Size = new System.Drawing.Size(416, 31);
            this.textBox8.TabIndex = 28;
            this.textBox8.Text = "1";
            // 
            // textBox9
            // 
            this.textBox9.Location = new System.Drawing.Point(496, 948);
            this.textBox9.Margin = new System.Windows.Forms.Padding(12, 12, 12, 12);
            this.textBox9.Name = "textBox9";
            this.textBox9.Size = new System.Drawing.Size(416, 31);
            this.textBox9.TabIndex = 27;
            this.textBox9.Text = "4";
            // 
            // dataGridViewQubic
            // 
            this.dataGridViewQubic.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewQubic.Location = new System.Drawing.Point(928, 622);
            this.dataGridViewQubic.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.dataGridViewQubic.Name = "dataGridViewQubic";
            this.dataGridViewQubic.RowHeadersWidth = 82;
            this.dataGridViewQubic.Size = new System.Drawing.Size(1144, 632);
            this.dataGridViewQubic.TabIndex = 3;
            // 
            // qubicNxtBtm
            // 
            this.qubicNxtBtm.Location = new System.Drawing.Point(12, 788);
            this.qubicNxtBtm.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.qubicNxtBtm.Name = "qubicNxtBtm";
            this.qubicNxtBtm.Size = new System.Drawing.Size(904, 92);
            this.qubicNxtBtm.TabIndex = 2;
            this.qubicNxtBtm.Text = "Наступний крок";
            this.qubicNxtBtm.UseVisualStyleBackColor = true;
            this.qubicNxtBtm.Click += new System.EventHandler(this.qubicNxtBtm_Click);
            // 
            // zedGraphControl4
            // 
            this.zedGraphControl4.Location = new System.Drawing.Point(1048, 12);
            this.zedGraphControl4.Margin = new System.Windows.Forms.Padding(12, 12, 12, 12);
            this.zedGraphControl4.Name = "zedGraphControl4";
            this.zedGraphControl4.ScrollGrace = 0D;
            this.zedGraphControl4.ScrollMaxX = 0D;
            this.zedGraphControl4.ScrollMaxY = 0D;
            this.zedGraphControl4.ScrollMaxY2 = 0D;
            this.zedGraphControl4.ScrollMinX = 0D;
            this.zedGraphControl4.ScrollMinY = 0D;
            this.zedGraphControl4.ScrollMinY2 = 0D;
            this.zedGraphControl4.Size = new System.Drawing.Size(1024, 592);
            this.zedGraphControl4.TabIndex = 1;
            this.zedGraphControl4.UseExtendedPrintDialog = true;
            // 
            // zedGraphControl3
            // 
            this.zedGraphControl3.Location = new System.Drawing.Point(12, 12);
            this.zedGraphControl3.Margin = new System.Windows.Forms.Padding(12, 12, 12, 12);
            this.zedGraphControl3.Name = "zedGraphControl3";
            this.zedGraphControl3.ScrollGrace = 0D;
            this.zedGraphControl3.ScrollMaxX = 0D;
            this.zedGraphControl3.ScrollMaxY = 0D;
            this.zedGraphControl3.ScrollMaxY2 = 0D;
            this.zedGraphControl3.ScrollMinX = 0D;
            this.zedGraphControl3.ScrollMinY = 0D;
            this.zedGraphControl3.ScrollMinY2 = 0D;
            this.zedGraphControl3.Size = new System.Drawing.Size(1024, 592);
            this.zedGraphControl3.TabIndex = 0;
            this.zedGraphControl3.UseExtendedPrintDialog = true;
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(2136, 1196);
            this.button2.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(60, 92);
            this.button2.TabIndex = 8;
            this.button2.Text = "функція Roh";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // MCE
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(192F, 192F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(2142, 1356);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.button2);
            this.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.Name = "MCE";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Гармонічні коливання h-адаптивним МСЕ";
            this.Load += new System.EventHandler(this.MCE_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabPage3.ResumeLayout(false);
            this.tabPage3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewLinear)).EndInit();
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewSquare)).EndInit();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewQubic)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.Button nextBtn;
        private ZedGraph.ZedGraphControl zedGraphControl2;
        private ZedGraph.ZedGraphControl zedGraphControl1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Button qubicNxtBtm;
        private ZedGraph.ZedGraphControl zedGraphControl4;
        private ZedGraph.ZedGraphControl zedGraphControl3;
        private System.Windows.Forms.DataGridView dataGridViewSquare;
        private System.Windows.Forms.DataGridView dataGridViewQubic;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.Button linNextBtn;
        private ZedGraph.ZedGraphControl zedGraphControl5;
        private ZedGraph.ZedGraphControl zedGraphControl6;
        private System.Windows.Forms.DataGridView dataGridViewLinear;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBox4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox textBox5;
        private System.Windows.Forms.TextBox textBox6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox textBox7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox textBox8;
        private System.Windows.Forms.TextBox textBox9;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button5;
    }
}

