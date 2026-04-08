using System;
using System.Linq;
using System.Windows;

namespace WpfApp1
{
    public partial class PasswordConfirmDialog : Window
    {
        private readonly string _email;
        public bool IsConfirmed { get; private set; } = false;

        public PasswordConfirmDialog(string email)
        {
            InitializeComponent();
            _email = email;
        }

        private void ConfirmButton_Click(object sender, RoutedEventArgs e)
        {
            string password = PasswordBox.Password;

            if (string.IsNullOrWhiteSpace(password))
            {
                ErrorTextBlock.Text = "Введите пароль!";
                return;
            }

            try
            {
                using (var context = new AppDbContext())
                {
                    var worker = context.Workers.FirstOrDefault(w => w.Email == _email);

                    if (worker != null && PasswordHasher.VerifyPassword(password, worker.PasswordHash))
                    {
                        IsConfirmed = true;
                        this.Close();
                    }
                    else
                    {
                        ErrorTextBlock.Text = "Неверный пароль!";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                               MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            IsConfirmed = false;
            this.Close();
        }
    }
}