namespace Zoo_Admin.Modele;

public class Karma : Produkt
{
    private decimal _Waga_Kg;

    public Karma(int Id_Produktu, string Nazwa_Produktu, decimal Cena_Netto, int Ilosc_Sztuk,
                 decimal Waga, Gatunek_Zwierzecia Gatunek_Docelowy)
        : base(Id_Produktu, Nazwa_Produktu, Cena_Netto, Ilosc_Sztuk)
    {
        Waga_Kg = Waga;
        Dla_Gatunku = Gatunek_Docelowy;
    }

    public decimal Waga_Kg
    {
        get => _Waga_Kg;
        set
        {
            if (value <= 0)
                throw new ArgumentException("Waga opakowania musi być większa od zera.");
            _Waga_Kg = value;
        }
    }

    public Gatunek_Zwierzecia Dla_Gatunku { get; set; }

    public override string Typ_Produktu => Typy_Produktow.Karma;

    public override decimal Stawka_Vat => 0.08m;

    public override string Pobierz_Opis()
    {
        decimal Cena_Za_Kg = decimal.Round(Cena_Brutto / Waga_Kg, 2);
        return $"Dla: {Dla_Gatunku}, {Waga_Kg} kg ({Cena_Za_Kg:N2} zł/kg)";
    }
}
