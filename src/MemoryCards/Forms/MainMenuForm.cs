using System;
using System.Windows.Forms;
using MemoryCards.Data;
using MemoryCards.Models;

namespace MemoryCards.Forms
{
    public partial class MainMenuForm : Form
    {
        private readonly User _user;
        private GameResult _lastResult;

        public MainMenuForm(User user)
        {
            InitializeComponent();
            _user = user;
            lblWelcome.Text = "Welcome, " + _user.Username + "!";
            RefreshScores();
        }

        private void RefreshScores()
        {
            try
            {
                lblBest.Text = "Best score: " + GameRepository.GetBestScore(_user) + "   |   Games played: " + GameRepository.GetGamesPlayed(_user);
            }
            catch (Exception)
            {
                lblBest.Text = "Best score: -";
            }
            lblLast.Text = _lastResult == null
                ? "No game played in this session yet."
                : string.Format("Last game - Level {0}: {1} points ({2} moves, {3} sec).",
                    _lastResult.Level, _lastResult.Score, _lastResult.Moves, _lastResult.Seconds);
        }

        private void StartGame(int level)
        {
            using (var game = new GameForm(_user, level))
            {
                game.GameFinished += Game_GameFinished;
                game.ShowDialog(this);
            }
            RefreshScores();
        }

        private void Game_GameFinished(GameResult result)
        {
            _lastResult = result;
        }

        private void btnLevel1_Click(object sender, EventArgs e)
        {
            StartGame(1);
        }

        private void btnLevel2_Click(object sender, EventArgs e)
        {
            StartGame(2);
        }

        private void OpenStatistics()
        {
            using (var stats = new StatsForm(_user))
            {
                stats.ShowDialog(this);
            }
            RefreshScores();
        }

        private void btnStats_Click(object sender, EventArgs e)
        {
            OpenStatistics();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void menuNewGameLevel1_Click(object sender, EventArgs e)
        {
            StartGame(1);
        }

        private void menuNewGameLevel2_Click(object sender, EventArgs e)
        {
            StartGame(2);
        }

        private void menuStatistics_Click(object sender, EventArgs e)
        {
            OpenStatistics();
        }

        private void menuExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
