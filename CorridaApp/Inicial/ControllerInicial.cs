namespace CorridaApp.Inicial
{
    internal class ControllerInicial
    {
        public object P_ultra()
        {
            string volTempo = "00:01:57.0";
            double kmL = 3.8;

            int volAcrs1Ini = 3;
            int volAcrs1Fim = 6;
            string volAcrs1T = "00:00:00.2";

            int volAcrs2Ini = 7;
            int volAcrs2Fim = 11;
            string volAcrs2T = "00:00:00.5";
            int limite = 11;

            int res = 4;

            return new object[] { volTempo, kmL, volAcrs1Ini, volAcrs1Fim, volAcrs1T, volAcrs2Ini, volAcrs2Fim, volAcrs2T, limite, res };
        }

        public object P_super()
        {
            string volTempo = "00:01:59.0";
            double kmL = 4.3;

            int volAcrs1Ini = 3;
            int volAcrs1Fim = 10;
            string volAcrs1T = "00:00:00.4";

            int volAcrs2Ini = 11;
            int volAcrs2Fim = 19;
            string volAcrs2T = "00:00:00.8";
            int limite = 19;

            int res = 4;

            return new object[] { volTempo, kmL, volAcrs1Ini, volAcrs1Fim, volAcrs1T, volAcrs2Ini, volAcrs2Fim, volAcrs2T, limite, res };
        }

        public object P_macio()
        {
            string volTempo = "00:02:03.0";
            double kmL = 4.7;

            int volAcrs1Ini = 3;
            int volAcrs1Fim = 15;
            string volAcrs1T = "00:00:00.7";

            int volAcrs2Ini = 16;
            int volAcrs2Fim = 27;
            string volAcrs2T = "00:00:01.0";
            int limite = 27;

            int res = 4;

            return new object[] { volTempo, kmL, volAcrs1Ini, volAcrs1Fim, volAcrs1T, volAcrs2Ini, volAcrs2Fim, volAcrs2T, limite, res };
        }

        public object P_medio()
        {
            string volTempo = "00:02:05.0";
            double kmL = 5.1;

            int volAcrs1Ini = 3;
            int volAcrs1Fim = 19;
            string volAcrs1T = "00:00:00.9";

            int volAcrs2Ini = 26;
            int volAcrs2Fim = 42;
            string volAcrs2T = "00:00:01.2";
            int limite = 34;

            int res = 4;

            return new object[] { volTempo, kmL, volAcrs1Ini, volAcrs1Fim, volAcrs1T, volAcrs2Ini, volAcrs2Fim, volAcrs2T, limite, res };
        }

        public object P_duro()
        {
            string volTempo = "00:02:09.0";
            double kmL = 5.5;

            int volAcrs1Ini = 3;
            int volAcrs1Fim = 25;
            string volAcrs1T = "00:00:01.1";

            int volAcrs2Ini = 26;
            int volAcrs2Fim = 42;
            string volAcrs2T = "00:00:01.5";
            int limite = 42;

            int res = 4;

            return new object[] { volTempo, kmL, volAcrs1Ini, volAcrs1Fim, volAcrs1T, volAcrs2Ini, volAcrs2Fim, volAcrs2T, limite, res };
        }

        public object P_chuva()
        {
            string volTempo = "00:02:17.0";
            double kmL = 3.7;

            int volAcrs1Ini = 3;
            int volAcrs1Fim = 35;
            string volAcrs1T = "00:00:01.5";

            int volAcrs2Ini = 36;
            int volAcrs2Fim = 70;
            string volAcrs2T = "00:00:02.2";
            int limite = 70;

            int res = 4;

            return new object[] { volTempo, kmL, volAcrs1Ini, volAcrs1Fim, volAcrs1T, volAcrs2Ini, volAcrs2Fim, volAcrs2T, limite, res };
        }
    }
}