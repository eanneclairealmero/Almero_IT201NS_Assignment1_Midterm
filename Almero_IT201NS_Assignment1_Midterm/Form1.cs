using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Almero_IT201NS_Assignment1_Midterm
{
    public partial class Grade : Form
    {
        public Grade()
        {
            InitializeComponent();
        }
        double GetPercentage(TextBox scoreBox, TextBox totalBox)
        {
            double score = 0;
            double total = 0;

            double.TryParse(scoreBox.Text, out score);
            double.TryParse(totalBox.Text, out total);

            if (total == 0)
                return 0;

            return (score / total) * 60 + 40;
        }

        private void Grade_Load(object sender, EventArgs e)
        {
           
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label20_Click(object sender, EventArgs e)
        {

        }

        private void label94_Click(object sender, EventArgs e)
        {

        }

        private void textBox8_TextChanged(object sender, EventArgs e)
        {

        }

        private void label32_Click(object sender, EventArgs e)
        {

        }

        private void label33_Click(object sender, EventArgs e)
        {

        }

        private void label123_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void textBox9_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnPrelimCompute_Click(object sender, EventArgs e)
        {
            double s, t;
            double sumClass = 0;
            TextBox[] scores = {txtPreClassAssign1Score, txtPreClassAssign2Score,
        txtPreClassSeat1Score, txtPreClassSeat2Score,
        txtPreClassRec1Score, txtPreClassRec2Score
    };
            TextBox[] totals = {txtPreClassAssign1Total, txtPreClassAssign2Total,
        txtPreClassSeat1Total, txtPreClassSeat2Total,
        txtPreClassRec1Total, txtPreClassRec2Total
    };
            for (int i = 0; i < scores.Length; i++)
            {
                if (!double.TryParse(scores[i].Text, out s) || !double.TryParse(totals[i].Text, out t))
                {
                    MessageBox.Show("Invalid input in Class Performance.");
                    return;
                }

                if (s < 0 || t <= 0 || s > t)
                {
                    MessageBox.Show("Check values in Class Performance.");
                    return;
                }
                double p = (s / t) * 60 + 40;
                if (p > 100) p = 100;
                sumClass += p;
            }
            double preClass = sumClass / 6;
            txtPreClassAvg.Text = preClass.ToString("0.00");
            double sumLab = 0;
            TextBox[] labScores = { txtPreLab1Score, txtPreLab2Score, txtPreLab3Score, txtPreLab4Score };
            TextBox[] labTotals = { txtPreLab1Total, txtPreLab2Total, txtPreLab3Total, txtPreLab4Total };
            for (int i = 0; i < labScores.Length; i++)
            {
                if (!double.TryParse(labScores[i].Text, out s) || !double.TryParse(labTotals[i].Text, out t))
                {
                    MessageBox.Show("Invalid input in Lab Exercise.");
                    return;
                }
                if (s < 0 || t <= 0 || s > t)
                {
                    MessageBox.Show("Check values in Lab Exercise.");
                    return;
                }
                double p = (s / t) * 60 + 40;
                if (p > 100) p = 100;
                sumLab += p;
            }
            double preLab = sumLab / 4;
            txtPreLabAvg.Text = preLab.ToString("0.00");
            double sumQuiz = 0;
            TextBox[] quizScores = { txtPreQuiz1Score, txtPreQuiz2Score, txtPreQuiz3Score };
            TextBox[] quizTotals = { txtPreQuiz1Total, txtPreQuiz2Total, txtPreQuiz3Total };
            for (int i = 0; i < quizScores.Length; i++)
            {
                if (!double.TryParse(quizScores[i].Text, out s) || !double.TryParse(quizTotals[i].Text, out t))
                {
                    MessageBox.Show("Invalid input in Quizzes.");
                    return;
                }
                if (s < 0 || t <= 0 || s > t)
                {
                    MessageBox.Show("Check values in Quizzes.");
                    return;
                }
                double p = (s / t) * 60 + 40;
                if (p > 100) p = 100;
                sumQuiz += p;
            }
            double preQuiz = sumQuiz / 3;
            txtPreQuizAvg.Text = preQuiz.ToString("0.00");
            double sumLabExam = 0;
            TextBox[] examScores = { txtPreLabExam1Score, txtPreLabExam2Score };
            TextBox[] examTotals = { txtPreLabExam1Total, txtPreLabExam2Total };
            for (int i = 0; i < examScores.Length; i++)
            {
                if (!double.TryParse(examScores[i].Text, out s) || !double.TryParse(examTotals[i].Text, out t))
                {
                    MessageBox.Show("Invalid input in Lab Exam.");
                    return;
                }
                if (s < 0 || t <= 0 || s > t)
                {
                    MessageBox.Show("Check values in Lab Exam.");
                    return;
                }
                double p = (s / t) * 60 + 40;
                if (p > 100) p = 100;
                sumLabExam += p;
            }
            double preLabExam = sumLabExam / 2;
            txtPreLabExamAvg.Text = preLabExam.ToString("0.00");
            if (!double.TryParse(txtPreWrittenScore.Text, out s) || !double.TryParse(txtPreWrittenTotal.Text, out t))
            {
                MessageBox.Show("Invalid input in Written Exam.");
                return;
            }
            if (s < 0 || t <= 0 || s > t)
            {
                MessageBox.Show("Check Written Exam values.");
                return;
            }
            double preWritten = (s / t) * 60 + 40;
            if (preWritten > 100) preWritten = 100;
            txtPreWrittenAvg.Text = preWritten.ToString("0.00");

            double prelimFinal =
                (preClass * 0.10) +
                (preLab * 0.10) +
                (preQuiz * 0.20) +
                (preLabExam * 0.20) +
                (preWritten * 0.40);
            txtPrelimAverage.Text = prelimFinal.ToString("0.00");
            txtFinalPrelim.Text = prelimFinal.ToString("0.00");

        }

        private void btnComputeFinalGrade_Click(object sender, EventArgs e)
        {
            double pre, mid, fin;

            if (!double.TryParse(txtFinalPrelim.Text, out pre) ||
                !double.TryParse(txtFinalMidterm.Text, out mid) ||
                !double.TryParse(txtFinalFinals.Text, out fin))
            {
                MessageBox.Show("Compute all sections first.");
                return;
            }

            double finalGrade = (pre + mid + fin) / 3;

            if (finalGrade > 100)
                finalGrade = 100;

            txtFinalGrade.Text = finalGrade.ToString("0.00");
        }

        private void btnMidtermCompute_Click(object sender, EventArgs e)
        {
            double s, t;
            double sumClass = 0;
            TextBox[] scores = {txtMidClassAssign1Score, txtMidClassAssign2Score,txtMidClassSeat1Score, txtMidClassSeat2Score,
        txtMidClassRec1Score, txtMidClassRec2Score
    };
            TextBox[] totals = {txtMidClassAssign1Total, txtMidClassAssign2Total,txtMidClassSeat1Total, txtMidClassSeat2Total,
        txtMidClassRec1Total, txtMidClassRec2Total
    };
            for (int i = 0; i < scores.Length; i++)
            {
                if (!double.TryParse(scores[i].Text, out s) || !double.TryParse(totals[i].Text, out t))
                {
                    MessageBox.Show("Invalid input in Class Performance (Midterm).");
                    return;
                }
                if (s < 0 || t <= 0 || s > t)
                {
                    MessageBox.Show("Check values in Class Performance (Midterm).");
                    return;
                }
                double p = (s / t) * 60 + 40;
                if (p > 100) p = 100;
                sumClass += p;
            }
            double midClass = sumClass / 6;
            txtMidClassAvg.Text = midClass.ToString("0.00");
            double sumLab = 0;
            TextBox[] labScores = {txtMidLab1Score, txtMidLab2Score,txtMidLab3Score, txtMidLab4Score
    };

            TextBox[] labTotals = {txtMidLab1Total, txtMidLab2Total,txtMidLab3Total, txtMidLab4Total
    };
            for (int i = 0; i < labScores.Length; i++)
            {
                if (!double.TryParse(labScores[i].Text, out s) || !double.TryParse(labTotals[i].Text, out t))
                {
                    MessageBox.Show("Invalid input in Lab Exercise (Midterm).");
                    return;
                }
                if (s < 0 || t <= 0 || s > t)
                {
                    MessageBox.Show("Check values in Lab Exercise (Midterm).");
                    return;
                }
                double p = (s / t) * 60 + 40;
                if (p > 100) p = 100;
                sumLab += p;
            }
            double midLab = sumLab / 4;
            txtMidLabAvg.Text = midLab.ToString("0.00");

            double sumQuiz = 0;
            TextBox[] quizScores = {txtMidQuiz1Score, txtMidQuiz2Score, txtMidQuiz3Score
    };
            TextBox[] quizTotals = {txtMidQuiz1Total, txtMidQuiz2Total, txtMidQuiz3Total
    };
            for (int i = 0; i < quizScores.Length; i++)
            {
                if (!double.TryParse(quizScores[i].Text, out s) || !double.TryParse(quizTotals[i].Text, out t))
                {
                    MessageBox.Show("Invalid input in Quizzes (Midterm).");
                    return;
                }
                if (s < 0 || t <= 0 || s > t)
                {
                    MessageBox.Show("Check values in Quizzes (Midterm).");
                    return;
                }
                double p = (s / t) * 60 + 40;
                if (p > 100) p = 100;
                sumQuiz += p;
            }
            double midQuiz = sumQuiz / 3;
            txtMidQuizAvg.Text = midQuiz.ToString("0.00");

            double sumLabExam = 0;
            TextBox[] examScores = {txtMidLabExam1Score, txtMidLabExam2Score
    };

            TextBox[] examTotals = {txtMidLabExam1Total, txtMidLabExam2Total
    };

            for (int i = 0; i < examScores.Length; i++)
            {
                if (!double.TryParse(examScores[i].Text, out s) || !double.TryParse(examTotals[i].Text, out t))
                {
                    MessageBox.Show("Invalid input in Lab Exam (Midterm).");
                    return;
                }
                if (s < 0 || t <= 0 || s > t)
                {
                    MessageBox.Show("Check values in Lab Exam (Midterm).");
                    return;
                }
                double p = (s / t) * 60 + 40;
                if (p > 100) p = 100;
                sumLabExam += p;
            }
            double midLabExam = sumLabExam / 2;
            txtMidLabExamAvg.Text = midLabExam.ToString("0.00");
            if (!double.TryParse(txtMidWrittenScore.Text, out s) || !double.TryParse(txtMidWrittenTotal.Text, out t))
            {
                MessageBox.Show("Invalid input in Written Exam (Midterm).");
                return;
            }
            if (s < 0 || t <= 0 || s > t)
            {
                MessageBox.Show("Check Written Exam values (Midterm).");
                return;
            }

            double midWritten = (s / t) * 60 + 40;
            if (midWritten > 100) midWritten = 100;
            txtMidWrittenAvg.Text = midWritten.ToString("0.00");
            double midFinal =
                (midClass * 0.10) +
                (midLab * 0.10) +
                (midQuiz * 0.20) +
                (midLabExam * 0.20) +
                (midWritten * 0.40);

            txtMidtermAverage.Text = midFinal.ToString("0.00");
            txtFinalMidterm.Text = midFinal.ToString("0.00");
        }

        private void btnFinalsCompute_Click(object sender, EventArgs e)
        {
            double s, t;
            double sumClass = 0;

            TextBox[] scores = {txtFinClassAssign1Score, txtFinClassAssign2Score,txtFinClassSeat1Score, txtFinClassSeat2Score,
        txtFinClassRec1Score, txtFinClassRec2Score
    };

            TextBox[] totals = {txtFinClassAssign1Total, txtFinClassAssign2Total,txtFinClassSeat1Total, txtFinClassSeat2Total,
        txtFinClassRec1Total, txtFinClassRec2Total
    };
            for (int i = 0; i < scores.Length; i++)
            {
                if (!double.TryParse(scores[i].Text, out s) || !double.TryParse(totals[i].Text, out t))
                {
                    MessageBox.Show("Invalid input in Class Performance (Finals).");
                    return;
                }

                if (s < 0 || t <= 0 || s > t)
                {
                    MessageBox.Show("Check values in Class Performance (Finals).");
                    return;
                }
                double p = (s / t) * 60 + 40;
                if (p > 100) p = 100;

                sumClass += p;
            }
            double finClass = sumClass / 6;
            txtFinClassAvg.Text = finClass.ToString("0.00");
            double sumLab = 0;

            TextBox[] labScores = {txtFinLab1Score, txtFinLab2Score,txtFinLab3Score, txtFinLab4Score
    };

            TextBox[] labTotals = {txtFinLab1Total, txtFinLab2Total,txtFinLab3Total, txtFinLab4Total
    };
            for (int i = 0; i < labScores.Length; i++)
            {
                if (!double.TryParse(labScores[i].Text, out s) || !double.TryParse(labTotals[i].Text, out t))
                {
                    MessageBox.Show("Invalid input in Lab Exercise (Finals).");
                    return;
                }
                if (s < 0 || t <= 0 || s > t)
                {
                    MessageBox.Show("Check values in Lab Exercise (Finals).");
                    return;
                }
                double p = (s / t) * 60 + 40;
                if (p > 100) p = 100;

                sumLab += p;
            }

            double finLab = sumLab / 4;
            txtFinLabAvg.Text = finLab.ToString("0.00");
            double sumQuiz = 0;

            TextBox[] quizScores = {txtFinQuiz1Score, txtFinQuiz2Score, txtFinQuiz3Score
    };

            TextBox[] quizTotals = {txtFinQuiz1Total, txtFinQuiz2Total, txtFinQuiz3Total
    };
            for (int i = 0; i < quizScores.Length; i++)
            {
                if (!double.TryParse(quizScores[i].Text, out s) || !double.TryParse(quizTotals[i].Text, out t))
                {
                    MessageBox.Show("Invalid input in Quizzes (Finals).");
                    return;
                }

                if (s < 0 || t <= 0 || s > t)
                {
                    MessageBox.Show("Check values in Quizzes (Finals).");
                    return;
                }

                double p = (s / t) * 60 + 40;
                if (p > 100) p = 100;

                sumQuiz += p;
            }
            double finQuiz = sumQuiz / 3;
            txtFinQuizAvg.Text = finQuiz.ToString("0.00");

            double sumLabExam = 0;

            TextBox[] examScores = {txtFinLabExam1Score, txtFinLabExam2Score
    };

            TextBox[] examTotals = {txtFinLabExam1Total, txtFinLabExam2Total
    };
            for (int i = 0; i < examScores.Length; i++)
            {
                if (!double.TryParse(examScores[i].Text, out s) || !double.TryParse(examTotals[i].Text, out t))
                {
                    MessageBox.Show("Invalid input in Lab Exam (Finals).");
                    return;
                }

                if (s < 0 || t <= 0 || s > t)
                {
                    MessageBox.Show("Check values in Lab Exam (Finals).");
                    return;
                }
                double p = (s / t) * 60 + 40;
                if (p > 100) p = 100;
                sumLabExam += p;
            }
            double finLabExam = sumLabExam / 2;
            txtFinLabExamAvg.Text = finLabExam.ToString("0.00");
            if (!double.TryParse(txtFinWrittenScore.Text, out s) || !double.TryParse(txtFinWrittenTotal.Text, out t))
            {
                MessageBox.Show("Invalid input in Written Exam (Finals).");
                return;
            }

            if (s < 0 || t <= 0 || s > t)
            {
                MessageBox.Show("Check Written Exam values (Finals).");
                return;
            }
            double finWritten = (s / t) * 60 + 40;
            if (finWritten > 100) finWritten = 100;
            txtFinWrittenAvg.Text = finWritten.ToString("0.00");
            double sumProj = 0;

            TextBox[] projScores = {txtFinProjPresentationScore,txtFinProjManuscriptScore
    };

            TextBox[] projTotals = {txtFinProjPresentationTotal,txtFinProjManuscriptTotal
    };
            for (int i = 0; i < projScores.Length; i++)
            {
                if (!double.TryParse(projScores[i].Text, out s) || !double.TryParse(projTotals[i].Text, out t))
                {
                    MessageBox.Show("Invalid input in Final Project.");
                    return;
                }
                if (s < 0 || t <= 0 || s > t)
                {
                    MessageBox.Show("Check Final Project values.");
                    return;
                }

                double p = (s / t) * 60 + 40;
                if (p > 100) p = 100;

                sumProj += p;
            }
            double finProj = sumProj / 2;
            txtFinProjAvg.Text = finProj.ToString("0.00");
            double finFinal =
                (finClass * 0.10) +
                (finLab * 0.10) +
                (finQuiz * 0.15) +
                (finLabExam * 0.15) +
                (finWritten * 0.25) +
                (finProj * 0.25);
            txtFinalsAverage.Text = finFinal.ToString("0.00");
            txtFinalFinals.Text = finFinal.ToString("0.00");

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
    }

