using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace BlagoFond.Pages
{
    /// <summary>
    /// Логика взаимодействия для MainPage.xaml
    /// </summary>
    public partial class MainPage : Page
    {
        public MainPage()
        {
            InitializeComponent();
            Button_voiti.Click += Button_voiti_Click;
           
            Button_voiti_guest.Click += Button_voiti_guest_Click;
        }

        private void Button_voiti_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new VoitiPage());
        }
        
        private void Button_voiti_guest_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new GuestPage());
        }
    }
}
