namespace CorridaApp.Equipes
{
    internal class ControllerEquipes
    {
        public object Equipe(ViewInicial v)
        {
            var i = v.umenu1.cbEquipe.Items;
            string[] e = [];
            foreach (var item in i)
            { e.Append(item); }
            return e;
        }
        public object Piloto(ViewInicial v)
        {
            var i = v.umenu1.cbPiloto.Items;
            string[] c = [];
            foreach (var item in i)
            { c.Append(item); }
            return c;
        }
        public object Carro(ViewInicial v)
        {
            var i = v.umenu1.cbCarro.Items;
            string[] c = [];
            foreach (var item in i)
            { c.Append(item); }
            return c;
        }
    }
}