using System;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Windows;

namespace WpfApp1
{
    public partial class ForgotPasswordWindow : Window
    {
        private string _verificationCode;
        private string _userEmail;
        private int _currentStep = 1;

        public ForgotPasswordWindow()
        {
            InitializeComponent();
        }

        private void SendCodeButton_Click(object sender, RoutedEventArgs e)
        {
            string email = EmailTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(email))
            {
                StatusTextBlock.Text = "Введите email!";
                return;
            }

            try
            {
                using (var context = new AppDbContext())
                {
                    var worker = context.Workers.FirstOrDefault(w => w.Email == email);

                    if (worker == null)
                    {
                        StatusTextBlock.Text = "Пользователь с таким email не найден!";
                        return;
                    }

                    _userEmail = email;
                    _verificationCode = GenerateCode();

                    if (SendEmail(email, _verificationCode))
                    {
                        StatusTextBlock.Text = "Код отправлен на ваш email!";
                        StatusTextBlock.Foreground = System.Windows.Media.Brushes.Green;

                        Step1Panel.Visibility = Visibility.Collapsed;
                        Step2Panel.Visibility = Visibility.Visible;
                        BackButton.Visibility = Visibility.Visible;
                        _currentStep = 2;
                    }
                    else
                    {
                        StatusTextBlock.Text = "Ошибка отправки письма! Проверьте настройки почты.";
                        StatusTextBlock.Foreground = System.Windows.Media.Brushes.Red;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                               MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ResetPasswordButton_Click(object sender, RoutedEventArgs e)
        {
            string code = CodeTextBox.Text.Trim();
            string newPassword = NewPasswordBox.Password;
            string confirmPassword = ConfirmPasswordBox.Password;

            if (code != _verificationCode)
            {
                StatusTextBlock.Text = "Неверный код подтверждения!";
                StatusTextBlock.Foreground = System.Windows.Media.Brushes.Red;
                return;
            }

            if (string.IsNullOrWhiteSpace(newPassword) || newPassword.Length < 6)
            {
                StatusTextBlock.Text = "Пароль должен быть минимум 6 символов!";
                StatusTextBlock.Foreground = System.Windows.Media.Brushes.Red;
                return;
            }

            if (newPassword != confirmPassword)
            {
                StatusTextBlock.Text = "Пароли не совпадают!";
                StatusTextBlock.Foreground = System.Windows.Media.Brushes.Red;
                return;
            }

            try
            {
                using (var context = new AppDbContext())
                {
                    var worker = context.Workers.FirstOrDefault(w => w.Email == _userEmail);

                    if (worker != null)
                    {
                        worker.PasswordHash = PasswordHasher.HashPassword(newPassword);
                        context.SaveChanges();

                        MessageBox.Show("Пароль успешно изменен!", "Успех",
                                       MessageBoxButton.OK, MessageBoxImage.Information);

                        var loginWindow = new LoginWindow();
                        loginWindow.Show();
                        this.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                               MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            Step1Panel.Visibility = Visibility.Visible;
            Step2Panel.Visibility = Visibility.Collapsed;
            BackButton.Visibility = Visibility.Collapsed;
            StatusTextBlock.Text = "";
            _currentStep = 1;
        }

        private string GenerateCode()
        {
            Random random = new Random();
            return random.Next(100000, 999999).ToString();
        }

        private bool SendEmail(string toEmail, string code)
        {
            try
            {
                string smtpServer = ConfigurationManager.AppSettings["SmtpServer"];
                int smtpPort = int.Parse(ConfigurationManager.AppSettings["SmtpPort"]);
                string senderEmail = ConfigurationManager.AppSettings["SmtpEmail"];
                string senderPassword = ConfigurationManager.AppSettings["SmtpPassword"];
                string senderName = "Управление персоналом";

                if (string.IsNullOrEmpty(senderEmail) || string.IsNullOrEmpty(senderPassword))
                {
                    System.Diagnostics.Debug.WriteLine("Не указаны настройки почты в App.config");
                    return false;
                }

                using (var client = new SmtpClient(smtpServer, smtpPort))
                {
                    client.EnableSsl = true;
                    client.Credentials = new NetworkCredential(senderEmail, senderPassword);

                    var mailMessage = new MailMessage
                    {
                        From = new MailAddress(senderEmail, senderName),
                        Subject = "Восстановление пароля",
                        Body = $@"
                            <html>
                            <body>
                                <h2>Восстановление пароля</h2>
                                <p>Ваш код подтверждения: <strong style='font-size: 24px; color: #2c3e50;'>{code}</strong></p>
                                <p>Введите этот код в приложении для смены пароля.</p>
                                <hr/>
                                <small>Если вы не запрашивали восстановление пароля, проигнорируйте это письмо.</small>
                            </body>
                            </html>",
                        IsBodyHtml = true,
                        BodyEncoding = Encoding.UTF8
                    };

                    mailMessage.To.Add(toEmail);
                    client.Send(mailMessage);
                    return true;
                }
            }
            catch (SmtpException smtpEx)
            {
                System.Diagnostics.Debug.WriteLine($"SMTP Ошибка: {smtpEx.StatusCode} - {smtpEx.Message}");
                MessageBox.Show($"SMTP Ошибка: {smtpEx.Message}", "Ошибка отправки",
                               MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка отправки: {ex.Message}");
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                               MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
        }
    }
}