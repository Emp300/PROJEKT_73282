namespace Zoo_Admin.Modele;

public class Klient : Osoba
{
    private string _Email = "";
    private string _Telefon = "";

    public Klient(int Id_Klienta, string Imie_Klienta, string Nazwisko_Klienta, string Email_Klienta, string Telefon_Klienta)
    {
        Id = Id_Klienta;
        Imie = Imie_Klienta;
        Nazwisko = Nazwisko_Klienta;
        Email = Email_Klienta;
        Telefon = Telefon_Klienta;
    }

    public string Email
    {
        get => _Email;
        set
        {
            string Czysty = (value ?? "").Trim();
            int Pozycja_Malpy = Czysty.IndexOf('@');
            bool Poprawny = Pozycja_Malpy > 0
                && Czysty.LastIndexOf('.') > Pozycja_Malpy + 1
                && !Czysty.EndsWith('.')
                && !Czysty.Contains(' ');
            if (!Poprawny)
                throw new ArgumentException("Podaj poprawny adres e-mail.");
            _Email = Czysty;
        }
    }

    public string Telefon
    {
        get => _Telefon;
        set
        {
            string Czysty = (value ?? "").Trim();
            bool Poprawny = Czysty.Count(char.IsDigit) >= 9
                && Czysty.All(Znak => char.IsDigit(Znak) || " +-".Contains(Znak));
            if (!Poprawny)
                throw new ArgumentException("Numer telefonu musi mieć co najmniej 9 cyfr (dozwolone: cyfry, spacje, + i -).");
            _Telefon = Czysty;
        }
    }

    public override string Typ_Osoby => "Klient";
}
