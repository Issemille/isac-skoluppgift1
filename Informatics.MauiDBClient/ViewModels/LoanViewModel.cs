using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.Input;
using Informatics.MauiDBClient.Interfaces;
using Informatics.MauiDBClient.Models;
using Informatics.MauiDBClient.Pages;
using Microsoft.Maui.Controls;

namespace Informatics.MauiDBClient.ViewModels;

public partial class LoanViewModel : BaseViewModel
{
    private readonly ILoanService _loanService;
    private readonly MemberViewModel _memberVM;
    private readonly BookViewModel _bookVM;

    public ObservableCollection<Loan> Loans { get; } = new();

    public IAsyncRelayCommand RefreshCommand { get; }
    public IAsyncRelayCommand OpenAddLoanCommand { get; }
    public IAsyncRelayCommand<int> DeleteLoanCommand { get; }

    public LoanViewModel(
        ILoanService loanService,
        MemberViewModel memberVM,
        BookViewModel bookVM)
    {
        _loanService = loanService;
        _memberVM = memberVM;
        _bookVM = bookVM;

        RefreshCommand = new AsyncRelayCommand(LoadLoansAsync);
        OpenAddLoanCommand = new AsyncRelayCommand(OpenAddLoanAsync);
        DeleteLoanCommand = new AsyncRelayCommand<int>(DeleteLoanAsync);
    }

    private async Task LoadLoansAsync()
    {
        if (IsBusy) return;
        try
        {
            IsBusy = true;
            Loans.Clear();

            var loans = await _loanService.GetLoansAsync();

            if (_memberVM.Members.Count == 0)
                await _memberVM.RefreshCommand.ExecuteAsync(null);
            if (_bookVM.Books.Count == 0)
                await _bookVM.RefreshCommand.ExecuteAsync(null);

            var memberLookup = _memberVM.Members.ToDictionary(m => m.Id);
            var bookLookup = _bookVM.Books.ToDictionary(b => b.Id);

            foreach (var loan in loans)
            {
                loan.MemberName = memberLookup.TryGetValue(loan.MemberId, out var m)
                    ? m.FullName : "(Unknown Member)";
                loan.BookTitle = bookLookup.TryGetValue(loan.BookId, out var b)
                    ? b.Title : "(Unknown Book)";
                Loans.Add(loan);
            }
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Fel vid hämtning", ex.Message, "OK");
        }
        finally
        {
            IsBusy = false;
        }
    }

    private Task OpenAddLoanAsync() =>
        Shell.Current.GoToAsync(nameof(AddLoanPage));

    private async Task DeleteLoanAsync(int loanId)
    {
        try
        {
            var confirm = await Shell.Current.DisplayAlert(
                "Ta bort lån",
                "Är du säker på att du vill ta bort detta lån?",
                "Ja", "Nej");

            if (!confirm) return;

            var success = await _loanService.DeleteLoanByIdAsync(loanId);
            if (!success)
                await Shell.Current.DisplayAlert("Fel", "Lånet kunde inte raderas.", "OK");

            await LoadLoansAsync();
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Fel vid radering", ex.Message, "OK");
        }
    }
}









