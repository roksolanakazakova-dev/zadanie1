namespace zadanie1;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private void OnSprawdzCeneClicked(object sender, EventArgs e)
    {
        if (PocztowkaRadio.IsChecked)
        {
            PrzesylkaImage.Source = "pocztowka.png";
            CenaLabel.Text = "Cena: 1 zł";
        }
        else if (ListRadio.IsChecked)
        {
            PrzesylkaImage.Source = "list.png";
            CenaLabel.Text = "Cena: 1,5 zł";
        }
        else if (PaczkaRadio.IsChecked)
        {
            PrzesylkaImage.Source = "paczka.png";
            CenaLabel.Text = "Cena: 10 zł";
        }
    }

    private async void OnZatwierdzClicked(object sender, EventArgs e)
    {
        string kod = (KodEntry.Text ?? string.Empty).Trim();

        if (kod.Length != 5)
        {
            KomunikatLabel.Text = "Nieprawidłowa liczba cyfr w kodzie pocztowym";
            await DisplayAlert("Błąd", KomunikatLabel.Text, "OK");
            return;
        }

        foreach (char c in kod)
        {
            if (!char.IsDigit(c))
            {
                KomunikatLabel.Text = "Kod pocztowy powinien się składać z samych cyfr";
                await DisplayAlert("Błąd", KomunikatLabel.Text, "OK");
                return;
            }
        }

        KomunikatLabel.Text = "Dane przesyłki zostały wprowadzone";
        await DisplayAlert("OK", KomunikatLabel.Text, "OK");
    }
}
