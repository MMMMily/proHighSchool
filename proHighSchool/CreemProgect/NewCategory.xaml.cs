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
    /// Interaction logic for NewCategory.xaml
    /// </summary>
    public partial class NewCategory : Page
    {
      Category cit;
       CategoryDB cDB = new CategoryDB();
        string statas;
      
       
       
        public NewCategory(Category c, string s)
        {
            InitializeComponent();
            cit = c;
            this.DataContext = cit;
            statas = s;
        }

        private void btn1_Click(object sender, RoutedEventArgs e)
        {

            if (statas == "new")
            {
                cDB.Insert(cit);
            }
            else
            {
                cDB.Update(cit);
            }

            NavigationService nav = NavigationService.GetNavigationService(this);
            if (nav.CanGoBack)
                nav.GoBack();
        }
    }
}
