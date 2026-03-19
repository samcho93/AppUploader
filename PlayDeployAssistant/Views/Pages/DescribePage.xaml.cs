using System.Windows.Controls;
using PlayDeployAssistant.ViewModels.Pages;

namespace PlayDeployAssistant.Views.Pages;

public partial class DescribePage : Page
{
    public DescribePage(DescribeViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
