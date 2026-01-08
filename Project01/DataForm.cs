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
    public partial class DataForm : Form
    {
        public DataForm()
        {
            InitializeComponent();
        }

        private void DataForm_Load(object sender, EventArgs e)
        {
            NameDatalabel.Text = "คุณ  " + Global.Name;
            LocationNamelabel.Text = Global.Location;
            Datelabel.Text = Global.Date;
            Costlabel.Text = Global.Cost.ToString() + " บาท";
            label12.ForeColor = Color.Red;
            label12.Visible=false;
            label13.ForeColor = Color.Red;
            label13.Visible = false;
            label14.ForeColor = Color.Red;
            label14.Visible = false;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void LocationpictureBox_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            bool status = true;
            string service = "";

            if (AdutnumericUpDown.Value > 0)
                Global.adult = AdutnumericUpDown.Value.ToString();
            else
            {
                MessageBox.Show("อย่างน้อยต้องมีผู้ใหญ่ 1 คน");
                label12.Visible = true;
                status = false;
            }
            Global.child = ChildnumericUpDown.Value.ToString();
            if (RoomnumericUpDown.Value > 0)
                Global.room = RoomnumericUpDown.Value.ToString();
            else
            {
                MessageBox.Show("กรุณาเลือกจำนวนห้องเข้าพัก");
                label13.Visible = true;
                status = false;
            }
            if (DatenumericUpDown.Value > 0)
                Global.night = DatenumericUpDown.Value.ToString();
            else
            {
                MessageBox.Show("กรุณาเลือกระยะเวลาเข้าพัก");
                label14.Visible = true;
                status = false;
            }
            if (BedcheckBox.Checked)
                service += " เตียงเสริม \n";
            if (AnimalcheckBox.Checked)
                service += " มีสัตว์เลี้ยง \n";
            if (BreakcheckBox.Checked)
                service += " อาหารเช้า \n";
            if (room1checkBox.Checked)
                service += " ห้องพักปลอดบุหรี่ \n";
            if (room2checkBox.Checked)
                service += " ห้องพักแบบเชื่อมกัน ";
            if (status)
            {
                Global.service = service;
                ReportData rd = new ReportData();
                rd.ShowDialog();
            }
        }

        private void AdutnumericUpDown_ValueChanged(object sender, EventArgs e)
        {
            label12.Visible = false;
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void RoomnumericUpDown_ValueChanged(object sender, EventArgs e)
        {
            label13.Visible = false;
        }

        private void DatenumericUpDown_ValueChanged(object sender, EventArgs e)
        {
            label14.Visible = false;
        }
    }
}
