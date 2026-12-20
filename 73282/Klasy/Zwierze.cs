namespace Zoo_Admin.Modele;

public class Zwierze : Produkt
{
    private string _Rasa = "";
    private int _Wiek_Miesiace;

    public Zwierze(int Id_Produktu, string Nazwa_Produktu, decimal Cena_Netto, int Ilosc_Sztuk,
                   Gatunek_Zwierzecia Gatunek_Zwierzaka, string Rasa_Zwierzaka, int Wiek, bool Szczepione)
        : base(Id_Produktu, Nazwa_Produktu, Cena_Netto, Ilosc_Sztuk)
    {
        Gatunek = Gatunek_Zwierzaka;
        Rasa = Rasa_Zwierzaka;
        Wiek_Miesiace = Wiek;
        Czy_Szczepione = Szczepione;
    }

    public Gatunek_Zwierzecia Gatunek { get; set; }

    public string Rasa
    {
        get => _Rasa;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Rasa nie może być pusta (wpisz np. „mieszaniec”).");
            _Rasa = value.Trim();
        }
    }

    public int Wiek_Miesiace
    {
        get => _Wiek_Miesiace;
        set
        {
            if (value < 0 || value > 300)
                throw new ArgumentException("Wiek zwierzęcia musi mieścić się w przedziale 0–300 miesięcy.");
            _Wiek_Miesiace = value;
        }
    }

    public bool Czy_Szczepione { get; set; }

    public override string Typ_Produktu => Typy_Produktow.Zwierze;

    public override decimal Stawka_Vat => 0.23m;

    public override string Pobierz_Opis()
    {
        string Szczepienia = Czy_Szczepione ? "szczepione" : "niezaszczepione";
        return $"{Gatunek}, rasa: {Rasa}, wiek: {Wiek_Miesiace} mies., {Szczepienia}";
    }
}
