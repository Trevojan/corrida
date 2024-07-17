using CorridaApp.Admin;

namespace CorridaApp.Views
{
    public partial class uLimpar : UserControl
    {
        public uLimpar()
        {
            InitializeComponent();
        }

        private void bDelOk_Click(object sender, EventArgs e, ViewInicial v)
        {
            ControllerAdmin ctrl = new();
            ctrl.Limpar(v);
            this.Visible = false;
        }
    }
}
