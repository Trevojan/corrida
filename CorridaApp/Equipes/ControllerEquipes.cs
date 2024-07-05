namespace CorridaApp.Equipes
{
    internal class ControllerEquipes
    {


        public void Equipe()
        {
            var i = new ViewInicial().umenu1.cbEquipe.Items;
            string[] Nome = [];
            foreach (var item in i)
            { Nome.Append(item); }
        }

        public void Piloto()
        {
            var i = new ViewInicial().umenu1.cbPiloto.Items;
            string[] Nome = [];
            foreach (var item in i)
            { Nome.Append(item); }
        }

        public void Carro()
        {
            string[] Nome = [];
        }
    }
}