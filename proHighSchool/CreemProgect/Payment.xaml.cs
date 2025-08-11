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
using ViewModel;

namespace CreemProgect
{
    /// <summary>
    /// Interaction logic for Payment.xaml
    /// </summary>
    public partial class Payment : Page
    {
        OrderDB oDB = new OrderDB();
        OrderdDB odDB = new OrderdDB();
        public Payment()
        {
            InitializeComponent();
            pay.Text = Vars.sum.ToString();
            List<int> lyear = new List<int>();
            for (int i = DateTime.Today.Year; i < DateTime.Today.Year + 8; i++)
            {
                lyear.Add(i);
            }
            List<int> lstm = new List<int>();
            for (int i = 1; i <= 12; i++)
            {
                lstm.Add(i);
            }
            cmbmonth.ItemsSource = lstm;
            cmbyear.ItemsSource = lyear;

        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            // כרטיס אשראי איך בודקים תקינות קלט
            Vars.order.Sum = Vars.sum;
            Vars.order.Card = miscredit.Text;
            int yy = (int)cmbyear.SelectedItem;
            int mmonth = (int)cmbmonth.SelectedItem;

            if (yy == DateTime.Today.Year)
            {
                if (mmonth <= DateTime.Today.Month)
                {
                    MessageBox.Show("הכרטיס לא בתוקף");
                    return;
                }
            }

            Vars.order.Datee = new DateTime(yy, mmonth, 1);
            Vars.order.Cvv = Convert.ToInt32(CVV.Text);
            int k = Vars.order.Kod;
            oDB.Insert(Vars.order);
            foreach(OrderDetails o in Vars.orderDetailslst)
            {
                odDB.Insert(o);
            }

            MessageBox.Show("הזמנתך בוצעה בהצלחה קוד ההזמנה הוא:"+k+"אנה שב והזמנתך תגיע עוד כמה דקות ");
            Vars.sum = 0;
            Vars.orderDetailslst.Clear();
            Vars.order = new Order();
            Vars.orderDetail = null;
            
            if (ok.IsEnabled == true)
            {
                var.m.frm.Navigate(new OpenPage());

            }
          
        }

       
    }
}
