
namespace MechanicsMathQuiz
{
    partial class Moments
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.button4 = new System.Windows.Forms.Button();
            this.answerEnter = new System.Windows.Forms.TextBox();
            this.NextQuestionButton = new System.Windows.Forms.Button();
            this.QuestionEnter = new System.Windows.Forms.Label();
            this.timer = new System.Windows.Forms.Timer(this.components);
            this.visualTimer = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // button4
            // 
            this.button4.BackColor = System.Drawing.Color.White;
            this.button4.Location = new System.Drawing.Point(42, 154);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(719, 266);
            this.button4.TabIndex = 0;
            this.button4.UseVisualStyleBackColor = false;
            // 
            // answerEnter
            // 
            this.answerEnter.Location = new System.Drawing.Point(71, 173);
            this.answerEnter.Multiline = true;
            this.answerEnter.Name = "answerEnter";
            this.answerEnter.Size = new System.Drawing.Size(665, 179);
            this.answerEnter.TabIndex = 3;
            // 
            // NextQuestionButton
            // 
            this.NextQuestionButton.Location = new System.Drawing.Point(603, 289);
            this.NextQuestionButton.Name = "NextQuestionButton";
            this.NextQuestionButton.Size = new System.Drawing.Size(121, 51);
            this.NextQuestionButton.TabIndex = 4;
            this.NextQuestionButton.Text = "Next Question";
            this.NextQuestionButton.UseVisualStyleBackColor = true;
            this.NextQuestionButton.Click += new System.EventHandler(this.NextQuestionButton_Click_1);
            // 
            // QuestionEnter
            // 
            this.QuestionEnter.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.QuestionEnter.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.QuestionEnter.Location = new System.Drawing.Point(42, 21);
            this.QuestionEnter.Name = "QuestionEnter";
            this.QuestionEnter.Size = new System.Drawing.Size(540, 117);
            this.QuestionEnter.TabIndex = 5;
            // 
            // timer
            // 
            this.timer.Interval = 600;
            this.timer.Tick += new System.EventHandler(this.timer_Tick);
            // 
            // visualTimer
            // 
            this.visualTimer.Font = new System.Drawing.Font("Microsoft Sans Serif", 30F);
            this.visualTimer.Location = new System.Drawing.Point(588, 37);
            this.visualTimer.Name = "visualTimer";
            this.visualTimer.Size = new System.Drawing.Size(173, 89);
            this.visualTimer.TabIndex = 6;
            // 
            // Moments
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.ClientSize = new System.Drawing.Size(797, 449);
            this.Controls.Add(this.visualTimer);
            this.Controls.Add(this.QuestionEnter);
            this.Controls.Add(this.NextQuestionButton);
            this.Controls.Add(this.answerEnter);
            this.Controls.Add(this.button4);
            this.Name = "Moments";
            this.Load += new System.EventHandler(this.Moments_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.TextBox answerEnter;
        private System.Windows.Forms.Button NextQuestionButton;
        public System.Windows.Forms.Label QuestionEnter;
        private System.Windows.Forms.Timer timer;
        private System.Windows.Forms.Label visualTimer;
    }
}