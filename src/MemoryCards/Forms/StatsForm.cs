using System;
using System.Linq;
using System.Windows.Forms;
using MemoryCards.Data;
using MemoryCards.Models;

namespace MemoryCards.Forms
{
    public partial class StatsForm : Form
    {
        private readonly User _user;

        public StatsForm(User user)
        {
            InitializeComponent();
            _user = user;
            lblHeader.Text = "Statistics for " + _user.Username;
            LoadStatistics();
        }

        private void LoadStatistics()
        {
            try
            {
                var results = GameRepository.GetRecentResults(_user, 10);
                results.Reverse();

                lblBest.Text = "Best score: " + GameRepository.GetBestScore(_user);
                lblAverage.Text = "Average score: " + GameRepository.GetAverageScore(_user).ToString("0.0");

                var fileRecords = FileService.ReadGameRecords();
                int fileRecordsForUser = fileRecords.Count(line =>
                {
                    string[] parts = line.Split(';');
                    return parts.Length >= 2 && parts[1] == _user.Username;
                });
                lblFileCount.Text = "results.csv: " + fileRecordsForUser +
                    " game record(s) stored for this player in the data file.";

                chartScores.Series["Score"].Points.Clear();
                if (results.Count == 0)
                {
                    lblEmpty.Visible = true;
                    chartScores.Visible = false;
                }
                else
                {
                    lblEmpty.Visible = false;
                    chartScores.Visible = true;
                    int index = 1;
                    foreach (var result in results)
                    {
                        chartScores.Series["Score"].Points.AddXY(index++, result.Score);
                    }
                }

                gridResults.DataSource = results
                    .Select(r => new
                    {
                        Date = r.PlayedAt.ToString("dd.MM.yyyy HH:mm"),
                        Level = r.Level,
                        Score = r.Score,
                        Moves = r.Moves,
                        Seconds = r.Seconds
                    })
                    .ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Statistics could not be loaded: " + ex.Message, "Statistics", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
