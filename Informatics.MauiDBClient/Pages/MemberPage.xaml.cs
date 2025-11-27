using Informatics.MauiDBClient.ViewModels;

namespace Informatics.MauiDBClient.Pages;

public partial class MemberPage : ContentPage
{
    public MemberPage(MemberViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        var viewModel = BindingContext as MemberViewModel;
        viewModel?.RefreshCommand.Execute(null);
    }
}



