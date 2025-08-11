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
    /// Interaction logic for PageCatalog1.xaml
    /// </summary>
    public partial class PageCatalog1 : Page
    {

        MenuDB mDB = new MenuDB();
        List<Menuu> ml;
        public PageCatalog1()
        {
        }
        public PageCatalog1(int kod, string cat)
        {
            

            InitializeComponent();
            ml = mDB.SelectAll();

            ml = ml.Where(x => x.KodCategory.Kod == kod).ToList();
            foreach (Menuu m in ml)
            {
                UCMenu uc = new UCMenu(m,this );
                uc.Height = 200;
                uc.Margin = new Thickness(3);
                uc.Width = 150;
                wrp1.Children.Add(uc);
            }
         





          
            txt11.Text = Vars.sum.ToString();//מילוי סך התשלום
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            NavigationService nn = NavigationService.GetNavigationService(this);
            nn.Navigate(new Payment());

        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {


            NavigationService nn = NavigationService.GetNavigationService(this);
            nn.GoBack();


        }
    }
      

    }
   




    


