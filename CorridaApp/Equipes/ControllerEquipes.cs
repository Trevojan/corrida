
namespace CorridaApp.Equipes
{
    internal class ControllerEquipes
    {
        public object NewEquipe(ViewInicial v)
        {
            var i = v.uMenu.cbEquipe.Items;
            string[] e = [];
            foreach (var item in i)
            { e.Append(item); }
            return e;
        }
        public object NewPiloto(ViewInicial v)
        {
            var i = v.uMenu.cbPiloto.Items;
            string[] c = [];
            foreach (var item in i)
            { c.Append(item); }
            return c;
        }
        public object NewCarro(ViewInicial v)
        {
            var i = v.uMenu.cbCarro.Items;
            string[] c = [];
            foreach (var item in i)
            { c.Append(item); }
            return c;
        }

        internal void EditEquipe(ViewInicial viewInicial,string s)
        {
            
        }

        internal void DelEquipe(ViewInicial viewInicial)
        {
            
        }
    }
}