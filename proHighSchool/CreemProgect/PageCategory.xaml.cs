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
    /// Interaction logic for PageCategory.xaml
    /// </summary>
    public partial class PageCategory : Page
    {
        CategoryDB cDB = new CategoryDB();
        CategoryList lstC;
        string status;
        Category c;
        public PageCategory()
        {
            InitializeComponent();
            lstC = cDB.SelectAll();
            lstv.ItemsSource = lstC;
           
        }
        private void btn1_Click(object sender, RoutedEventArgs e)
        {
            status = "new";
            c = new Category();
            this.NavigationService.Navigate(new NewCategory(c, status));
        }

        private void btn3_Click(object sender, RoutedEventArgs e)
        {
            c = lstv.SelectedItem as Category;
            lstC.Remove(c);
            cDB.Delete(c);
            lstv.Items.Refresh();
            
        }

        private void btn2_Click(object sender, RoutedEventArgs e)
        {
            status = "update";         
            c = lstv.SelectedItem as Category;
            NavigationService n = NavigationService.GetNavigationService(this);
            n.Navigate(new NewCategory(c, status));
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            if (status == "new")
            {
                lstC.Add(c);
                lstv.Items.Refresh();
            }
            else
                 if (status == "update")

                lstv.Items.Refresh();
        }
    }
}
