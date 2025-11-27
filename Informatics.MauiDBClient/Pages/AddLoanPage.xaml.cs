using Informatics.MauiDBClient.ViewModels;

namespace Informatics.MauiDBClient.Pages;

public partial class AddLoanPage : ContentPage
{
    public AddLoanPage(LoanAddViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
