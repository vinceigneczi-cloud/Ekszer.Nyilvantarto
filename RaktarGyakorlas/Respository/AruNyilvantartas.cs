using System;
using System.Collections.Generic;
using System.IO;

namespace RaktarGyakorlas.Respository
{
    public class AruNyilvantartas
    {
        private List<Aru> aruLista; 

        public AruNyilvantartas()
        {
            aruLista = new List<Aru>();
            Seeder();
        }

        public void Seeder()
        {
            string utvonal = @"C:\PROGRAMOZÁS\RENDES\RaktarGyakorlas\RaktarGyakorlas\Modell\ekszerek.txt";

            if (File.Exists(utvonal))
            {
                var sorok = File.ReadAllLines(utvonal);
                foreach (var sor in sorok)
                {
                    aruLista.Add(new Aru(sor));
                }
            }
        }

        public List<Aru> OsszesAruLekerdez()
        {
            return aruLista;
        }
    }
}