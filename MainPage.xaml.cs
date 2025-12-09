using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;

namespace Lab_Assignment_007
{
    public sealed partial class MainPage : Page
    {
        public MainPage()
        {
            this.InitializeComponent();
        }

        private async void Login_Click(object sender, RoutedEventArgs e)
        {
            string user = UsernameInput.Text.Trim();
            string pass = PasswordInput.Password.Trim();

            bool success = await DatabaseHelper.ValidateLoginAsync(user, pass);

            if (success)
            {
                Frame.Navigate(typeof(LoggedInPage), user);
            }
            else
            {
                MessageText.Text = "Invalid username or password.";
            }
        }


        private void GoToCreateUser_Click(object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(CreateNewUserPage));
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            DatabaseHelper.TestConnection();

        }
    }
}
