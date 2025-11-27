using Informatics.MauiDBClient.ViewModels;

namespace Informatics.MauiDBClient.Pages;

public partial class AddBookPage : ContentPage
{
	public AddBookPage(BookAddViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
	}
}