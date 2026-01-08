using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project01
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        // เข้าสู่ระบบ
        private void Loginbutton_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < Global.dt.Rows.Count; i++)
            {
                if (UsernametextBox.Text == Global.dt.Rows[i]["ชื่อผู้ใช้"].ToString() && PasswordtextBox.Text == Global.dt.Rows[i]["รหัสผ่าน"].ToString())
                {
                    Global.Name = Global.dt.Rows[i]["ชื่อลูกค้า"].ToString();
                    Global.ID = UsernametextBox.Text;
                    this.DialogResult = DialogResult.OK;
                }
                else
                {
                    label8.Visible = true;
                }
            }
        }

        private void label4_Click(object sender, EventArgs e)
        {
            LogingroupBox.Visible = false;
            ReggroupBox.Visible = true;
        }

        //บันทึก ข้อมูลสมัครสมาชิก
        private void Savebutton_Click(object sender, EventArgs e)
        {
            bool status = true;
            if (NametextBox.Text == "")
            {
                status = false;
                NametextBox.BackColor = Color.Red;
            }
            if (Username2textBox.Text == "")
            {
                status = false;
                Username2textBox.BackColor = Color.Red;
            }
            if(Password2textBox.Text == "")
            {
                status = false;
                MessageBox.Show("กรุณากรอกรหัสผ่าน");
            }
            else if (Password2textBox.TextLength < 4)
            {
                status = false;
                MessageBox.Show("รหัสผ่านอย่างน้อย 4 ตัว");
            }
            for (int i = 0;i< Global.dt.Rows.Count;i++)
            {
                if (Username2textBox.Text == Global.dt.Rows[i]["ชื่อผู้ใช้"].ToString())
                {
                    status = false;
                    MessageBox.Show("ชื่อผู้ใช้นี้มีคนใช้แล้ว");
                }
            }

            if (status)
            {
                if (ConfirmtextBox.Text == Password2textBox.Text)
                {
                    Global.dt.Rows.Add(auto_id(), NametextBox.Text, "-", "-", "-", "-", "-","-", Username2textBox.Text, Password2textBox.Text);
                    LogingroupBox.Visible = true;
                    ReggroupBox.Visible = false;
                    NametextBox.Text = "";
                    Username2textBox.Text = "";
                    Password2textBox.Text = "";
                    ConfirmtextBox.Text = "";
                }
                else MessageBox.Show("รหัสของคุณไม่ตรงกัน");
            }
           
        }

        private void Form1_Load_1(object sender, EventArgs e)
        {
            PasswordtextBox.PasswordChar = '*';
            label8.ForeColor = Color.Red;
            label8.Visible = false;
            ReggroupBox.Visible = false;
        }

        private void NametextBox_TextChanged(object sender, EventArgs e)
        {
            NametextBox.BackColor = Color.White;
        }

        private void Username2textBox_TextChanged(object sender, EventArgs e)
        {
            Username2textBox.BackColor = Color.White;
        }

        private void Cancelbutton_Click(object sender, EventArgs e)
        {
            LogingroupBox.Visible = true;
            ReggroupBox.Visible = false;
            NametextBox.Text = "";
            Username2textBox.Text = "";
            Password2textBox.Text = "";
            ConfirmtextBox.Text = "";
        }
        //ฟังค์ชั่น ออโต้ไอดี
        string auto_id()
        {
            string auto_ID;
            if (Global.dt.Rows.Count == 1)
            {
                auto_ID = "BP001";
            }
            else
            {
                int rowMax = Global.dt.Rows.Count - 1;
                string s1 = Global.dt.Rows[rowMax][0].ToString().Substring(0, 2);
                string s2 = Global.dt.Rows[rowMax][0].ToString().Substring(2, 3);
                int id1 = Convert.ToInt32(s2) + 1;
                string s3 = id1.ToString("000");
                auto_ID = s1 + s3;
            }
            return auto_ID;
        }
    }
}
