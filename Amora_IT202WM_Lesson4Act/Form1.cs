using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Amora_IT202WM_Lesson4Act
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtRateHR1.Text) ||
                    string.IsNullOrWhiteSpace(txtNoHRCT1.Text))
                {
                    MessageBox.Show("Please fill in all required fields before calculating.",
                                    "Empty Fields", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                double basicRate = Convert.ToDouble(txtRateHR1.Text);
                double basicHours = Convert.ToDouble(txtNoHRCT1.Text);
                double basicPay = basicRate * basicHours;

                double honorRate = string.IsNullOrWhiteSpace(txtRateHR2.Text) ? 0 : Convert.ToDouble(txtRateHR2.Text);
                double honorHours = string.IsNullOrWhiteSpace(txtNoHRCT2.Text) ? 0 : Convert.ToDouble(txtNoHRCT2.Text);
                double honorPay = honorRate * honorHours;

                double otherRate = string.IsNullOrWhiteSpace(txtRateHR3.Text) ? 0 : Convert.ToDouble(txtRateHR3.Text);
                double otherHours = string.IsNullOrWhiteSpace(txtNoHRCT3.Text) ? 0 : Convert.ToDouble(txtNoHRCT3.Text);
                double otherPay = otherRate * otherHours;

                double grossIncome = basicPay + honorPay + otherPay;

                txtGrossIncome.Text = grossIncome.ToString("N2");
            }
            catch (FormatException)
            {
                MessageBox.Show("Invalid input! Please enter numbers only.",
                                "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unexpected error: " + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        private void txtEmployeeName_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
