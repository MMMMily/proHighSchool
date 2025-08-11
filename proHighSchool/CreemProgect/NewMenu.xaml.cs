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
using Microsoft.Win32;
namespace CreemProgect
{
    /// <summary>
    /// Interaction logic for NewMenu.xaml
    /// </summary>
    /// 


    public partial class NewMenu : Page
    {
       MenuDB emDB = new MenuDB();

       Menuu men;

        CategoryDB catDB = new CategoryDB();
        CategoryList catList;

        //Menu p;
        string statas3;
        public NewMenu(Menuu c, string s3)
        {
            InitializeComponent();

            catList = catDB.SelectAll();
            cmb5.ItemsSource = catList;

           men = c;
            statas3 = s3;
            this.DataContext = men;
            if (s3 == "update")
            {
                men.KodCategory = catList.Find(cat => cat.Kod == men.KodCategory.Kod);
                try
                {
                    Uri fileUri = new Uri(men.FullPathPic );
                    imgPic.Source = new BitmapImage(fileUri);
                }
                catch
                {
                }
            }

        }

        private void bb_Click(object sender, RoutedEventArgs e)
        {
            if (statas3 == "new")
            {
                emDB.Insert(men);
            }
            else
            {
                emDB.Update(men);
            }
            NavigationService nav = NavigationService.GetNavigationService(this);
            if (nav.CanGoBack)
                nav.GoBack();
        }

        private void txt7_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

     
        private void image_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            if (ofd.ShowDialog() == true)
            {
                Uri fileUri = new Uri(ofd.FileName);
                imgPic.Source = new BitmapImage(fileUri);
            }
            txbPic.Text = ofd.SafeFileName;
            men.Pic = txbPic.Text;
        }

        
    }

   
    }

