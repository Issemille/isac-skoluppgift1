using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Informatics.MauiDBClient.Interfaces;
using Informatics.MauiDBClient.Models;
using Microsoft.Maui.Controls;
using System.Text.RegularExpressions;

namespace Informatics.MauiDBClient.ViewModels;

public partial class LoanAddViewModel : BaseViewModel
{
    private readonly ILoanService _loanService;
    private readonly MemberViewModel _memberVM;
    private readonly BookViewModel _bookVM;

    public ObservableCollection<Member> Members => _memberVM.Members;
    public ObservableCollection<Book> Books => _bookVM.Books;

    [ObservableProperty] private Loan newLoan;
    [ObservableProperty] private Member? selectedMember;
    [ObservableProperty] private Book? selectedBook;

    public IAsyncRelayCommand SaveLoanCommand { get; }
    public IAsyncRelayCommand GoBackCommand { get; }

    public LoanAddViewModel(
        ILoanService loanService,
        MemberViewModel memberVM,
        BookViewModel bookVM)
    {
        _loanService = loanService;
        _memberVM = memberVM;
        _bookVM = bookVM;

        SaveLoanCommand = new AsyncRelayCommand(SaveLoanAsync);
        GoBackCommand = new AsyncRelayCommand(GoBackAsync);

        _ = InitializeAsync();
    }

    private async Task InitializeAsync()
    {
        if (Members.Count == 0)
            await _memberVM.RefreshCommand.ExecuteAsync(null);

        if (Books.Count == 0)
            await _bookVM.RefreshCommand.ExecuteAsync(null);

        ResetForm();
        OnPropertyChanged(nameof(Members));
        OnPropertyChanged(nameof(Books));
    }

    private void ResetForm()
    {
        NewLoan = new Loan
        {
            LoanDate = DateTime.Today,
            DueDate = DateTime.Today.AddDays(14)
        };
        SelectedMember = null;
        SelectedBook = null;
    }

    private async Task SaveLoanAsync()
    {
        try
        {
            if (string.IsNullOrWhiteSpace(NewLoan?.LoanNumber))
            {
                await Shell.Current.DisplayAlert("Fel", "Loan Number får inte vara tomt.", "OK");
                return;
            }
            if (!Regex.IsMatch(NewLoan.LoanNumber, @"^L[0-9]{3}$"))
            {
                await Shell.Current.DisplayAlert("Fel", "Loan Number måste vara i formatet L följt av 3 siffror, t.ex. L123.", "OK");
                return;
            }
            if (!Regex.IsMatch(NewLoan.LoanNumber, @"^[A-Za-z0-9\-]+$"))
            {
                await Shell.Current.DisplayAlert("Fel", "Loan Number får bara innehålla bokstäver, siffror och '-'.", "OK");
                return;
            }
            if (SelectedMember is null)
            {
                await Shell.Current.DisplayAlert("Fel", "Du måste välja en medlem.", "OK");
                return;
            }
            if (SelectedBook is null)
            {
                await Shell.Current.DisplayAlert("Fel", "Du måste välja en bok.", "OK");
                return;
            }
            if (NewLoan.DueDate < NewLoan.LoanDate)
            {
                await Shell.Current.DisplayAlert("Fel", "Due Date får inte vara före Loan Date.", "OK");
                return;
            }

            NewLoan.MemberId = SelectedMember.Id;
            NewLoan.BookId = SelectedBook.Id;

            await _loanService.SaveLoanAsync(NewLoan);
            await Shell.Current.DisplayAlert("Klart", "Lånet sparades.", "OK");
            await GoBackAsync();
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Fel vid sparande", ex.Message, "OK");
        }
    }

    private Task GoBackAsync() =>
        Shell.Current.GoToAsync("..");
}


