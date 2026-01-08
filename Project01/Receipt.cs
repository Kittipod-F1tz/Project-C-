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
    public partial class Receipt : Form
    {
        public Receipt()
        {
            InitializeComponent();
        }

        private void Receipt_Load(object sender, EventArgs e)
        {
            Costlabel.Text = Global.Cost.ToString() + " บาท";
            roomlabel.Text = Global.room + " ห้อง";
            nightlabel.Text = Global.night + " คืน";
            Global.Sumcost = Convert.ToString(Convert.ToInt32(Global.Cost) * Convert.ToInt32(Global.room) * Convert.ToInt32(Global.night)) + " บาท";
            sumlabel.Text = Global.Sumcost;
        }

        private void credittextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // ยกเลิกอักขระที่ไม่ใช่ตัวเลข
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            bool status = true;
            if (credittextBox.Text == "")
            {
                MessageBox.Show("กรุณากรอกเลชบัตรเครดิต");
                credittextBox.BackColor = Color.Red;
                status = false;
            }
            
            if (credittextBox.TextLength != 16)
            {
                MessageBox.Show("เลขบัตรเครดิตต้องมี 16 หลัก");
                status = false;
            }
            for(int i =0; i < CreditlistBox.Items.Count;i++)
            {
                if (credittextBox.Text == CreditlistBox.Items[i].ToString())
                {
                    MessageBox.Show("หมายเลขบัตรเครดิตซ้ำ");
                    status = false;
                }
            }
            if (status)
            {
                CreditlistBox.Items.Add(credittextBox.Text);
                credittextBox.Text = "";
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int i = CreditlistBox.SelectedIndex;
            if (CreditlistBox.SelectedIndex < 0)
            {

                MessageBox.Show("กรุณาเลือกเลขบัตรเครดิตที่จะลบ");
            }
            else CreditlistBox.Items.RemoveAt(i);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int i = CreditlistBox.SelectedIndex;
            bool status = true;
            if (CreditlistBox.SelectedIndex < 0)
            {
                status = false;
                MessageBox.Show("กรุณาเลือกบัตรที่ต้องการใช้");
            }
            Global.Credit = CreditlistBox.SelectedItem.ToString();
            for (int j = 0; j < Global.dt.Rows.Count; j++)
            {
                if(Global.ID == Global.dt.Rows[j]["ชื่อผู้ใช้"].ToString())
                {
                    Global.dt.Rows[j]["เลขบัตรเครดิต"] = Global.Credit; 
                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (Global.Credit == "")
            {
                MessageBox.Show("กรุณาเลือกบัตรเครดิต");
            }
            else
            {
                Finish finish = new Finish();
                if(finish.ShowDialog() == DialogResult.OK)
                {
                    for (int i = 0; i < Global.dt.Rows.Count; i++)
                    {
                        if (Global.ID == Global.dt.Rows[i]["ชื่อผู้ใช้"].ToString())
                        {
                            Global.dt.Rows[i]["ที่พัก"] = Global.Location;
                            Global.dt.Rows[i]["วันเข้าพัก"] = Global.Date;
                            Global.dt.Rows[i]["ระยะเวลา/คืน"] = Global.night;
                            Global.dt.Rows[i]["จำนวนผู้เข้าพัก"] = Convert.ToString(Convert.ToInt32(Global.adult) + Convert.ToInt32(Global.child));
                            Global.dt.Rows[i]["จำนวนห้องพัก"] = Global.room;
                            Global.dt.Rows[i]["เลขบัตรเครดิต"] = Global.Credit;
                        }
                    }
                    MessageBox.Show("ขอบคุณที่ใช้บริการ");
                }
            }
        }

        private void credittextBox_TextChanged(object sender, EventArgs e)
        {
            credittextBox.BackColor = Color.White;
        }
    }
}
