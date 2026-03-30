namespace GALANG_IT202NIS_ASSIGNMENT1_MIDTERM
{
    public partial class Form1 : Form
    {
        public Form1()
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

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }

        private void label21_Click(object sender, EventArgs e)
        {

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

        private void textBox14_TextChanged(object sender, EventArgs e)
        {

        }

        private void LEXAMlab2_TextChanged(object sender, EventArgs e)
        {

        }

        private void prelim_exam_TextChanged(object sender, EventArgs e)
        {

        }

        private void Compute_Click(object sender, EventArgs e)
        {
            try
            {
                // =========================
                // CLASS PERFORMANCE INPUTS
                // =========================
                double[] scores = new double[6];

                TextBox[] scoreBoxes =
                {
            CPass1, CPass2, CPsw1, CPsw2, CPrecit1, CPrecit2
        };

                // GET VALUES (VALIDATION)
                for (int i = 0; i < scores.Length; i++)
                {
                    if (!double.TryParse(scoreBoxes[i].Text, out scores[i]))
                    {
                        MessageBox.Show("Invalid input in " + scoreBoxes[i].Name);
                        return;
                    }

                    // VALIDATION
                    if (scores[i] < 0)
                    {
                        MessageBox.Show("Negative values are not allowed.");
                        return;
                    }
                }

                // =========================
                // COMPUTE EACH (TOTAL = 100)
                // =========================
                for (int i = 0; i < scores.Length; i++)
                {
                    scores[i] = (scores[i] / 100) * 60 + 40;
                }

                // =========================
                // CLASS PERFORMANCE AVERAGE
                // =========================
                double classPerformance = 0;

                for (int i = 0; i < scores.Length; i++)
                {
                    classPerformance += scores[i];
                }

                classPerformance /= scores.Length;

                // =========================
                // OTHER COMPONENTS
                // =========================

                double writtenExam;

                if (!double.TryParse(prelim_exam.Text, out writtenExam))
                {
                    MessageBox.Show("Invalid input in prelim_exam");
                    return;
                }

                // TEMP VALUES (SAFE FOR NOW)
                double labExercise = 85;
                double quizzes = 88;
                double labExam = 90;

                // =========================
                // PRELIM FORMULA
                // =========================
                double prelim =
                    (classPerformance * 0.10) +
                    (labExercise * 0.10) +
                    (quizzes * 0.20) +
                    (labExam * 0.20) +
                    (writtenExam * 0.40);

                // SAVE
                GradeData.PrelimGrade = prelim;

                MessageBox.Show("Prelim Grade: " + prelim.ToString("F2"));

                // NEXT FORM
                Form2 f2 = new Form2();
                f2.Show();
                this.Hide();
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

        private void Midterm_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.Show();

        }

        private void txtCPass1Total_Load(object sender, EventArgs e)
        {

        }

        private void Finals_Click(object sender, EventArgs e)
        {

        }
    }
}
