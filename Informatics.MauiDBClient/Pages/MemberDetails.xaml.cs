using Microsoft.Maui.Controls;
using Informatics.MauiDBClient.ViewModels;

namespace Informatics.MauiDBClient.Pages;

[QueryProperty(nameof(MemberNo), "memberNo")]
public partial class MemberDetailsPage : ContentPage
{
    private readonly MemberDetailsViewModel _viewModel;

    public string? MemberNo { get; set; }

    public MemberDetailsPage(MemberDetailsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        var code = string.IsNullOrWhiteSpace(MemberNo) ? string.Empty : MemberNo;
        try
        {
            await _viewModel.LoadMemberAsync(code);
        }
        catch (Exception ex)
        {
            await DisplayAlert("Fel", ex.Message, "OK");
        }
    }
}







