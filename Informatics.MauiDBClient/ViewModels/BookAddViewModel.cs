using CommunityToolkit.Mvvm.Input;
using Informatics.MauiDBClient.Interfaces;
using Informatics.MauiDBClient.Models;
using System.Text.RegularExpressions;

namespace Informatics.MauiDBClient.ViewModels;

public partial class BookAddViewModel : BaseViewModel
{
    private readonly IBookService _bookService;

    public Book NewBook { get; private set; } = new();

    public BookAddViewModel(IBookService bookService)
    {
        _bookService = bookService;
        Title = "Add Book";

        SaveBookCommand = new AsyncRelayCommand(SaveBookAsync);
        CancelCommand   = new AsyncRelayCommand(CancelAsync);
        ResetForm();
    }

    public IAsyncRelayCommand SaveBookCommand { get; }
    public IAsyncRelayCommand CancelCommand { get; }

    public void ResetForm()
    {
        NewBook = new Book();
        OnPropertyChanged(nameof(NewBook));
    }

    private async Task SaveBookAsync()
    {
        try
        {
            if (string.IsNullOrWhiteSpace(NewBook.BookCode))
            {
                await Shell.Current.DisplayAlert("Fel", "Book Code får inte vara tomt.", "OK");
                return;
            }
            if (!Regex.IsMatch(NewBook.BookCode, @"^B[0-9]{3}$"))
            {
                await Shell.Current.DisplayAlert("Fel", "Book Code måste vara i formatet B följt av 3 siffror, t.ex. B123.", "OK");
                return;
            }
            if (string.IsNullOrWhiteSpace(NewBook.Title))
            {
                await Shell.Current.DisplayAlert("Fel", "Title får inte vara tomt.", "OK");
                return;
            }
            if (string.IsNullOrWhiteSpace(NewBook.Author))
            {
                await Shell.Current.DisplayAlert("Fel", "Author får inte vara tomt.", "OK");
                return;
            }
            if (!Regex.IsMatch(NewBook.Author, @"^[A-Za-zÅÄÖåäö\s'-]+$"))
            {
                await Shell.Current.DisplayAlert("Fel", "Author får endast innehålla bokstäver och mellanslag.", "OK");
                return;
            }
            if (NewBook.PublishedYear is not null && 
                (NewBook.PublishedYear < 0 || NewBook.PublishedYear > DateTime.Now.Year))
            {
                await Shell.Current.DisplayAlert("Fel", "Ogiltigt publiceringsår.", "OK");
                return;
            }
            await _bookService.SaveBookAsync(NewBook);
            await Shell.Current.DisplayAlert("Success", "Book saved!", "OK");
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Error", ex.Message, "OK");
        }
    }

    private Task CancelAsync() => Shell.Current.GoToAsync("..");
}
