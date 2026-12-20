namespace Zoo_Admin.Modele;

public abstract class Produkt : IOpisywalny
{
    private string _Nazwa = "";
    private decimal _Cena;
    private int _Ilosc;

    protected Produkt(int Id_Produktu, string Nazwa_Produktu, decimal Cena_Netto, int Ilosc_Sztuk)
    {
        Id = Id_Produktu;
        Nazwa = Nazwa_Produktu;
        Cena = Cena_Netto;
        Ilosc = Ilosc_Sztuk;
    }

    public int Id { get; set; }

    public string Nazwa
    {
        get => _Nazwa;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Nazwa produktu nie może być pusta.");
            if (value.Trim().Length > 80)
                throw new ArgumentException("Nazwa produktu może mieć maksymalnie 80 znaków.");
            _Nazwa = value.Trim();
        }
    }

    public decimal Cena
    {
        get => _Cena;
        set
        {
            if (value <= 0)
                throw new ArgumentException("Cena netto musi być większa od zera.");
            _Cena = decimal.Round(value, 2);
        }
    }

    public int Ilosc
    {
        get => _Ilosc;
        set
        {
            if (value < 0)
                throw new ArgumentException("Ilość w magazynie nie może być ujemna.");
            _Ilosc = value;
        }
    }

    public abstract string Typ_Produktu { get; }

    public abstract decimal Stawka_Vat { get; }

    public decimal Cena_Brutto => decimal.Round(Cena * (1 + Stawka_Vat), 2);

    public virtual decimal Wartosc_Magazynowa => Cena_Brutto * Ilosc;

    public string Dodatkowe_Informacje => Pobierz_Opis();

    public abstract string Pobierz_Opis();

    public override string ToString() => Nazwa;
}
