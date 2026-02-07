namespace W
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
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            textBox4 = new TextBox();
            textBox5 = new TextBox();
            buttonCalculate = new Button();
            clearButton = new Button();
            label1 = new Label();
            firstNumber = new Label();
            secondNumber = new Label();
            thirdNumber = new Label();
            fourthNumber = new Label();
            fifthNumber = new Label();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.Location = new Point(334, 120);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(135, 23);
            textBox1.TabIndex = 0;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(334, 149);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(135, 23);
            textBox2.TabIndex = 1;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(334, 178);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(135, 23);
            textBox3.TabIndex = 1;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(334, 207);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(135, 23);
            textBox4.TabIndex = 1;
            // 
            // textBox5
            // 
            textBox5.Location = new Point(334, 236);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(135, 23);
            textBox5.TabIndex = 1;
            // 
            // buttonCalculate
            // 
            buttonCalculate.Location = new Point(303, 278);
            buttonCalculate.Name = "buttonCalculate";
            buttonCalculate.Size = new Size(75, 23);
            buttonCalculate.TabIndex = 2;
            buttonCalculate.Text = "Calculate";
            buttonCalculate.UseVisualStyleBackColor = true;
            buttonCalculate.Click += buttonCalculate_Click;
            // 
            // clearButton
            // 
            clearButton.Location = new Point(422, 278);
            clearButton.Name = "clearButton";
            clearButton.Size = new Size(75, 23);
            clearButton.TabIndex = 3;
            clearButton.Text = "Clear";
            clearButton.UseVisualStyleBackColor = true;
            clearButton.Click += clearButton_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 17F);
            label1.Location = new Point(282, 23);
            label1.Name = "label1";
            label1.Size = new Size(237, 31);
            label1.TabIndex = 4;
            label1.Text = "Instant Math Analyzer";
            // 
            // firstNumber
            // 
            firstNumber.AutoSize = true;
            firstNumber.Location = new Point(223, 123);
            firstNumber.Name = "firstNumber";
            firstNumber.Size = new Size(82, 15);
            firstNumber.TabIndex = 5;
            firstNumber.Text = "First Number: ";
            // 
            // secondNumber
            // 
            secondNumber.AutoSize = true;
            secondNumber.Location = new Point(223, 152);
            secondNumber.Name = "secondNumber";
            secondNumber.Size = new Size(99, 15);
            secondNumber.TabIndex = 5;
            secondNumber.Text = "Second Number: ";
            // 
            // thirdNumber
            // 
            thirdNumber.AutoSize = true;
            thirdNumber.Location = new Point(223, 181);
            thirdNumber.Name = "thirdNumber";
            thirdNumber.Size = new Size(87, 15);
            thirdNumber.TabIndex = 5;
            thirdNumber.Text = "Third Number: ";
            // 
            // fourthNumber
            // 
            fourthNumber.AutoSize = true;
            fourthNumber.Location = new Point(223, 210);
            fourthNumber.Name = "fourthNumber";
            fourthNumber.Size = new Size(95, 15);
            fourthNumber.TabIndex = 5;
            fourthNumber.Text = "Fourth Number: ";
            // 
            // fifthNumber
            // 
            fifthNumber.AutoSize = true;
            fifthNumber.Location = new Point(223, 239);
            fifthNumber.Name = "fifthNumber";
            fifthNumber.Size = new Size(81, 15);
            fifthNumber.TabIndex = 5;
            fifthNumber.Text = "Fifth Number:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(fifthNumber);
            Controls.Add(fourthNumber);
            Controls.Add(thirdNumber);
            Controls.Add(secondNumber);
            Controls.Add(firstNumber);
            Controls.Add(label1);
            Controls.Add(clearButton);
            Controls.Add(buttonCalculate);
            Controls.Add(textBox5);
            Controls.Add(textBox4);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private TextBox textBox4;
        private TextBox textBox5;
        private Button buttonCalculate;
        private Button clearButton;
        private Label label1;
        private Label firstNumber;
        private Label secondNumber;
        private Label thirdNumber;
        private Label fourthNumber;
        private Label fifthNumber;
    }
}
