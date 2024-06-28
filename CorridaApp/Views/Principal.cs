using CorridaApp.Views;

namespace CorridaApp
{
    public partial class Principal : Form
    {
        public Principal()
        {
            InitializeComponent();
        }

        private void bAddInfo_Click(object sender, EventArgs e)
        {
            
        }

        private void bAcao_Click(object sender, EventArgs e)
        {
            _ = new Principal
            { Visible = false };
            var F = new Acao();
                F .ShowDialog();
        }
    }
}