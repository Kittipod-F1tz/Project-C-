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
    public partial class ReportData : Form
    {
        public ReportData()
        {
            InitializeComponent();
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void ReportData_Load(object sender, EventArgs e)
        {
            for (int i = 0; i < Global.dt.Rows.Count; i++) 
            {
                if(Global.ID == Global.dt.Rows[i]["ชื่อผู้ใช้"].ToString())
                {
                    IDlabel.Text = Global.dt.Rows[i]["รหัสลูกค้า"].ToString(); 
                }
            }
            locationlabel.Text = Global.Location;
            datelabel.Text = Global.Date;
            namelabel.Text = Global.Name;
            numemplabel.Text = "ผู้ใหญ่ " + Global.adult + " เด็ก " + Global.child;
            roomlabel.Text = Global.room;
            numdatelabel.Text = Global.night;
            servicelabel.Text = Global.service;
        }

        private void OKbutton_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
        }

        private void Cancelbutton_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void numdatelabel_Click(object sender, EventArgs e)
        {

        }
    }
}
