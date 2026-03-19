using System.Windows.Controls;
using PlayDeployAssistant.ViewModels.Pages;

namespace PlayDeployAssistant.Views.Pages;

public partial class ManualPage : Page
{
    public ManualPage(ManualViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
