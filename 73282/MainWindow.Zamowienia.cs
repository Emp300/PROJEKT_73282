using System.Windows;
using System.Windows.Controls;
using Zoo_Admin.Modele;
using Zoo_Admin.Narzedzia;

namespace Zoo_Admin;

public partial class MainWindow
{
    private void Wczytaj_Zamowienia()
    {
        Dictionary<int, Klient> Klienci_Wedlug_Id = Klienci.ToDictionary(Klient_Z_Listy => Klient_Z_Listy.Id);
        Dictionary<int, Produkt> Produkty_Wedlug_Id = Produkty.ToDictionary(Produkt_Z_Listy => Produkt_Z_Listy.Id);

        Zamowienia.Clear();
        foreach (Zamowienie Wczytane in Repo_Zamowien.Pobierz_Wszystkie(Klienci_Wedlug_Id, Produkty_Wedlug_Id))
            Zamowienia.Add(Wczytane);
    }

    private void Odswiez_Koszyk()
    {
        Tekst_Suma_Koszyka.Text = $"Suma koszyka (brutto): {Koszyk.Sum(Pozycja => Pozycja.Wartosc):N2} zł";
    }

    private void Zmiana_Zaznaczenia_Zamowienia(object sender, SelectionChangedEventArgs e)
    {
        if (Tabela_Zamowien.SelectedItem is not Zamowienie Wybrane)
            return;

        Lista_Statusow.SelectedItem = Wybrane.Status;
    }

    private void Dodaj_Do_Koszyka(object sender, RoutedEventArgs e)
    {
        Wykonaj_Bezpiecznie(() =>
        {
            if (Lista_Produktow_Zamowienia.SelectedItem is not Produkt Wybrany)
                throw new InvalidOperationException("Wybierz produkt.");

            int Ilosc = Parsowanie.Pobierz_Liczbe_Calkowita(Tekst_Ilosc_Zamowienia.Text, "Ilość sztuk");
            if (Ilosc <= 0)
                throw new ArgumentException("Ilość sztuk musi być większa od zera.");

            Pozycja_Zamowienia? Istniejaca = Koszyk.FirstOrDefault(Pozycja => Pozycja.Produkt.Id == Wybrany.Id);
            int Juz_W_Koszyku = Istniejaca?.Ilosc ?? 0;

            if (Juz_W_Koszyku + Ilosc > Wybrany.Ilosc)
                throw new InvalidOperationException(
                    $"Dostępne sztuki produktu „{Wybrany.Nazwa}”: {Wybrany.Ilosc} (w koszyku już: {Juz_W_Koszyku}).");

            if (Istniejaca is null)
            {
                Koszyk.Add(new Pozycja_Zamowienia(Wybrany, Ilosc));
            }
            else
            {
                Istniejaca.Ilosc += Ilosc;
                Tabela_Koszyka.Items.Refresh();
            }

            Odswiez_Koszyk();
        });
    }

    private void Usun_Z_Koszyka(object sender, RoutedEventArgs e)
    {
        Wykonaj_Bezpiecznie(() =>
        {
            if (Tabela_Koszyka.SelectedItem is not Pozycja_Zamowienia Wybrana)
                throw new InvalidOperationException("Zaznacz pozycję w koszyku.");

            Koszyk.Remove(Wybrana);
            Odswiez_Koszyk();
        });
    }

    private void Utworz_Zamowienie(object sender, RoutedEventArgs e)
    {
        Wykonaj_Bezpiecznie(() =>
        {
            if (Lista_Klientow_Zamowienia.SelectedItem is not Klient Klient_Zamowienia)
                throw new InvalidOperationException("Wybierz klienta.");

            if (Koszyk.Count == 0)
                throw new InvalidOperationException("Koszyk jest pusty – dodaj co najmniej jeden produkt.");

            Zamowienie Nowe = new Zamowienie(0, Klient_Zamowienia, DateTime.Now, Status_Zamowienia.Nowe);
            foreach (Pozycja_Zamowienia Pozycja_Z_Koszyka in Koszyk)
                Nowe.Dodaj_Pozycje(new Pozycja_Zamowienia(Pozycja_Z_Koszyka.Produkt, Pozycja_Z_Koszyka.Ilosc, Pozycja_Z_Koszyka.Cena_Jednostkowa));

            Repo_Zamowien.Dodaj(Nowe);

            Koszyk.Clear();
            Odswiez_Koszyk();
            Wczytaj_Produkty();
            Wczytaj_Zamowienia();
            Odswiez_Statystyki();
        });
    }

    private void Zmien_Status_Zamowienia(object sender, RoutedEventArgs e)
    {
        Wykonaj_Bezpiecznie(() =>
        {
            if (Tabela_Zamowien.SelectedItem is not Zamowienie Wybrane)
                throw new InvalidOperationException("Zaznacz zamówienie w tabeli.");

            if (Lista_Statusow.SelectedItem is not Status_Zamowienia Nowy_Status)
                throw new InvalidOperationException("Wybierz nowy status.");

            Repo_Zamowien.Zmien_Status(Wybrane, Nowy_Status);

            Wczytaj_Produkty();
            Wczytaj_Zamowienia();
            Odswiez_Statystyki();
        });
    }

    private void Usun_Zamowienie(object sender, RoutedEventArgs e)
    {
        Wykonaj_Bezpiecznie(() =>
        {
            if (Tabela_Zamowien.SelectedItem is not Zamowienie Wybrane)
                throw new InvalidOperationException("Zaznacz zamówienie w tabeli.");

            string Informacja = Wybrane.Rezerwuje_Towar
                ? " Zarezerwowane produkty wrócą do magazynu."
                : "";

            if (!Potwierdz($"Czy na pewno usunąć zamówienie nr {Wybrane.Id}?{Informacja}"))
                return;

            Repo_Zamowien.Usun(Wybrane);

            Wczytaj_Produkty();
            Wczytaj_Zamowienia();
            Odswiez_Statystyki();
        });
    }
}
