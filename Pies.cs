using System;
using System.Collections.Generic;
using System.Text;

namespace KartkowkaSzymon
{
    public class Pies:Zwierze
    {
        public Osoba wlasciciel;
        public Pies(string imie, int wiek, Osoba wlasciciel) : base(imie, wiek)
        {
            this.wlasciciel = wlasciciel;
        }
        public override string ToString()
        {
            return "Imie: "+this.imie+" | Wiek: "+this.wiek+" | Dane właściciela: "+this.wlasciciel.imie+" "+this.wlasciciel.nazwisko;
        }
    }
}
