using Informatics.MauiDBClient.ViewModels;
    

namespace Informatics.MauiDBClient.Pages;

public partial class AddMemberPage : ContentPage
{
    public AddMemberPage(MemberViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}

