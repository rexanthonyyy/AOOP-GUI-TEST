using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;

namespace SuppliMed
{
    partial class MainWindow : Window
    {
        int loginAttempts = 0;
        const int maxAttempts = 3;
        bool isLocked = false;
        int lockTime = 60;
        DispatcherTimer? lockTimer;

        string eyeOpenData = "M12 4.5C7.3 4.5 3.3 8.3 2 12c1.3 3.7 5.3 7.5 10 7.5s8.7-3.8 10-7.5c-1.3-3.7-5.3-7.5-10-7.5zM12 17c-2.8 0-5-2.2-5-5s2.2-5 5-5 5 2.2 5 5-2.2 5-5 5z";
        string eyeClosedData = "M12,7c-2.76,0-5,2.24-5,5c0,0.65,0.13,1.26,0.36,1.82l2.92-2.92C10.74,10.13,11.35,10,12,10c2.76,0,5,2.24,5,5 c0,0.65-0.13,1.26-0.36,1.82l2.92-2.92C19.87,13.26,20,12.65,20,12C20,9.24,17.76,7,12,7z M2,4.27l2.28,2.28l0.46,0.46 C3.08,8.3,1.78,10.03,1,12c1.73,4.39,6,7.5,11,7.5c1.55,0,3.03-0.3,4.38-0.84l0.42,0.42L19.73,22L21,20.73L3.27,3L2,4.27z M7.53,9.8l1.55,1.55c-0.05,0.21-0.08,0.43-0.08,0.65c0,1.66,1.34,3,3,3c0.22,0,0.44-0.03,0.65-0.08l1.55,1.55 C12.67,16.67,11.93,16.87,11.14,16.87c-2.76,0-5-2.24-5-5C6.14,11.08,6.34,10.34,6.67,9.67L7.53,9.8z";

        public MainWindow()
        {
            InitializeComponent();
            
            // UI Logic: Placeholders
            txtUsername.TextChanged += (s, e) => lblUsernamePlaceholder.Visibility = string.IsNullOrEmpty(txtUsername.Text) ? Visibility.Visible : Visibility.Collapsed;
            txtPassword.PasswordChanged += (s, e) => lblPasswordPlaceholder.Visibility = string.IsNullOrEmpty(txtPassword.Password) ? Visibility.Visible : Visibility.Collapsed;
            txtPasswordVisible.TextChanged += (s, e) => lblPasswordPlaceholder.Visibility = string.IsNullOrEmpty(txtPasswordVisible.Text) ? Visibility.Visible : Visibility.Collapsed;
        }

        void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            if (isLocked)
            {
                MessageBox.Show($"Too many failed attempts. Try again in {lockTime} seconds.");
                return;
            }

            string username = txtUsername.Text.Trim();
            string password = (txtPassword.Visibility == Visibility.Visible) ? txtPassword.Password : txtPasswordVisible.Text;

            // Call the AuthService
            var user = AuthService.Login(username, password);

            if (user != null)
            {
                string role = user.GetType().Name;
                MessageBox.Show($"Access Granted: {role}");
                
                // Triggers the dashboard transition
                OpenMainForm(role);
            }
            else
            {
                loginAttempts++;
                MessageBox.Show("Invalid username or password.");
                if (loginAttempts >= maxAttempts) StartLockout();
            }
        }

        // --- Transition Method ---
        void OpenMainForm(string role)
        {
            this.Hide(); // Hide the login window

            // Opens the Dashboard window and passes the role
            Dashboard dashboard = new Dashboard(role);
            dashboard.Show();
        }

        // --- UI Helpers ---
        void TogglePassword_Click(object sender, RoutedEventArgs e)
        {
            if (txtPassword.Visibility == Visibility.Visible)
            {
                txtPasswordVisible.Text = txtPassword.Password;
                txtPassword.Visibility = Visibility.Collapsed;
                txtPasswordVisible.Visibility = Visibility.Visible;
                EyeIcon.Data = Geometry.Parse(eyeClosedData);
                txtPasswordVisible.Focus();
            }
            else
            {
                txtPassword.Password = txtPasswordVisible.Text;
                txtPasswordVisible.Visibility = Visibility.Collapsed;
                txtPassword.Visibility = Visibility.Visible;
                EyeIcon.Data = Geometry.Parse(eyeOpenData);
                txtPassword.Focus();
            }
        }

        void StartLockout()
        {
            isLocked = true;
            lockTime = 60;
            btnLogin.Content = $"Locked ({lockTime}s)";
            btnLogin.Opacity = 0.5;

            lockTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
            lockTimer.Tick += (s, e) => {
                lockTime--;
                btnLogin.Content = $"Locked ({lockTime}s)";
                if (lockTime <= 0) {
                    lockTimer?.Stop();
                    isLocked = false;
                    loginAttempts = 0;
                    btnLogin.Content = "Login";
                    btnLogin.Opacity = 1.0;
                }
            };
            lockTimer.Start();
            MessageBox.Show("Too many failed attempts. Locked for 1 minute.");
        }
    }
}