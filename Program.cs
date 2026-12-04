using KartkowkaSzymon;

Osoba os1 = new Osoba("Adam", "Strzelecki");
Osoba os2 = new Osoba("Ala", "Borowska");
Pies zw1 = new Pies("Fafik", 4, os1);
Pies zw2 = new Pies("Pufek", 3, os2);
Klub kl = new Klub();
kl.dodajZwierze(zw1);
kl.dodajZwierze(zw2);

Console.WriteLine(kl.zwierzeta[1].wlasciciel.imie);
Console.WriteLine(kl.zwierzeta[0].ToString());
/*
 * klasa Zwierze. Nie można utworzyć obiektu
 * Pola chronione: string imie, int wiek
 * Konstruktor z argumentami
 * 
 * klasa Pies, dziedziczy z Zwierze
 * pole właściciel do osoby(konstruktor)
 * klasa Osoba
 * Osoba pola: imie, nazwisko. Konstruktor
 * 
 * klasa Klub
 * pole: zwierzeta<Pies> lista. Metoda dodajZwierze().
 * 
 * Program: 2 obiekty Osoba. 2 obiekty Pies. obydwa dodane do Klubu.
 */