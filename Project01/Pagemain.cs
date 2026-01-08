using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Project01
{
    public partial class Pagemain : Form
    {
        public Pagemain()
        {
            InitializeComponent();
        }

        private void Pagemain_Load(object sender, EventArgs e)
        {
           
            label1.Text = "คูณ " + Global.Name + " จะไปที่ไหน";
            string[] Location = new string[5];
            Location[0] = "พัทยา";
            Location[1] = "หัวหิน";
            Location[2] = "เขาใหญ่";
            Location[3] = "เกาะล้าน";
            Location[4] = "เชียงใหม่";

            for (int i =0; i < Location.Length; i++)
            {
                LocationcomboBox.Items.Add(Location[i]);
            }
        }

        private void Searchbutton_Click(object sender, EventArgs e)
        {
            DateTime selectedDateTime = DateTimePicker.Value; //ตั้งค่าวันที่ ที่เราเลือก
            DateTime currentDateTime = DateTime.Now;    //ตั้งค่าวันที่ปัจจุบัน
            int result = selectedDateTime.CompareTo(currentDateTime); //เปรียบเทียบค่าวันที่ที่เลือกกับปัจจุบัน
            bool status = true;
            if (LocationcomboBox.Text == "")
            {
                status = false;
                MessageBox.Show("กรุณาเลือกสถานที่ที่จะไป");
            }

            if (result < 1)
            {
                MessageBox.Show("กรุณาเลือกวันที่เข้าพักล่วงหน้า 1 วัน");
                status = false;
            }
            if (status)
            {
                if (LocationcomboBox.Text == "พัทยา")
                {
                    Showpanel.Controls.Clear();
                    Pattaya pattaya = new Pattaya() { TopLevel = false, TopMost = true };
                    pattaya.FormBorderStyle = FormBorderStyle.None;
                    Showpanel.Controls.Add(pattaya);
                    pattaya.Show();
                }
                else if (LocationcomboBox.Text == "หัวหิน")
                {
                    Showpanel.Controls.Clear();
                    Huahin huahin = new Huahin() { TopLevel = false, TopMost = true };
                    huahin.FormBorderStyle = FormBorderStyle.None;
                    Showpanel.Controls.Add(huahin);
                    huahin.Show();
                }
                else if (LocationcomboBox.Text == "เขาใหญ่")
                {
                    Showpanel.Controls.Clear();
                    Khaoyai khoayai = new Khaoyai() { TopLevel = false, TopMost = true };
                    khoayai.FormBorderStyle = FormBorderStyle.None;
                    Showpanel.Controls.Add(khoayai);
                    khoayai.Show();
                }
                else if (LocationcomboBox.Text == "เกาะล้าน")
                {
                    Showpanel.Controls.Clear();
                    KohLarn kohlarn = new KohLarn() { TopLevel = false, TopMost = true };
                    kohlarn.FormBorderStyle = FormBorderStyle.None;
                    Showpanel.Controls.Add(kohlarn);
                    kohlarn.Show();
                }
                else if (LocationcomboBox.Text == "เชียงใหม่")
                {
                    Showpanel.Controls.Clear();
                    ChiangMai chiangmai = new ChiangMai() { TopLevel = false, TopMost = true };
                    chiangmai.FormBorderStyle = FormBorderStyle.None;
                    Showpanel.Controls.Add(chiangmai);
                    chiangmai.Show();
                }
            }
        }

        private void DateTimePicker_ValueChanged(object sender, EventArgs e)
        {
            Global.Date = DateTimePicker.Text.ToString();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
