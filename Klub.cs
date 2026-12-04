using System;
using System.Collections.Generic;
using System.Text;

namespace KartkowkaSzymon
{
    public class Klub
    {
        public List<Pies> zwierzeta = new List<Pies>();
        
        public Klub()
        {

        }
        public void dodajZwierze(Pies zwierz)
        {
            this.zwierzeta.Add(zwierz);
        }
    }
}
