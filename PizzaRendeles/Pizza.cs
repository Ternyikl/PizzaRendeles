using System;
using System.Collections.Generic;
using System.Text;

namespace PizzaRendeles
{
    class Pizza
    {
        private string nev;
        private string teszta;
        private string meret;
        private string feltet;
        private string szalitas;

        public Pizza(string nev, string teszta, string meret, string feltet, string szalitas)
        {
            this.nev = nev;
            this.teszta = teszta;
            this.meret = meret;
            this.feltet = feltet;
            this.szalitas = szalitas;
        }

        public string Nev { get => nev; set => nev = value; }
        public string Teszta { get => teszta; set => teszta = value; }
        public string Meret { get => meret; set => meret = value; }
        public string Feltet { get => feltet; set => feltet = value; }
        public string Szalitas { get => szalitas; set => szalitas = value; }
    }
}
