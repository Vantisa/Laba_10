using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;

namespace WpfApp1
{
    public partial class RegisterWindow : Window
    {
        public RegisterWindow()
        {
            InitializeComponent();
            BirthDatePicker.SelectedDate = DateTime.Now.AddYears(-25);
            HireDatePicker.SelectedDate = DateTime.Now;
        }

        private void RegisterBtn_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateInputs()) return;

            try
            {
                using (var context = new AppDbContext())
                {
                    if (context.Workers.Any(w => w.Email == EmailTextBox.Text.Trim()))
                    {
                        ErrorTextBlock.Text = "Пользователь с таким email уже существует!";
                        return;
                    }

                    var worker = new Worker
                    {
                        FirstName = FirstNameTextBox.Text.Trim(),
                        LastName = LastNameTextBox.Text.Trim(),
                        BirthDate = BirthDatePicker.SelectedDate ?? DateTime.Now.AddYears(-25),
                        Email = EmailTextBox.Text.Trim(),
                        PasswordHash = PasswordHasher.HashPassword(PasswordBox.Password),
                        PhoneNumber = PhoneTextBox.Text.Trim(),
                        Position = PositionTextBox.Text.Trim(),
                        Department = DepartmentTextBox.Text.Trim(),
                        Salary = decimal.Parse(SalaryTextBox.Text.Trim()),
                        HireDate = HireDatePicker.SelectedDate ?? DateTime.Now
                    };

                    context.Workers.Add(worker);
                    context.SaveChanges();

                    MessageBox.Show("Регистрация успешно завершена!", "Успех",
                                   MessageBoxButton.OK, MessageBoxImage.Information);

                    var loginWindow = new LoginWindow();
                    loginWindow.Show();
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                               MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(FirstNameTextBox.Text))
            { ErrorTextBlock.Text = "Введите имя!"; return false; }

            if (string.IsNullOrWhiteSpace(LastNameTextBox.Text))
            { ErrorTextBlock.Text = "Введите фамилию!"; return false; }

            string email = EmailTextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(email) || !Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            { ErrorTextBlock.Text = "Введите корректный email!"; return false; }

            string password = PasswordBox.Password;
            if (string.IsNullOrWhiteSpace(password) || password.Length < 6)
            { ErrorTextBlock.Text = "Пароль должен быть минимум 6 символов!"; return false; }

            if (password != ConfirmPasswordBox.Password)
            { ErrorTextBlock.Text = "Пароли не совпадают!"; return false; }

            if (string.IsNullOrWhiteSpace(PhoneTextBox.Text))
            { ErrorTextBlock.Text = "Введите номер телефона!"; return false; }

            if (string.IsNullOrWhiteSpace(PositionTextBox.Text))
            { ErrorTextBlock.Text = "Введите должность!"; return false; }

            if (string.IsNullOrWhiteSpace(DepartmentTextBox.Text))
            { ErrorTextBlock.Text = "Введите отдел!"; return false; }

            if (!decimal.TryParse(SalaryTextBox.Text.Trim(), out _))
            { ErrorTextBlock.Text = "Введите корректную зарплату!"; return false; }

            ErrorTextBlock.Text = "";
            return true;
        }

        private void CancelBtn_Click(object sender, RoutedEventArgs e)
        {
            var loginWindow = new LoginWindow();
            loginWindow.Show();
            this.Close();
        }
    }
}