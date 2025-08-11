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
    /// Interaction logic for NewEmployee.xaml
    /// </summary>
    public partial class NewEmployee : Page
    {
        EmployeeDB emDB = new EmployeeDB();
        
        Employee employ;
        string statas3;
        public NewEmployee(Employee c, string s3)
        {
            InitializeComponent();

                      
            employ = c;
            statas3 = s3;                    
            this.DataContext = employ;
            
        }

        private void bb_Click(object sender, RoutedEventArgs e)
        {
            if (statas3 == "new")
            {
                emDB.Insert(employ);
            }
            else
            {
                emDB.Update(employ);
            }
            NavigationService nav = NavigationService.GetNavigationService(this);
            if (nav.CanGoBack)
                nav.GoBack();
        }

        private void txt7_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }
    }


   
    }

