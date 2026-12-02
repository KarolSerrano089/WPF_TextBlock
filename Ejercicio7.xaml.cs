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
    /// Interaction logic for Ejercicio7.xaml
    /// </summary>
    public partial class Ejercicio7 : Window
    {
        public Ejercicio7()
        {
            InitializeComponent();
        }
        private void BotonSinTry_Click(object sender, RoutedEventArgs e)
        {
            int[] numeros = new int[3];
            // Índice 5 está fuera del rango (0..2): lanza IndexOutOfRangeException no controlada
            numeros[5] = 100;
        }
    }
}