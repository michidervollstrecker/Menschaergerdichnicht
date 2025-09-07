using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Menschaergerdichnicht
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            var wuerfelWindow = new Wuerfel();
            wuerfelWindow.Show();
            
        }

        private void Spieler1_d_Checked(object sender, RoutedEventArgs e)
        {


            Thickness p1 = new Thickness(60, 375, 0, 0);
            Thickness p2 = new Thickness(56, 306, 0, 0);
            Thickness p3 = new Thickness(136, 299, 0, 0);
            Thickness p4 = new Thickness(208, 303, 0, 0);
            Thickness p5 = new Thickness(291, 303, 0, 0);
            Thickness p6 = new Thickness(374, 303, 0, 0);
            Thickness p7 = new Thickness(375, 233, 0, 0);
            Thickness p8 = new Thickness(374, 107, 0, 0);
            Thickness p9 = new Thickness(376, 35, 0, 0);
            Thickness p10 = new Thickness(447, 30, 0, 0);
            Thickness p11 = new Thickness(522, 33, 0, 0);
            Thickness p12 = new Thickness(522, 103, 0, 0);
            Thickness p13 = new Thickness(523, 149, 0, 0);
            Thickness p14 = new Thickness(522, 234, 0, 0);
            Thickness p15 = new Thickness(518, 250, 0, 0);
            Thickness p16 = new Thickness(522, 318, 0, 0);
            Thickness p17 = new Thickness(520, 350, 0, 0);
            Thickness p18 = new Thickness(592, 380, 0, 0);
            Thickness p19 = new Thickness(827, 400, 0, 0);
            Thickness p20 = new Thickness(824, 500, 0, 0);
            Thickness p21 = new Thickness(826, 463, 0, 0);
            Thickness p22 = new Thickness(754, 463, 0, 0);
            Thickness p23 = new Thickness(671, 463, 0, 0);
            Thickness p24 = new Thickness(594, 463, 0, 0);
            Thickness p25 = new Thickness(521, 463, 0, 0);
            Thickness p26 = new Thickness(515, 529, 0, 0);
            Thickness p27 = new Thickness(511, 599, 0, 0);
            Thickness p28 = new Thickness(518, 661, 0, 0);
            Thickness p29 = new Thickness(523, 723, 0, 0);
            Thickness p30 = new Thickness(448, 725, 0, 0);
            Thickness p31 = new Thickness(379, 708, 0, 0);
            Thickness p32 = new Thickness(371, 652, 0, 0);
            Thickness p33 = new Thickness(364, 576, 0, 0);
            Thickness p34 = new Thickness(364, 513, 0, 0);
            Thickness p35 = new Thickness(289, 446, 0, 0);
            Thickness p36 = new Thickness(289, 446, 0, 0);
            Thickness p37 = new Thickness(136, 442, 0, 0);
            Thickness p38 = new Thickness(54, 442, 0, 0);
            Thickness p39 = new Thickness(54, 364, 0, 0);

           
       
           
                
                Spieler1_d.Margin = p1;
            MessageBox.Show("Next");
            Spieler1_d.Margin = p2;
            MessageBox.Show("Next");
            Spieler1_d.Margin = p3;
            MessageBox.Show("Next");
            Spieler1_d.Margin = p4;
            MessageBox.Show("Next");
            Spieler1_d.Margin = p5;
            MessageBox.Show("Next");
            Spieler1_d.Margin = p6;
            MessageBox.Show("Next");
            Spieler1_d.Margin = p7;
            MessageBox.Show("Next");
            Spieler1_d.Margin = p8;
            MessageBox.Show("Next");
            Spieler1_d.Margin = p9;
            MessageBox.Show("Next");
            Spieler1_d.Margin = p10;
            MessageBox.Show("Next");
            Spieler1_d.Margin = p11;
            MessageBox.Show("Next");
            Spieler1_d.Margin = p12;
            MessageBox.Show("Next");
            Spieler1_d.Margin = p13;
            MessageBox.Show("Next");
            Spieler1_d.Margin = p14;
            MessageBox.Show("Next");
            Spieler1_d.Margin = p15;
            MessageBox.Show("Next");
            Spieler1_d.Margin = p16;
            MessageBox.Show("Next");
            Spieler1_d.Margin = p17;
            MessageBox.Show("Next");
            Spieler1_d.Margin = p18;
            MessageBox.Show("Next");
            Spieler1_d.Margin = p19;
            MessageBox.Show("Next");
            Spieler1_d.Margin = p20;
            MessageBox.Show("Next");
            Spieler1_d.Margin = p21;
            MessageBox.Show("Next");
            Spieler1_d.Margin = p22;
            MessageBox.Show("Next");
            Spieler1_d.Margin = p23;
            MessageBox.Show("Next");
            Spieler1_d.Margin = p24;
            MessageBox.Show("Next");
            Spieler1_d.Margin = p25;
            MessageBox.Show("Next");
            Spieler1_d.Margin = p26;
            MessageBox.Show("Next");
            Spieler1_d.Margin = p27;
            MessageBox.Show("Next");
            Spieler1_d.Margin = p28;
            MessageBox.Show("Next");
            Spieler1_d.Margin = p29;
            MessageBox.Show("Next");
            Spieler1_d.Margin = p30;
            MessageBox.Show("Next");
            Spieler1_d.Margin = p31;
            MessageBox.Show("Next");
            Spieler1_d.Margin = p32;
            MessageBox.Show("Next");
            Spieler1_d.Margin = p33;
            MessageBox.Show("Next");
            Spieler1_d.Margin = p34;
            MessageBox.Show("Next");
            Spieler1_d.Margin = p35;
            MessageBox.Show("Next");
            Spieler1_d.Margin = p36;
            MessageBox.Show("Next");
            Spieler1_d.Margin = p37;
            MessageBox.Show("Next");
            Spieler1_d.Margin = p38;
            MessageBox.Show("Next");
            Spieler1_d.Margin = p39;
            MessageBox.Show("Next");
            //  Spieler1_d.Margin = new Thickness(365, 515, 0, 0);//
            //Spieler1_d.Margin = new Thickness(290, 445, 0, 0);
            //Spieler1_d.Margin = new Thickness(290, 445, 0, 0);
            //Spieler1_d.Margin = new Thickness(135, 440, 0, 0);
            //Spieler1_d.Margin = new Thickness(55, 440, 0, 0);
            //Spieler1_d.Margin = new Thickness(55, 365, 0, 0);

            //40 Felder //
#pragma warning restore IDE0019 // Musterabgleich verwenden



            // Beispiel: Positionierung oder andere Eigenschaften setzen, falls gewünscht.
            // radioButton.Margin = new Thickness(186, 442, 0, 0);
            // Weitere Logik hier einfügen, falls benötigt.

        }
    }
    //P1 "60, 375, 0, 0"
    //P2 "56,306,0,0"
    //P3 "136,299,0,0"
    //P4 "208,303,0,0#
    //P5 "291,303,0,0"
    //P6 "374,303,0,0"
    //P7 "375,233,0,0" #
    //P8 "374,107,0,0" #
    //P9 "376,35,0,0" #
    //P10 "447,30,0,0" #
    //P11 "522,33,0,0" #
    //P12 "522,103,0,0" #
    //P13 "523,169,0,0" #
    //P14 "522,234,0,0" #
    //P15 "518,317,0,0" #
    //P16 "524,322,0,0" #
    //P17 "520,322,0,0" #
    //P18 "592,322,0,0" #
    //P19 "672,322,0,0" #
    //P18 "751,322,0,0" #
    //P19 "827,322,0,0" #
    //P20 "824,393,0,0" #
    //P21 "826,463,0,0" #
    //P22 "754,463,0,0" #
    //P23 "671,463,0,0" #
    //P24 "594,463,0,0" #
    //P25 "521,463,0,0" #
    //P26 "515,529,0,0" #
    //P27 "511,599,0,0" #
    //P28 "518,661,0,0" #
    //P29 "523,723,0,0" #
    //P30 "448,725,0,0" #
    //P31 "379,708,0,0" #
    //P32 "371,652,0,0" #
    //P33 "364,576,0,0" #
    //P34 "364,513,0,0" #
    //p35 "289,446,0,0" #
    //p36 "289,446,0,0" #
    //p37 "136,442,0,0" #
    //p38 "54,442,0,0" #
    //p39 "54,364,0,0" #
}