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
    public partial class SignUpForm : Form
    {
        // Path to CSV file
        public const string csvFilePath = @"\userandpass.csv";

        // Constructor
        public SignUpForm()
        {
            InitializeComponent();
        }

        // Event handler for OK button click
        private void okButton_Click(object sender, EventArgs e)
        {
            // Trim whitespace from username and password inputs
            string username = usernamesign.Text.Trim();
            string password = passwordsign.Text.Trim();

            // Validate username length
            if (username.Length < 10 || username.Length > 15)
            {
                // Display error message for invalid username length
                MessageBox.Show("Username must be between 10 and 15 characters long.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ClearFields(); // Clear input fields
                return;
            }

            // Validate password length and if it contains a number
            if (password.Length < 10 || password.Length > 15 || !password.Any(char.IsDigit))
            {
                // Display error message for invalid password length or format
                MessageBox.Show("Password must be between 10 and 15 characters long and contain at least one digit.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ClearFields(); // Clear input fields
                return;
            }

            // Check if the user already exists
            if (UserExists(username))
            {
                // Display error message for existing username
                MessageBox.Show("Username already exists. Please choose a different one.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ClearFields(); // Clear input fields
                return;
            }

            // Add the new user to the CSV file
            AddUserToCSV(username, password);

            // Show next forms
            Topicselec topicForm = new Topicselec();
            topicForm.Show();
            Moments momentsForm = new Moments(username);

            // Clear text boxes after registration
            ClearFields();
        }

        // Function to check if the user already exists in the CSV file
        private bool UserExists(string username)
        {
            // Read CSV file line by line to check for existing username
            using (var reader = new StreamReader(csvFilePath))
            {
                while (!reader.EndOfStream)
                {
                    var line = reader.ReadLine();
                    var values = line.Split(',');

                    // Compare usernames case-insensitively
                    if (values.Length > 0 && values[0].Equals(username, StringComparison.OrdinalIgnoreCase))
                    {
                        return true; // Username exists
                    }
                }
            }
            return false; // Username does not exist
        }

        // Function to add a new user to the CSV file
        public void AddUserToCSV(string username, string password)
        {
            // Append new user information to CSV file
            using (var writer = new StreamWriter(csvFilePath, true))
            {
                writer.WriteLine($"{username},{password}");
            }
        }

        // Event handler for back button click
        private void backButton_Click(object sender, EventArgs e)
        {
            // Close the current form to go back to the main menu
            this.Close();
        }

        // Helper method to clear text boxes
        private void ClearFields()
        {
            // Clear username and password text boxes
            usernamesign.Clear();
            passwordsign.Clear();
        }
    }

}



