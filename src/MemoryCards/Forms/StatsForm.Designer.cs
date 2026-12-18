namespace MemoryCards.Forms
{
    partial class StatsForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.lblHeader = new System.Windows.Forms.Label();
            this.lblBest = new System.Windows.Forms.Label();
            this.lblAverage = new System.Windows.Forms.Label();
            this.lblFileCount = new System.Windows.Forms.Label();
            this.chartScores = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.lblEmpty = new System.Windows.Forms.Label();
            this.gridResults = new System.Windows.Forms.DataGridView();
            this.btnClose = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.chartScores)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridResults)).BeginInit();
            this.SuspendLayout();
            //
            // lblHeader
            //
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblHeader.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.lblHeader.Location = new System.Drawing.Point(12, 12);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(500, 30);
            this.lblHeader.TabIndex = 0;
            //
            // lblBest
            //
            this.lblBest.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblBest.Location = new System.Drawing.Point(12, 48);
            this.lblBest.Name = "lblBest";
            this.lblBest.Size = new System.Drawing.Size(340, 24);
            this.lblBest.TabIndex = 1;
            //
            // lblAverage
            //
            this.lblAverage.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblAverage.Location = new System.Drawing.Point(360, 48);
            this.lblAverage.Name = "lblAverage";
            this.lblAverage.Size = new System.Drawing.Size(348, 24);
            this.lblAverage.TabIndex = 2;
            //
            // lblFileCount
            //
            this.lblFileCount.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblFileCount.ForeColor = System.Drawing.Color.Gray;
            this.lblFileCount.Location = new System.Drawing.Point(12, 74);
            this.lblFileCount.Name = "lblFileCount";
            this.lblFileCount.Size = new System.Drawing.Size(696, 22);
            this.lblFileCount.TabIndex = 3;
            //
            // chartScores
            //
            chartArea1.Name = "MainArea";
            this.chartScores.ChartAreas.Add(chartArea1);
            this.chartScores.Location = new System.Drawing.Point(12, 100);
            this.chartScores.Name = "chartScores";
            series1.ChartArea = "MainArea";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series1.IsValueShownAsLabel = true;
            series1.Legend = "";
            series1.Name = "Score";
            this.chartScores.Series.Add(series1);
            this.chartScores.Size = new System.Drawing.Size(696, 260);
            this.chartScores.TabIndex = 4;
            this.chartScores.Text = "chartScores";
            //
            // lblEmpty
            //
            this.lblEmpty.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblEmpty.ForeColor = System.Drawing.Color.Gray;
            this.lblEmpty.Location = new System.Drawing.Point(12, 210);
            this.lblEmpty.Name = "lblEmpty";
            this.lblEmpty.Size = new System.Drawing.Size(696, 30);
            this.lblEmpty.TabIndex = 5;
            this.lblEmpty.Text = "No games played yet. Play a game to see your score chart.";
            this.lblEmpty.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblEmpty.Visible = false;
            //
            // gridResults
            //
            this.gridResults.AllowUserToAddRows = false;
            this.gridResults.AllowUserToDeleteRows = false;
            this.gridResults.AllowUserToResizeRows = false;
            this.gridResults.BackgroundColor = System.Drawing.Color.White;
            this.gridResults.ReadOnly = true;
            this.gridResults.RowHeadersVisible = false;
            this.gridResults.Location = new System.Drawing.Point(12, 368);
            this.gridResults.Name = "gridResults";
            this.gridResults.Size = new System.Drawing.Size(696, 126);
            this.gridResults.TabIndex = 6;
            //
            // btnClose
            //
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(127, 140, 141);
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(600, 502);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(108, 30);
            this.btnClose.TabIndex = 7;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            //
            // StatsForm
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(720, 540);
            this.Controls.Add(this.lblHeader);
            this.Controls.Add(this.lblBest);
            this.Controls.Add(this.lblAverage);
            this.Controls.Add(this.lblFileCount);
            this.Controls.Add(this.chartScores);
            this.Controls.Add(this.lblEmpty);
            this.Controls.Add(this.gridResults);
            this.Controls.Add(this.btnClose);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "StatsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Memory Cards - Statistics";
            ((System.ComponentModel.ISupportInitialize)(this.chartScores)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridResults)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Label lblBest;
        private System.Windows.Forms.Label lblAverage;
        private System.Windows.Forms.Label lblFileCount;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartScores;
        private System.Windows.Forms.Label lblEmpty;
        private System.Windows.Forms.DataGridView gridResults;
        private System.Windows.Forms.Button btnClose;
    }
}
