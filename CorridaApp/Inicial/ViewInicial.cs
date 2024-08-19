using CorridaApp.Equipes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CorridaApp
{
    public partial class ViewInicial : Form
    {
        public ViewInicial()
        {
            InitializeComponent();
        }

        private void ViewInicial_Load(object sender, EventArgs e)
        {

            ControllerEquipes ctrl = new();
            ctrl.NewEquipe(this);
            ctrl.NewPiloto(this);
            ctrl.NewCarro(this);
        }

        public void bAddEquipe_Click(object sender, EventArgs e, ViewInicial v)
        {
            Admin.ControllerAdmin adm = new();
            adm.ForwardAddEquipe(this);
            ControllerEquipes ctrl = new();
            ctrl.NewEquipe(this);
        }

        public void bEditEquipe_Click(object sender, EventArgs e, ViewInicial v)
        {
            var x = v.uNovo.listEquipes.SelectedItem;
        }

        public void bDelEquipe_Click(object sender, EventArgs e, ViewInicial v)
        {
            ControllerEquipes ctrl = new();
            ctrl.DelEquipe(this);
        }
    }
}
