using ShumeykoPR13.View;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ShumeykoPR13
{
    public partial class MainForm : Form
    {
        public static MainForm FORMA { get; set; }
        public MainForm()
        {
            InitializeComponent();




        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void buttonAddUser_Click(object sender, EventArgs e)
        {
            RegistryForm registryForm = new RegistryForm();
            

            FORMA = this;

            this.Hide();
            registryForm.Show();
        }

        private void buttonAccount_Click(object sender, EventArgs e)
        {
            FormShowUser frq = new FormShowUser();

            FORMA = this;

            this.Hide();
            frq.Show();
        }
    }
}
