using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;

namespace Lab_Assignment_007
{
    public sealed partial class LoggedInPage : Page
    {
        public LoggedInPage()
        {
            this.InitializeComponent();
        }

        protected override void OnNavigatedTo(Windows.UI.Xaml.Navigation.NavigationEventArgs e)
        {
            string username = e.Parameter as string;
            WelcomeText.Text = $"Welcome, {username}! You are now logged in.";
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(MainPage));
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Exit();
        }
    }
}
