using System.Windows;
using ReflectionInvoker.App.ViewModels;

namespace ReflectionInvoker.App
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new InvokerViewModel();
        }
    }
}
