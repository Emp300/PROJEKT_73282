using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Data;
using Microsoft.Data.Sqlite;
using Zoo_Admin.Dane;
using Zoo_Admin.Modele;

namespace Zoo_Admin;

public partial class MainWindow : Window
{
    private readonly Repozytorium_Produktow Repo_Produktow = new Repozytorium_Produktow();
    private readonly Repozytorium_Klientow Repo_Klientow = new Repozytorium_Klientow();
    private readonly Repozytorium_Zamowien Repo_Zamowien = new Repozytorium_Zamowien();

    private readonly ObservableCollection<Produkt> Produkty = new ObservableCollection<Produkt>();
    private readonly ObservableCollection<Klient> Klienci = new ObservableCollection<Klient>();
    private readonly ObservableCollection<Zamowienie> Zamowienia = new ObservableCollection<Zamowienie>();
    private readonly ObservableCollection<Pozycja_Zamowienia> Koszyk = new ObservableCollection<Pozycja_Zamowienia>();

    private ICollectionView? Widok_Produktow;

    public MainWindow()
    {
        InitializeComponent();

        Tabela_Produktow.ItemsSource = Produkty;
        Tabela_Klientow.ItemsSource = Klienci;
        Tabela_Zamowien.ItemsSource = Zamowienia;
        Tabela_Koszyka.ItemsSource = Koszyk;

        Widok_Produktow = CollectionViewSource.GetDefaultView(Produkty);
        Widok_Produktow.Filter = Filtruj_Produkt;

        Lista_Typow_Produktow.ItemsSource = Typy_Produktow.Wszystkie;
        Lista_Gatunkow_Karmy.ItemsSource = Enum.GetValues<Gatunek_Zwierzecia>();
        Lista_Gatunkow_Zwierzat.ItemsSource = Enum.GetValues<Gatunek_Zwierzecia>();
        Lista_Statusow.ItemsSource = Enum.GetValues<Status_Zamowienia>();
        Lista_Klientow_Zamowienia.ItemsSource = Klienci;
        Lista_Produktow_Zamowienia.ItemsSource = Produkty;

        Lista_Typow_Produktow.SelectedIndex = 0;
        Lista_Gatunkow_Karmy.SelectedIndex = 0;
        Lista_Gatunkow_Zwierzat.SelectedIndex = 0;
        Lista_Statusow.SelectedIndex = 0;

        Odswiez_Koszyk();

        Wykonaj_Bezpiecznie(() =>
        {
            Baza_Danych.Inicjalizuj();
            Wczytaj_Klientow();
            Wczytaj_Produkty();
            Wczytaj_Zamowienia();
            Odswiez_Statystyki();
        });
    }

    private void Wykonaj_Bezpiecznie(Action Akcja)
    {
        try
        {
            Akcja();
        }
        catch (Exception Wyjatek) when (Wyjatek is ArgumentException || Wyjatek is FormatException || Wyjatek is InvalidOperationException)
        {
            MessageBox.Show(Wyjatek.Message, "Niepoprawne dane", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        catch (SqliteException Wyjatek)
        {
            string Tresc = Wyjatek.SqliteErrorCode == 19
                ? "Nie można wykonać operacji – rekord jest powiązany z innymi danymi (np. z zamówieniami)."
                : $"Błąd bazy danych: {Wyjatek.Message}";
            MessageBox.Show(Tresc, "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private bool Potwierdz(string Pytanie)
    {
        return MessageBox.Show(Pytanie, "Potwierdzenie", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
    }

    private void Odswiez_Statystyki()
    {
        decimal Wartosc_Magazynu = Produkty.Sum(Produkt_W_Magazynie => Produkt_W_Magazynie.Wartosc_Magazynowa);
        int Aktywne_Zamowienia = Zamowienia.Count(Zamowienie_Aktywne => Zamowienie_Aktywne.Rezerwuje_Towar);

        Tekst_Statystyki.Text =
            $"Produkty: {Produkty.Count}   |   Wartość magazynu (brutto): {Wartosc_Magazynu:N2} zł   |   " +
            $"Klienci: {Klienci.Count}   |   Aktywne zamówienia: {Aktywne_Zamowienia}";
    }
}
