using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp35
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double sayi, yuzde,cevap;
            sayi=Convert.ToDouble(txtsayi.Text);
            yuzde=Convert.ToDouble(txtyuzde.Text);
            cevap = (sayi * yuzde) / 100;
            lblcevap.Text=cevap.ToString();

        }
    }
}
