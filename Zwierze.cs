using System;
using System.Collections.Generic;
using System.Text;

namespace KartkowkaSzymon
{
    public abstract class Zwierze
    {
        protected string imie;
        protected int wiek;

        public Zwierze(string imie, int wiek)
        {
            this.imie = imie;
            this.wiek = wiek;
        }
    }
}
