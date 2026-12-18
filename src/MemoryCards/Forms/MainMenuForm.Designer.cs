namespace MemoryCards.Forms
{
    partial class MainMenuForm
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
            this.menuStrip = new System.Windows.Forms.MenuStrip();
            this.menuGame = new System.Windows.Forms.ToolStripMenuItem();
            this.menuNewGameLevel1 = new System.Windows.Forms.ToolStripMenuItem();
            this.menuNewGameLevel2 = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStatistics = new System.Windows.Forms.ToolStripMenuItem();
            this.menuExit = new System.Windows.Forms.ToolStripMenuItem();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.lblPrompt = new System.Windows.Forms.Label();
            this.lblBest = new System.Windows.Forms.Label();
            this.lblLast = new System.Windows.Forms.Label();
            this.btnLevel1 = new System.Windows.Forms.Button();
            this.btnLevel2 = new System.Windows.Forms.Button();
            this.btnStats = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.menuStrip.SuspendLayout();
            this.SuspendLayout();
            //
            // menuStrip
            //
            this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.menuGame,
                this.menuStatistics});
            this.menuStrip.Location = new System.Drawing.Point(0, 0);
            this.menuStrip.Name = "menuStrip";
            this.menuStrip.Size = new System.Drawing.Size(560, 24);
            this.menuStrip.TabIndex = 0;
            //
            // menuGame
            //
            this.menuGame.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.menuNewGameLevel1,
                this.menuNewGameLevel2,
                this.menuExit});
            this.menuGame.Name = "menuGame";
            this.menuGame.Size = new System.Drawing.Size(50, 20);
            this.menuGame.Text = "&Game";
            //
            // menuNewGameLevel1
            //
            this.menuNewGameLevel1.Name = "menuNewGameLevel1";
            this.menuNewGameLevel1.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.D1)));
            this.menuNewGameLevel1.Size = new System.Drawing.Size(237, 22);
            this.menuNewGameLevel1.Text = "New Game - Level 1";
            this.menuNewGameLevel1.Click += new System.EventHandler(this.menuNewGameLevel1_Click);
            //
            // menuNewGameLevel2
            //
            this.menuNewGameLevel2.Name = "menuNewGameLevel2";
            this.menuNewGameLevel2.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.D2)));
            this.menuNewGameLevel2.Size = new System.Drawing.Size(237, 22);
            this.menuNewGameLevel2.Text = "New Game - Level 2";
            this.menuNewGameLevel2.Click += new System.EventHandler(this.menuNewGameLevel2_Click);
            //
            // menuStatistics
            //
            this.menuStatistics.Name = "menuStatistics";
            this.menuStatistics.Size = new System.Drawing.Size(75, 20);
            this.menuStatistics.Text = "&Statistics";
            this.menuStatistics.Click += new System.EventHandler(this.menuStatistics_Click);
            //
            // menuExit
            //
            this.menuExit.Name = "menuExit";
            this.menuExit.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Q)));
            this.menuExit.Size = new System.Drawing.Size(237, 22);
            this.menuExit.Text = "Exit";
            this.menuExit.Click += new System.EventHandler(this.menuExit_Click);
            //
            // lblWelcome
            //
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblWelcome.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.lblWelcome.Location = new System.Drawing.Point(0, 50);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(560, 34);
            this.lblWelcome.TabIndex = 1;
            this.lblWelcome.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblPrompt
            //
            this.lblPrompt.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblPrompt.ForeColor = System.Drawing.Color.Gray;
            this.lblPrompt.Location = new System.Drawing.Point(0, 92);
            this.lblPrompt.Name = "lblPrompt";
            this.lblPrompt.Size = new System.Drawing.Size(560, 24);
            this.lblPrompt.TabIndex = 2;
            this.lblPrompt.Text = "Match all the card pairs as fast as you can. Choose a level:";
            this.lblPrompt.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblBest
            //
            this.lblBest.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblBest.Location = new System.Drawing.Point(0, 126);
            this.lblBest.Name = "lblBest";
            this.lblBest.Size = new System.Drawing.Size(560, 24);
            this.lblBest.TabIndex = 3;
            this.lblBest.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblLast
            //
            this.lblLast.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblLast.ForeColor = System.Drawing.Color.FromArgb(39, 174, 96);
            this.lblLast.Location = new System.Drawing.Point(0, 152);
            this.lblLast.Name = "lblLast";
            this.lblLast.Size = new System.Drawing.Size(560, 24);
            this.lblLast.TabIndex = 4;
            this.lblLast.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // btnLevel1
            //
            this.btnLevel1.BackColor = System.Drawing.Color.FromArgb(41, 128, 185);
            this.btnLevel1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLevel1.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnLevel1.ForeColor = System.Drawing.Color.White;
            this.btnLevel1.Location = new System.Drawing.Point(130, 200);
            this.btnLevel1.Name = "btnLevel1";
            this.btnLevel1.Size = new System.Drawing.Size(300, 46);
            this.btnLevel1.TabIndex = 5;
            this.btnLevel1.Text = "Play Level 1  (4 x 4)";
            this.btnLevel1.UseVisualStyleBackColor = false;
            this.btnLevel1.Click += new System.EventHandler(this.btnLevel1_Click);
            //
            // btnLevel2
            //
            this.btnLevel2.BackColor = System.Drawing.Color.FromArgb(39, 174, 96);
            this.btnLevel2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLevel2.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnLevel2.ForeColor = System.Drawing.Color.White;
            this.btnLevel2.Location = new System.Drawing.Point(130, 256);
            this.btnLevel2.Name = "btnLevel2";
            this.btnLevel2.Size = new System.Drawing.Size(300, 46);
            this.btnLevel2.TabIndex = 6;
            this.btnLevel2.Text = "Play Level 2  (6 x 6)";
            this.btnLevel2.UseVisualStyleBackColor = false;
            this.btnLevel2.Click += new System.EventHandler(this.btnLevel2_Click);
            //
            // btnStats
            //
            this.btnStats.BackColor = System.Drawing.Color.FromArgb(142, 68, 173);
            this.btnStats.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStats.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnStats.ForeColor = System.Drawing.Color.White;
            this.btnStats.Location = new System.Drawing.Point(130, 314);
            this.btnStats.Name = "btnStats";
            this.btnStats.Size = new System.Drawing.Size(300, 42);
            this.btnStats.TabIndex = 7;
            this.btnStats.Text = "Statistics & Chart";
            this.btnStats.UseVisualStyleBackColor = false;
            this.btnStats.Click += new System.EventHandler(this.btnStats_Click);
            //
            // btnExit
            //
            this.btnExit.BackColor = System.Drawing.Color.FromArgb(127, 140, 141);
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExit.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnExit.ForeColor = System.Drawing.Color.White;
            this.btnExit.Location = new System.Drawing.Point(130, 364);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(300, 40);
            this.btnExit.TabIndex = 8;
            this.btnExit.Text = "Exit";
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            //
            // MainMenuForm
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(560, 430);
            this.Controls.Add(this.lblWelcome);
            this.Controls.Add(this.lblPrompt);
            this.Controls.Add(this.lblBest);
            this.Controls.Add(this.lblLast);
            this.Controls.Add(this.btnLevel1);
            this.Controls.Add(this.btnLevel2);
            this.Controls.Add(this.btnStats);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.menuStrip);
            this.MainMenuStrip = this.menuStrip;
            this.MaximizeBox = false;
            this.Name = "MainMenuForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Memory Cards - Main Menu";
            this.menuStrip.ResumeLayout(false);
            this.menuStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.ToolStripMenuItem menuGame;
        private System.Windows.Forms.ToolStripMenuItem menuNewGameLevel1;
        private System.Windows.Forms.ToolStripMenuItem menuNewGameLevel2;
        private System.Windows.Forms.ToolStripMenuItem menuStatistics;
        private System.Windows.Forms.ToolStripMenuItem menuExit;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblPrompt;
        private System.Windows.Forms.Label lblBest;
        private System.Windows.Forms.Label lblLast;
        private System.Windows.Forms.Button btnLevel1;
        private System.Windows.Forms.Button btnLevel2;
        private System.Windows.Forms.Button btnStats;
        private System.Windows.Forms.Button btnExit;
    }
}
