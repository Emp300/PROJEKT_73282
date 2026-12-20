namespace Zoo_Admin.Modele;

public abstract class Osoba
{
    private string _Imie = "";
    private string _Nazwisko = "";

    public int Id { get; set; }

    public string Imie
    {
        get => _Imie;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Imię nie może być puste.");
            _Imie = value.Trim();
        }
    }

    public string Nazwisko
    {
        get => _Nazwisko;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Nazwisko nie może być puste.");
            _Nazwisko = value.Trim();
        }
    }

    public string Pelne_Nazwisko => $"{Imie} {Nazwisko}";

    public abstract string Typ_Osoby { get; }

    public override string ToString() => Pelne_Nazwisko;
}
