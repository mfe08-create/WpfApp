using System.Windows;
using System.Windows.Controls;

namespace WpfApp2
{
    public partial class MainWindow : Window
    {
        private MainViewModel _viewModel;

        public MainWindow()
        {
            InitializeComponent();
            _viewModel = new MainViewModel();
            DataContext = _viewModel;
        }

        private void Filter_Checked(object sender, RoutedEventArgs e)
        {
            if (DataContext is MainViewModel viewModel)
            {
                if (sender is RadioButton radioButton)
                {
                    switch (radioButton.Name)
                    {
                        case "AllFilter":
                            viewModel.SetFilter(MainViewModel.FilterType.All);
                            break;
                        case "PurchasedFilter":
                            viewModel.SetFilter(MainViewModel.FilterType.Purchased);
                            break;
                        case "NotPurchasedFilter":
                            viewModel.SetFilter(MainViewModel.FilterType.NotPurchased);
                            break;
                    }
                }
            }
        }
    }
}
