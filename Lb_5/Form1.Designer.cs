using System.Windows.Forms.DataVisualization.Charting;

namespace Lb_5
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dataGridViewValues;
        private System.Windows.Forms.DataGridView dataGridViewComparison;
        private System.Windows.Forms.Button btnLoad;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnFindModel;
        private System.Windows.Forms.Button btnForecast;
        private System.Windows.Forms.Button btnCompare;
        private System.Windows.Forms.ListBox listBoxCoeffs;
        private System.Windows.Forms.Label labelRMSE;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart;
        private System.Windows.Forms.Button btnLoadExample;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            dataGridViewValues = new DataGridView();
            btnLoad = new Button();
            btnClear = new Button();
            btnFindModel = new Button();
            btnForecast = new Button();
            btnCompare = new Button();
            listBoxCoeffs = new ListBox();
            labelRMSE = new Label();
            btnLoadExample = new Button();
            dataGridViewComparison = new DataGridView();
            numericUpDownForecast = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)dataGridViewValues).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewComparison).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownForecast).BeginInit();
            SuspendLayout();
            // 
            // dataGridViewValues
            // 
            dataGridViewValues.Location = new Point(12, 12);
            dataGridViewValues.Name = "dataGridViewValues";
            dataGridViewValues.Size = new Size(200, 300);
            dataGridViewValues.TabIndex = 0;
            // 
            // btnLoad
            // 
            btnLoad.Location = new Point(230, 12);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(120, 30);
            btnLoad.TabIndex = 2;
            btnLoad.Text = "Ввести дані";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += btnLoad_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(230, 92);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(120, 30);
            btnClear.TabIndex = 4;
            btnClear.Text = "Очистити";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnFindModel
            // 
            btnFindModel.Location = new Point(230, 132);
            btnFindModel.Name = "btnFindModel";
            btnFindModel.Size = new Size(120, 30);
            btnFindModel.TabIndex = 5;
            btnFindModel.Text = "Знайти модель";
            btnFindModel.UseVisualStyleBackColor = true;
            btnFindModel.Click += btnFindModel_Click;
            // 
            // btnForecast
            // 
            btnForecast.Location = new Point(230, 272);
            btnForecast.Name = "btnForecast";
            btnForecast.Size = new Size(120, 30);
            btnForecast.TabIndex = 7;
            btnForecast.Text = "Зпрогнозувати";
            btnForecast.UseVisualStyleBackColor = true;
            btnForecast.Click += btnForecast_Click;
            // 
            // btnCompare
            // 
            btnCompare.Location = new Point(230, 222);
            btnCompare.Name = "btnCompare";
            btnCompare.Size = new Size(120, 30);
            btnCompare.TabIndex = 0;
            btnCompare.Text = "Порівняти прогнози";
            btnCompare.Click += btnCompare_Click;
            // 
            // listBoxCoeffs
            // 
            listBoxCoeffs.FormattingEnabled = true;
            listBoxCoeffs.ItemHeight = 15;
            listBoxCoeffs.Location = new Point(370, 12);
            listBoxCoeffs.Name = "listBoxCoeffs";
            listBoxCoeffs.Size = new Size(200, 94);
            listBoxCoeffs.TabIndex = 10;
            // 
            // labelRMSE
            // 
            labelRMSE.AutoSize = true;
            labelRMSE.Location = new Point(370, 120);
            labelRMSE.Name = "labelRMSE";
            labelRMSE.Size = new Size(0, 15);
            labelRMSE.TabIndex = 11;
            // 
            // btnLoadExample
            // 
            btnLoadExample.Location = new Point(230, 52);
            btnLoadExample.Name = "btnLoadExample";
            btnLoadExample.Size = new Size(120, 30);
            btnLoadExample.TabIndex = 3;
            btnLoadExample.Text = "Завантажити приклад";
            btnLoadExample.UseVisualStyleBackColor = true;
            btnLoadExample.Click += btnLoadExample_Click;
            // 
            // dataGridViewComparison
            // 
            dataGridViewComparison.Location = new Point(12, 358);
            dataGridViewComparison.Name = "dataGridViewComparison";
            dataGridViewComparison.ReadOnly = true;
            dataGridViewComparison.ScrollBars = ScrollBars.Vertical;
            dataGridViewComparison.Size = new Size(776, 254);
            dataGridViewComparison.TabIndex = 1;
            dataGridViewComparison.CellContentClick += dataGridViewComparison_CellContentClick;
            // 
            // numericUpDownForecast
            // 
            numericUpDownForecast.Location = new Point(230, 180);
            numericUpDownForecast.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDownForecast.Name = "numericUpDownForecast";
            numericUpDownForecast.Size = new Size(120, 23);
            numericUpDownForecast.TabIndex = 6;
            numericUpDownForecast.Value = new decimal(new int[] { 2, 0, 0, 0 });
            // 
            // Form1
            // 
            ClientSize = new Size(800, 650);
            Controls.Add(btnCompare);
            Controls.Add(dataGridViewComparison);
            Controls.Add(dataGridViewValues);
            Controls.Add(btnLoad);
            Controls.Add(btnLoadExample);
            Controls.Add(btnClear);
            Controls.Add(btnFindModel);
            Controls.Add(numericUpDownForecast);
            Controls.Add(btnForecast);
            Controls.Add(listBoxCoeffs);
            Controls.Add(labelRMSE);
            Name = "Form1";
            Text = "Прогнозуючий фільтр - лабораторна робота";
            ((System.ComponentModel.ISupportInitialize)dataGridViewValues).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewComparison).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownForecast).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private NumericUpDown numericUpDownForecast;
    }
}
