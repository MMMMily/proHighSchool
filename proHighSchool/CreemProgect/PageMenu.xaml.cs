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
using Model;
using ViewModel;

namespace CreemProgect
{
    /// <summary>
    /// Interaction logic for PageMenu.xaml
    /// </summary>
    public partial class PageMenu : Page
    {
        MenuDB mDB = new MenuDB();
        MenuList lstMenu;


        string status;
        Menuu  c;


        public PageMenu()
        {
            InitializeComponent();
            lstMenu = mDB.SelectAll();
            lstv.ItemsSource = lstMenu;




        }

        private void btn3_Click(object sender, RoutedEventArgs e)
        {
            c = lstv.SelectedItem as Menuu;
            lstMenu.Remove(c);
            mDB.Delete(c);
            lstv.Items.Refresh();


        }

        private void btn2_Click(object sender, RoutedEventArgs e)
        {
            //c = new Menuu();
            status = "update";
            c = lstv.SelectedItem as Menuu;
            NavigationService n = NavigationService.GetNavigationService(this);
            n.Navigate(new NewMenu(c, status));

        }

        private void btn1_Click(object sender, RoutedEventArgs e)
        {
            status = "new";
            c = new Menuu();
            this.NavigationService.Navigate(new NewMenu(c, status));
        }


        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            if (status == "new")
            {
                lstMenu.Add(c);
                lstv.Items.Refresh();
            }
            else
                  if (status == "update")

                lstv.Items.Refresh();
        }

        private void lstv_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

    }
}
