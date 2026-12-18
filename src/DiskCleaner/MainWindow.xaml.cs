using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using DiskCleaner.Services;
using DiskCleaner.ViewModels;

namespace DiskCleaner;

public partial class MainWindow : Window
{
    private readonly MainViewModel viewModel;

    public MainWindow()
    {
        InitializeComponent();
        viewModel = new MainViewModel(ConfirmCleanup);
        DataContext = viewModel;
    }

    private bool ConfirmCleanup(int count, long bytes, string? filePath)
    {
        var dialog = new ConfirmCleanupWindow(count, bytes, filePath) { Owner = this };
        return dialog.ShowDialog() == true;
    }

    private void OnCategoryClick(object sender, RoutedEventArgs args)
    {
        // 鼠标直接勾选时，列表默认不会切换当前行，明细应跟随刚勾选的类别。
        if (sender is CheckBox { IsChecked: true, DataContext: CleanupGroupViewModel group }
            && DataContext is MainViewModel model)
        {
            model.SelectedGroup = group;
        }
    }

    private void OnLargeSelectionChanged(object sender, SelectionChangedEventArgs args)
    {
        if (ReferenceEquals(args.Source, LargeGrid) && DataContext is MainViewModel model)
        {
            model.SetLargeSelection(LargeGrid.SelectedItems.Cast<DiskFile>().ToArray());
        }
    }

    private void OnClosing(object? sender, CancelEventArgs args)
    {
        if (viewModel.IsCleaning)
        {
            args.Cancel = true;
            return;
        }

        if (viewModel.CancelScanCommand.CanExecute(null))
        {
            viewModel.CancelScanCommand.Execute(null);
        }
    }
}
