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
using ViewModel;
using Model;

namespace CreemProgect
{
    /// <summary>
    /// Interaction logic for PageEmployee.xaml
    /// </summary>
    public partial class PageEmployee : Page
    {
        EmployeeDB EmpDB = new EmployeeDB();      
        EmployeeList lstEmploye;

       
        string status;
        Employee c;
       

        public PageEmployee()
        {
            InitializeComponent();
            lstEmploye = EmpDB.SelectAll();
            lstv.ItemsSource = lstEmploye;

          


        }

        private void btn3_Click(object sender, RoutedEventArgs e)
        {
            c = lstv.SelectedItem as Employee;
            lstEmploye.Remove(c);
            EmpDB.Delete(c);
            lstv.Items.Refresh();
          

        }

        private void btn2_Click(object sender, RoutedEventArgs e)
        {
            c = new Employee();
            status = "update";
            c = lstv.SelectedItem as Employee;
            NavigationService n = NavigationService.GetNavigationService(this);
            n.Navigate(new NewEmployee(c, status));

        }

        private void btn1_Click(object sender, RoutedEventArgs e)
        {
            status = "new";
            c = new Employee();
            this.NavigationService.Navigate(new NewEmployee(c, status));
        }

        
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            if (status == "new")
            {
                lstEmploye.Add(c);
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
