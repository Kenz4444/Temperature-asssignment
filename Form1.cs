using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Temperature_asssignment
{
    public partial class tempaturegauge : Form
    {
        public tempaturegauge()
        {
            InitializeComponent();
        }

        private void btnimage_Click(object sender, EventArgs e)
        {
            double celsius;
            celsius = Convert.ToDouble(txtcelsius.Text);
            
           
             if (celsius < 0 || celsius<= 25)
            {
                imgintro.Image= Properties.Resources.cold;
            }
            
            else if (celsius>=26 && celsius<= 40)
            {
                imgintro.Image=Properties.Resources.sun;
            }
            else if ( celsius>= 100 || celsius>= 41)
            {
                imgintro.Image=Properties.Resources.hot;
            }
            else
            {
                imgintro.Image = Properties.Resources.error;
            }

            

            


        }

        private void trckbar_Scroll(object sender, EventArgs e)
        {
            trckbar.Maximum = 100;
            trckbar.Minimum = 0;
            double celsiusTwo;
            celsiusTwo = Convert.ToDouble(trckbar.Value);


            if ( celsiusTwo< 0 || celsiusTwo <= 25)
            {
                imgintro.Image = Properties.Resources.cold;
            }

            else if (celsiusTwo >= 26 && celsiusTwo <= 40)
            {
                imgintro.Image = Properties.Resources.sun;
            }
            else if (celsiusTwo >= 100 || celsiusTwo >= 41)
            {
                imgintro.Image = Properties.Resources.hot;
            }
            else
            {
                imgintro.Image = Properties.Resources.error;
            }
        }
    }
}
