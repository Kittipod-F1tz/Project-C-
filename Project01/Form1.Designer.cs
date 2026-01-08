namespace Project01
{
    partial class Form1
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
            this.label4 = new System.Windows.Forms.Label();
            this.PasswordtextBox = new System.Windows.Forms.TextBox();
            this.UsernametextBox = new System.Windows.Forms.TextBox();
            this.Loginbutton = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.LogingroupBox = new System.Windows.Forms.GroupBox();
            this.label11 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.ReggroupBox = new System.Windows.Forms.GroupBox();
            this.label10 = new System.Windows.Forms.Label();
            this.Cancelbutton = new System.Windows.Forms.Button();
            this.NametextBox = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.ConfirmtextBox = new System.Windows.Forms.TextBox();
            this.Password2textBox = new System.Windows.Forms.TextBox();
            this.Username2textBox = new System.Windows.Forms.TextBox();
            this.Savebutton = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.LogingroupBox.SuspendLayout();
            this.ReggroupBox.SuspendLayout();
            this.SuspendLayout();
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Cursor = System.Windows.Forms.Cursors.Hand;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(149, 262);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(98, 24);
            this.label4.TabIndex = 6;
            this.label4.Text = "สมัครสมาชิก";
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // PasswordtextBox
            // 
            this.PasswordtextBox.Location = new System.Drawing.Point(153, 136);
            this.PasswordtextBox.Name = "PasswordtextBox";
            this.PasswordtextBox.Size = new System.Drawing.Size(198, 32);
            this.PasswordtextBox.TabIndex = 5;
            // 
            // UsernametextBox
            // 
            this.UsernametextBox.Location = new System.Drawing.Point(153, 83);
            this.UsernametextBox.Name = "UsernametextBox";
            this.UsernametextBox.Size = new System.Drawing.Size(198, 32);
            this.UsernametextBox.TabIndex = 4;
            // 
            // Loginbutton
            // 
            this.Loginbutton.Location = new System.Drawing.Point(118, 207);
            this.Loginbutton.Name = "Loginbutton";
            this.Loginbutton.Size = new System.Drawing.Size(159, 42);
            this.Loginbutton.TabIndex = 3;
            this.Loginbutton.Text = "เข้าสู่ระบบ";
            this.Loginbutton.UseVisualStyleBackColor = true;
            this.Loginbutton.Click += new System.EventHandler(this.Loginbutton_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(34, 136);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(83, 26);
            this.label3.TabIndex = 2;
            this.label3.Text = "รหัสผ่าน";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(34, 86);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(69, 26);
            this.label2.TabIndex = 1;
            this.label2.Text = "ชื่อผู้ใช้";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Stencil Std", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(133, 34);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(141, 29);
            this.label1.TabIndex = 0;
            this.label1.Text = "Travel BP";
            // 
            // LogingroupBox
            // 
            this.LogingroupBox.Controls.Add(this.label11);
            this.LogingroupBox.Controls.Add(this.label8);
            this.LogingroupBox.Controls.Add(this.label4);
            this.LogingroupBox.Controls.Add(this.PasswordtextBox);
            this.LogingroupBox.Controls.Add(this.UsernametextBox);
            this.LogingroupBox.Controls.Add(this.Loginbutton);
            this.LogingroupBox.Controls.Add(this.label3);
            this.LogingroupBox.Controls.Add(this.label2);
            this.LogingroupBox.Controls.Add(this.label1);
            this.LogingroupBox.Location = new System.Drawing.Point(15, 140);
            this.LogingroupBox.Name = "LogingroupBox";
            this.LogingroupBox.Size = new System.Drawing.Size(400, 336);
            this.LogingroupBox.TabIndex = 7;
            this.LogingroupBox.TabStop = false;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(104, 302);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(194, 17);
            this.label11.TabIndex = 23;
            this.label11.Text = " ชื่อผู้ใช้ : Admin  รหัสผ่าน: 1234";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(72, 177);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(297, 17);
            this.label8.TabIndex = 7;
            this.label8.Text = "ชื่อผู้ใช้ และ รหัสผ่านไม่ถูกต้อง กรุณากรอกใหม่อีกครั้ง";
            // 
            // ReggroupBox
            // 
            this.ReggroupBox.Controls.Add(this.label10);
            this.ReggroupBox.Controls.Add(this.Cancelbutton);
            this.ReggroupBox.Controls.Add(this.NametextBox);
            this.ReggroupBox.Controls.Add(this.label9);
            this.ReggroupBox.Controls.Add(this.label5);
            this.ReggroupBox.Controls.Add(this.ConfirmtextBox);
            this.ReggroupBox.Controls.Add(this.Password2textBox);
            this.ReggroupBox.Controls.Add(this.Username2textBox);
            this.ReggroupBox.Controls.Add(this.Savebutton);
            this.ReggroupBox.Controls.Add(this.label6);
            this.ReggroupBox.Controls.Add(this.label7);
            this.ReggroupBox.Location = new System.Drawing.Point(15, 140);
            this.ReggroupBox.Name = "ReggroupBox";
            this.ReggroupBox.Size = new System.Drawing.Size(400, 336);
            this.ReggroupBox.TabIndex = 8;
            this.ReggroupBox.TabStop = false;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Stencil Std", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(141, 34);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(141, 29);
            this.label10.TabIndex = 8;
            this.label10.Text = "Travel BP";
            // 
            // Cancelbutton
            // 
            this.Cancelbutton.Location = new System.Drawing.Point(31, 277);
            this.Cancelbutton.Name = "Cancelbutton";
            this.Cancelbutton.Size = new System.Drawing.Size(159, 42);
            this.Cancelbutton.TabIndex = 22;
            this.Cancelbutton.TabStop = false;
            this.Cancelbutton.Text = "ยกเลิก";
            this.Cancelbutton.UseVisualStyleBackColor = true;
            this.Cancelbutton.Click += new System.EventHandler(this.Cancelbutton_Click);
            // 
            // NametextBox
            // 
            this.NametextBox.Location = new System.Drawing.Point(165, 81);
            this.NametextBox.Name = "NametextBox";
            this.NametextBox.Size = new System.Drawing.Size(198, 32);
            this.NametextBox.TabIndex = 21;
            this.NametextBox.TextChanged += new System.EventHandler(this.NametextBox_TextChanged);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(26, 84);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(80, 26);
            this.label9.TabIndex = 20;
            this.label9.Text = "ชื่อลูกค้า";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(26, 239);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(133, 26);
            this.label5.TabIndex = 19;
            this.label5.Text = "ยืนยันรหัสผ่าน";
            // 
            // ConfirmtextBox
            // 
            this.ConfirmtextBox.Location = new System.Drawing.Point(165, 239);
            this.ConfirmtextBox.Name = "ConfirmtextBox";
            this.ConfirmtextBox.Size = new System.Drawing.Size(198, 32);
            this.ConfirmtextBox.TabIndex = 18;
            // 
            // Password2textBox
            // 
            this.Password2textBox.Location = new System.Drawing.Point(165, 186);
            this.Password2textBox.Name = "Password2textBox";
            this.Password2textBox.Size = new System.Drawing.Size(198, 32);
            this.Password2textBox.TabIndex = 17;
            // 
            // Username2textBox
            // 
            this.Username2textBox.Location = new System.Drawing.Point(165, 133);
            this.Username2textBox.Name = "Username2textBox";
            this.Username2textBox.Size = new System.Drawing.Size(198, 32);
            this.Username2textBox.TabIndex = 16;
            this.Username2textBox.TextChanged += new System.EventHandler(this.Username2textBox_TextChanged);
            // 
            // Savebutton
            // 
            this.Savebutton.Location = new System.Drawing.Point(204, 277);
            this.Savebutton.Name = "Savebutton";
            this.Savebutton.Size = new System.Drawing.Size(159, 42);
            this.Savebutton.TabIndex = 15;
            this.Savebutton.TabStop = false;
            this.Savebutton.Text = "บันทึก";
            this.Savebutton.UseVisualStyleBackColor = true;
            this.Savebutton.Click += new System.EventHandler(this.Savebutton_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(26, 186);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(83, 26);
            this.label6.TabIndex = 14;
            this.label6.Text = "รหัสผ่าน";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(26, 136);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(69, 26);
            this.label7.TabIndex = 13;
            this.label7.Text = "ชื่อผู้ใช้";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DeepSkyBlue;
            this.ClientSize = new System.Drawing.Size(434, 611);
            this.Controls.Add(this.ReggroupBox);
            this.Controls.Add(this.LogingroupBox);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(6);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load_1);
            this.LogingroupBox.ResumeLayout(false);
            this.LogingroupBox.PerformLayout();
            this.ReggroupBox.ResumeLayout(false);
            this.ReggroupBox.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button Loginbutton;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox PasswordtextBox;
        private System.Windows.Forms.TextBox UsernametextBox;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.GroupBox LogingroupBox;
        private System.Windows.Forms.GroupBox ReggroupBox;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox ConfirmtextBox;
        private System.Windows.Forms.TextBox Password2textBox;
        private System.Windows.Forms.TextBox Username2textBox;
        private System.Windows.Forms.Button Savebutton;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox NametextBox;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Button Cancelbutton;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
    }
}

