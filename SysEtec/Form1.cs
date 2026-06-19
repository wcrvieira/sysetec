using System.Diagnostics;

namespace SysEtec
{
    public partial class FrmPrincipal : Form
    {
        public FrmPrincipal()
        {
            InitializeComponent();
        }

        private void sairToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void blocoDeNotasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Process.Start("notepad.exe");
        }

        private void calculadoraToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Process.Start("calc.exe");
        }

        private void catálogoDeProdutosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string navegador = "\"C:\\Program Files\\Mozilla Firefox\\firefox.exe\"";
            string url = "https://www.youtube.com/@etecdanstaquaritinga8806";
            Process.Start(navegador, url);
        }

        private void cotaçãoDeMoedaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string caminho = "\"C:\\Program Files (x86)\\Microsoft\\Edge\\Application\\msedge.exe\"";
            string site = "https://www.infomoney.com.br/ferramentas/cambio/";
            Process.Start(caminho, site);
        }

        private void DataHora_Tick(object sender, EventArgs e)
        {
            DateTime DataHora = DateTime.Now;

            SLDataHora.Text = DataHora.ToString();
        }

        private void FrmPrincipal_Load(object sender, EventArgs e)
        {
            string usuario = Environment.UserName;
            SLUsuario.Text = "Usuário logado: " + usuario.ToString();

            string computador = Environment.MachineName;
            SLComputador.Text = "Computador: "+ computador.ToString();
        }
    }
}
