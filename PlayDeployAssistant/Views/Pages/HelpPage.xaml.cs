using System.Windows;
using System.Windows.Controls;
using PlayDeployAssistant.ViewModels.Pages;

namespace PlayDeployAssistant.Views.Pages;

public partial class HelpPage : Page
{
    public HelpPage(HelpViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;

        TocList.SelectionChanged += TocList_SelectionChanged;
    }

    private void TocList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (TocList.SelectedItem is not ListBoxItem item) return;

        var targetName = item.Tag?.ToString();
        if (targetName == null) return;

        var target = (FrameworkElement?)FindName(targetName);
        target?.BringIntoView();
    }
}
