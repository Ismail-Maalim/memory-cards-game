using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using MemoryCards.Data;
using MemoryCards.Models;

namespace MemoryCards.Forms
{
    public partial class GameForm : Form
    {
        private static readonly string[] Faces =
        {
            "🐶", "🐱", "🐭", "🐹", "🐰", "🦊", "🐻", "🐼", "🐨",
            "🐯", "🦁", "🐮", "🐷", "🐸", "🐵", "🐔", "🐧", "🦉"
        };

        private readonly Random _random = new Random();
        private readonly User _user;
        private readonly int _level;
        private readonly List<Button> _cards = new List<Button>();
        private Button _firstCard;
        private int _moves;
        private int _seconds;
        private int _matchesFound;
        private int _totalPairs;
        private bool _locked;

        public event Action<GameResult> GameFinished;

        public GameForm(User user, int level)
        {
            InitializeComponent();
            _user = user;
            _level = level;
            lblLevel.Text = "Level " + _level;
            lblPlayer.Text = "Player: " + _user.Username;
            lblMoves.Text = "Moves: 0";
            lblTime.Text = "Time: 0 s";
            BuildBoard();
            gameTimer.Start();
        }

        private void BuildBoard()
        {
            _totalPairs = _level == 1 ? 8 : 18;
            int columns = _level == 1 ? 4 : 6;
            int cardCount = _totalPairs * 2;

            var faces = Faces.ToList();
            Shuffle(faces);
            faces = faces.Take(_totalPairs).ToList();
            faces.AddRange(faces);
            Shuffle(faces);

            _cards.Clear();
            _firstCard = null;
            _matchesFound = 0;
            _moves = 0;
            _seconds = 0;
            _locked = false;
            lblMoves.Text = "Moves: 0";
            lblTime.Text = "Time: 0 s";

            boardPanel.Controls.Clear();
            boardPanel.ColumnStyles.Clear();
            boardPanel.RowStyles.Clear();
            boardPanel.ColumnCount = columns;
            boardPanel.RowCount = (int)Math.Ceiling(cardCount / (double)columns);

            for (int i = 0; i < columns; i++)
            {
                boardPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / columns));
            }
            for (int i = 0; i < boardPanel.RowCount; i++)
            {
                boardPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100f / boardPanel.RowCount));
            }

            for (int i = 0; i < cardCount; i++)
            {
                var card = new Button();
                card.Dock = DockStyle.Fill;
                card.Margin = new Padding(4);
                card.Tag = faces[i];
                card.Text = string.Empty;
                card.BackColor = Color.FromArgb(52, 73, 94);
                card.FlatAppearance.BorderColor = Color.White;
                card.FlatStyle = FlatStyle.Flat;
                card.Font = new Font("Segoe UI Emoji", _level == 1 ? 16F : 12F, FontStyle.Bold);
                card.UseVisualStyleBackColor = false;
                card.Click += Card_Click;
                boardPanel.Controls.Add(card, i % columns, i / columns);
                _cards.Add(card);
            }
        }

        private void Shuffle(List<string> list)
        {
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = _random.Next(i + 1);
                string temp = list[i];
                list[i] = list[j];
                list[j] = temp;
            }
        }

        private void Card_Click(object sender, EventArgs e)
        {
            if (_locked)
            {
                return;
            }

            var card = (Button)sender;
            if (card.Text.Length > 0 || card == _firstCard)
            {
                return;
            }

            RevealCard(card);

            if (_firstCard == null)
            {
                _firstCard = card;
                return;
            }

            _moves++;
            lblMoves.Text = "Moves: " + _moves;

            if ((string)_firstCard.Tag == (string)card.Tag)
            {
                _firstCard.BackColor = Color.FromArgb(46, 204, 113);
                card.BackColor = Color.FromArgb(46, 204, 113);
                _firstCard = null;
                _matchesFound++;
                if (_matchesFound == _totalPairs)
                {
                    FinishGame();
                }
            }
            else
            {
                _locked = true;
                revealTimer.Start();
            }
        }

        private void RevealCard(Button card)
        {
            card.Text = (string)card.Tag;
            card.BackColor = Color.FromArgb(236, 240, 241);
        }

        private void HideCard(Button card)
        {
            card.Text = string.Empty;
            card.BackColor = Color.FromArgb(52, 73, 94);
        }

        private void revealTimer_Tick(object sender, EventArgs e)
        {
            revealTimer.Stop();
            if (_firstCard != null)
            {
                HideCard(_firstCard);
                _firstCard = null;
            }
            foreach (var card in _cards.Where(c => c.Text.Length > 0 && c.BackColor != Color.FromArgb(46, 204, 113)))
            {
                HideCard(card);
            }
            _locked = false;
        }

        private void gameTimer_Tick(object sender, EventArgs e)
        {
            _seconds++;
            lblTime.Text = "Time: " + _seconds + " s";
        }

        private int CalculateScore()
        {
            int basePoints = _level == 1 ? 1000 : 2000;
            int extraMoves = Math.Max(0, _moves - _totalPairs);
            int score = basePoints - extraMoves * 25 - _seconds * 5;
            return Math.Max(score, 0);
        }

        private void FinishGame()
        {
            gameTimer.Stop();

            var result = new GameResult
            {
                UserId = _user.Id,
                Level = _level,
                Score = CalculateScore(),
                Moves = _moves,
                Seconds = _seconds,
                PlayedAt = DateTime.Now
            };

            try
            {
                GameRepository.AddResult(result);
                FileService.AppendGameRecord(_user.Username, result);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Result could not be saved: " + ex.Message, "Memory Cards", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            if (GameFinished != null)
            {
                GameFinished(result);
            }

            MessageBox.Show(
                "Congratulations " + _user.Username + "! You completed Level " + _level + "." + Environment.NewLine + Environment.NewLine +
                "Score: " + result.Score + Environment.NewLine +
                "Moves: " + result.Moves + Environment.NewLine +
                "Time: " + result.Seconds + " s",
                "Level Complete",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            this.Close();
        }

        private void menuRestart_Click(object sender, EventArgs e)
        {
            gameTimer.Stop();
            revealTimer.Stop();
            BuildBoard();
            gameTimer.Start();
        }

        private void menuBackToMenu_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void menuExitApp_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
