
using System;
using System.IO;
using System.Windows.Forms;

namespace MechanicsMathQuiz
{
    public partial class Topicselec : Form
    {
        public Topicselec()
        {
            InitializeComponent();
        }

        public void MomentsButton_Click(object sender, EventArgs e)
        {
            Moments QuizScreen = new Moments(
                Path.Combine(Application.StartupPath, "easymomentsquestions1.csv"),
                Path.Combine(Application.StartupPath, "mediummomentquestions.csv"),
                Path.Combine(Application.StartupPath, "hardmomensquestions1.csv"));

            QuizScreen.Show();
        }

        public void CoeffButton_Click(object sender, EventArgs e)
        {
            Moments QuizScreen = new Moments(
                Path.Combine(Application.StartupPath, "easycoefficient.csv"),
                Path.Combine(Application.StartupPath, "mediumcCoefficient.csv"),
                Path.Combine(Application.StartupPath, "hardCoefficient.csv"));

            QuizScreen.Show();
        }

        public void NewtButton_Click(object sender, EventArgs e)
        {
            Moments QuizScreen = new Moments(
                Path.Combine(Application.StartupPath, "easyNewton.csv"),
                Path.Combine(Application.StartupPath, "mediumNewton.csv"),
                Path.Combine(Application.StartupPath, "hardNewton.csv"));

            QuizScreen.Show();
        }

        public void ProjButton_Click(object sender, EventArgs e)
        {
            Moments QuizScreen = new Moments(
                Path.Combine(Application.StartupPath, "easyProjectiles.csv"),
                Path.Combine(Application.StartupPath, "mediumProjectiles.csv"),
                Path.Combine(Application.StartupPath, "hardProjectiles.csv"));

            QuizScreen.Show();
        }

        public void VectorsButton_Click(object sender, EventArgs e)
        {
            Moments QuizScreen = new Moments(
                Path.Combine(Application.StartupPath, "easyVectors.csv"),
                Path.Combine(Application.StartupPath, "mediumVectors.csv"),
                Path.Combine(Application.StartupPath, "hardVectors.csv"));

            QuizScreen.Show();
        }

        public void Acelbutton_Click(object sender, EventArgs e)
        {
            Moments QuizScreen = new Moments(
                Path.Combine(Application.StartupPath, "easyAcceleration.csv"),
                Path.Combine(Application.StartupPath, "mediumAcceleration.csv"),
                Path.Combine(Application.StartupPath, "hardAcceleration.csv"));

            QuizScreen.Show();
        }

        public void ImpulseButton_Click(object sender, EventArgs e)
        {
            Moments QuizScreen = new Moments(
                Path.Combine(Application.StartupPath, "easyImpluse.csv"),
                Path.Combine(Application.StartupPath, "mediumImpulse.csv"),
                Path.Combine(Application.StartupPath, "hardImpulse.csv"));

            QuizScreen.Show();
        }

        public void AnglesButton_Click(object sender, EventArgs e)
        {
            Moments QuizScreen = new Moments(
                Path.Combine(Application.StartupPath, "easyAngles.csv"),
                Path.Combine(Application.StartupPath, "mediumAngles.csv"),
                Path.Combine(Application.StartupPath, "hardAngles.csv"));

            QuizScreen.Show();
        }

        public void Topicselec_Load(object sender, EventArgs e)
        {
        }
    }
}

