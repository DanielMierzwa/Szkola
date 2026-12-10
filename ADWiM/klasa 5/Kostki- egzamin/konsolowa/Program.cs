namespace konsolowa;
public class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Podaj tekst do usunięcia powtórzeń i policzenia samogłosek:");
        string tekst = Console.ReadLine();
        string nowyTekst = ObslugaStringow.UsunPowtorzenia(tekst);
        Console.WriteLine("Tekst po usunięciu powtórzeń:\n"+nowyTekst);
        Console.WriteLine("Liczba samogłosek po usunięciu powtórzeń:\n"+ObslugaStringow.PoliczSamogloski(nowyTekst).ToString());
    }
}