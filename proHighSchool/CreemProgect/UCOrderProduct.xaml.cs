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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace CreemProgect
{
    /// <summary>
    /// Interaction logic for UCOrderProduct.xaml
    /// </summary>
    public partial class UCOrderProduct : UserControl
    {
        PageCatalog1 Catalog;
        OrderDetails orderDetail;
        public UCOrderProduct( OrderDetails oo, PageCatalog1 pCatalog)
        {
            InitializeComponent();
           orderDetail = oo;
            Catalog = pCatalog;
            this.DataContext = orderDetail;
            txtNum.Text = orderDetail.Mount.ToString();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("האם אתה בטוח שברצונך למחוק את " + orderDetail.KodMenu.NameProduct, "מחיקת מוצר", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                Vars.sum -= orderDetail.KodMenu.Price;
                Catalog.txt11.Text = Vars.sum.ToString();
                Vars.orderDetailslst.Remove(orderDetail);

                Catalog.wrp3.Children.Clear();
                List<OrderDetails> list = new List<OrderDetails>();
                list = Vars.orderDetailslst.ToList();
                int y = list.Count;

                for (int i = 0; i < list.Count; i++)
                {
                    UCOrderProduct uc = new UCOrderProduct(list[i], Catalog);
                    uc.BorderThickness = new Thickness(3);
                    uc.Width = 150;
                    Catalog.wrp3.Children.Add(uc);
                }


                MessageBox.Show("הפריט" + " " + orderDetail.KodMenu.NameProduct + " " + "נמחק בהצלחה");
            

        }
        }
            private void btnLess_Click(object sender, RoutedEventArgs e)
        {
            if (txtNum.Text == "1")
            {
                Button_Click(sender, e);
            }
            else
            {
                orderDetail.Mount--;
                txtNum.Text = orderDetail.Mount.ToString();
                Vars.sum -= orderDetail.KodMenu.Price;
                Catalog.txt11.Text = Vars.sum.ToString();


            }
        }
    

        private void btnmore_Click(object sender, RoutedEventArgs e)
        {
            btnLess.IsEnabled = true;
            btnLess.Foreground = btnmore.Foreground;
            orderDetail.Mount++;
            Vars.sum += orderDetail.KodMenu.Price;
            txtNum.Text = orderDetail.Mount.ToString();
            Catalog.txt11.Text = Vars.sum.ToString();

        }
    }
}
