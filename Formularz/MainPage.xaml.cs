using System.Text.RegularExpressions;
namespace Formularz
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnSendClicked(object sender, EventArgs e)
        {
            if (!ValidateForm())
                return;
            await DisplayAlertAsync("Sukces", "Formularz został wysłany!", "OK");
        }
        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(nameEntry.Text))
            {
                DisplayAlertAsync("Błąd", "Pole imię jest wymagane.", "OK");
                return false;
            }
            if (string.IsNullOrWhiteSpace(emailEntry.Text) || !Regex.IsMatch(emailEntry.Text, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                DisplayAlertAsync("Błąd", "Podaj poprawny adres email.", "OK");
                return false;
            }
            if (string.IsNullOrWhiteSpace(messageEditor.Text))
            {
                DisplayAlertAsync("Błąd", "Pole wiadomość jest wymagane.", "OK");
                return false;
            }
            return true;
        }
        private async void ShowError(string message)
        {
            await DisplayAlertAsync("Błąd", message, "OK");
        }
        private bool IsValidEmail(string email)
        {
            return Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }
    }
}
