using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.DataFormats;

namespace GALANG_IT202NIS_ASSIGNMENT1_MIDTERM
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private double ComputePercentage(double score, double total)
        {
            if (total == 0)
                throw new DivideByZeroException();

            if (score > total)
                throw new Exception("Score cannot be greater than total.");

            if (score < 0 || total < 0)
                throw new Exception("Negative values are not allowed.");

            return (score / total) * 60 + 40;
        }

        private void CPass1_TextChanged(object sender, EventArgs e)
        {

        }

        private void CPass2_TextChanged(object sender, EventArgs e)
        {

        }

        private void CPsw1_TextChanged(object sender, EventArgs e)
        {

        }

        private void CPsw2_TextChanged(object sender, EventArgs e)
        {

        }

        private void CPrecit1_TextChanged(object sender, EventArgs e)
        {

        }

        private void CPrecit2_TextChanged(object sender, EventArgs e)
        {

        }

        private void LElab1_TextChanged(object sender, EventArgs e)
        {

        }

        private void LElab2_TextChanged(object sender, EventArgs e)
        {

        }

        private void LElab3_TextChanged(object sender, EventArgs e)
        {

        }

        private void LElab4_TextChanged(object sender, EventArgs e)
        {

        }

        private void Quiz1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Quiz2_TextChanged(object sender, EventArgs e)
        {

        }

        private void Quiz3_TextChanged(object sender, EventArgs e)
        {

        }

        private void FPpresentation_TextChanged(object sender, EventArgs e)
        {

        }

        private void FPmanuscript_TextChanged(object sender, EventArgs e)
        {

        }

        private void Final_exam_TextChanged(object sender, EventArgs e)
        {

        }

        private void Compute_Click(object sender, EventArgs e)
        {
            try
            {
                // SAMPLE INPUT (you can expand later)
                double score = double.Parse(CPass1.Text);
                double total = 100;

                double classPerformance = ComputePercentage(score, total);

                // SAMPLE VALUES (replace later with full computation)
                double labExercise = 85;
                double quizzes = 88;

                double presentation = double.Parse(FPpresentation.Text);
                double manuscript = double.Parse(FPmanuscript.Text);

                double finalProject = (presentation + manuscript) / 2;

                double writtenExam = double.Parse(Final_exam.Text);

                // FINALS FORMULA
                double finals =
                    (classPerformance * 0.05) +
                    (labExercise * 0.10) +
                    (quizzes * 0.20) +
                    (finalProject * 0.25) +
                    (writtenExam * 0.40);

                // SAVE FINALS
                GradeData.FinalsGrade = finals;

                // FINAL GRADE COMPUTATION
                GradeData.FinalGrade =
                    (GradeData.PrelimGrade * 0.33) +
                    (GradeData.MidtermGrade * 0.33) +
                    (GradeData.FinalsGrade * 0.33);

                MessageBox.Show("Finals Grade: " + finals.ToString("F2"));

                // GO TO FORM4 (RESULT)
                Form4 f4 = new Form4();
                f4.Show();
                this.Hide();
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter valid numbers.");
            }
            catch (DivideByZeroException)
            {
                MessageBox.Show("Total cannot be zero.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Clear_Click(object sender, EventArgs e)
        {
            foreach (Control c in this.Controls)
            {
                if (c is TextBox)
                    ((TextBox)c).Clear();
            }
        }

        private void Exit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
