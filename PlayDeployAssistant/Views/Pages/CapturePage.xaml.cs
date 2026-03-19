using System.Windows.Controls;
using PlayDeployAssistant.ViewModels.Pages;

namespace PlayDeployAssistant.Views.Pages;

public partial class CapturePage : Page
{
    public CapturePage(CaptureViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
