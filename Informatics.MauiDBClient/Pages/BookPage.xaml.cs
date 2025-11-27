using Informatics.MauiDBClient.ViewModels;

namespace Informatics.MauiDBClient.Pages;

public partial class BookPage : ContentPage
{
    public BookPage(BookViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        (BindingContext as BookViewModel)?.RefreshCommand.Execute(null);
    }
}
