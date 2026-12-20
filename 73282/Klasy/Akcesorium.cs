namespace Zoo_Admin.Modele;

public class Akcesorium : Produkt
{
    private string _Material = "";
    private string _Rozmiar = "";

    public Akcesorium(int Id_Produktu, string Nazwa_Produktu, decimal Cena_Netto, int Ilosc_Sztuk,
                      string Material_Wykonania, string Rozmiar_Akcesorium)
        : base(Id_Produktu, Nazwa_Produktu, Cena_Netto, Ilosc_Sztuk)
    {
        Material = Material_Wykonania;
        Rozmiar = Rozmiar_Akcesorium;
    }

    public string Material
    {
        get => _Material;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Materiał nie może być pusty.");
            _Material = value.Trim();
        }
    }

    public string Rozmiar
    {
        get => _Rozmiar;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Rozmiar nie może być pusty.");
            _Rozmiar = value.Trim();
        }
    }

    public override string Typ_Produktu => Typy_Produktow.Akcesorium;

    public override decimal Stawka_Vat => 0.23m;

    public override string Pobierz_Opis() => $"Materiał: {Material}, rozmiar: {Rozmiar}";
}
