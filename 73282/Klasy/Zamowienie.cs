namespace Zoo_Admin.Modele;

public class Zamowienie
{
    private readonly List<Pozycja_Zamowienia> _Pozycje = new List<Pozycja_Zamowienia>();

    public Zamowienie(int Id_Zamowienia, Klient Klient_Zamowienia, DateTime Data, Status_Zamowienia Poczatkowy_Status)
    {
        Id = Id_Zamowienia;
        Klient = Klient_Zamowienia ?? throw new ArgumentNullException(nameof(Klient_Zamowienia));
        Data_Zamowienia = Data;
        Status = Poczatkowy_Status;
    }

    public int Id { get; set; }

    public Klient Klient { get; }

    public DateTime Data_Zamowienia { get; }

    public Status_Zamowienia Status { get; private set; }

    public IReadOnlyList<Pozycja_Zamowienia> Pozycje => _Pozycje;

    public string Klient_Opis => Klient.Pelne_Nazwisko;

    public string Status_Opis => Status.ToString().Replace('_', ' ');

    public decimal Suma => _Pozycje.Sum(Pozycja => Pozycja.Wartosc);

    public string Opis_Pozycji => string.Join(", ", _Pozycje.Select(Pozycja => $"{Pozycja.Nazwa_Produktu} ×{Pozycja.Ilosc}"));

    public bool Rezerwuje_Towar => Status == Status_Zamowienia.Nowe || Status == Status_Zamowienia.W_Realizacji;

    public bool Czy_Zakonczone => Status == Status_Zamowienia.Zrealizowane || Status == Status_Zamowienia.Anulowane;

    public void Dodaj_Pozycje(Pozycja_Zamowienia Nowa_Pozycja)
    {
        Pozycja_Zamowienia? Istniejaca = _Pozycje.FirstOrDefault(Pozycja => Pozycja.Produkt.Id == Nowa_Pozycja.Produkt.Id);
        if (Istniejaca is null)
            _Pozycje.Add(Nowa_Pozycja);
        else
            Istniejaca.Ilosc += Nowa_Pozycja.Ilosc;
    }

    public void Sprawdz_Zmiane_Statusu(Status_Zamowienia Nowy_Status)
    {
        if (Czy_Zakonczone)
            throw new InvalidOperationException("Nie można zmienić statusu zamówienia, które jest już zakończone.");
        if (Nowy_Status == Status)
            throw new InvalidOperationException("Zamówienie ma już ten status.");
    }

    public void Zmien_Status(Status_Zamowienia Nowy_Status)
    {
        Sprawdz_Zmiane_Statusu(Nowy_Status);
        Status = Nowy_Status;
    }
}
