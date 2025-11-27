using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Informatics.MauiDBClient.Contexts;
using Informatics.MauiDBClient.Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Informatics.MauiDBClient.Models;

namespace Informatics.MauiDBClient.Services
{
    public class LoanService : ILoanService
    {
        private readonly LibraryContext _context;

        private const string SpLoanDeleteById = "[Library].[spLoan_DeleteById]";
        private const string SpLoanGetAll     = "[Library].[spLoan_GetAll]";
        private const string SpLoanSave       = "[Library].[spLoan_Save]";

        public LoanService(LibraryContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<bool> DeleteLoanByIdAsync(int loanId)
        {
            try
            {
                await _context.Database
                    .ExecuteSqlInterpolatedAsync($"EXEC {SpLoanDeleteById} @LoanID={loanId}")
                    .ConfigureAwait(false);

                return true;
            }
            catch (SqlException ex) when (ex.Number == 53006)
            {
                throw new InvalidOperationException("Lånet kunde inte hittas (LoanID ogiltigt).", ex);
            }
            catch (SqlException ex)
            {
                throw new InvalidOperationException($"Fel vid borttagning av lån (SQL-fel): {ex.Message}", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Oväntat fel vid borttagning av lån.", ex);
            }
        }

        public async Task<IEnumerable<Loan>> GetLoansAsync()
        {
            try
            {
                var loans = await _context.Loans
                    .FromSqlRaw($"EXEC {SpLoanGetAll}")
                    .AsNoTracking()
                    .ToListAsync()
                    .ConfigureAwait(false);

                return loans;
            }
            catch (SqlException ex)
            {
                throw new InvalidOperationException($"Fel vid hämtning av lån (SQL-fel): {ex.Message}", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Oväntat fel vid hämtning av lån.", ex);
            }
        }

        public async Task SaveLoanAsync(Loan loan)
        {
            if (loan is null)
                throw new ArgumentNullException(nameof(loan));

            if (string.IsNullOrWhiteSpace(loan.LoanNumber))
                throw new ArgumentException("LoanNumber får inte vara tomt.", nameof(loan.LoanNumber));

            try
            {
                await _context.Database.ExecuteSqlInterpolatedAsync($@"
                    EXEC {SpLoanSave}
                        @LoanNumber={loan.LoanNumber},
                        @MemberID={loan.MemberId},
                        @BookID={loan.BookId},
                        @LoanDate={loan.LoanDate},
                        @DueDate={loan.DueDate}
                ").ConfigureAwait(false);
            }
            catch (SqlException ex) when (ex.Number == 53001)
            {
                throw new InvalidOperationException("DueDate måste vara samma som eller senare än LoanDate.", ex);
            }
            catch (SqlException ex) when (ex.Number == 53003)
            {
                throw new InvalidOperationException("Medlemmen kunde inte hittas i DB2.", ex);
            }
            catch (SqlException ex) when (ex.Number == 53004)
            {
                throw new InvalidOperationException("Boken kunde inte hittas i DB1.", ex);
            }
            catch (SqlException ex) when (ex.Number == 51000)
            {
                throw new InvalidOperationException("Denna medlem har redan lånat denna bok.", ex);
            }
            catch (SqlException ex)
            {
                throw new InvalidOperationException($"Fel vid sparande av lån (SQL-fel): {ex.Message}", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Oväntat fel vid sparande av lån.", ex);
            }

        }
    }
}


