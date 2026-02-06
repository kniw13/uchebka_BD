using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using BlagoFond.Data;
using BlagoFond.Models;
using BlagoFond.Services;
using Microsoft.EntityFrameworkCore;

namespace BlagoFond.Pages
{
    public partial class VoitiPage : Page
    {
       

        public VoitiPage()
        {
            InitializeComponent();

            

            Enter_button.Click += EnterButton_Click;
        }

        private void EnterButton_Click(object sender, RoutedEventArgs e)
        {
            string username = LoginTextBox.Text.Trim();
            string password = PasswordBox.Password.Trim();

            
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Введите логин и пароль", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                // Аутентификация пользователя
                User user = AuthenticateUser(username, password);

                if (user != null)
                {
                    // Сохраняем информацию о пользователе
                    CurrentUser.CurrentUsers = user;

                    MessageBox.Show($"Добро пожаловать, {user.Username}!", "Успешный вход",
                                  MessageBoxButton.OK, MessageBoxImage.Information);

                    // Навигация выполняется в методе AuthenticateUser
                    // в зависимости от роли пользователя
                }
                else
                {
                    MessageBox.Show("Неверный логин или пароль", "Ошибка",
                                  MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при входе: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public User AuthenticateUser(string username, string password)
        {
            try
            {
                // СОЗДАЕМ контекст прямо здесь
                using (var context = new AppDbContext())
                {
                    // Проверяем, что контекст создан
                    if (context == null)
                    {
                        MessageBox.Show("Не удалось создать контекст базы данных");
                        return null;
                    }

                    var user = context.users
                        .Include(u => u.UserRole)
                        .Include(u => u.UserStatus)
                        .Include(u=>u.UserProfile)
                        .FirstOrDefault(u => u.Username == username && u.PasswordHash == password);

                    if (user != null)
                    {
                        Dispatcher.BeginInvoke(new Action(() =>
                        {
                            switch (user.UserRoleId)
                            {
                                case 1: // Админ
                                    NavigationService?.Navigate(new AdminPage(user));
                                    break;
                                case 2: // Координатор
                                    NavigationService?.Navigate(new coordinatorPage(user.UsersId));
                                    break;
                                case 6: // Пользователь
                                    NavigationService?.Navigate(new UserPage(user));
                                    break;
                                default:
                                    // Обработка неизвестной роли
                                    MessageBox.Show("Неизвестная роль пользователя", "Ошибка",
                                        MessageBoxButton.OK, MessageBoxImage.Error);
                                    break;
                            }
                        }));


                        return user;
                    }

                    return null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
                return null;
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.GoBack();
        }
    }
}