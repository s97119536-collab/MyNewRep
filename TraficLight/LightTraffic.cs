using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TraficLight
{
    public partial class LightTraffic : Form
    {
        int interval = 1000;
        bool goingToRed = true; 

        public LightTraffic()
        {
            InitializeComponent();
        }
        private void tmrLight_Tick(object sender, EventArgs e)
        {
            if (GreenLight.BackColor == Color.LightGreen)
            {
                GreenLight.BackColor = Color.DarkGreen;
                OrangeLight.BackColor = Color.Orange;
                RedLight.BackColor = Color.DarkRed;
                goingToRed = true;
                interval = 1000;
            }
            else if (OrangeLight.BackColor == Color.Orange)
            {
                if (goingToRed)
                {
                    GreenLight.BackColor = Color.DarkGreen;
                    OrangeLight.BackColor = Color.DarkOrange;
                    RedLight.BackColor = Color.Red;
                    interval = 2000;
                }
                else
                {
                    GreenLight.BackColor = Color.LightGreen;
                    OrangeLight.BackColor = Color.DarkOrange;
                    RedLight.BackColor = Color.DarkRed;
                    interval = 2000;
                }
            }
            else if (RedLight.BackColor == Color.Red)
            {
                GreenLight.BackColor = Color.DarkGreen;
                OrangeLight.BackColor = Color.Orange;
                RedLight.BackColor = Color.DarkRed;
                goingToRed = false;
                interval = 1000;
            }

            tmrLight.Interval = interval;
        }
        private void btnStart_Click(object sender, EventArgs e)
        {
            tmrLight.Start();
        }
        private void btnStop_Click(object sender, EventArgs e)
        {
            tmrLight.Stop();
            GreenLight.BackColor = Color.LightGreen;
            OrangeLight.BackColor = Color.DarkOrange;
            RedLight.BackColor = Color.DarkRed;
            goingToRed = true;
            interval = 1000;
            tmrLight.Interval = interval;
        }

        private void GreenLight_Click(object sender, EventArgs e)
        {

        }

        private void OrangeLight_Click(object sender, EventArgs e)
        {

        }

        private void RedLight_Click(object sender, EventArgs e)
        {

        }
    }
}
