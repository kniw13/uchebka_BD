using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using BlagoFond.Data;
using BlagoFond.Models;
using Microsoft.EntityFrameworkCore;

namespace BlagoFond.Pages
{
    public partial class coordinatorPage : Page
    {
        private List<AssistanceProgram> _allPrograms;
        private int? _currentUserId;
        private bool _isLoading;

        public coordinatorPage(int? userId = null)
        {
            InitializeComponent();
            _currentUserId = userId;
            Loaded += Page_Loaded;
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                LoadPrograms();
            }), DispatcherPriority.Background);
        }

        private void LoadPrograms()
        {
            if (_isLoading) return;

            _isLoading = true;

            try
            {
                ShowProgress(true);

                using (var context = new AppDbContext())
                {
                    if (_currentUserId.HasValue)
                    {
                        _allPrograms = context.assistance_programs
                            .Include(p => p.ProgramCoordinators)
                            .Where(p => p.ProgramCoordinators.Any(pc =>
                                pc.UsersId == _currentUserId.Value && pc.IsActive))
                            .OrderByDescending(p => p.StartDate)
                            .ToList();
                    }
                    else
                    {
                        _allPrograms = context.assistance_programs
                            .OrderByDescending(p => p.StartDate)
                            .ToList();
                    }

                    dgAssistancePrograms.ItemsSource = _allPrograms;
                    tbRecordCount.Text = $"Программ: {_allPrograms.Count}";
                    tbStatus.Text = "Данные загружены";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                tbStatus.Text = "Ошибка загрузки данных";
            }
            finally
            {
                ShowProgress(false);
                _isLoading = false;
            }
        }

        private void ShowProgress(bool show)
        {
            progressOverlay.Visibility = show ? Visibility.Visible : Visibility.Collapsed;
        }

        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                LoadPrograms();
            }), DispatcherPriority.Background);
        }

        private void btnViewInfoRow_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button?.Tag is int programId)
            {
                var program = _allPrograms?.FirstOrDefault(p => p.AssistanceProgramsId == programId);
                if (program != null)
                {
                    // Создаем окно с подробной информацией о программе
                    var infoWindow = new Window
                    {
                        Title = $"Информация о программе: {program.ProgramName}",
                        Width = 500,
                        Height = 400,
                        WindowStartupLocation = WindowStartupLocation.CenterOwner,
                        Owner = Window.GetWindow(this)
                    };

                    var stackPanel = new StackPanel { Margin = new Thickness(15) };

                    // Добавляем информацию о программе
                    stackPanel.Children.Add(CreateInfoLabel("Код программы:", program.ProgramCode));
                    stackPanel.Children.Add(CreateInfoLabel("Название:", program.ProgramName));
                    stackPanel.Children.Add(CreateInfoLabel("Описание:", program.Description));
                    stackPanel.Children.Add(CreateInfoLabel("Дата начала:", program.StartDate.ToString("dd.MM.yyyy")));

                    if (program.EndDate.HasValue)
                        stackPanel.Children.Add(CreateInfoLabel("Дата окончания:", program.EndDate.Value.ToString("dd.MM.yyyy")));

                    stackPanel.Children.Add(CreateInfoLabel("Бюджет:", $"{program.Budget:N2} ₽"));

                    // Конвертируем статус из числа в текст
                   

                    infoWindow.Content = stackPanel;
                    infoWindow.ShowDialog();
                }
            }
        }

        private StackPanel CreateInfoLabel(string label, string value)
        {
            var panel = new StackPanel { Margin = new Thickness(0, 0, 0, 10) };
            panel.Children.Add(new TextBlock
            {
                Text = label,
                FontWeight = FontWeights.Bold,
                Foreground = System.Windows.Media.Brushes.DarkBlue
            });
            panel.Children.Add(new TextBlock
            {
                Text = value,
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(5, 2, 0, 0)
            });
            return panel;
        }
    }
}