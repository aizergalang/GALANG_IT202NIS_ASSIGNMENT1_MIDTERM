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
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2dasd_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form4_Load(object sender, EventArgs e)
        {
            txtPrelim.Text = GradeData.PrelimGrade.ToString("F2");
            txtMidterm.Text = GradeData.MidtermGrade.ToString("F2");
            txtFinals.Text = GradeData.FinalsGrade.ToString("F2");
            txtFinalGrade.Text = GradeData.FinalGrade.ToString("F2");
        }

        private void exit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 f1 = new Form1();
            f1.Show();
            this.Close();
        }
    }
}
