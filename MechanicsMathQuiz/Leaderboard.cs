
using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace MechanicsMathQuiz
{
    public partial class Leaderboard : Form
    {
        private readonly string filePath = Path.Combine(
            Application.StartupPath, "userandpass1.csv");

        public string currentUser;
        public int overallScore;

        public Leaderboard(string username, int score)
        {
            InitializeComponent();
            currentUser = username;
            overallScore = score;
            LoadScores();
        }

        private void LoadScores()
        {
            List<(string, int)> scores = ReadScores(filePath);
            DisplayLeaderboard(scores);
        }

        private List<(string, int)> ReadScores(string filePath)
        {
            List<(string, int)> scores = new List<(string, int)>();

            if (!File.Exists(filePath))
                return scores;

            using (StreamReader sr = new StreamReader(filePath))
            {
                string line;

                while ((line = sr.ReadLine()) != null)
                {
                    string[] parts = line.Split(',');

                    if (parts.Length >= 3 &&
                        int.TryParse(parts[2], out int score))
                    {
                        scores.Add((parts[0], score));
                    }
                }
            }

            return scores;
        }

        private void DisplayLeaderboard(List<(string, int)> scores)
        {
            scores.Sort((a, b) => b.Item2.CompareTo(a.Item2));

            listBoxLeaderboard.Items.Clear();

            for (int i = 0; i < Math.Min(5, scores.Count); i++)
            {
                string username = scores[i].Item1;
                int score = scores[i].Item2;

                listBoxLeaderboard.Items.Add(
                    $"{i + 1}. {username}: {score}");
            }

            theirRanking.Text = currentUser;
            thierScore.Text = $"{overallScore}";
        }

        private void GotoFeed_Click(object sender, EventArgs e)
        {
            Feedback feedbackForm = new Feedback();
            this.Hide();
            feedbackForm.Show();
        }
    }
}