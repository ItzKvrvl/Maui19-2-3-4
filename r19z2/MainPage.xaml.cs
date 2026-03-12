using System.Threading.Tasks;

namespace r19z2
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();

            var today = DateTime.Today;
            DatePicker.MinimumDate = today;
            DatePicker.MaximumDate = today.AddDays(30);
        }

        private async void OnClicked(object? sender, EventArgs e)
        {
            string data = DatePicker.Date.ToString("dd.MM.yyyy");
            string godz = HourPicker.Time.ToString(@"hh\:mm");

            if (Specs.SelectedIndex > -1) await DisplayAlert("Rezerwacja zatwierdzona", $"Wizyta u: {Specs.SelectedItem}, dnia {data} o godzinie {godz}", "ok");
            else await DisplayAlert("Rezerwacja sie nie powiodla","Dane są niepoprawne lub formularz nie zostal uzupelniony poprawnie","ok");
        }
    }
}

/*
*****************************
nazwa funkcji: OnClicked
opis funkcji: funkcja pobiera wybrana date i godzine i jezeli wybrano specjaliste, wyswietla alert z podsumowaniem
parametry: object? sender, EventArgs e
zwracany typ i opis: brak
autor: Karol Słotwiński
*****************************
*/
