
namespace MechanicsMathQuiz
{
    partial class Topicselec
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
            this.MomentsButton = new System.Windows.Forms.Button();
            this.CoeffButton = new System.Windows.Forms.Button();
            this.NewtButton = new System.Windows.Forms.Button();
            this.ProjButton = new System.Windows.Forms.Button();
            this.VectorsButton = new System.Windows.Forms.Button();
            this.Acelbutton = new System.Windows.Forms.Button();
            this.ImpulseButton = new System.Windows.Forms.Button();
            this.AnglesButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // MomentsButton
            // 
            this.MomentsButton.Location = new System.Drawing.Point(61, 137);
            this.MomentsButton.Name = "MomentsButton";
            this.MomentsButton.Size = new System.Drawing.Size(128, 104);
            this.MomentsButton.TabIndex = 0;
            this.MomentsButton.Text = "Moments";
            this.MomentsButton.UseVisualStyleBackColor = true;
            this.MomentsButton.Click += new System.EventHandler(this.MomentsButton_Click);
            // 
            // CoeffButton
            // 
            this.CoeffButton.Location = new System.Drawing.Point(232, 137);
            this.CoeffButton.Name = "CoeffButton";
            this.CoeffButton.Size = new System.Drawing.Size(128, 104);
            this.CoeffButton.TabIndex = 1;
            this.CoeffButton.Text = "Coefficient Of Friction";
            this.CoeffButton.UseVisualStyleBackColor = true;
            this.CoeffButton.Click += new System.EventHandler(this.CoeffButton_Click);
            // 
            // NewtButton
            // 
            this.NewtButton.Location = new System.Drawing.Point(403, 137);
            this.NewtButton.Name = "NewtButton";
            this.NewtButton.Size = new System.Drawing.Size(128, 104);
            this.NewtButton.TabIndex = 2;
            this.NewtButton.Text = "Newton\'s Laws";
            this.NewtButton.UseVisualStyleBackColor = true;
            this.NewtButton.Click += new System.EventHandler(this.NewtButton_Click);
            // 
            // ProjButton
            // 
            this.ProjButton.Location = new System.Drawing.Point(577, 137);
            this.ProjButton.Name = "ProjButton";
            this.ProjButton.Size = new System.Drawing.Size(128, 104);
            this.ProjButton.TabIndex = 3;
            this.ProjButton.Text = "Projectiles";
            this.ProjButton.UseVisualStyleBackColor = true;
            this.ProjButton.Click += new System.EventHandler(this.ProjButton_Click);
            // 
            // VectorsButton
            // 
            this.VectorsButton.Location = new System.Drawing.Point(61, 266);
            this.VectorsButton.Name = "VectorsButton";
            this.VectorsButton.Size = new System.Drawing.Size(128, 104);
            this.VectorsButton.TabIndex = 4;
            this.VectorsButton.Text = "Vectors";
            this.VectorsButton.UseVisualStyleBackColor = true;
            this.VectorsButton.Click += new System.EventHandler(this.VectorsButton_Click);
            // 
            // Acelbutton
            // 
            this.Acelbutton.Location = new System.Drawing.Point(232, 266);
            this.Acelbutton.Name = "Acelbutton";
            this.Acelbutton.Size = new System.Drawing.Size(128, 104);
            this.Acelbutton.TabIndex = 5;
            this.Acelbutton.Text = "Acceleration";
            this.Acelbutton.UseVisualStyleBackColor = true;
            this.Acelbutton.Click += new System.EventHandler(this.Acelbutton_Click);
            // 
            // ImpulseButton
            // 
            this.ImpulseButton.Location = new System.Drawing.Point(403, 266);
            this.ImpulseButton.Name = "ImpulseButton";
            this.ImpulseButton.Size = new System.Drawing.Size(128, 104);
            this.ImpulseButton.TabIndex = 6;
            this.ImpulseButton.Text = "Impulse";
            this.ImpulseButton.UseVisualStyleBackColor = true;
            this.ImpulseButton.Click += new System.EventHandler(this.ImpulseButton_Click);
            // 
            // AnglesButton
            // 
            this.AnglesButton.Location = new System.Drawing.Point(577, 266);
            this.AnglesButton.Name = "AnglesButton";
            this.AnglesButton.Size = new System.Drawing.Size(128, 104);
            this.AnglesButton.TabIndex = 7;
            this.AnglesButton.Text = "Angles at a Force";
            this.AnglesButton.UseVisualStyleBackColor = true;
            this.AnglesButton.Click += new System.EventHandler(this.AnglesButton_Click);
            // 
            // Topicselec
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.AnglesButton);
            this.Controls.Add(this.ImpulseButton);
            this.Controls.Add(this.Acelbutton);
            this.Controls.Add(this.VectorsButton);
            this.Controls.Add(this.ProjButton);
            this.Controls.Add(this.NewtButton);
            this.Controls.Add(this.CoeffButton);
            this.Controls.Add(this.MomentsButton);
            this.Name = "Topicselec";
            this.Text = "Topicselec";
            this.Load += new System.EventHandler(this.Topicselec_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button MomentsButton;
        private System.Windows.Forms.Button CoeffButton;
        private System.Windows.Forms.Button NewtButton;
        private System.Windows.Forms.Button ProjButton;
        private System.Windows.Forms.Button VectorsButton;
        private System.Windows.Forms.Button Acelbutton;
        private System.Windows.Forms.Button ImpulseButton;
        private System.Windows.Forms.Button AnglesButton;
    }
}