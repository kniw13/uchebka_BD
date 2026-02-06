using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using BlagoFond.Data;
using BlagoFond.Models;
using System.Collections.Generic;
using System.Data.Entity;

namespace BlagoFond.Pages
{
    public partial class UserPage : Page
    {
        private User _currentUser;

        public class DonationDisplayItem
        {
            public int DonationsId { get; set; }
            public string DonationNumber { get; set; }
            public string DonationType { get; set; }
            public decimal? Amount { get; set; }
            public string Status { get; set; }
            public DateTime DonationDate { get; set; }
        }

        public UserPage(User user)
        {
            InitializeComponent();
            _currentUser = user;
            LoadUserInfo();
            LoadDonationHistory();
        }

        private void LoadUserInfo()
        {
            try
            {
                using (var context = new AppDbContext())
                {
                    
                    var userWithProfile = (from u in context.users
                                           join up in context.user_profiles on u.UsersId equals up.UsersId into profileJoin
                                           from profile in profileJoin.DefaultIfEmpty() // LEFT JOIN на случай отсутствия профиля
                                           where u.UsersId == _currentUser.UsersId
                                           select new
                                           {
                                               User = u,
                                               Profile = profile
                                           }).FirstOrDefault();

                    if (userWithProfile != null)
                    {
                        // Связываем профиль с пользователем
                        userWithProfile.User.UserProfile = userWithProfile.Profile;
                        _currentUser = userWithProfile.User;

                        // Теперь можно безопасно обращаться к свойствам
                        string firstName = userWithProfile.Profile?.FirstName ?? "Не указано";
                        string secondName = userWithProfile.Profile?.SecondName ?? "Не указано";

                        lb_Greetings.Text = $"Добро пожаловать, {firstName} {secondName}!";
                        tb_UserInfo.Text = $"Имя: {firstName}\n" +
                                          $"Фамилия: {secondName}\n" +
                                          $"Email: {_currentUser.Email}";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки информации о пользователе: {ex.Message}\n\n{ex.InnerException?.Message}");
            }
        }

        private void LoadDonationHistory()
        {
            using (var context = new AppDbContext())
            {
                // Используйте явный JOIN без Include
                var donations = (from d in context.donations
                                 join ds in context.donation_status
                                     on d.DonationStatusId equals ds.DonationStatusId // ← маленькая d
                                 where d.UsersId == _currentUser.UsersId
                                 orderby d.DonationDate descending
                                 select new DonationDisplayItem
                                 {
                                     DonationsId = d.DonationsId,
                                     DonationNumber = d.DonationNumber,
                                     Amount = d.Amount,
                                     DonationDate = d.DonationDate,
                                     Status = ds.StatusName // Получаем статус напрямую
                                 }).ToList();

                lvDonations.ItemsSource = donations;
            }
        }

        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadDonationHistory();
        }


        private void btnLogout_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Вы действительно хотите выйти?", "Подтверждение выхода",
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                NavigationService.GoBack();
            }
        }
    }
}