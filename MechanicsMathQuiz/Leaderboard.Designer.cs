
namespace MechanicsMathQuiz
{
    partial class Leaderboard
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
            this.background = new System.Windows.Forms.Button();
            this.back = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.label = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.theirRanking = new System.Windows.Forms.Label();
            this.thierScore = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.listBoxLeaderboard = new System.Windows.Forms.ListBox();
            this.GotoFeed = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // background
            // 
            this.background.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.background.Location = new System.Drawing.Point(0, -2);
            this.background.Name = "background";
            this.background.Size = new System.Drawing.Size(802, 452);
            this.background.TabIndex = 0;
            this.background.UseVisualStyleBackColor = false;
            // 
            // back
            // 
            this.back.BackColor = System.Drawing.Color.White;
            this.back.Location = new System.Drawing.Point(26, 13);
            this.back.Name = "back";
            this.back.Size = new System.Drawing.Size(371, 425);
            this.back.TabIndex = 1;
            this.back.UseVisualStyleBackColor = false;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.White;
            this.button1.Location = new System.Drawing.Point(403, 11);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(373, 426);
            this.button1.TabIndex = 2;
            this.button1.UseVisualStyleBackColor = false;
            // 
            // label
            // 
            this.label.BackColor = System.Drawing.Color.White;
            this.label.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F);
            this.label.Location = new System.Drawing.Point(83, 31);
            this.label.Name = "label";
            this.label.Size = new System.Drawing.Size(291, 64);
            this.label.TabIndex = 3;
            this.label.Text = "You Ranked:";
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.White;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F);
            this.label1.Location = new System.Drawing.Point(50, 224);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(324, 64);
            this.label1.TabIndex = 4;
            this.label1.Text = "With A Score Of:";
            // 
            // theirRanking
            // 
            this.theirRanking.BackColor = System.Drawing.Color.White;
            this.theirRanking.Font = new System.Drawing.Font("Microsoft Sans Serif", 30F);
            this.theirRanking.Location = new System.Drawing.Point(163, 106);
            this.theirRanking.Name = "theirRanking";
            this.theirRanking.Size = new System.Drawing.Size(86, 101);
            this.theirRanking.TabIndex = 5;
            // 
            // thierScore
            // 
            this.thierScore.BackColor = System.Drawing.Color.White;
            this.thierScore.Font = new System.Drawing.Font("Microsoft Sans Serif", 30F);
            this.thierScore.Location = new System.Drawing.Point(163, 297);
            this.thierScore.Name = "thierScore";
            this.thierScore.Size = new System.Drawing.Size(115, 101);
            this.thierScore.TabIndex = 6;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.White;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F);
            this.label2.Location = new System.Drawing.Point(410, 31);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(366, 64);
            this.label2.TabIndex = 7;
            this.label2.Text = "TOP FIVE PLAYERS:";
            // 
            // listBoxLeaderboard
            // 
            this.listBoxLeaderboard.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.listBoxLeaderboard.FormattingEnabled = true;
            this.listBoxLeaderboard.ItemHeight = 36;
            this.listBoxLeaderboard.Location = new System.Drawing.Point(417, 99);
            this.listBoxLeaderboard.Name = "listBoxLeaderboard";
            this.listBoxLeaderboard.Size = new System.Drawing.Size(344, 292);
            this.listBoxLeaderboard.TabIndex = 8;
            // 
            // GotoFeed
            // 
            this.GotoFeed.Location = new System.Drawing.Point(640, 398);
            this.GotoFeed.Name = "GotoFeed";
            this.GotoFeed.Size = new System.Drawing.Size(121, 29);
            this.GotoFeed.TabIndex = 9;
            this.GotoFeed.Text = "See Feedback";
            this.GotoFeed.UseVisualStyleBackColor = true;
            this.GotoFeed.Click += new System.EventHandler(this.GotoFeed_Click);
            // 
            // Leaderboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.GotoFeed);
            this.Controls.Add(this.listBoxLeaderboard);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.thierScore);
            this.Controls.Add(this.theirRanking);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.back);
            this.Controls.Add(this.background);
            this.Name = "Leaderboard";
            this.Text = "Leaderboard";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button background;
        private System.Windows.Forms.Button back;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label theirRanking;
        private System.Windows.Forms.Label thierScore;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ListBox listBoxLeaderboard;
        private System.Windows.Forms.Button GotoFeed;
    }
}