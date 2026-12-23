
namespace MechanicsMathQuiz
{
    partial class Feedback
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
            this.nothing = new System.Windows.Forms.Button();
            this.feedbacktitle = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // nothing
            // 
            this.nothing.BackColor = System.Drawing.Color.White;
            this.nothing.Location = new System.Drawing.Point(34, 86);
            this.nothing.Name = "nothing";
            this.nothing.Size = new System.Drawing.Size(739, 330);
            this.nothing.TabIndex = 0;
            this.nothing.UseVisualStyleBackColor = false;
            // 
            // feedbacktitle
            // 
            this.feedbacktitle.AutoSize = true;
            this.feedbacktitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F);
            this.feedbacktitle.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.feedbacktitle.Location = new System.Drawing.Point(26, 25);
            this.feedbacktitle.Name = "feedbacktitle";
            this.feedbacktitle.Size = new System.Drawing.Size(206, 46);
            this.feedbacktitle.TabIndex = 1;
            this.feedbacktitle.Text = "Feedback:";
            // 
            // Feedback
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.feedbacktitle);
            this.Controls.Add(this.nothing);
            this.Name = "Feedback";
            this.Text = "Feedback";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button nothing;
        private System.Windows.Forms.Label feedbacktitle;
    }
}