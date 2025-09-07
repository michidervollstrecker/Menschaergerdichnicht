using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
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

namespace Menschaergerdichnicht
{
    /// <summary>
    /// Interaktionslogik für Wuerfel.xaml
    /// </summary>
    public partial class Wuerfel : Window
    {
        public Wuerfel()
        {
            InitializeComponent();
        }
        public  int ergebnis;
        public Random rnd = new Random();
        public int getErgebnis()
        {
            return this.ergebnis;
        }
        public void wuerfeln()
        {
           ergebnis = rnd.Next(1, 7);
            
        }

        public void W1_Click(object sender, RoutedEventArgs e)
        {
            
            int w2 = rnd.Next(1, 7);
            
            WB2.Content = w2;
            
           
            
        }

        public void W2_Click(object sender, RoutedEventArgs e)
        {
            int w1 = rnd.Next(1, 7);
            
            WB1.Content = w1;
            
            
        }
    }
}
