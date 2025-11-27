using Informatics.MauiDBClient.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Informatics.MauiDBClient.Interfaces
{
    public interface IBookService
    {
        Task<IEnumerable<Book>> GetBooksAsync();                                          
        
        Task<Book?> GetBookByCodeAsync(string bookCode);             
        
        Task SaveBookAsync(Book book);             
        
        Task DeleteBookByCodeAsync(String bookCode);                      
        
        Task<bool> AdjustAvailableCopiesAsync(int bookId, int delta);
    }
}
