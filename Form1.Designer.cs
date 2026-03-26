namespace SimpleCalculator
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
            label1 = new Label();
            CE = new Button();
            C = new Button();
            del = new Button();
            quo = new Button();
            Number_7 = new Button();
            Number_8 = new Button();
            Number_9 = new Button();
            pro = new Button();
            dif = new Button();
            sum = new Button();
            result = new Button();
            Number_6 = new Button();
            Number_3 = new Button();
            dot = new Button();
            Number_5 = new Button();
            Number_2 = new Button();
            Number_0 = new Button();
            Number_4 = new Button();
            Number_1 = new Button();
            minus_change = new Button();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(17, 9);
            label1.Name = "label1";
            label1.Size = new Size(133, 20);
            label1.TabIndex = 0;
            label1.Text = "Simeple Calcuator";
            label1.Click += label1_Click;
            // 
            // CE
            // 
            CE.Font = new Font("예스체", 25.8F);
            CE.Location = new Point(17, 143);
            CE.Name = "CE";
            CE.Size = new Size(120, 104);
            CE.TabIndex = 1;
            CE.Text = "CE";
            CE.UseVisualStyleBackColor = true;
            // 
            // C
            // 
            C.Font = new Font("예스체", 25.8F);
            C.Location = new Point(143, 143);
            C.Name = "C";
            C.Size = new Size(120, 104);
            C.TabIndex = 2;
            C.Text = "C";
            C.UseVisualStyleBackColor = true;
            // 
            // del
            // 
            del.Font = new Font("예스체", 25.8F);
            del.Location = new Point(269, 143);
            del.Name = "del";
            del.Size = new Size(120, 104);
            del.TabIndex = 3;
            del.Text = "del";
            del.UseVisualStyleBackColor = true;
            // 
            // quo
            // 
            quo.Font = new Font("예스체", 25.8F);
            quo.Location = new Point(395, 143);
            quo.Name = "quo";
            quo.Size = new Size(120, 104);
            quo.TabIndex = 4;
            quo.Text = "÷";
            quo.UseVisualStyleBackColor = true;
            // 
            // Number_7
            // 
            Number_7.Font = new Font("예스체", 25.8F, FontStyle.Bold);
            Number_7.Location = new Point(17, 253);
            Number_7.Name = "Number_7";
            Number_7.Size = new Size(120, 104);
            Number_7.TabIndex = 5;
            Number_7.Text = "7";
            Number_7.UseVisualStyleBackColor = true;
            // 
            // Number_8
            // 
            Number_8.Font = new Font("예스체", 25.8F, FontStyle.Bold);
            Number_8.Location = new Point(143, 253);
            Number_8.Name = "Number_8";
            Number_8.Size = new Size(120, 104);
            Number_8.TabIndex = 6;
            Number_8.Text = "8";
            Number_8.UseVisualStyleBackColor = true;
            // 
            // Number_9
            // 
            Number_9.Font = new Font("예스체", 25.8F, FontStyle.Bold);
            Number_9.Location = new Point(269, 253);
            Number_9.Name = "Number_9";
            Number_9.Size = new Size(120, 104);
            Number_9.TabIndex = 7;
            Number_9.Text = "9";
            Number_9.UseVisualStyleBackColor = true;
            // 
            // pro
            // 
            pro.Font = new Font("예스체", 25.8F);
            pro.Location = new Point(395, 253);
            pro.Name = "pro";
            pro.Size = new Size(120, 104);
            pro.TabIndex = 8;
            pro.Text = "x";
            pro.UseVisualStyleBackColor = true;
            // 
            // dif
            // 
            dif.Font = new Font("예스체", 25.8F);
            dif.Location = new Point(395, 363);
            dif.Name = "dif";
            dif.Size = new Size(120, 104);
            dif.TabIndex = 9;
            dif.Text = "-";
            dif.UseVisualStyleBackColor = true;
            // 
            // sum
            // 
            sum.Font = new Font("예스체", 25.8F);
            sum.Location = new Point(395, 473);
            sum.Name = "sum";
            sum.Size = new Size(120, 104);
            sum.TabIndex = 10;
            sum.Text = "+";
            sum.UseVisualStyleBackColor = true;
            // 
            // result
            // 
            result.Font = new Font("예스체", 25.8F);
            result.Location = new Point(395, 583);
            result.Name = "result";
            result.Size = new Size(120, 104);
            result.TabIndex = 11;
            result.Text = "=";
            result.UseVisualStyleBackColor = true;
            // 
            // Number_6
            // 
            Number_6.Font = new Font("예스체", 25.8F, FontStyle.Bold);
            Number_6.Location = new Point(269, 363);
            Number_6.Name = "Number_6";
            Number_6.Size = new Size(120, 104);
            Number_6.TabIndex = 12;
            Number_6.Text = "6";
            Number_6.UseVisualStyleBackColor = true;
            // 
            // Number_3
            // 
            Number_3.Font = new Font("예스체", 25.8F, FontStyle.Bold);
            Number_3.Location = new Point(269, 473);
            Number_3.Name = "Number_3";
            Number_3.Size = new Size(120, 104);
            Number_3.TabIndex = 13;
            Number_3.Text = "3";
            Number_3.UseVisualStyleBackColor = true;
            // 
            // dot
            // 
            dot.Font = new Font("예스체", 25.8F, FontStyle.Bold);
            dot.Location = new Point(269, 583);
            dot.Name = "dot";
            dot.Size = new Size(120, 104);
            dot.TabIndex = 14;
            dot.Text = ".";
            dot.UseVisualStyleBackColor = true;
            // 
            // Number_5
            // 
            Number_5.Font = new Font("예스체", 25.8F, FontStyle.Bold);
            Number_5.Location = new Point(143, 363);
            Number_5.Name = "Number_5";
            Number_5.Size = new Size(120, 104);
            Number_5.TabIndex = 15;
            Number_5.Text = "5";
            Number_5.UseVisualStyleBackColor = true;
            // 
            // Number_2
            // 
            Number_2.Font = new Font("예스체", 25.8F, FontStyle.Bold);
            Number_2.Location = new Point(143, 473);
            Number_2.Name = "Number_2";
            Number_2.Size = new Size(120, 104);
            Number_2.TabIndex = 16;
            Number_2.Text = "2";
            Number_2.UseVisualStyleBackColor = true;
            // 
            // Number_0
            // 
            Number_0.Font = new Font("예스체", 25.8F, FontStyle.Bold);
            Number_0.Location = new Point(143, 583);
            Number_0.Name = "Number_0";
            Number_0.Size = new Size(120, 104);
            Number_0.TabIndex = 17;
            Number_0.Text = "0";
            Number_0.UseVisualStyleBackColor = true;
            // 
            // Number_4
            // 
            Number_4.Font = new Font("예스체", 25.8F, FontStyle.Bold);
            Number_4.Location = new Point(17, 363);
            Number_4.Name = "Number_4";
            Number_4.Size = new Size(120, 104);
            Number_4.TabIndex = 18;
            Number_4.Text = "4";
            Number_4.UseVisualStyleBackColor = true;
            // 
            // Number_1
            // 
            Number_1.Font = new Font("예스체", 25.8F, FontStyle.Bold);
            Number_1.Location = new Point(17, 473);
            Number_1.Name = "Number_1";
            Number_1.Size = new Size(120, 104);
            Number_1.TabIndex = 19;
            Number_1.Text = "1";
            Number_1.UseVisualStyleBackColor = true;
            // 
            // minus_change
            // 
            minus_change.Font = new Font("예스체", 25.8F, FontStyle.Bold);
            minus_change.Location = new Point(17, 583);
            minus_change.Name = "minus_change";
            minus_change.Size = new Size(120, 104);
            minus_change.TabIndex = 20;
            minus_change.Text = "+/-";
            minus_change.UseVisualStyleBackColor = true;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(17, 49);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(498, 27);
            textBox1.TabIndex = 21;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(17, 94);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(498, 27);
            textBox2.TabIndex = 22;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(615, 736);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(minus_change);
            Controls.Add(Number_1);
            Controls.Add(Number_4);
            Controls.Add(Number_0);
            Controls.Add(Number_2);
            Controls.Add(Number_5);
            Controls.Add(dot);
            Controls.Add(Number_3);
            Controls.Add(Number_6);
            Controls.Add(result);
            Controls.Add(sum);
            Controls.Add(dif);
            Controls.Add(pro);
            Controls.Add(Number_9);
            Controls.Add(Number_8);
            Controls.Add(Number_7);
            Controls.Add(quo);
            Controls.Add(del);
            Controls.Add(C);
            Controls.Add(CE);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button CE;
        private Button C;
        private Button del;
        private Button quo;
        private Button Number_7;
        private Button Number_8;
        private Button Number_9;
        private Button pro;
        private Button dif;
        private Button sum;
        private Button result;
        private Button Number_6;
        private Button Number_3;
        private Button dot;
        private Button Number_5;
        private Button Number_2;
        private Button Number_0;
        private Button Number_4;
        private Button Number_1;
        private Button minus_change;
        private TextBox textBox1;
        private TextBox textBox2;
    }
}
