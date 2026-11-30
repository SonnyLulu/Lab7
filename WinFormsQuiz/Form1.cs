using System.IO;
namespace WinFormsQuiz
{
    public partial class Form1 : Form
    {
        // array of questions and answers
        string[,] questions = new string[4, 2];

        // track current question
        int currentQuestion = 0;

        // track correct answers
        int correct = 0;

        bool isDark = false;

        int questionCount = 0;

        // startup method that runs automatically when this form loads
        public Form1()
        {
            InitializeComponent();

            // call new LoadQuestions() method to populate quiz data
            LoadQuestions();
        }

        /// <summary>
        /// populate question / answer array
        /// </summary>
        /// <author>Rich</author>
        private void LoadQuestions()
        {
            // populate array
            questions[0, 0] = "What's 5 times 3?";
            questions[0, 1] = "15";
            questions[1, 0] = "What colour is the sky?";
            questions[1, 1] = "Blue";
            questions[2, 0] = "Which came first, the chicken or the egg?";
            questions[2, 1] = "Chicken";
            questions[3, 0] = "What day is our class?";
            questions[3, 1] = "Monday";

            // show 1st question on question label
            // lblQuestion.Text = questions[0, 0];
        }

        /// <summary>
        /// give feedback on answer
        /// </summary>
        /// <param name="text">feedback to show on label</param>
        /// <param name="colour">text color for feedback label</param>
        private void ShowFeedback(string text, Color colour)
        {
            lblMessage.Text = text;

            if (isDark && colour == Color.Black)
            {
                lblMessage.ForeColor = Color.White;
            }
            else
            {
                lblMessage.ForeColor = colour;
            }
        }

        /// <summary>
        /// user has finished
        /// </summary>
        private void FinishQuiz()
        {
            btnSubmit.Enabled = false;
            int percent = GetPercentScore(correct, questionCount);
            string letterGrade = GetGrade(percent);
            lblQuestion.Text = $"Score: {correct}/{questionCount} ({percent})% - Grade: {letterGrade}";

            // store score permanently using a text file
            //string username = txtUsername.Text;
            // After calculating the final score:
            string username = txtUsername.Text.Trim();
            int finalScore = correct;
            string attemptDate = DateTime.Now.ToString("yyyy-MM-dd");

            string attemptLine = $"{username},{finalScore},{attemptDate}{Environment.NewLine}";
            File.AppendAllText("attempts.txt", attemptLine);
            System.IO.File.AppendAllText("leaderboard.txt", $"{username},{percent}{Environment.NewLine}");
        }

        /// <summary>
        /// show % of correct answers
        /// </summary>
        /// <param name="correct"># correct answers</param>
        /// <param name="total"># of total questions</param>
        /// <returns>% w/o decimals</returns>
        private int GetPercentScore(int correct, int total)
        {
            if (total == 0)
            {
                return 0;
            }
            return correct * 100 / total;
        }

        /// <summary>
        /// determine letter grade based on % correct
        /// </summary>
        /// <param name="percent">correct %</param>
        /// <returns>letter grade</returns>
        private string GetGrade(int percent)
        {
            if (percent >= 90)
            {
                return "A";
            }
            else if (percent >= 80)
            {
                return "B";
            }
            else if (percent >= 70)
            {
                return "C";
            }
            else if (percent >= 60)
            {
                return "D";
            }
            else
            {
                return "F";
            }
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                // testing 1st question only - convert answer to an int
                // int answer = int.Parse(txtAnswer.Text);

                // if user has entered correct answer in the textbox
                if (txtAnswer.Text == questions[currentQuestion, 1])
                {
                    ShowFeedback("Correct", Color.Green);

                    // add 1 to correct answer count
                    correct++;
                }
                else
                {
                    // wrong answer
                    ShowFeedback("Incorrect", Color.Red);
                }

                // increment current question 
                currentQuestion++;

                // are there more questions?
                if (currentQuestion < questionCount) //questions.GetLength(0))
                {
                    //  move to next question                
                    lblQuestion.Text = questions[currentQuestion, 0];
                }
                else
                {
                    // user is done - no more questions
                    FinishQuiz();
                }

                // clear last answer
                txtAnswer.Text = "";
            }
            catch (FormatException)
            {
                ShowFeedback("Enter a whole number", Color.Red);
                txtAnswer.Focus();
            }
            catch (OverflowException)
            {
                ShowFeedback("That number is too large", Color.Red);
                txtAnswer.Focus();
            }

            return; // stop here

            // MessageBox.Show("You clicked me");

        }

        private void btnRestart_Click(object sender, EventArgs e)
        {
            currentQuestion = 0;
            correct = 0;
            lblMessage.Text = "Restarting the Quiz";
            lblMessage.ForeColor = Color.Black;
            //lblQuestion.Text = questions[0, 0];
            //btnSubmit.Enabled = true;
            lblQuestion.Text = "";
            questionCount = 0;
            lblQuestionCount.Text = "Question Count";
            txtQuestionCount.Text = "";
            txtAnswer.Enabled = false;
            btnSubmit.Enabled = false;
        }

        private void btnToggleTheme_Click(object sender, EventArgs e)
        {
            if (isDark == true)
            {
                this.BackColor = Color.Black;
                lblMessage.ForeColor = Color.White;
                lblQuestion.ForeColor = Color.White;
                lblUsername.ForeColor = Color.White;
                txtAnswer.ForeColor = Color.White;
                txtUsername.ForeColor = Color.White;
                //btnSubmit.ForeColor = Color.Black;
                //btnRestart.ForeColor = Color.Black;
                //btnToggleTheme.ForeColor = Color.Black;
                txtAnswer.BackColor = Color.Gray;
                isDark = false;
                lblQuestionCount.ForeColor = Color.White;
                lblTimeLimit.ForeColor = Color.White;
            }
            else
            {
                {
                    this.BackColor = Color.White;
                    lblMessage.ForeColor = Color.Black;
                    lblQuestion.ForeColor = Color.Black;
                    lblUsername.ForeColor= Color.Black;
                    txtAnswer.ForeColor = Color.Black;
                    txtUsername.ForeColor= Color.Black;
                    //btnSubmit.ForeColor = Color.White;
                    //btnRestart.ForeColor = Color.White;
                    //btnToggleTheme.ForeColor = Color.White;
                    txtAnswer.BackColor = Color.DimGray;
                    isDark = true;
                    lblQuestionCount.ForeColor = Color.Black;
                    lblTimeLimit.ForeColor = Color.Black;
                }
            }
        }

        private void btnSetTimeLimit_Click(object sender, EventArgs e)
        {
            // use int.TryParse to TRY converting value to an int without crashing
            // if text input is a valid number, store it in timeLimit var
            // TryParse returns true if value is a number, false if it is not a number
            if (int.TryParse(txtTimeLimit.Text, out int timeLimit) == true)
            {
                lblTimeLimit.Text = $"Time Limit: {timeLimit}";
                // remove any error message
                ShowFeedback("", Color.Black);
            }
            else
            {
                ShowFeedback("Invalid Time Limit", Color.Red);
                txtTimeLimit.Focus();
            }

        }

        private void btnSetQuestionCount_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtQuestionCount.Text, out int qCount) == true)
            {
                if (qCount < 1 || qCount > questions.GetLength(0))
                {
                    ShowFeedback("Invalid Question Count", Color.Red);
                    txtQuestionCount.Focus();
                }
                else
                {
                    // validate username not empty
                    if (String.IsNullOrWhiteSpace(txtUsername.Text))
                    {
                        ShowFeedback("Username is required", Color.Red);
                        return;
                    }

                    questionCount = qCount;
                    lblQuestionCount.Text = $"Question Count: {qCount}";
                    // remove any error message
                    ShowFeedback("", Color.Black);
                    txtAnswer.Enabled = true;
                    btnSubmit.Enabled = true;
                    lblQuestion.Text = questions[0, 0];
                }
            }
            else
            {
                ShowFeedback("Invalid Question Count", Color.Red);
                txtQuestionCount.Focus();
            }
        }

        private void btnLeaderboard_Click(object sender, EventArgs e)
        {
            // show leaderboard form
            var frmLeaderboard = new frmLeaderboard();
            frmLeaderboard.Show();
        }

        private void btnAttemptHistory_Click(object sender, EventArgs e)
        {
            frmAttemptHistory historyForm = new frmAttemptHistory();
            historyForm.Show();
        }
    }
}
