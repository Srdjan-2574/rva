using solid.principi;

internal class Program
{
    private static void Main(string[] args)
    {
        Radnik r = new Radnik("Mika", "Mikic", "0305010000000", 23);
        Stipendista s = new Stipendista("Luka", "Lukic", "1002020000000");
        List<IOsnovneInfo> list = new List<IOsnovneInfo>() { r, s};

        List<IGenerator> generatori = new List<IGenerator>();
        GeneratorTxt g = new GeneratorTxt("radnici.txt");
        GeneratorXml g1 = new GeneratorXml("radnici.xml");

        RadnikMenadzer rm = new RadnikMenadzer(list, g);
        rm.Ispisi();
        rm.UpisiSve();
        rm.Ispisi();
        r.Otkljucaj();
        s.Otvori();
        r.Zatvori();
        r.Zakljucaj();

    }
}