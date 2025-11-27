using Informatics.MauiDBClient.ViewModels;

namespace Informatics.MauiDBClient.Pages;

public partial class LoanPage : ContentPage
{
    public LoanPage(LoanViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        var vm = BindingContext as LoanViewModel;
        vm?.RefreshCommand.Execute(null);
    }
}
