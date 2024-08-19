using CorridaApp.Views;

namespace CorridaApp.Admin
{
    public class ControllerAdmin
    {
        public void Limpar(ViewInicial v)
        {
            v.uNovo.listEquipes.Items.Clear();
            v.uNovo.listPilotos.Items.Clear();
            v.uNovo.listCarros.Items.Clear();
        }

        public void ForwardAddEquipe(ViewInicial v)
        {
            string s = v.uNovo.txtEquipe.Text;
            string? inlist = "";
            foreach (string item in v.uNovo.listEquipes.Items)
            {
                inlist = (item == s) ? inlist = s : inlist = null;
            }
            if (!string.IsNullOrEmpty(s) && s != inlist)
            {
                v.uNovo.listEquipes.Items.Add(s);
            }
        }

        public void ForwardEditEquipe(ViewInicial v)
        {
            string? s = v.uNovo.listEquipes.SelectedItem?.ToString();
            switch(v.uNovo.bEditEquipe.Text)
            {
                case "Alterar":
                    if (!string.IsNullOrEmpty(s))
                    {
                        v.uNovo.bEditEquipe.Text = "Confirmar";
                        v.uNovo.bDelEquipe.Enabled = false;
                        v.uNovo.bAddEquipe.Enabled = false;
                    }
                break;
                case "Confirmar":
                    v.uNovo.listEquipes.SelectedItem = v.uNovo.listEquipes.Items.Contains(s) ? v.uNovo.txtEquipe.Text : null;
                break;
            }
        }

        public void ForwardDelEquipe(ViewInicial v)
        {
            if(!string.IsNullOrEmpty(v.uNovo.listEquipes.SelectedItem?.ToString()))
            {
                v.uNovo.listEquipes.Items.Remove(v.uNovo.listEquipes.SelectedItem);
            }
        }

        public void ForwardAddCarro(ViewInicial v)
        {
            string s = v.uNovo.txtCarro.Text;
            string? inlist = "";
            foreach (string item in v.uNovo.listCarros.Items)
            {
                inlist = (item == s) ? inlist = s : inlist = null;
            }
            if (!string.IsNullOrEmpty(s) && s != inlist)
            {
                v.uNovo.listCarros.Items.Add(s);
            }
        }

        public void ForwardEditCarro(ViewInicial v)
        {
            string? s = v.uNovo.listCarros.SelectedItem?.ToString();
            switch (v.uNovo.bEditCarro.Text)
            {
                case "Alterar":
                    if (!string.IsNullOrEmpty(s))
                    {
                        v.uNovo.bEditCarro.Text = "Confirmar";
                        v.uNovo.bDelCarro.Enabled = false;
                        v.uNovo.bAddCarro.Enabled = false;
                    }
                    break;
                case "Confirmar":
                    v.uNovo.listCarros.SelectedItem = v.uNovo.listCarros.Items.Contains(s) ? v.uNovo.txtCarro.Text : null;
                    break;
            }
        }

        public void ForwardDelCarro(ViewInicial v)
        {
            if (!string.IsNullOrEmpty(v.uNovo.listCarros.SelectedItem?.ToString()))
            {
                v.uNovo.listCarros.Items.Remove(v.uNovo.listCarros.SelectedItem);
            }
        }

        public void ForwardAddPiloto(ViewInicial v)
        {
            string s = v.uNovo.txtPiloto.Text;
            string? inlist = "";
            foreach (string item in v.uNovo.listPilotos.Items)
            {
                inlist = (item == s) ? inlist = s : inlist = null;
            }
            if (!string.IsNullOrEmpty(s) && s != inlist)
            {
                v.uNovo.listPilotos.Items.Add(s);
            }
        }

        public void ForwardEditPilotos(ViewInicial v)
        {
            string? s = v.uNovo.listPilotos.SelectedItem?.ToString();
            switch (v.uNovo.bEditEquipe.Text)
            {
                case "Alterar":
                    if (!string.IsNullOrEmpty(s))
                    {
                        v.uNovo.bEditPiloto.Text = "Confirmar";
                        v.uNovo.bDelPiloto.Enabled = false;
                        v.uNovo.bAddPiloto.Enabled = false;
                    }
                    break;
                case "Confirmar":
                    v.uNovo.listPilotos.SelectedItem = v.uNovo.listPilotos.Items.Contains(s) ? v.uNovo.txtPiloto.Text : null;
                    break;
            }
        }

        public void ForwardDelPiloto(ViewInicial v)
        {
            if (!string.IsNullOrEmpty(v.uNovo.listPilotos.SelectedItem?.ToString()))
            {
                v.uNovo.listPilotos.Items.Remove(v.uNovo.listPilotos.SelectedItem);
            }
        }


    }
}
