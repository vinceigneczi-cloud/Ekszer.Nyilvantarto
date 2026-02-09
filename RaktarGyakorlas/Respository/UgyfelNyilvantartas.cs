using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RaktarGyakorlas.Respository
{
    public class UgyfelNyilvantartas
    {
        private List<Ugyfel> ugyfelLista;

        public UgyfelNyilvantartas()
        {
            ugyfelLista = new List<Ugyfel>();
            Seeder();
        }

        public void Seeder()
        {
            string utvonal = @"C:\PROGRAMOZÁS\RENDES\RaktarGyakorlas\RaktarGyakorlas\Modell\Ugyfel.txt";

            if (File.Exists(utvonal))
            {
                var sorok = File.ReadAllLines(utvonal);
                foreach (var sor in sorok)
                {
                    ugyfelLista.Add(new Ugyfel(sor));
                }
            }
        }
    }
}
