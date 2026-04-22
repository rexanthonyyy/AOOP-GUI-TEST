using System;
using System.Windows;
using System.Windows.Threading;

namespace SuppliMed
{
    public partial class Dashboard : Window
    {
        string role;

        public Dashboard(string userRole)
        {
            InitializeComponent();
            this.role = userRole;
            
            // Set the greeting
            txtGreeting.Text = $"Hello, {role}";

            // Start the live clock timer
            DispatcherTimer timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += UpdateDateTime;
            timer.Start();

            // Initial call to set time immediately
            UpdateDateTime(this, EventArgs.Empty);
        }

        private void UpdateDateTime(object? sender, EventArgs? e)
        {
            txtLiveTime.Text = DateTime.Now.ToString("HH:mm:ss");
            txtLiveDate.Text = DateTime.Now.ToString("dd MMMM yyyy");
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            // Create a new instance of the login window
            MainWindow login = new MainWindow();
            login.Show();

            // Close this dashboard
            this.Close();
        }
    }
}