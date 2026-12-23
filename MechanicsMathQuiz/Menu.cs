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
    public partial class Menu : Form
    {
        public Menu()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            // Hide the main menu form
            this.Hide();

            LoginForm loginForm = new LoginForm();
            loginForm.FormClosed += (s, args) => this.Show(); // Show the main menu form when the login form is closed
            loginForm.Show(); // Show the login form 

        }


        private void button2_Click(object sender, EventArgs e)
        {
            // Hide the main menu form
            this.Hide();

            SignUpForm signUpForm = new SignUpForm(); 
            // Show the main menu form when the sign-up form is closed
            signUpForm.FormClosed += (s, args) => this.Show();
            // Show the sign-up form
            signUpForm.Show(); 
        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
