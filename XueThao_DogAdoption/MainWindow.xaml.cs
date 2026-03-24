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

namespace XueThao_DogAdoption
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        
        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnPick_Click(object sender, RoutedEventArgs e)
        {
            DogAdoption_Checkout dogAdoption_Checkout = new DogAdoption_Checkout(); //open the checkout window

            this.Visibility = Visibility.Hidden; //hide the main window

            dogAdoption_Checkout.ShowDialog(); //show the checkout window dialog

            MessageBox.Show("Thank you for adopting a dog!"); //show a message box to thank the user for adopting a dog
            this.Visibility = Visibility.Visible; //show the main window again

        }
    }
}