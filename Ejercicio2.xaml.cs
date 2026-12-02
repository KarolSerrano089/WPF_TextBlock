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

namespace WPF_TextBlock
{
    /// <summary>
    /// Interaction logic for Ejerccio2.xaml
    /// </summary>
    public partial class Ejercicio2 : Window
    {
        public Ejercicio2()
        {
            InitializeComponent();

            Grid gridPrincipal = new Grid();
            Content = gridPrincipal;

            WrapPanel wrapPanel = new WrapPanel();

            TextBlock tbVerde = new TextBlock
            {
                Text = "Verde ",
                Foreground = Brushes.Green
            };

            TextBlock tbAzul = new TextBlock
            {
                Text = "Azul ",
                Foreground = Brushes.Blue
            };

            TextBlock tbNormal = new TextBlock
            {
                Text = "Normal"
            };

            wrapPanel.Children.Add(tbVerde);
            wrapPanel.Children.Add(tbAzul);
            wrapPanel.Children.Add(tbNormal);

            Button boton = new Button
            {
                FontWeight = FontWeights.Bold,
                Content = wrapPanel,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                Padding = new Thickness(12, 6, 12, 6)
            };

            gridPrincipal.Children.Add(boton);
        }
    }
}