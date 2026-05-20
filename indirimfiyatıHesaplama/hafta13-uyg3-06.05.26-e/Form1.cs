using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace hafta13_uyg3_06._05._26_e
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //yüzde 10 indirim
            int EtiketFiyati;
            double indirimlifiyat;

            EtiketFiyati = Convert.ToInt32(textBox1.Text);
            indirimlifiyat = EtiketFiyati - EtiketFiyati * 0.10;//etiketfiyati*10/100
            label3.Text=indirimlifiyat.ToString();
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //yüzde 25 indirim
            int EtiketFiyati;
            double indirimlifiyat;

            EtiketFiyati = Convert.ToInt32(textBox1.Text);
            indirimlifiyat = EtiketFiyati - EtiketFiyati * 0.25;//etiketfiyati*10/100
            label3.Text = indirimlifiyat.ToString();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            //yüzde 50 indirim
            int EtiketFiyati;
            double indirimlifiyat;

            EtiketFiyati = Convert.ToInt32(textBox1.Text);
            indirimlifiyat = EtiketFiyati - EtiketFiyati * 0.50;//etiketfiyati*10/100
            label3.Text = indirimlifiyat.ToString();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            //yüzde 75 indirim
            int EtiketFiyati;
            double indirimlifiyat;

            EtiketFiyati = Convert.ToInt32(textBox1.Text);
            indirimlifiyat = EtiketFiyati - EtiketFiyati * 0.75;//etiketfiyati*10/100
            label3.Text = indirimlifiyat.ToString();
        }
    }
}
