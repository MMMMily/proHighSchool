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
    /// Interaction logic for UCMenu.xaml
    /// </summary>
    public partial class UCMenu : UserControl
    {
        Menuu men;
        PageCatalog1 catalog;

        public UCMenu(Menuu m, PageCatalog1 catalog)
        {
           
           InitializeComponent();
            this.catalog = catalog;
            try
            {
                Uri fileUri = new Uri(m.FullPathPic);
                PIC.Source = new BitmapImage(fileUri);
            }
            catch
            {
            }
            
            nameP.Text = m.NameProduct;
            IsParve.Text = m.Parve.ToString();
            Price.Text = m.Price.ToString();
            this.men = m;

            if (Vars.orderDetailslst!=null)
            {
                List<OrderDetails> list = new List<OrderDetails>();
                list = Vars.orderDetailslst.ToList();
                if (list.Count > 0)
                {

                    int y = list.Count;

                    for (int i = 0; i < list.Count; i++)
                    {
                        UCOrderProduct uc = new UCOrderProduct(list[i], catalog);

                        uc.BorderThickness = new Thickness(3);
                        uc.Width = 350;

                        catalog.wrp3.Children.Add(uc);
                    }

                    catalog.txt11.Text = Vars.sum.ToString();
                }

            
            }
        }


        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            if (Vars.order==null)
            {
                Vars.order = new Order();
                Vars.orderDetailslst = new List<OrderDetails>();
            }

            OrderDetails orderDetail = new OrderDetails();
            orderDetail.KodMenu = men;
            orderDetail.Mount = 1;
            orderDetail.KodOrder = Vars.order;
            Vars.orderDetailslst.Add(orderDetail);



            Vars.order.Sum += men.Price;
            Vars.sum += men.Price;



            List<OrderDetails> list = new List<OrderDetails>();
            list = Vars.orderDetailslst.ToList();
            int y = list.Count;

            for (int i = list.Count - 1; i < list.Count; i++)
            {
                UCOrderProduct uc = new UCOrderProduct(list[i], catalog);

                uc.BorderThickness = new Thickness(3);
                uc.Width = 350;

              catalog.wrp3.Children.Add(uc);
            }

            catalog.txt11.Text = Vars.sum.ToString();
        }
        
    }
    }
       
    

