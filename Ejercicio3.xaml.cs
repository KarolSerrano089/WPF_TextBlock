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
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class Ejercicio3 : Window
    {
        public Ejercicio3()
        {
            InitializeComponent();
        }
        private void MiBoton_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("1. Evento Click manejado en el Button.", "Evento en Button");
            // Si pusieras e.Handled = true; aquí, el evento no subiría al StackPanel.
        }

        private void StackPanel_ButtonClick(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "2. Evento recibido en el StackPanel mediante la propiedad adjunta Button.Click.\n\n" +
                "Nombre del evento: Click (enrutado tipo Bubbling).\n" +
                "Comportamiento: se origina en el elemento hijo (Button) y asciende por el árbol visual " +
                "hasta los contenedores padres (como este StackPanel) mientras e.Handled sea false.",
                "Bubbling en StackPanel"
            );
        }
    }
}