namespace WinFormsApp7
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
            txtPassword = new TextBox();
            txtMessage = new TextBox();
            txtOutput = new TextBox();
            button1 = new Button();
            label1 = new Label();
            SuspendLayout();
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(73, 38);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.Size = new Size(450, 23);
            txtPassword.TabIndex = 0;
            // 
            // txtMessage
            // 
            txtMessage.Location = new Point(73, 99);
            txtMessage.Multiline = true;
            txtMessage.Name = "txtMessage";
            txtMessage.ScrollBars = ScrollBars.Vertical;
            txtMessage.Size = new Size(450, 128);
            txtMessage.TabIndex = 1;
            // 
            // txtOutput
            // 
            txtOutput.Location = new Point(73, 250);
            txtOutput.Name = "txtOutput";
            txtOutput.ReadOnly = true;
            txtOutput.Size = new Size(450, 23);
            txtOutput.TabIndex = 2;
            // 
            // button1
            // 
            button1.Font = new Font("微軟正黑體", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 136);
            button1.Location = new Point(543, 38);
            button1.Name = "button1";
            button1.Size = new Size(75, 34);
            button1.TabIndex = 3;
            button1.Text = "輸入";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("微軟正黑體", 12F, FontStyle.Bold, GraphicsUnit.Point, 136);
            label1.Location = new Point(21, 38);
            label1.Name = "label1";
            label1.Size = new Size(46, 21);
            label1.TabIndex = 4;
            label1.Text = "密碼:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label1);
            Controls.Add(button1);
            Controls.Add(txtOutput);
            Controls.Add(txtMessage);
            Controls.Add(txtPassword);
            Name = "Form1";
            Text = "密碼和多行文字方塊";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtPassword;
        private TextBox txtMessage;
        private TextBox txtOutput;
        private Button button1;
        private Label label1;
    }
}
