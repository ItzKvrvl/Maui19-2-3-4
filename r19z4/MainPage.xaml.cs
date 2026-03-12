namespace r19z4
{
    public partial class MainPage : ContentPage
    {
        decimal koszt = 0;

        public MainPage()
        {
            InitializeComponent();
        }
        private async void Register_Clicked(object sender, EventArgs e)
        {
            if (companies.SelectedIndex > -1 && string.IsNullOrEmpty(PersonalData.Text) == false && string.IsNullOrEmpty(mail.Text) == false) await DisplayAlertAsync(
                "Rejestracja zakonczona pomyslnie",
                $"Dane uczestnika: {PersonalData.Text}\n" +
                $"Adres e-mail: {mail.Text}\n" +
                $"Wybrana data: {DatePicker.Date:dd.MM.yyyy}\n" +
                $"Wybrana firma: {companies.SelectedItem}\n" +
                $"Calkowity koszt: {koszt}zl",
                "ok");
            else await DisplayAlertAsync("Rejestracja zakonczona niepowodzeniem", "Wprowadz poprawne dane", "ok");
        }

        private void AktualnyKoszt(object sender, EventArgs e)
        {
            decimal kosztKursu = 0;

            if (Basic.IsChecked) kosztKursu += 200;
            else if (Mid.IsChecked) kosztKursu += 350;
            else if (Premium.IsChecked) kosztKursu += 500;

            int LiczbaTowarzyszy = (int)Stepp.Value;
            koszt = kosztKursu + LiczbaTowarzyszy * 100;

            Koszt.Text = $"Koszt Rejestracji: {koszt}zl";
            Towarzysze.Text = $"liczba osob towarzyszacych: {LiczbaTowarzyszy} ({LiczbaTowarzyszy*100}zl)";
        }
    }
}

/*
*****************************
nazwa funkcji: Register_Clicked
opis funkcji: funkcja sprawdza poprawnosc danych formularza i wyswietla odpowiednio alert z bledem lub podsumowaniem
parametry: object? sender, EventArgs e
zwracany typ i opis: brak
autor: Karol Słotwiński
*****************************

******************************
nazwa funkcji: AktualnyKoszt
opis funkcji: funkcja na biezaco aktualizuje cene w zaleznosci od wybranej uslugi i ilosci osob
parametry: object? sender, EventArgs e
zwracany typ i opis: brak
autor: Karol Słotwiński
*****************************
*/