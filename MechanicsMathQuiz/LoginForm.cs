using DocumentFormat.OpenXml.Spreadsheet;
using OpenXmlPowerTools;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Threading.Tasks;

namespace MechanicsMathQuiz
{
    public partial class LoginForm : Form
    { private void label1_Click(object sender, EventArgs e)
        {

        }
        public LoginForm()
        {
            InitializeComponent();
        }

        private void backButton_Click(object sender, EventArgs e)
        {
            // Go back to the main menu
            this.Close();
        }

        private void okButton_Click(object sender, EventArgs e)
        {
            string FilePath = Directory.GetCurrentDirectory();
            string FileName = @"\userandpass.csv";
            string FnUse = FilePath + FileName;
            bool validUser = false;

            // Input validation
            if (string.IsNullOrEmpty(usernamelog.Text) || string.IsNullOrEmpty(passwordlog.Text))
            {
                MessageBox.Show("Please enter both username and password.");
                return;
            }

            using (TextReader file = new StreamReader(FnUse))
            {
                string line;
                file.ReadLine(); // Skip header line
                while ((line = file.ReadLine()) != null)
                {
                    string[] splitData = line.Split(',');

                    string user = splitData[0];
                    string pass = splitData[1];
                    if (usernamelog.Text == user && passwordlog.Text == pass)
                    {
                        validUser = true;
                        string username = usernamelog.Text;
                        // Set the currentUser in the leaderboard form
                        Moments momentsForm = new Moments(username);
                        break; // No need to continue looping once a valid user is found
                    }
                }
            }

            // Clear username and password fields
            usernamelog.Text = "";
            passwordlog.Text = "";

            if (validUser)
            {
                // Accept & go to the next form - topic selection
                Topicselec topicForm = new Topicselec();
                topicForm.Show();
                this.Hide(); // Hide the current form
            }
            else
            {
                // Let them try entering it in again
                MessageBox.Show("Wrong username or password, try again...");
            }
        }
    }
}
    

