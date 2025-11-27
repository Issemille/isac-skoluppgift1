using Informatics.MauiDBClient.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Informatics.MauiDBClient.Interfaces
{
    public interface ILoanService
    {
        Task<IEnumerable<Loan>> GetLoansAsync();
        Task SaveLoanAsync(Loan loan);
        Task<bool> DeleteLoanByIdAsync(int loanId);
        
    }
}

