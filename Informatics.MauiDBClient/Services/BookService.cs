using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Informatics.MauiDBClient.Contexts;
using Informatics.MauiDBClient.Interfaces;
using Informatics.MauiDBClient.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;

namespace Informatics.MauiDBClient.Services
{
    public class BookService : IBookService
    {
        private readonly LibraryContext _context;

        private const string SpGetAll        = "[Library].[GetBooks]";
        private const string SpGetByCode     = "[Library].[GetByCode]";
        private const string SpSave          = "[Library].[Books_Save]";
        private const string SpDeleteByCode  = "[Library].[spBook_DeleteByCode]";
        private const string SpAdjustAvail   = "[Library].[BookAdjustAvailable]";

        public BookService(LibraryContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<IEnumerable<Book>> GetBooksAsync()
        {
            try
            {
                return await _context.Books
                    .FromSqlRaw($"EXEC {SpGetAll}")
                    .AsNoTracking()
                    .ToListAsync()
                    .ConfigureAwait(false);
            }
            catch (SqlException ex)
            {
                throw new InvalidOperationException("Fel vid hämtning av böcker (SQL-fel).", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Ov�ntat fel vid hämtning av böcker.", ex);
            }
        }

        public async Task<Book?> GetBookByCodeAsync(string bookCode)
        {
            try
            {
                return await _context.Books
                    .FromSqlInterpolated($"EXEC {SpGetByCode} @BookCode={bookCode}")
                    .AsNoTracking()
                    .FirstOrDefaultAsync()
                    .ConfigureAwait(false);
            }
            catch (SqlException ex)
            {
                throw new InvalidOperationException("Fel vid hämtning av bok från databasen (SQL-fel).", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Ov�ntat fel vid hämtning av bok.", ex);
            }
        }

        public async Task SaveBookAsync(Book book)
        {
            if (book is null) throw new ArgumentNullException(nameof(book));

            try
            {
                await _context.Database.ExecuteSqlInterpolatedAsync($@"
                    EXEC {SpSave}
                        @BookCode={book.BookCode},
                        @Title={book.Title},
                        @Author={book.Author},
                        @PublishedYear={book.PublishedYear},
                        @AvailableCopies={book.AvailableCopies}
                ");
            }
            catch (SqlException ex)
            {
                throw new InvalidOperationException("Fel vid sparande av bok (SQL-fel).", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Ov�ntat fel vid sparande av bok.", ex);
            }
        }

        public async Task DeleteBookByCodeAsync(string bookCode)
        {
            if (string.IsNullOrWhiteSpace(bookCode))
                throw new ArgumentException("BookCode får inte vara tomt.", nameof(bookCode));

            try
            {
                await _context.Database
                    .ExecuteSqlInterpolatedAsync($"EXEC {SpDeleteByCode} @BookCode={bookCode}")
                    .ConfigureAwait(false);
            }
            catch (SqlException ex)
            {
                throw new InvalidOperationException($"Fel vid borttagning av bok: {ex.Message}", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Ov�ntat fel vid borttagning av bok.", ex);
            }
        }

        public async Task<bool> AdjustAvailableCopiesAsync(int bookId, int delta)
        {
            try
            {
                var updated = await _context.Books
                    .FromSqlInterpolated($@"EXEC {SpAdjustAvail} @BookID={bookId}, @Delta={delta}")
                    .AsNoTracking()
                    .FirstOrDefaultAsync()
                    .ConfigureAwait(false);

                return updated is not null;
            }
            catch (SqlException ex)
            {
                throw new InvalidOperationException($"Fel vid uppdatering av AvailableCopies: {ex.Message}", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Ov�ntat fel vid uppdatering av tillgängliga kopior.", ex);
            }
        }
    }
}




