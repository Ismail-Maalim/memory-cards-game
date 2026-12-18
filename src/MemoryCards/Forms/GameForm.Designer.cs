namespace MemoryCards.Forms
{
    partial class GameForm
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
            this.components = new System.ComponentModel.Container();
            this.menuStrip = new System.Windows.Forms.MenuStrip();
            this.menuGame = new System.Windows.Forms.ToolStripMenuItem();
            this.menuRestart = new System.Windows.Forms.ToolStripMenuItem();
            this.menuBackToMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.menuExitApp = new System.Windows.Forms.ToolStripMenuItem();
            this.panelTop = new System.Windows.Forms.Panel();
            this.lblLevel = new System.Windows.Forms.Label();
            this.lblPlayer = new System.Windows.Forms.Label();
            this.lblMoves = new System.Windows.Forms.Label();
            this.lblTime = new System.Windows.Forms.Label();
            this.boardPanel = new System.Windows.Forms.TableLayoutPanel();
            this.gameTimer = new System.Windows.Forms.Timer(this.components);
            this.revealTimer = new System.Windows.Forms.Timer(this.components);
            this.menuStrip.SuspendLayout();
            this.panelTop.SuspendLayout();
            this.SuspendLayout();
            //
            // menuStrip
            //
            this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.menuGame});
            this.menuStrip.Location = new System.Drawing.Point(0, 0);
            this.menuStrip.Name = "menuStrip";
            this.menuStrip.Size = new System.Drawing.Size(640, 24);
            this.menuStrip.TabIndex = 0;
            //
            // menuGame
            //
            this.menuGame.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.menuRestart,
                this.menuBackToMenu,
                this.menuExitApp});
            this.menuGame.Name = "menuGame";
            this.menuGame.Size = new System.Drawing.Size(50, 20);
            this.menuGame.Text = "&Game";
            //
            // menuRestart
            //
            this.menuRestart.Name = "menuRestart";
            this.menuRestart.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.R)));
            this.menuRestart.Size = new System.Drawing.Size(180, 22);
            this.menuRestart.Text = "Restart";
            this.menuRestart.Click += new System.EventHandler(this.menuRestart_Click);
            //
            // menuBackToMenu
            //
            this.menuBackToMenu.Name = "menuBackToMenu";
            this.menuBackToMenu.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Escape)));
            this.menuBackToMenu.Size = new System.Drawing.Size(180, 22);
            this.menuBackToMenu.Text = "Back to Menu";
            this.menuBackToMenu.Click += new System.EventHandler(this.menuBackToMenu_Click);
            //
            // menuExitApp
            //
            this.menuExitApp.Name = "menuExitApp";
            this.menuExitApp.Size = new System.Drawing.Size(180, 22);
            this.menuExitApp.Text = "Exit";
            this.menuExitApp.Click += new System.EventHandler(this.menuExitApp_Click);
            //
            // panelTop
            //
            this.panelTop.Controls.Add(this.lblLevel);
            this.panelTop.Controls.Add(this.lblPlayer);
            this.panelTop.Controls.Add(this.lblMoves);
            this.panelTop.Controls.Add(this.lblTime);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 24);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(640, 50);
            this.panelTop.TabIndex = 1;
            //
            // lblLevel
            //
            this.lblLevel.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblLevel.Location = new System.Drawing.Point(12, 15);
            this.lblLevel.Name = "lblLevel";
            this.lblLevel.Size = new System.Drawing.Size(120, 24);
            this.lblLevel.TabIndex = 0;
            this.lblLevel.Text = "Level 1";
            //
            // lblPlayer
            //
            this.lblPlayer.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblPlayer.Location = new System.Drawing.Point(140, 16);
            this.lblPlayer.Name = "lblPlayer";
            this.lblPlayer.Size = new System.Drawing.Size(190, 24);
            this.lblPlayer.TabIndex = 1;
            this.lblPlayer.Text = "Player:";
            //
            // lblMoves
            //
            this.lblMoves.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblMoves.Location = new System.Drawing.Point(340, 16);
            this.lblMoves.Name = "lblMoves";
            this.lblMoves.Size = new System.Drawing.Size(130, 24);
            this.lblMoves.TabIndex = 2;
            this.lblMoves.Text = "Moves: 0";
            //
            // lblTime
            //
            this.lblTime.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTime.Location = new System.Drawing.Point(480, 16);
            this.lblTime.Name = "lblTime";
            this.lblTime.Size = new System.Drawing.Size(140, 24);
            this.lblTime.TabIndex = 3;
            this.lblTime.Text = "Time: 0 s";
            //
            // boardPanel
            //
            this.boardPanel.BackColor = System.Drawing.Color.FromArgb(34, 49, 63);
            this.boardPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.boardPanel.Location = new System.Drawing.Point(0, 74);
            this.boardPanel.Name = "boardPanel";
            this.boardPanel.Padding = new System.Windows.Forms.Padding(10);
            this.boardPanel.Size = new System.Drawing.Size(640, 626);
            this.boardPanel.TabIndex = 2;
            //
            // gameTimer
            //
            this.gameTimer.Interval = 1000;
            this.gameTimer.Tick += new System.EventHandler(this.gameTimer_Tick);
            //
            // revealTimer
            //
            this.revealTimer.Interval = 800;
            this.revealTimer.Tick += new System.EventHandler(this.revealTimer_Tick);
            //
            // GameForm
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(640, 700);
            this.Controls.Add(this.boardPanel);
            this.Controls.Add(this.panelTop);
            this.Controls.Add(this.menuStrip);
            this.KeyPreview = true;
            this.MainMenuStrip = this.menuStrip;
            this.Name = "GameForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Memory Cards - Game";
            this.menuStrip.ResumeLayout(false);
            this.menuStrip.PerformLayout();
            this.panelTop.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.ToolStripMenuItem menuGame;
        private System.Windows.Forms.ToolStripMenuItem menuRestart;
        private System.Windows.Forms.ToolStripMenuItem menuBackToMenu;
        private System.Windows.Forms.ToolStripMenuItem menuExitApp;
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblLevel;
        private System.Windows.Forms.Label lblPlayer;
        private System.Windows.Forms.Label lblMoves;
        private System.Windows.Forms.Label lblTime;
        private System.Windows.Forms.TableLayoutPanel boardPanel;
        private System.Windows.Forms.Timer gameTimer;
        private System.Windows.Forms.Timer revealTimer;
    }
}
