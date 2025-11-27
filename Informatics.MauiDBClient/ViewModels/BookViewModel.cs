using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.Input;
using Informatics.MauiDBClient.Interfaces;
using Informatics.MauiDBClient.Models;
using Informatics.MauiDBClient.Pages;

namespace Informatics.MauiDBClient.ViewModels;

public partial class BookViewModel : BaseViewModel
{
    private readonly IBookService _bookService;

    public ObservableCollection<Book> Books { get; } = new();

    public BookViewModel(IBookService bookService)
    {
        _bookService = bookService;
        Title = "Books";

        RefreshCommand         = new AsyncRelayCommand(LoadBooksAsync);
        OpenBookDetailsCommand = new AsyncRelayCommand<int>(OpenBookDetailsAsync);
        OpenAddBookCommand     = new AsyncRelayCommand(OpenAddBookAsync);
        DeleteBookCommand      = new AsyncRelayCommand<string>(DeleteBookAsync);
    }

    public IAsyncRelayCommand RefreshCommand { get; }
    public IAsyncRelayCommand<int> OpenBookDetailsCommand { get; }
    public IAsyncRelayCommand OpenAddBookCommand { get; }
    public IAsyncRelayCommand<string> DeleteBookCommand { get; }

    public async Task LoadBooksAsync()
    {
        if (IsBusy) return;
        try
        {
            IsBusy = true;
            var books = await _bookService.GetBooksAsync();
            Books.Clear();
            foreach (var b in books) Books.Add(b);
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

    private Task OpenAddBookAsync() =>
        Shell.Current.GoToAsync(nameof(AddBookPage));

    private Task OpenBookDetailsAsync(int bookId) =>
        Shell.Current.GoToAsync($"{nameof(BookPage)}?bookId={bookId}");

    private async Task DeleteBookAsync(string bookCode)
    {
        if (string.IsNullOrWhiteSpace(bookCode)) return;

        try
        {
            var confirm = await Shell.Current.DisplayAlert(
                "Ta bort bok",
                "Är du säker på att du vill ta bort denna bok?",
                "Ja", "Nej");
            if (!confirm) return;

            await _bookService.DeleteBookByCodeAsync(bookCode);
            await LoadBooksAsync();
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert(
                "Fel vid radering",
                ex.Message,
                "OK");
        }
    }
}




