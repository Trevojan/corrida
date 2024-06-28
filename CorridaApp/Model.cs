namespace CorridaApp
{
    public class Model
    {
        public static void PitStop()
        {
            Controller p = new();

            object[] ultra = (object[])p.P_ultra();
            object[] super = (object[])p.P_super();
            object[] macio = (object[])p.P_macio();
            object[] medio = (object[])p.P_medio();
             object[] duro =  (object[])p.P_duro();
            object[] chuva = (object[])p.P_chuva();

           string volTempo = (string)ultra[0];
                double kmL = (double)ultra[1];
           int volAcrs1Ini = (int)ultra[2];
           int volAcrs1Fim = (int)ultra[3];
          string volAcrs1T = (string)ultra[4];
           int volAcrs2Ini = (int)ultra[5];
           int volAcrs2Fim = (int)ultra[6];
          string volAcrs2T = (string)ultra[7];
                int limite = (int)ultra[8];
            Carro ultraCar = new(volTempo, kmL, volAcrs1Ini, volAcrs1Fim, volAcrs1T, volAcrs2Ini, volAcrs2Fim, volAcrs2T, limite);

                  volTempo = (string)super[0];
                       kmL = (double)super[1];
               volAcrs1Ini = (int)super[2];
               volAcrs1Fim = (int)super[3];
                 volAcrs1T = (string)super[4];
               volAcrs2Ini = (int)super[5];
               volAcrs2Fim = (int)super[6];
                 volAcrs2T = (string)super[7];
                    limite = (int)super[8];
            Carro superCar = new(volTempo, kmL, volAcrs1Ini, volAcrs1Fim, volAcrs1T, volAcrs2Ini, volAcrs2Fim, volAcrs2T, limite);

                  volTempo = (string)macio[0];
                       kmL = (double)macio[1];
               volAcrs1Ini = (int)macio[2];
               volAcrs1Fim = (int)macio[3];
                 volAcrs1T = (string)macio[4];
               volAcrs2Ini = (int)macio[5];
               volAcrs2Fim = (int)macio[6];
                 volAcrs2T = (string)macio[7];
                    limite = (int)macio[8];
            Carro macioCar = new(volTempo, kmL, volAcrs1Ini, volAcrs1Fim, volAcrs1T, volAcrs2Ini, volAcrs2Fim, volAcrs2T, limite);

                  volTempo = (string)medio[0];
                       kmL = (double)medio[1];
               volAcrs1Ini = (int)medio[2];
               volAcrs1Fim = (int)medio[3];
                 volAcrs1T = (string)medio[4];
               volAcrs2Ini = (int)medio[5];
               volAcrs2Fim = (int)medio[6];
                 volAcrs2T = (string)medio[7];
                    limite = (int)medio[8];
            Carro medioCar = new(volTempo, kmL, volAcrs1Ini, volAcrs1Fim, volAcrs1T, volAcrs2Ini, volAcrs2Fim, volAcrs2T, limite);

                  volTempo = (string)duro[0];
                       kmL = (double)duro[1];
               volAcrs1Ini = (int)duro[2];
               volAcrs1Fim = (int)duro[3];
                 volAcrs1T = (string)duro[4];
               volAcrs2Ini = (int)duro[5];
               volAcrs2Fim = (int)duro[6];
                 volAcrs2T = (string)duro[7];
                    limite = (int)duro[8];
             Carro duroCar = new(volTempo, kmL, volAcrs1Ini, volAcrs1Fim, volAcrs1T, volAcrs2Ini, volAcrs2Fim, volAcrs2T, limite);
         
                  volTempo = (string)chuva[0];
                       kmL = (double)chuva[1];
               volAcrs1Ini = (int)chuva[2];
               volAcrs1Fim = (int)chuva[3];
                 volAcrs1T = (string)chuva[4];
               volAcrs2Ini = (int)chuva[5];
               volAcrs2Fim = (int)chuva[6];
                 volAcrs2T = (string)chuva[7];
                    limite = (int)chuva[8];
            Carro chuvaCar = new(volTempo, kmL, volAcrs1Ini, volAcrs1Fim, volAcrs1T, volAcrs2Ini, volAcrs2Fim, volAcrs2T, limite);
        }

        public static string Gas(double l)
        {
            if (l < 19.99) { return "00:00:00.3"; }
            if (l < 39.99) { return "00:00:00.2"; }
            if (l < 59.99) { return "00:00:00.1"; }
            return "00:00:00";
        }

        public void Volta()
        {

        }

        public class Carro(string v, double g, double d1i, double d1f, string d1t, double d2i, double d2f, string d2t, int lim)
        {
            public string Voltabase { get; set; } = v;
            public double Gasolina { get; set; } = g;
            public double Desgaste1Ini { get; set; } = d1i;
            public double Desgaste1Fim { get; set; } = d1f;
            public string Desgaste1T { get; set; } = d1t;
            public double Desgaste2Ini { get; set; } = d2i;
            public double Desgaste2Fim { get; set; } = d2f;
            public string Desgaste2T { get; set; } = d2t;
            public int L { get; set; } = lim;
        }
    }
}