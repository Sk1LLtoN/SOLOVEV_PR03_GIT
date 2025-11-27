using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SOLOVEV_PR03_GIT
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string currentDateTime = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");
            MessageBox.Show($"Текущая дата и время: {currentDateTime}", "Дата и время");
        }
    }
}
