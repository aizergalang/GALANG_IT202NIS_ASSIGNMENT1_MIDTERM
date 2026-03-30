namespace GALANG_IT202NIS_ASSIGNMENT1_MIDTERM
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
            title = new Label();
            label1 = new Label();
            Compute = new Button();
            Clear = new Button();
            Exit = new Button();
            CPass1 = new TextBox();
            groupBox1 = new GroupBox();
            CPrecit2 = new TextBox();
            CPrecit1 = new TextBox();
            CPsw2 = new TextBox();
            CPsw1 = new TextBox();
            CPass2 = new TextBox();
            txtCPrecit2Total = new Label();
            txtCPsw2Total = new Label();
            txtCPsw1Total = new Label();
            txtCPrecit1Total = new Label();
            txtCPass2Total = new Label();
            txtCPass1Total = new Label();
            label5 = new Label();
            groupBox2 = new GroupBox();
            LElab4 = new TextBox();
            LElab3 = new TextBox();
            LElab2 = new TextBox();
            LElab1 = new TextBox();
            label13 = new Label();
            label14 = new Label();
            label12 = new Label();
            label17 = new Label();
            label18 = new Label();
            groupBox3 = new GroupBox();
            Quiz3 = new TextBox();
            Quiz2 = new TextBox();
            Quiz1 = new TextBox();
            label16 = new Label();
            label19 = new Label();
            label20 = new Label();
            label21 = new Label();
            LEXAMlab1 = new GroupBox();
            LEXAMlab2 = new TextBox();
            textBox14 = new TextBox();
            label22 = new Label();
            label23 = new Label();
            label24 = new Label();
            groupBox5 = new GroupBox();
            prelim_exam = new TextBox();
            label25 = new Label();
            label26 = new Label();
            Prelim = new Button();
            Midterm = new Button();
            Finals = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            LEXAMlab1.SuspendLayout();
            groupBox5.SuspendLayout();
            SuspendLayout();
            // 
            // title
            // 
            title.AutoSize = true;
            title.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            title.Location = new Point(437, 31);
            title.Name = "title";
            title.Size = new Size(431, 45);
            title.TabIndex = 0;
            title.Text = "Grade Computation System";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(620, 99);
            label1.Name = "label1";
            label1.Size = new Size(73, 30);
            label1.TabIndex = 1;
            label1.Text = "Prelim";
            // 
            // Compute
            // 
            Compute.Location = new Point(886, 440);
            Compute.Name = "Compute";
            Compute.Size = new Size(358, 38);
            Compute.TabIndex = 5;
            Compute.Text = "Compute";
            Compute.UseVisualStyleBackColor = true;
            Compute.Click += Compute_Click;
            // 
            // Clear
            // 
            Clear.Location = new Point(886, 484);
            Clear.Name = "Clear";
            Clear.Size = new Size(358, 38);
            Clear.TabIndex = 6;
            Clear.Text = "Clear ";
            Clear.UseVisualStyleBackColor = true;
            Clear.Click += Clear_Click;
            // 
            // Exit
            // 
            Exit.Location = new Point(886, 528);
            Exit.Name = "Exit";
            Exit.Size = new Size(358, 38);
            Exit.TabIndex = 7;
            Exit.Text = "Exit";
            Exit.UseVisualStyleBackColor = true;
            Exit.Click += Exit_Click;
            // 
            // CPass1
            // 
            CPass1.Location = new Point(128, 35);
            CPass1.Name = "CPass1";
            CPass1.Size = new Size(230, 23);
            CPass1.TabIndex = 8;
            CPass1.TextChanged += CPass1_TextChanged;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(CPrecit2);
            groupBox1.Controls.Add(CPrecit1);
            groupBox1.Controls.Add(CPsw2);
            groupBox1.Controls.Add(CPsw1);
            groupBox1.Controls.Add(CPass2);
            groupBox1.Controls.Add(txtCPrecit2Total);
            groupBox1.Controls.Add(txtCPsw2Total);
            groupBox1.Controls.Add(txtCPsw1Total);
            groupBox1.Controls.Add(txtCPrecit1Total);
            groupBox1.Controls.Add(txtCPass2Total);
            groupBox1.Controls.Add(CPass1);
            groupBox1.Controls.Add(txtCPass1Total);
            groupBox1.Controls.Add(label5);
            groupBox1.Location = new Point(59, 146);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(364, 211);
            groupBox1.TabIndex = 9;
            groupBox1.TabStop = false;
            groupBox1.Text = "Class Performance (10%)";
            // 
            // CPrecit2
            // 
            CPrecit2.Location = new Point(128, 178);
            CPrecit2.Name = "CPrecit2";
            CPrecit2.Size = new Size(230, 23);
            CPrecit2.TabIndex = 13;
            CPrecit2.TextChanged += CPrecit2_TextChanged;
            // 
            // CPrecit1
            // 
            CPrecit1.Location = new Point(128, 151);
            CPrecit1.Name = "CPrecit1";
            CPrecit1.Size = new Size(230, 23);
            CPrecit1.TabIndex = 12;
            CPrecit1.TextChanged += CPrecit1_TextChanged;
            // 
            // CPsw2
            // 
            CPsw2.Location = new Point(128, 122);
            CPsw2.Name = "CPsw2";
            CPsw2.Size = new Size(230, 23);
            CPsw2.TabIndex = 11;
            CPsw2.TextChanged += CPsw2_TextChanged;
            // 
            // CPsw1
            // 
            CPsw1.Location = new Point(128, 93);
            CPsw1.Name = "CPsw1";
            CPsw1.Size = new Size(230, 23);
            CPsw1.TabIndex = 10;
            CPsw1.TextChanged += CPsw1_TextChanged;
            // 
            // CPass2
            // 
            CPass2.Location = new Point(128, 64);
            CPass2.Name = "CPass2";
            CPass2.Size = new Size(230, 23);
            CPass2.TabIndex = 9;
            CPass2.TextChanged += CPass2_TextChanged;
            // 
            // txtCPrecit2Total
            // 
            txtCPrecit2Total.AutoSize = true;
            txtCPrecit2Total.Location = new Point(22, 181);
            txtCPrecit2Total.Name = "txtCPrecit2Total";
            txtCPrecit2Total.Size = new Size(72, 15);
            txtCPrecit2Total.TabIndex = 6;
            txtCPrecit2Total.Text = "Recitation 2:";
            // 
            // txtCPsw2Total
            // 
            txtCPsw2Total.AutoSize = true;
            txtCPsw2Total.Location = new Point(22, 125);
            txtCPsw2Total.Name = "txtCPsw2Total";
            txtCPsw2Total.Size = new Size(67, 15);
            txtCPsw2Total.TabIndex = 4;
            txtCPsw2Total.Text = "Seatwork 2:";
            txtCPsw2Total.Click += label9_Click;
            // 
            // txtCPsw1Total
            // 
            txtCPsw1Total.AutoSize = true;
            txtCPsw1Total.Location = new Point(22, 96);
            txtCPsw1Total.Name = "txtCPsw1Total";
            txtCPsw1Total.Size = new Size(67, 15);
            txtCPsw1Total.TabIndex = 3;
            txtCPsw1Total.Text = "Seatwork 1:";
            // 
            // txtCPrecit1Total
            // 
            txtCPrecit1Total.AutoSize = true;
            txtCPrecit1Total.Location = new Point(22, 159);
            txtCPrecit1Total.Name = "txtCPrecit1Total";
            txtCPrecit1Total.Size = new Size(72, 15);
            txtCPrecit1Total.TabIndex = 5;
            txtCPrecit1Total.Text = "Recitation 1:";
            // 
            // txtCPass2Total
            // 
            txtCPass2Total.AutoSize = true;
            txtCPass2Total.Location = new Point(22, 67);
            txtCPass2Total.Name = "txtCPass2Total";
            txtCPass2Total.Size = new Size(82, 15);
            txtCPass2Total.TabIndex = 2;
            txtCPass2Total.Text = "Assignment 2:";
            txtCPass2Total.Click += label7_Click;
            // 
            // txtCPass1Total
            // 
            txtCPass1Total.AutoSize = true;
            txtCPass1Total.Location = new Point(22, 38);
            txtCPass1Total.Name = "txtCPass1Total";
            txtCPass1Total.Size = new Size(82, 15);
            txtCPass1Total.TabIndex = 1;
            txtCPass1Total.Text = "Assignment 1:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(6, 19);
            label5.Name = "label5";
            label5.Size = new Size(72, 15);
            label5.TabIndex = 0;
            label5.Text = "Assesments:";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(LElab4);
            groupBox2.Controls.Add(LElab3);
            groupBox2.Controls.Add(LElab2);
            groupBox2.Controls.Add(LElab1);
            groupBox2.Controls.Add(label13);
            groupBox2.Controls.Add(label14);
            groupBox2.Controls.Add(label12);
            groupBox2.Controls.Add(label17);
            groupBox2.Controls.Add(label18);
            groupBox2.Location = new Point(59, 380);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(364, 193);
            groupBox2.TabIndex = 10;
            groupBox2.TabStop = false;
            groupBox2.Text = "Laboratory Excercise (10%)";
            groupBox2.Enter += groupBox2_Enter;
            // 
            // LElab4
            // 
            LElab4.Location = new Point(122, 135);
            LElab4.Name = "LElab4";
            LElab4.Size = new Size(236, 23);
            LElab4.TabIndex = 17;
            LElab4.TextChanged += LElab4_TextChanged;
            // 
            // LElab3
            // 
            LElab3.Location = new Point(122, 106);
            LElab3.Name = "LElab3";
            LElab3.Size = new Size(236, 23);
            LElab3.TabIndex = 16;
            LElab3.TextChanged += LElab3_TextChanged;
            // 
            // LElab2
            // 
            LElab2.Location = new Point(122, 77);
            LElab2.Name = "LElab2";
            LElab2.Size = new Size(236, 23);
            LElab2.TabIndex = 15;
            LElab2.TextChanged += LElab2_TextChanged;
            // 
            // LElab1
            // 
            LElab1.Location = new Point(122, 44);
            LElab1.Name = "LElab1";
            LElab1.Size = new Size(236, 23);
            LElab1.TabIndex = 14;
            LElab1.TextChanged += LElab1_TextChanged;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(16, 138);
            label13.Name = "label13";
            label13.Size = new Size(76, 15);
            label13.TabIndex = 4;
            label13.Text = "Laboratory 4:";
            label13.Click += label13_Click;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(16, 109);
            label14.Name = "label14";
            label14.Size = new Size(76, 15);
            label14.TabIndex = 3;
            label14.Text = "Laboratory 3:";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(16, 80);
            label12.Name = "label12";
            label12.Size = new Size(76, 15);
            label12.TabIndex = 2;
            label12.Text = "Laboratory 2:";
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Location = new Point(16, 47);
            label17.Name = "label17";
            label17.Size = new Size(76, 15);
            label17.TabIndex = 1;
            label17.Text = "Laboratory 1:";
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Location = new Point(6, 19);
            label18.Name = "label18";
            label18.Size = new Size(72, 15);
            label18.TabIndex = 0;
            label18.Text = "Assesments:";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(Quiz3);
            groupBox3.Controls.Add(Quiz2);
            groupBox3.Controls.Add(Quiz1);
            groupBox3.Controls.Add(label16);
            groupBox3.Controls.Add(label19);
            groupBox3.Controls.Add(label20);
            groupBox3.Controls.Add(label21);
            groupBox3.Location = new Point(462, 146);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(358, 211);
            groupBox3.TabIndex = 11;
            groupBox3.TabStop = false;
            groupBox3.Text = "Quizzes (20%)";
            groupBox3.Enter += groupBox3_Enter;
            // 
            // Quiz3
            // 
            Quiz3.Location = new Point(97, 135);
            Quiz3.Name = "Quiz3";
            Quiz3.Size = new Size(236, 23);
            Quiz3.TabIndex = 20;
            Quiz3.TextChanged += Quiz3_TextChanged;
            // 
            // Quiz2
            // 
            Quiz2.Location = new Point(97, 99);
            Quiz2.Name = "Quiz2";
            Quiz2.Size = new Size(236, 23);
            Quiz2.TabIndex = 19;
            Quiz2.TextChanged += Quiz2_TextChanged;
            // 
            // Quiz1
            // 
            Quiz1.Location = new Point(97, 66);
            Quiz1.Name = "Quiz1";
            Quiz1.Size = new Size(236, 23);
            Quiz1.TabIndex = 18;
            Quiz1.TextChanged += Quiz1_TextChanged;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Location = new Point(22, 138);
            label16.Name = "label16";
            label16.Size = new Size(43, 15);
            label16.TabIndex = 3;
            label16.Text = "Quiz 3:";
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.Location = new Point(22, 102);
            label19.Name = "label19";
            label19.Size = new Size(43, 15);
            label19.TabIndex = 2;
            label19.Text = "Quiz 2:";
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.Location = new Point(22, 69);
            label20.Name = "label20";
            label20.Size = new Size(43, 15);
            label20.TabIndex = 1;
            label20.Text = "Quiz 1:";
            // 
            // label21
            // 
            label21.AutoSize = true;
            label21.Location = new Point(6, 19);
            label21.Name = "label21";
            label21.Size = new Size(72, 15);
            label21.TabIndex = 0;
            label21.Text = "Assesments:";
            label21.Click += label21_Click;
            // 
            // LEXAMlab1
            // 
            LEXAMlab1.Controls.Add(LEXAMlab2);
            LEXAMlab1.Controls.Add(textBox14);
            LEXAMlab1.Controls.Add(label22);
            LEXAMlab1.Controls.Add(label23);
            LEXAMlab1.Controls.Add(label24);
            LEXAMlab1.Location = new Point(462, 380);
            LEXAMlab1.Name = "LEXAMlab1";
            LEXAMlab1.Size = new Size(358, 193);
            LEXAMlab1.TabIndex = 12;
            LEXAMlab1.TabStop = false;
            LEXAMlab1.Text = "Lab Exam (20%)";
            // 
            // LEXAMlab2
            // 
            LEXAMlab2.Location = new Point(97, 113);
            LEXAMlab2.Name = "LEXAMlab2";
            LEXAMlab2.Size = new Size(236, 23);
            LEXAMlab2.TabIndex = 22;
            LEXAMlab2.TextChanged += LEXAMlab2_TextChanged;
            // 
            // textBox14
            // 
            textBox14.Location = new Point(97, 60);
            textBox14.Name = "textBox14";
            textBox14.Size = new Size(236, 23);
            textBox14.TabIndex = 21;
            textBox14.TextChanged += textBox14_TextChanged;
            // 
            // label22
            // 
            label22.AutoSize = true;
            label22.Location = new Point(22, 116);
            label22.Name = "label22";
            label22.Size = new Size(76, 15);
            label22.TabIndex = 2;
            label22.Text = "Laboratory 2:";
            // 
            // label23
            // 
            label23.AutoSize = true;
            label23.Location = new Point(22, 60);
            label23.Name = "label23";
            label23.Size = new Size(76, 15);
            label23.TabIndex = 1;
            label23.Text = "Laboratory 1:";
            // 
            // label24
            // 
            label24.AutoSize = true;
            label24.Location = new Point(6, 19);
            label24.Name = "label24";
            label24.Size = new Size(72, 15);
            label24.TabIndex = 0;
            label24.Text = "Assesments:";
            // 
            // groupBox5
            // 
            groupBox5.Controls.Add(prelim_exam);
            groupBox5.Controls.Add(label25);
            groupBox5.Controls.Add(label26);
            groupBox5.Location = new Point(886, 234);
            groupBox5.Name = "groupBox5";
            groupBox5.Size = new Size(358, 193);
            groupBox5.TabIndex = 13;
            groupBox5.TabStop = false;
            groupBox5.Text = "Lab Exam (20%)";
            // 
            // prelim_exam
            // 
            prelim_exam.Location = new Point(115, 85);
            prelim_exam.Name = "prelim_exam";
            prelim_exam.Size = new Size(236, 23);
            prelim_exam.TabIndex = 21;
            prelim_exam.TextChanged += prelim_exam_TextChanged;
            // 
            // label25
            // 
            label25.AutoSize = true;
            label25.Location = new Point(33, 90);
            label25.Name = "label25";
            label25.Size = new Size(76, 15);
            label25.TabIndex = 1;
            label25.Text = "Prelim Exam:";
            // 
            // label26
            // 
            label26.AutoSize = true;
            label26.Location = new Point(15, 36);
            label26.Name = "label26";
            label26.Size = new Size(72, 15);
            label26.TabIndex = 0;
            label26.Text = "Assesments:";
            // 
            // Prelim
            // 
            Prelim.Location = new Point(331, 690);
            Prelim.Name = "Prelim";
            Prelim.Size = new Size(219, 48);
            Prelim.TabIndex = 14;
            Prelim.Text = "Prelim";
            Prelim.UseVisualStyleBackColor = true;
            // 
            // Midterm
            // 
            Midterm.Location = new Point(576, 691);
            Midterm.Name = "Midterm";
            Midterm.Size = new Size(219, 47);
            Midterm.TabIndex = 15;
            Midterm.Text = "Midterm";
            Midterm.UseVisualStyleBackColor = true;
            Midterm.Click += Midterm_Click;
            // 
            // Finals
            // 
            Finals.Location = new Point(824, 691);
            Finals.Name = "Finals";
            Finals.Size = new Size(219, 48);
            Finals.TabIndex = 16;
            Finals.Text = "Finals";
            Finals.UseVisualStyleBackColor = true;
            Finals.Click += Finals_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1323, 801);
            Controls.Add(Finals);
            Controls.Add(Midterm);
            Controls.Add(Prelim);
            Controls.Add(groupBox5);
            Controls.Add(LEXAMlab1);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(Exit);
            Controls.Add(Clear);
            Controls.Add(Compute);
            Controls.Add(label1);
            Controls.Add(title);
            Name = "Form1";
            Text = "Form1";
            Load += txtCPass1Total_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            LEXAMlab1.ResumeLayout(false);
            LEXAMlab1.PerformLayout();
            groupBox5.ResumeLayout(false);
            groupBox5.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label title;
        private Label label1;
        private Button Compute;
        private Button Clear;
        private Button Exit;
        private TextBox CPass1;
        private GroupBox groupBox1;
        private Label label5;
        private Label txtCPrecit2Total;
        private Label txtCPrecit1Total;
        private Label txtCPsw2Total;
        private Label txtCPsw1Total;
        private Label txtCPass2Total;
        private Label txtCPass1Total;
        private GroupBox groupBox2;
        private Label label17;
        private Label label18;
        private Label label12;
        private Label label13;
        private Label label14;
        private GroupBox groupBox3;
        private Label label16;
        private Label label19;
        private Label label20;
        private Label label21;
        private GroupBox LEXAMlab1;
        private Label label22;
        private Label label23;
        private Label label24;
        private TextBox CPrecit2;
        private TextBox CPrecit1;
        private TextBox CPsw2;
        private TextBox CPsw1;
        private TextBox CPass2;
        private GroupBox groupBox5;
        private Label label25;
        private Label label26;
        private TextBox LElab4;
        private TextBox LElab3;
        private TextBox LElab2;
        private TextBox LElab1;
        private TextBox Quiz3;
        private TextBox Quiz2;
        private TextBox Quiz1;
        private TextBox LEXAMlab2;
        private TextBox textBox14;
        private TextBox prelim_exam;
        private Button Prelim;
        private Button Midterm;
        private Button Finals;
    }
}
