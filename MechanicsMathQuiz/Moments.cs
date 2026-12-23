using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MechanicsMathQuiz
{
    public partial class Moments : Form
    {

        private int remainingTimeSeconds = 600; // 10 minutes

        //get in the 3 csv files for the topic, with easy, medium and hard questions.

        public string CurrentUser;
        public Moments(string username)
        { 
            InitializeComponent();
            CurrentUser = username;
        }
        public  Moments(string easyFile, string mediumFile, string hardFile)
        {
            InitializeComponent();
            easyQuizFile = easyFile;
            mediumQuizFile = mediumFile;
            hardQuizFile = hardFile;
            LoadQuizData();
            DisplayQuestion();
            // Start the countdown timer
            timer.Interval = 1000; // For 1 second
            timer.Tick += timer_Tick;
            timer.Start();
        }

       
       
        public string easyQuizFile = "nothing";
        public string mediumQuizFile = "nothing";
        public string hardQuizFile = "nothing";

        public string user;

        public string FilePath = Directory.GetCurrentDirectory();

        private string[,] quizData;
        //which number question we're on
        private int currentQuestionIndex = 0;
        //keep score
        public int score = 0;
        //how many correct answers in a row
        private int correctAnswersInCurrentLevel = 0;
        //diffculty level for the question, 0 for easy, 1 for medium, 2 for hard
        private int currentDifficultyLevel = 0;

        public void LoadQuizData()
        {
            //make sure the difficulty level produces questions from the 3 different question level files.
            string filePath;
           
            if (currentDifficultyLevel == 0)
            {
               
                filePath = easyQuizFile;
            }
            else if (currentDifficultyLevel == 1)
            {
               
                filePath = mediumQuizFile;
                
            }
            else
            {
               
                filePath = hardQuizFile;
            }

            string fullPath = Path.Combine(FilePath, filePath);

            string[] lines = File.ReadAllLines(fullPath);
            quizData = new string[lines.Length, 2];

            for (int i = 0; i < lines.Length; i++)
            {
                string[] parts = lines[i].Split(',');
                quizData[i, 0] = parts[0];
                quizData[i, 1] = parts[1];
            }
        }

        public void DisplayQuestion()
        {
            if (currentQuestionIndex < quizData.GetLength(0))
            {
                QuestionEnter.Text = quizData[currentQuestionIndex, 0];
                answerEnter.Clear();
            }
            else
            {
                //go to feedback/leaderboard screen
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            
            Topicselec topicForm = new Topicselec();
            topicForm.Show();
        }

        private void Moments_Load(object sender, EventArgs e)
        {

        }

        public void NextQuestionButton_Click_1(object sender, EventArgs e)
        {
            string userAnswer = answerEnter.Text;
            string correctAnswer = quizData[currentQuestionIndex, 1];

            if (userAnswer.Equals(correctAnswer, StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Correct!");
                score++;
                correctAnswersInCurrentLevel++;
                if (correctAnswersInCurrentLevel == 3 && currentDifficultyLevel < 2)
                {
                    correctAnswersInCurrentLevel = 0;
                    currentDifficultyLevel++;
                    LoadQuizData(); // Load questions from the next difficulty level
                }
            }
            else
            {
                    correctAnswersInCurrentLevel = 0; // Reset the counter
                    // Move down a difficulty level if applicable
                    if (correctAnswersInCurrentLevel == 0 && currentDifficultyLevel > 0)
                    {
                       
                        LoadQuizData(); // Load questions from next difficulty level
                    }
                    
                MessageBox.Show("Incorrect! The correct answer was:" + correctAnswer);
                //add that question to the list of incorrect answers for the feedback page later
            }

            currentQuestionIndex++;
            DisplayQuestion();
        }
       
        public void timer_Tick(object sender, EventArgs e)
        {
            remainingTimeSeconds--;

            // Update the timer label to display the remaining time
            int minutes = remainingTimeSeconds / 60;
            int seconds = remainingTimeSeconds % 60;
            visualTimer.Text = $"{minutes:00}:{seconds:00}";

            if (remainingTimeSeconds <= 0)
            {
                // Stop the timer and show a message when the countdown reaches zero
                timer.Stop();
                this.Close();
                this.Hide();
                // Open up the leaderboard
                Leaderboard leaderboardForm = new Leaderboard(CurrentUser, score); 
                leaderboardForm.Show(); 
                MessageBox.Show("Your Score was: " + score); ;
            }
        }
    }
}
