namespace WinFormsQuiz
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Button btnRestart;
            btnSubmit = new Button();
            lblMessage = new Label();
            lblQuestion = new Label();
            txtAnswer = new TextBox();
            btnToggleTheme = new Button();
            lblTimeLimit = new Label();
            txtTimeLimit = new TextBox();
            btnSetTimeLimit = new Button();
            btnSetQuestionCount = new Button();
            txtQuestionCount = new TextBox();
            lblQuestionCount = new Label();
            lblUsername = new Label();
            txtUsername = new TextBox();
            btnLeaderboard = new Button();
            btnAttemptHistory = new Button();
            btnRestart = new Button();
            SuspendLayout();
            // 
            // btnRestart
            // 
            btnRestart.Location = new Point(668, 686);
            btnRestart.Margin = new Padding(5);
            btnRestart.Name = "btnRestart";
            btnRestart.Size = new Size(208, 64);
            btnRestart.TabIndex = 5;
            btnRestart.Text = "Restart";
            btnRestart.UseVisualStyleBackColor = true;
            btnRestart.Click += btnRestart_Click;
            // 
            // btnSubmit
            // 
            btnSubmit.Location = new Point(416, 686);
            btnSubmit.Margin = new Padding(5);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(208, 64);
            btnSubmit.TabIndex = 4;
            btnSubmit.Text = "Submit";
            btnSubmit.UseVisualStyleBackColor = true;
            btnSubmit.Click += btnSubmit_Click;
            // 
            // lblMessage
            // 
            lblMessage.AutoSize = true;
            lblMessage.Font = new Font("Segoe UI", 16F);
            lblMessage.Location = new Point(543, 360);
            lblMessage.Margin = new Padding(5, 0, 5, 0);
            lblMessage.MinimumSize = new Size(718, 0);
            lblMessage.Name = "lblMessage";
            lblMessage.Size = new Size(718, 45);
            lblMessage.TabIndex = 1;
            lblMessage.Text = "Enter your answer below";
            lblMessage.TextAlign = ContentAlignment.TopCenter;
            // 
            // lblQuestion
            // 
            lblQuestion.AutoSize = true;
            lblQuestion.Location = new Point(543, 546);
            lblQuestion.Margin = new Padding(5, 0, 5, 0);
            lblQuestion.MinimumSize = new Size(718, 0);
            lblQuestion.Name = "lblQuestion";
            lblQuestion.Size = new Size(718, 38);
            lblQuestion.TabIndex = 2;
            lblQuestion.TextAlign = ContentAlignment.TopCenter;
            // 
            // txtAnswer
            // 
            txtAnswer.Location = new Point(543, 606);
            txtAnswer.Margin = new Padding(5);
            txtAnswer.MaxLength = 11;
            txtAnswer.Name = "txtAnswer";
            txtAnswer.Size = new Size(716, 45);
            txtAnswer.TabIndex = 3;
            // 
            // btnToggleTheme
            // 
            btnToggleTheme.Location = new Point(920, 686);
            btnToggleTheme.Margin = new Padding(5);
            btnToggleTheme.Name = "btnToggleTheme";
            btnToggleTheme.Size = new Size(208, 64);
            btnToggleTheme.TabIndex = 5;
            btnToggleTheme.Text = "Toggle Theme";
            btnToggleTheme.UseVisualStyleBackColor = true;
            btnToggleTheme.Click += btnToggleTheme_Click;
            // 
            // lblTimeLimit
            // 
            lblTimeLimit.AutoSize = true;
            lblTimeLimit.Location = new Point(543, 157);
            lblTimeLimit.Margin = new Padding(5, 0, 5, 0);
            lblTimeLimit.Name = "lblTimeLimit";
            lblTimeLimit.Size = new Size(146, 38);
            lblTimeLimit.TabIndex = 6;
            lblTimeLimit.Text = "Time Limit";
            // 
            // txtTimeLimit
            // 
            txtTimeLimit.Location = new Point(803, 155);
            txtTimeLimit.Margin = new Padding(5);
            txtTimeLimit.Name = "txtTimeLimit";
            txtTimeLimit.Size = new Size(201, 45);
            txtTimeLimit.TabIndex = 7;
            // 
            // btnSetTimeLimit
            // 
            btnSetTimeLimit.Location = new Point(1053, 146);
            btnSetTimeLimit.Margin = new Padding(5);
            btnSetTimeLimit.Name = "btnSetTimeLimit";
            btnSetTimeLimit.Size = new Size(208, 59);
            btnSetTimeLimit.TabIndex = 8;
            btnSetTimeLimit.Text = "Set";
            btnSetTimeLimit.UseVisualStyleBackColor = true;
            btnSetTimeLimit.Click += btnSetTimeLimit_Click;
            // 
            // btnSetQuestionCount
            // 
            btnSetQuestionCount.Location = new Point(1053, 234);
            btnSetQuestionCount.Margin = new Padding(5);
            btnSetQuestionCount.Name = "btnSetQuestionCount";
            btnSetQuestionCount.Size = new Size(208, 59);
            btnSetQuestionCount.TabIndex = 11;
            btnSetQuestionCount.Text = "Set";
            btnSetQuestionCount.UseVisualStyleBackColor = true;
            btnSetQuestionCount.Click += btnSetQuestionCount_Click;
            // 
            // txtQuestionCount
            // 
            txtQuestionCount.Location = new Point(803, 243);
            txtQuestionCount.Margin = new Padding(5);
            txtQuestionCount.MaxLength = 2;
            txtQuestionCount.Name = "txtQuestionCount";
            txtQuestionCount.Size = new Size(201, 45);
            txtQuestionCount.TabIndex = 10;
            // 
            // lblQuestionCount
            // 
            lblQuestionCount.AutoSize = true;
            lblQuestionCount.Location = new Point(543, 246);
            lblQuestionCount.Margin = new Padding(5, 0, 5, 0);
            lblQuestionCount.Name = "lblQuestionCount";
            lblQuestionCount.Size = new Size(199, 38);
            lblQuestionCount.TabIndex = 9;
            lblQuestionCount.Text = "# of Questions";
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Location = new Point(546, 67);
            lblUsername.Margin = new Padding(5, 0, 5, 0);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(142, 38);
            lblUsername.TabIndex = 12;
            lblUsername.Text = "Username";
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(804, 67);
            txtUsername.Margin = new Padding(5);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(201, 45);
            txtUsername.TabIndex = 13;
            // 
            // btnLeaderboard
            // 
            btnLeaderboard.Location = new Point(1172, 686);
            btnLeaderboard.Margin = new Padding(5);
            btnLeaderboard.Name = "btnLeaderboard";
            btnLeaderboard.Size = new Size(208, 64);
            btnLeaderboard.TabIndex = 14;
            btnLeaderboard.Text = "Leaderboard";
            btnLeaderboard.UseVisualStyleBackColor = true;
            btnLeaderboard.Click += btnLeaderboard_Click;
            // 
            // btnAttemptHistory
            // 
            btnAttemptHistory.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAttemptHistory.Location = new Point(171, 686);
            btnAttemptHistory.Name = "btnAttemptHistory";
            btnAttemptHistory.Size = new Size(208, 64);
            btnAttemptHistory.TabIndex = 15;
            btnAttemptHistory.Text = "Attempt History";
            btnAttemptHistory.UseVisualStyleBackColor = true;
            btnAttemptHistory.Click += btnAttemptHistory_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(15F, 38F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1822, 978);
            Controls.Add(btnAttemptHistory);
            Controls.Add(btnLeaderboard);
            Controls.Add(txtUsername);
            Controls.Add(lblUsername);
            Controls.Add(btnSetQuestionCount);
            Controls.Add(txtQuestionCount);
            Controls.Add(lblQuestionCount);
            Controls.Add(btnSetTimeLimit);
            Controls.Add(txtTimeLimit);
            Controls.Add(lblTimeLimit);
            Controls.Add(btnToggleTheme);
            Controls.Add(btnRestart);
            Controls.Add(txtAnswer);
            Controls.Add(lblQuestion);
            Controls.Add(lblMessage);
            Controls.Add(btnSubmit);
            Font = new Font("Segoe UI", 14F);
            Margin = new Padding(5);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnSubmit;
        private Label lblMessage;
        private Label lblQuestion;
        private TextBox txtAnswer;
        private Button btnToggleTheme;
        private Button btnRestart;
        private Label lblTimeLimit;
        private TextBox txtTimeLimit;
        private Button btnSetTimeLimit;
        private Button btnSetQuestionCount;
        private TextBox txtQuestionCount;
        private Label lblQuestionCount;
        private Label lblUsername;
        private TextBox txtUsername;
        private Button btnLeaderboard;
        private Button btnAttemptHistory;
    }
}
