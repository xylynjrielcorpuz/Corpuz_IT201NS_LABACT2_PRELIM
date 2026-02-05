using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Corpuz_LabAct1
{
    public partial class Salary_Calculator : Form
    {
        public Salary_Calculator()
        {
            InitializeComponent();
        }

        private void txtSalary_TextChanged(object sender, EventArgs e)
        {
            txtSalary.Enabled = false;
            txtSalary.ReadOnly = true;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtHours.Clear();
            txtRate.Clear();
            txtSalary.Clear();
            txtHours.Focus();
        }

        private void btnCompute_Click(object sender, EventArgs e)
        {
            double rate, hours;
  

            double.TryParse(txtRate.Text, out rate);
            double.TryParse(txtHours.Text, out hours);

            txtSalary.Text = (rate * hours * 24).ToString("F2") + " "+ "PHP";
        }

        private void txt_Hours_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
