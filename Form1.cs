using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Tela_cadastro
{
    public partial class Tela_cad : Form
    {
        private Timer timerProcesso;

        public Tela_cad()
        {
            InitializeComponent();
            timerProcesso = new Timer();
            timerProcesso.Interval = 1000;
            timerProcesso.Tick += timer1_Tick;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {

        }

        private void Tela_cad_Load(object sender, EventArgs e)
        {

        }

        private void progressBar1_Click(object sender, EventArgs e)
        {
            if (progressBar1.Value < 100)
            {
                progressBar1.Value += 2;
            }
            else
            {
                timer1.Enabled = false; // ou timerProcesso.Enabled se esse for o nome real

                login frl = new login();
                this.Hide();    // esconde a tela atual
                frl.Show();     // exibe a nova tela
            }
            }
        }
    }
}
