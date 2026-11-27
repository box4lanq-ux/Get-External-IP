using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Windows.Forms;

namespace Get_External_IP
{
    public partial class StartForm : Form
    {
        public StartForm()
        {
            InitializeComponent();
            btGetIp.Focus();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            GetIP();
        }

        private void GetIP()
        {

            IPAddress ip;
            if (new ExternalIpLookup().TryGetExternalIp(out ip))
                textBox1.Text = ip.ToString();
            else
            {
                textBox1.Text = "Could not get external IP";
                return;
            }

            textBox1.SelectAll();
            textBox1.Focus();
            Clipboard.SetText(textBox1.Text);
            labelInfo.Text = "Copied to clipboard";
            //labelInfo.Refresh();
            

        }


    }
}
