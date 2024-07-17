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
            ctrl.Equipe(this);
            ctrl.Piloto(this);
            ctrl.Carro(this);
        }
    }
}
