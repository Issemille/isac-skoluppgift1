using Informatics.MauiDBClient.Pages;

namespace Informatics.MauiDBClient;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();

		Routing.RegisterRoute(nameof(AddMemberPage), typeof(AddMemberPage));
		Routing.RegisterRoute(nameof(AddBookPage), typeof(AddBookPage));
		Routing.RegisterRoute(nameof(AddLoanPage), typeof(AddLoanPage));
		Routing.RegisterRoute(nameof(MemberDetailsPage), typeof(MemberDetailsPage));

	}
}
