using System;
using System.Data.Entity;
using System.Linq;
using System.Windows;

namespace WpfApp1
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string email = EmailTextBox.Text.Trim();
            string password = PasswordBox.Password;

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                ErrorTextBlock.Text = "Введите email и пароль!";
                return;
            }

            try
            {
                using (var context = new AppDbContext())
                {
                    var worker = context.Workers.FirstOrDefault(w => w.Email == email);

                    if (worker != null && PasswordHasher.VerifyPassword(password, worker.PasswordHash))
                    {
                        MessageBox.Show($"Добро пожаловать, {worker.FullName}!",
                                       "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                        var mainWindow = new MainWindow(worker);
                        mainWindow.Show();
                        this.Hide();
                    }
                    else
                    {
                        ErrorTextBlock.Text = "Неверный email или пароль!";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                               MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            var registerWindow = new RegisterWindow();
            registerWindow.Show();
            this.Hide();
        }

        private void ForgotPasswordButton_Click(object sender, RoutedEventArgs e)
        {
            var forgotPasswordWindow = new ForgotPasswordWindow();
            forgotPasswordWindow.ShowDialog();
        }
    }
}