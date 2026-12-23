using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MechanicsMathQuiz
{
    public partial class Feedback : Form
    {
        // Define the number of questions
        private const int NumQuestions = 3;
        private List<string> questions = new List<string>(); // List to store dynamically generated questions
        private List<string> userAnswers = new List<string>(); // List to store user's answers
        private List<string> correctAnswers = new List<string>(); // List to store correct answers

        // Constructor for the Feedback form
        public Feedback()
        {
            InitializeComponent(); // Initializes the form components
        }

        // Event handler for when the Feedback form is loaded
        private void FeedbackForm_Load(object sender, EventArgs e)
        {
            // Generate questions dynamically
            for (int i = 1; i <= NumQuestions; i++)
            {
                questions.Add($"Question {i}: What is the answer?"); // Generates questions and adds them to the list
            }

            // Display questions to the user and collect their answers
            for (int i = 0; i < NumQuestions; i++)
            {
                string question = questions[i]; // Gets the current question
                string userAnswer = Microsoft.VisualBasic.Interaction.InputBox(question, "Question"); // Displays an input box to the user for answering
                userAnswers.Add(userAnswer); // Adds user's answer to the list
            }

            // Assuming correct answers are hardcoded for demonstration purposes
            correctAnswers = new List<string> { "Answer 1", "Answer 2", "Answer 3" }; // Sets correct answers for comparison

            // Display feedback with incorrect answers and correct answers
            string feedback = "Feedback:\n\n";
            for (int i = 0; i < NumQuestions; i++)
            {
                string question = questions[i]; // Gets the current question
                string userAnswer = userAnswers[i]; // Gets the user's answer for the current question
                string correctAnswer = correctAnswers[i]; // Gets the correct answer for the current question

                if (userAnswer != correctAnswer) // Checks if user's answer is incorrect
                {
                    feedback += "Question: " + question + "\n"; // Appends the question to the feedback
                    feedback += "Your Answer: " + userAnswer + "\n"; // Appends user's answer to the feedback
                    feedback += "Correct Answer: " + correctAnswer + "\n\n"; // Appends correct answer to the feedback
                }
            }

            MessageBox.Show(feedback, "Feedback"); // Displays the feedback to the user in a message box
        }
    }
}
