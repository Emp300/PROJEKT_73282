namespace Zoo_Admin.Modele;

public class Pozycja_Zamowienia
{
    private int _Ilosc;

    public Pozycja_Zamowienia(Produkt Produkt_Pozycji, int Ilosc_Sztuk)
        : this(Produkt_Pozycji, Ilosc_Sztuk, Produkt_Pozycji.Cena_Brutto)
    {
    }

    public Pozycja_Zamowienia(Produkt Produkt_Pozycji, int Ilosc_Sztuk, decimal Cena_Jednostkowa_Brutto)
    {
        Produkt = Produkt_Pozycji ?? throw new ArgumentNullException(nameof(Produkt_Pozycji));
        Ilosc = Ilosc_Sztuk;
        Cena_Jednostkowa = Cena_Jednostkowa_Brutto;
    }

    public Produkt Produkt { get; }

    public int Ilosc
    {
        get => _Ilosc;
        set
        {
            if (value <= 0)
                throw new ArgumentException("Ilość w pozycji zamówienia musi być większa od zera.");
            _Ilosc = value;
        }
    }

    public decimal Cena_Jednostkowa { get; }

    public string Nazwa_Produktu => Produkt.Nazwa;

    public decimal Wartosc => Cena_Jednostkowa * Ilosc;
}
