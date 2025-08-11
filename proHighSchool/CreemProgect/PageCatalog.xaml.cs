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
    /// Interaction logic for PageCatalog.xaml
    /// </summary>
    public partial class PageCatalog : Page
    {
        CategoryDB cdb = new CategoryDB();
        CategoryList cl;
        public PageCatalog()
        {
            InitializeComponent();
            cl = cdb.SelectAll();
             foreach (Category c in cl)
                {
                    Button btn = new Button();
                    btn.Content = c.NameCategory;
                    btn.Width = 200;
                    btn.Height = 50;
                    btn.Tag = c.Kod;
                    btn.Click += new System.Windows.RoutedEventHandler(btn_Click);
                    this.stkButtons.Children.Add(btn);

                }


        }
        private void btn_Click(object sender, RoutedEventArgs e)
        {
            string cat = ((Button)sender).Content.ToString();
            int kod = Convert.ToInt32(((Button)sender).Tag);
            NavigationService nav = NavigationService.GetNavigationService(this);
            nav.Navigate(new PageCatalog1(kod, cat));
        }
    }
    }

