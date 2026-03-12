namespace r19z3
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private void AktualnaCena(object sender, EventArgs e)
        {
            NumbOfOrders.Text = $"Ilosc: {quantityStepper.Value}";

            double Cena = 0;
            double sztuki = quantityStepper.Value;

            if (mala.IsChecked) Cena += 20 * sztuki;
            else if (srednia.IsChecked) Cena += 28 * sztuki;
            else if (duza.IsChecked) Cena += 38 * sztuki;

            if (ZSerem.IsChecked) Cena += 5 * sztuki;

            AktualneZamowienie.Text = $"Aktualna cena zamowienia: {Cena}zl";
        }
    }
}


/*
*****************************
nazwa funkcji: AktualnaCena
opis funkcji: funkcja oblicza aktualny koszt zamowien i wyswietla cene oraz ilosc zamowien w czasie rzeczywistym
parametry: object? sender, EventArgs e
zwracany typ i opis: brak
autor: Karol Słotwiński
*****************************
*/