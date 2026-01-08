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
    public partial class Home : Form
    {
        public Home()
        {
            InitializeComponent();

            Global.dt.Columns.Add("รหัสลูกค้า", typeof(string)); 
            Global.dt.Columns.Add("ชื่อลูกค้า", typeof(string));
            Global.dt.Columns.Add("ที่พัก", typeof(string));
            Global.dt.Columns.Add("วันเข้าพัก", typeof(string));
            Global.dt.Columns.Add("ระยะเวลา/คืน", typeof(string));
            Global.dt.Columns.Add("จำนวนผู้เข้าพัก", typeof(string));
            Global.dt.Columns.Add("จำนวนห้องพัก", typeof(string));
            Global.dt.Columns.Add("เลขบัตรเครดิต", typeof(string));
            Global.dt.Columns.Add("ชื่อผู้ใช้", typeof(string));
            Global.dt.Columns.Add("รหัสผ่าน", typeof(string));

            Global.dt.Rows.Add("Admin", "กิตติพศ", "-", "-", "-", "-", "-","-", "Admin", "1234");
            Global.dt.Rows.Add("BP001", "ภาสพิสิฐ์", "Rancho Charnvee Resort", "30 ธันวาคม 2566", "4", "2","1", "2563211254862514", "Pipe", "5678");
        }

        private void หนาหลกToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form f in MdiChildren) //วน f ใน ฟอร์มลูกทั้งหมด ให้ปิด
            {
                f.Close();
            }
            Pagemain pagemain = new Pagemain();
            pagemain.MdiParent = this;
            pagemain.WindowState = FormWindowState.Maximized;
            pagemain.Show();
        }

        private void Home_Load(object sender, EventArgs e)
        {
            menuStrip1.Visible = false;
        }
        // ปุ่มเข้าสู่ระบบ
        private void button1_Click(object sender, EventArgs e)
        {
            if (Global.SignInStatus)
            {
                Global.SignInStatus = false;
                Login2button.Text = "เข้าสู่ระบบ";
                menuStrip1.Visible = false;
                foreach (Form f in MdiChildren) 
                {
                    f.Close();
                }
            }
            else
            {
                Form1 form = new Form1();
                if (form.ShowDialog() == DialogResult.OK)
                {
                    Global.SignInStatus = true;
                    menuStrip1.Visible = true;
                    Login2button.Text = "ออกจากระบบ";
                    RefreshMenubar();
                }
            }
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void ขอมลลกคาToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form f in MdiChildren) 
            {
                f.Close();
            }
            DataEMP data = new DataEMP();
            data.MdiParent = this;
            data.WindowState = FormWindowState.Maximized;
            data.Show();
        }
        private void กรอกรายละเอยดToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if(Global.Location == "-")
            {
                MessageBox.Show("กรุณาเลือกที่พัก");
            }
            else
            {
                foreach (Form f in MdiChildren)
                {
                    f.Close();
                }
                DataForm data = new DataForm();
                data.MdiParent = this;
                data.WindowState = FormWindowState.Maximized;
                data.Show();
            }
        }
        //ฟังค์ชั่น รีเฟรส เมนู
        void RefreshMenubar()
        {

                if (Global.ID == "Admin")
                {
                    หนาหลกToolStripMenuItem.Visible = true;
                    กรอกรายละเอยดToolStripMenuItem.Visible=true;
                    คาใชจายToolStripMenuItem.Visible = true;
                    ขอมลลกคาToolStripMenuItem.Visible = true;
                }
                else
                {
                    หนาหลกToolStripMenuItem.Visible = true;
                    กรอกรายละเอยดToolStripMenuItem.Visible = true;
                    คาใชจายToolStripMenuItem.Visible = true;
                    ขอมลลกคาToolStripMenuItem.Visible = false;
                }
            }

        private void คาใชจายToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Global.Cost == 0)
            {
                MessageBox.Show("กรุณาเลือกที่พัก");
            }
            else
            {
                foreach (Form f in MdiChildren)
                {
                    f.Close();
                }
                Receipt receipt = new Receipt();
                receipt.MdiParent = this;
                receipt.WindowState = FormWindowState.Maximized;
                receipt.Show();
            }
        }
    }
    }