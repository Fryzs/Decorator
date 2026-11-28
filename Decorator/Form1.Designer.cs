namespace Decorator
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
            lblOrder = new System.Windows.Forms.Label();
            lblIngredients = new System.Windows.Forms.Label();
            textBox1 = new TextBox();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.Location = new System.Drawing.Point(210, 40);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.BackColor = System.Drawing.Color.White;
            textBox1.ReadOnly = true;
            textBox1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            textBox1.Size = new System.Drawing.Size(370, 212);
            textBox1.TabIndex = 0;
            // 
            // button1
            // 
            button1.Location = new System.Drawing.Point(20, 40);
            button1.Name = "button1";
            button1.Size = new System.Drawing.Size(170, 32);
            button1.TabIndex = 1;
            button1.Text = "Base burger";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new System.Drawing.Point(20, 80);
            button2.Name = "button2";
            button2.Size = new System.Drawing.Size(170, 32);
            button2.TabIndex = 2;
            button2.Text = "+ Cheese";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Location = new System.Drawing.Point(20, 120);
            button3.Name = "button3";
            button3.Size = new System.Drawing.Size(170, 32);
            button3.TabIndex = 3;
            button3.Text = "+ Bacon";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.Location = new System.Drawing.Point(20, 160);
            button4.Name = "button4";
            button4.Size = new System.Drawing.Size(170, 32);
            button4.TabIndex = 4;
            button4.Text = "+ Sauce";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // button5
            // 
            button5.Location = new System.Drawing.Point(20, 220);
            button5.Name = "button5";
            button5.Size = new System.Drawing.Size(170, 32);
            button5.TabIndex = 5;
            button5.Text = "Reset";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // lblIngredients
            // 
            lblIngredients.AutoSize = true;
            lblIngredients.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblIngredients.Location = new System.Drawing.Point(20, 16);
            lblIngredients.Name = "lblIngredients";
            lblIngredients.Text = "Інгредієнти";
            // 
            // lblOrder
            // 
            lblOrder.AutoSize = true;
            lblOrder.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblOrder.Location = new System.Drawing.Point(210, 16);
            lblOrder.Name = "lblOrder";
            lblOrder.Text = "Замовлення";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(600, 272);
            Controls.Add(lblOrder);
            Controls.Add(lblIngredients);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(textBox1);
            Name = "Form1";
            Text = "Конструктор бургерів";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private System.Windows.Forms.Label lblOrder;
        private System.Windows.Forms.Label lblIngredients;

        private TextBox textBox1;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button5;
    }
}
