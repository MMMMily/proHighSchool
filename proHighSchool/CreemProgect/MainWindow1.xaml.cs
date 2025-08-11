using Model;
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
using System.Windows.Shapes;

using ViewModel;


namespace CreemProgect
{
    /// <summary>
    /// Interaction logic for MainWindow1.xaml
    /// </summary>
    public partial class MainWindow1 : Window
    {
        public MainWindow1()
        {
            InitializeComponent();
            var.m = this;
        }

      
        private void frm_Navigated(object sender, System.Windows.Navigation.NavigationEventArgs e)
        {

        }

        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {
            frm.Navigate(new OpenPage());

            Item6.Visibility = Visibility.Visible;
        }

        private void MenuItem_Click_1(object sender, RoutedEventArgs e)
        {
            frm.Navigate(new PageCategory());
            Item1.Visibility = Visibility.Visible;
        }

        private void MenuItem_Click_2(object sender, RoutedEventArgs e)
        {
            frm.Navigate(new PageEmployee());
        }

        private void MenuItem_Click_3(object sender, RoutedEventArgs e)
        {
            frm.Navigate(new PageMenu());
        }
        private void Item6_Click(object sender, RoutedEventArgs e)
        {
            frm.Navigate(new PageCatalog());
        }

        private void bteshore_Click_1(object sender, RoutedEventArgs e)
        {
            Item6.Visibility = Visibility.Visible;
            EmployeeDB empDB = new EmployeeDB();
           Vars.emp = empDB.SelectByPassword(txt.Text);
            if (Vars.emp != null)
            {
                txt.Text = " שלום ל " + Vars.emp.FirstName + " " + Vars.emp.LastName;
                if (Vars.emp.Principal)
                {
                    Item1.Visibility = Visibility.Visible;
                    Item2.Visibility = Visibility.Visible;
                    Item3.Visibility = Visibility.Visible;
                    Item4.Visibility = Visibility.Visible;
                }
             stack.Visibility = Visibility.Visible;
        }
            else
                txt.Text = "עובד לא קיים ";
            stack.Visibility = Visibility.Visible;
}
        private void btn_Click(object sender, RoutedEventArgs e)
        {
            stack.Visibility = Visibility.Visible;

            }

        private void frm_Navigated_1(object sender, System.Windows.Navigation.NavigationEventArgs e)
        {

        }
    }
    }

