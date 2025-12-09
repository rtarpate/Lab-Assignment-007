using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;

namespace Lab_Assignment_007
{
    public sealed partial class CreateNewUserPage : Page
    {
        public CreateNewUserPage()
        {
            this.InitializeComponent();
        }

        private async void CreateUser_Click(object sender, RoutedEventArgs e)
        {
            string user = NewUsernameInput.Text.Trim();
            string pass = NewPasswordInput.Password.Trim();
            string confirm = ConfirmPasswordInput.Password.Trim();

            if (pass != confirm)
            {
                MessageText.Text = "Passwords do not match.";
                MessageText.Foreground = new Windows.UI.Xaml.Media.SolidColorBrush(Windows.UI.Colors.Red);
                return;
            }

            bool success = await DatabaseHelper.CreateUserAsync(user, pass);

            if (success)
            {
                MessageText.Text = "User created successfully!";
                MessageText.Foreground = new Windows.UI.Xaml.Media.SolidColorBrush(Windows.UI.Colors.Green);
            }
            else
            {
                MessageText.Text = "Error: Username already exists.";
                MessageText.Foreground = new Windows.UI.Xaml.Media.SolidColorBrush(Windows.UI.Colors.Red);
            }
        }


        private void Back_Click(object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(MainPage));
        }
    }
}
