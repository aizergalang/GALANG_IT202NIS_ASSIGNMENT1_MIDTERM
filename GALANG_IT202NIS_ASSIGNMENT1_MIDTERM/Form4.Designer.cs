namespace GALANG_IT202NIS_ASSIGNMENT1_MIDTERM
{
    partial class Form4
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
            label1 = new Label();
            title = new Label();
            label2dasd = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtPrelim = new TextBox();
            txtMidterm = new TextBox();
            txtFinals = new TextBox();
            label5 = new Label();
            txtFinalGrade = new TextBox();
            Back = new Button();
            exit = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(608, 98);
            label1.Name = "label1";
            label1.Size = new Size(125, 30);
            label1.TabIndex = 33;
            label1.Text = "Final results";
            label1.Click += label1_Click;
            // 
            // title
            // 
            title.AutoSize = true;
            title.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            title.Location = new Point(448, 30);
            title.Name = "title";
            title.Size = new Size(431, 45);
            title.TabIndex = 32;
            title.Text = "Grade Computation System";
            // 
            // label2dasd
            // 
            label2dasd.AutoSize = true;
            label2dasd.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2dasd.Location = new Point(67, 204);
            label2dasd.Name = "label2dasd";
            label2dasd.Size = new Size(240, 32);
            label2dasd.TabIndex = 34;
            label2dasd.Text = "Summary of Grades";
            label2dasd.Click += label2dasd_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(133, 274);
            label2.Name = "label2";
            label2.Size = new Size(137, 30);
            label2.TabIndex = 35;
            label2.Text = "Prelim Grade:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(133, 337);
            label3.Name = "label3";
            label3.Size = new Size(158, 30);
            label3.TabIndex = 36;
            label3.Text = "Midterm Grade:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(133, 396);
            label4.Name = "label4";
            label4.Size = new Size(131, 30);
            label4.TabIndex = 37;
            label4.Text = "Finals Grade:";
            // 
            // txtPrelim
            // 
            txtPrelim.BorderStyle = BorderStyle.None;
            txtPrelim.Location = new Point(357, 266);
            txtPrelim.Multiline = true;
            txtPrelim.Name = "txtPrelim";
            txtPrelim.Size = new Size(269, 38);
            txtPrelim.TabIndex = 38;
            txtPrelim.TextChanged += textBox1_TextChanged;
            // 
            // txtMidterm
            // 
            txtMidterm.BorderStyle = BorderStyle.None;
            txtMidterm.Location = new Point(357, 329);
            txtMidterm.Multiline = true;
            txtMidterm.Name = "txtMidterm";
            txtMidterm.Size = new Size(269, 38);
            txtMidterm.TabIndex = 39;
            // 
            // txtFinals
            // 
            txtFinals.BorderStyle = BorderStyle.None;
            txtFinals.Location = new Point(357, 388);
            txtFinals.Multiline = true;
            txtFinals.Name = "txtFinals";
            txtFinals.Size = new Size(269, 38);
            txtFinals.TabIndex = 40;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(133, 548);
            label5.Name = "label5";
            label5.Size = new Size(122, 30);
            label5.TabIndex = 41;
            label5.Text = "Final Grade:";
            // 
            // txtFinalGrade
            // 
            txtFinalGrade.BorderStyle = BorderStyle.None;
            txtFinalGrade.Location = new Point(357, 540);
            txtFinalGrade.Multiline = true;
            txtFinalGrade.Name = "txtFinalGrade";
            txtFinalGrade.Size = new Size(269, 38);
            txtFinalGrade.TabIndex = 42;
            // 
            // Back
            // 
            Back.Location = new Point(882, 311);
            Back.Name = "Back";
            Back.Size = new Size(268, 56);
            Back.TabIndex = 43;
            Back.Text = "Back";
            Back.UseVisualStyleBackColor = true;
            Back.Click += button1_Click;
            // 
            // exit
            // 
            exit.Location = new Point(882, 412);
            exit.Name = "exit";
            exit.Size = new Size(268, 56);
            exit.TabIndex = 44;
            exit.Text = "Exit";
            exit.UseVisualStyleBackColor = true;
            exit.Click += exit_Click;
            // 
            // Form4
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1319, 807);
            Controls.Add(exit);
            Controls.Add(Back);
            Controls.Add(txtFinalGrade);
            Controls.Add(label5);
            Controls.Add(txtFinals);
            Controls.Add(txtMidterm);
            Controls.Add(txtPrelim);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label2dasd);
            Controls.Add(label1);
            Controls.Add(title);
            Name = "Form4";
            Text = "Form4";
            Load += Form4_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label title;
        private Label label2dasd;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtPrelim;
        private TextBox txtMidterm;
        private TextBox txtFinals;
        private Label label5;
        private TextBox txtFinalGrade;
        private Button Back;
        private Button exit;
    }
}