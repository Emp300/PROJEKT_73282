using System.Globalization;

namespace Zoo_Admin.Narzedzia;

public static class Parsowanie
{
    public static decimal Pobierz_Liczbe_Dziesietna(string Tekst, string Nazwa_Pola)
    {
        string Czysty = (Tekst ?? "").Trim().Replace(',', '.');
        if (decimal.TryParse(Czysty, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
                             CultureInfo.InvariantCulture, out decimal Wynik))
            return Wynik;
        throw new FormatException($"Pole „{Nazwa_Pola}” musi zawierać liczbę .");
    }

    public static int Pobierz_Liczbe_Calkowita(string Tekst, string Nazwa_Pola)
    {
        string Czysty = (Tekst ?? "").Trim();
        if (int.TryParse(Czysty, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out int Wynik))
            return Wynik;
        throw new FormatException($"Pole „{Nazwa_Pola}” musi zawierać liczbę całkowitą.");
    }
}
