namespace Project01
{
    partial class Home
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
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.หนาหลกToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.กรอกรายละเอยดToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.คาใชจายToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ขอมลลกคาToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.Login2button = new System.Windows.Forms.Button();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.AutoSize = false;
            this.menuStrip1.BackColor = System.Drawing.Color.DeepSkyBlue;
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.หนาหลกToolStripMenuItem,
            this.กรอกรายละเอยดToolStripMenuItem,
            this.คาใชจายToolStripMenuItem,
            this.ขอมลลกคาToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(884, 46);
            this.menuStrip1.TabIndex = 1;
            this.menuStrip1.Text = "menuStrip1";
            this.menuStrip1.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.menuStrip1_ItemClicked);
            // 
            // หนาหลกToolStripMenuItem
            // 
            this.หนาหลกToolStripMenuItem.Name = "หนาหลกToolStripMenuItem";
            this.หนาหลกToolStripMenuItem.Size = new System.Drawing.Size(58, 42);
            this.หนาหลกToolStripMenuItem.Text = "หน้าหลัก";
            this.หนาหลกToolStripMenuItem.Click += new System.EventHandler(this.หนาหลกToolStripMenuItem_Click);
            // 
            // กรอกรายละเอยดToolStripMenuItem
            // 
            this.กรอกรายละเอยดToolStripMenuItem.Name = "กรอกรายละเอยดToolStripMenuItem";
            this.กรอกรายละเอยดToolStripMenuItem.Size = new System.Drawing.Size(92, 42);
            this.กรอกรายละเอยดToolStripMenuItem.Text = "กรอกรายละเอียด";
            this.กรอกรายละเอยดToolStripMenuItem.Click += new System.EventHandler(this.กรอกรายละเอยดToolStripMenuItem_Click);
            // 
            // คาใชจายToolStripMenuItem
            // 
            this.คาใชจายToolStripMenuItem.Name = "คาใชจายToolStripMenuItem";
            this.คาใชจายToolStripMenuItem.Size = new System.Drawing.Size(60, 42);
            this.คาใชจายToolStripMenuItem.Text = "ค่าใช้จ่าย";
            this.คาใชจายToolStripMenuItem.Click += new System.EventHandler(this.คาใชจายToolStripMenuItem_Click);
            // 
            // ขอมลลกคาToolStripMenuItem
            // 
            this.ขอมลลกคาToolStripMenuItem.Name = "ขอมลลกคาToolStripMenuItem";
            this.ขอมลลกคาToolStripMenuItem.Size = new System.Drawing.Size(70, 42);
            this.ขอมลลกคาToolStripMenuItem.Text = "ข้อมูลลูกค้า";
            this.ขอมลลกคาToolStripMenuItem.Click += new System.EventHandler(this.ขอมลลกคาToolStripMenuItem_Click);
            // 
            // Login2button
            // 
            this.Login2button.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Login2button.Location = new System.Drawing.Point(731, 6);
            this.Login2button.Name = "Login2button";
            this.Login2button.Size = new System.Drawing.Size(135, 35);
            this.Login2button.TabIndex = 3;
            this.Login2button.Text = "เข้าสู่ระบบ";
            this.Login2button.UseVisualStyleBackColor = true;
            this.Login2button.Click += new System.EventHandler(this.button1_Click);
            // 
            // Home
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(884, 561);
            this.Controls.Add(this.Login2button);
            this.Controls.Add(this.menuStrip1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(6);
            this.Name = "Home";
            this.Text = "TravelBP";
            this.Load += new System.EventHandler(this.Home_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem หนาหลกToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem กรอกรายละเอยดToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem คาใชจายToolStripMenuItem;
        private System.Windows.Forms.Button Login2button;
        private System.Windows.Forms.ToolStripMenuItem ขอมลลกคาToolStripMenuItem;
    }
}