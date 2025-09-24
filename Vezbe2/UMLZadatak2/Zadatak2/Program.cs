using PSI.RVA;

internal class Program
{
    private static void Main(string[] args)
    {
        Prodavnica prodavnica = new Prodavnica("Bulevar Kralja Milana", "MStore");

        Sat rolex = new Sat("Rolex", 1500);
        Sat casio = new Sat("Casio", 2500);
        Naocare naocare = new Naocare("RayBan", 1200);

        prodavnica.DodajProizvod(rolex);
        prodavnica.DodajProizvod(casio);
        prodavnica.DodajProizvod(naocare);

        Klijent klijent = new Klijent("Petar", "Petrović");

        Stavka stavka = new Stavka(2, casio);
        List<Stavka> stavke = new List<Stavka> { stavka };

        Porudzbina porudzbina = new Porudzbina(DateTime.Now, stavke, klijent, prodavnica);
        klijent.DodajPorudzbinu(porudzbina);
        prodavnica.DodajPorudzbinu(porudzbina);

        Console.WriteLine($"Prodavnica: {prodavnica.ime}, Adresa: {prodavnica.adresa}");
        Console.WriteLine($"Klijent: {klijent.ime} {klijent.prezime}");
        Console.WriteLine($"Poručeno: {stavka.kolicina}x {stavka.proizvod.ime} po ceni {stavka.proizvod.cena}");
    }
}