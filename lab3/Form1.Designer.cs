namespace lab3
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
            tabcontrol = new TabControl();
            tabPage1 = new TabPage();
            txtResultMoney = new TextBox();
            label5 = new Label();
            txtBKop = new TextBox();
            txtBHrn = new TextBox();
            txtAKop = new TextBox();
            txtAHrn = new TextBox();
            btnDivMoney = new Button();
            btnMulMoney = new Button();
            btnSubMoney = new Button();
            btnAddMoney = new Button();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            tabPage2 = new TabPage();
            txtAReal = new TextBox();
            label6 = new Label();
            txtAImag = new TextBox();
            txtBReal = new TextBox();
            txtBImag = new TextBox();
            txtResultComplex = new TextBox();
            btnAddComplex = new Button();
            btnSubComplex = new Button();
            btnMulComplex = new Button();
            btnDivComplex = new Button();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            tabcontrol.SuspendLayout();
            tabPage1.SuspendLayout();
            tabPage2.SuspendLayout();
            SuspendLayout();
            // 
            // tabcontrol
            // 
            tabcontrol.Controls.Add(tabPage1);
            tabcontrol.Controls.Add(tabPage2);
            tabcontrol.Location = new Point(-1, -1);
            tabcontrol.Name = "tabcontrol";
            tabcontrol.SelectedIndex = 0;
            tabcontrol.Size = new Size(802, 450);
            tabcontrol.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(txtResultMoney);
            tabPage1.Controls.Add(label5);
            tabPage1.Controls.Add(txtBKop);
            tabPage1.Controls.Add(txtBHrn);
            tabPage1.Controls.Add(txtAKop);
            tabPage1.Controls.Add(txtAHrn);
            tabPage1.Controls.Add(btnDivMoney);
            tabPage1.Controls.Add(btnMulMoney);
            tabPage1.Controls.Add(btnSubMoney);
            tabPage1.Controls.Add(btnAddMoney);
            tabPage1.Controls.Add(label4);
            tabPage1.Controls.Add(label3);
            tabPage1.Controls.Add(label2);
            tabPage1.Controls.Add(label1);
            tabPage1.Location = new Point(4, 29);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(794, 417);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Гроші";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // txtResultMoney
            // 
            txtResultMoney.Location = new Point(232, 201);
            txtResultMoney.Name = "txtResultMoney";
            txtResultMoney.Size = new Size(124, 27);
            txtResultMoney.TabIndex = 28;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(148, 201);
            label5.Name = "label5";
            label5.Size = new Size(78, 20);
            label5.TabIndex = 27;
            label5.Text = "Результат:";
            // 
            // txtBKop
            // 
            txtBKop.Location = new Point(364, 145);
            txtBKop.Name = "txtBKop";
            txtBKop.Size = new Size(124, 27);
            txtBKop.TabIndex = 26;
            // 
            // txtBHrn
            // 
            txtBHrn.Location = new Point(232, 142);
            txtBHrn.Name = "txtBHrn";
            txtBHrn.Size = new Size(124, 27);
            txtBHrn.TabIndex = 25;
            // 
            // txtAKop
            // 
            txtAKop.Location = new Point(364, 85);
            txtAKop.Name = "txtAKop";
            txtAKop.Size = new Size(124, 27);
            txtAKop.TabIndex = 24;
            // 
            // txtAHrn
            // 
            txtAHrn.Location = new Point(232, 85);
            txtAHrn.Name = "txtAHrn";
            txtAHrn.Size = new Size(124, 27);
            txtAHrn.TabIndex = 23;
            // 
            // btnDivMoney
            // 
            btnDivMoney.Location = new Point(255, 301);
            btnDivMoney.Name = "btnDivMoney";
            btnDivMoney.Size = new Size(72, 31);
            btnDivMoney.TabIndex = 22;
            btnDivMoney.Text = "/";
            btnDivMoney.UseVisualStyleBackColor = true;
            btnDivMoney.Click += btnDivMoney_Click;
            // 
            // btnMulMoney
            // 
            btnMulMoney.Location = new Point(177, 301);
            btnMulMoney.Name = "btnMulMoney";
            btnMulMoney.Size = new Size(72, 31);
            btnMulMoney.TabIndex = 21;
            btnMulMoney.Text = "*";
            btnMulMoney.UseVisualStyleBackColor = true;
            btnMulMoney.Click += btnMulMoney_Click;
            // 
            // btnSubMoney
            // 
            btnSubMoney.Location = new Point(254, 244);
            btnSubMoney.Name = "btnSubMoney";
            btnSubMoney.Size = new Size(72, 31);
            btnSubMoney.TabIndex = 20;
            btnSubMoney.Text = "-";
            btnSubMoney.UseVisualStyleBackColor = true;
            btnSubMoney.Click += btnSubMoney_Click;
            // 
            // btnAddMoney
            // 
            btnAddMoney.Location = new Point(176, 244);
            btnAddMoney.Name = "btnAddMoney";
            btnAddMoney.Size = new Size(72, 31);
            btnAddMoney.TabIndex = 19;
            btnAddMoney.Text = "+";
            btnAddMoney.UseVisualStyleBackColor = true;
            btnAddMoney.Click += btnAddMoney_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(177, 145);
            label4.Name = "label4";
            label4.Size = new Size(21, 20);
            label4.TabIndex = 18;
            label4.Text = "B:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(405, 52);
            label3.Name = "label3";
            label3.Size = new Size(65, 20);
            label3.TabIndex = 17;
            label3.Text = "Копійки";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(265, 52);
            label2.Name = "label2";
            label2.Size = new Size(55, 20);
            label2.TabIndex = 16;
            label2.Text = "Гривні";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(176, 88);
            label1.Name = "label1";
            label1.Size = new Size(22, 20);
            label1.TabIndex = 15;
            label1.Text = "A:";
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(txtAReal);
            tabPage2.Controls.Add(label6);
            tabPage2.Controls.Add(txtAImag);
            tabPage2.Controls.Add(txtBReal);
            tabPage2.Controls.Add(txtBImag);
            tabPage2.Controls.Add(txtResultComplex);
            tabPage2.Controls.Add(btnAddComplex);
            tabPage2.Controls.Add(btnSubComplex);
            tabPage2.Controls.Add(btnMulComplex);
            tabPage2.Controls.Add(btnDivComplex);
            tabPage2.Controls.Add(label7);
            tabPage2.Controls.Add(label8);
            tabPage2.Controls.Add(label9);
            tabPage2.Controls.Add(label10);
            tabPage2.Location = new Point(4, 29);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(794, 417);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Числа";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // txtAReal
            // 
            txtAReal.Location = new Point(232, 92);
            txtAReal.Name = "txtAReal";
            txtAReal.Size = new Size(124, 27);
            txtAReal.TabIndex = 28;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(176, 95);
            label6.Name = "label6";
            label6.Size = new Size(22, 20);
            label6.TabIndex = 27;
            label6.Text = "A:";
            // 
            // txtAImag
            // 
            txtAImag.Location = new Point(383, 92);
            txtAImag.Name = "txtAImag";
            txtAImag.Size = new Size(124, 27);
            txtAImag.TabIndex = 26;
            // 
            // txtBReal
            // 
            txtBReal.Location = new Point(232, 161);
            txtBReal.Name = "txtBReal";
            txtBReal.Size = new Size(124, 27);
            txtBReal.TabIndex = 25;
            // 
            // txtBImag
            // 
            txtBImag.Location = new Point(383, 161);
            txtBImag.Name = "txtBImag";
            txtBImag.Size = new Size(124, 27);
            txtBImag.TabIndex = 24;
            // 
            // txtResultComplex
            // 
            txtResultComplex.Location = new Point(232, 203);
            txtResultComplex.Name = "txtResultComplex";
            txtResultComplex.Size = new Size(124, 27);
            txtResultComplex.TabIndex = 23;
            // 
            // btnAddComplex
            // 
            btnAddComplex.Location = new Point(177, 246);
            btnAddComplex.Name = "btnAddComplex";
            btnAddComplex.Size = new Size(72, 31);
            btnAddComplex.TabIndex = 22;
            btnAddComplex.Text = "+";
            btnAddComplex.UseVisualStyleBackColor = true;
            btnAddComplex.Click += btnAddComplex_Click;
            // 
            // btnSubComplex
            // 
            btnSubComplex.Location = new Point(255, 246);
            btnSubComplex.Name = "btnSubComplex";
            btnSubComplex.Size = new Size(72, 31);
            btnSubComplex.TabIndex = 21;
            btnSubComplex.Text = "-";
            btnSubComplex.UseVisualStyleBackColor = true;
            btnSubComplex.Click += btnSubComplex_Click;
            // 
            // btnMulComplex
            // 
            btnMulComplex.Location = new Point(176, 312);
            btnMulComplex.Name = "btnMulComplex";
            btnMulComplex.Size = new Size(72, 31);
            btnMulComplex.TabIndex = 20;
            btnMulComplex.Text = "*";
            btnMulComplex.UseVisualStyleBackColor = true;
            btnMulComplex.Click += btnMulComplex_Click;
            // 
            // btnDivComplex
            // 
            btnDivComplex.Location = new Point(254, 312);
            btnDivComplex.Name = "btnDivComplex";
            btnDivComplex.Size = new Size(72, 31);
            btnDivComplex.TabIndex = 19;
            btnDivComplex.Text = "/";
            btnDivComplex.UseVisualStyleBackColor = true;
            btnDivComplex.Click += btnDivComplex_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(265, 59);
            label7.Name = "label7";
            label7.Size = new Size(52, 20);
            label7.TabIndex = 18;
            label7.Text = "Дійсні";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(421, 59);
            label8.Name = "label8";
            label8.Size = new Size(47, 20);
            label8.TabIndex = 17;
            label8.Text = "Уявні";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(176, 164);
            label9.Name = "label9";
            label9.Size = new Size(21, 20);
            label9.TabIndex = 16;
            label9.Text = "B:";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(123, 206);
            label10.Name = "label10";
            label10.Size = new Size(75, 20);
            label10.TabIndex = 15;
            label10.Text = "Результат";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(tabcontrol);
            Name = "Form1";
            Text = "Form1";
            tabcontrol.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabcontrol;
        private TabPage tabPage1;
        private TextBox txtResultMoney;
        private Label label5;
        private TextBox txtBKop;
        private TextBox txtBHrn;
        private TextBox txtAKop;
        private TextBox txtAHrn;
        private Button btnDivMoney;
        private Button btnMulMoney;
        private Button btnSubMoney;
        private Button btnAddMoney;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private TabPage tabPage2;
        private TextBox txtAReal;
        private Label label6;
        private TextBox txtAImag;
        private TextBox txtBReal;
        private TextBox txtBImag;
        private TextBox txtResultComplex;
        private Button btnAddComplex;
        private Button btnSubComplex;
        private Button btnMulComplex;
        private Button btnDivComplex;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label label10;
    }
}
