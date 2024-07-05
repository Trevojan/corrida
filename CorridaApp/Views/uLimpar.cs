using CorridaApp.Inicial;

namespace CorridaApp.Views
{
    public partial class uLimpar : UserControl
    {
        public uLimpar()
        {
            InitializeComponent();
        }

        private void bDelOk_Click(object sender, EventArgs e)
        {
            ControllerInicial.
            this.Visible = false;
        }
    }
}
