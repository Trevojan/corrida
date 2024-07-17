using CorridaApp.Views;
using System.Security.Policy;

namespace CorridaApp.Admin
{
    internal class ControllerAdmin
    {
        public void Limpar(ViewInicial v)
        {
            v.uNovo1.listEquipes.Items.Clear();
            v.uNovo1.listPilotos.Items.Clear();
            v.uNovo1.listCarros.Items.Clear();
        }
    }
}
