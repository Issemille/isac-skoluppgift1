using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Informatics.MauiDBClient.Contexts;
using Informatics.MauiDBClient.Interfaces;
using Informatics.MauiDBClient.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Informatics.MauiDBClient.Services
{
    public class MemberService : IMemberService
    {
        private readonly LibraryContext _context;

        private const string SpMemberDeleteByNo = "[Library].[spMember_DeleteByNo]";
        private const string SpMemberGetAll     = "[Library].[spMember_GetAll]";
        private const string SpMemberGetByNo    = "[Library].[spMember_GetByNo]";
        private const string SpMemberSave       = "[Library].[spMember_Save]";

        public MemberService(LibraryContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<IEnumerable<Member>> GetMembersAsync()
        {
            try
            {
                return await _context.Members
                    .FromSqlRaw($"EXEC {SpMemberGetAll}")
                    .AsNoTracking()
                    .ToListAsync()
                    .ConfigureAwait(false);
            }
            catch (SqlException ex)
            {
                throw new InvalidOperationException("Fel vid hämtning av medlemmar (SQL-fel).", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Oväntat fel vid hämtning av medlemmar.", ex);
            }
        }

        public async Task<Member?> GetMemberByNoAsync(string memberNo)
        {
            try
            {
                return (await _context.Members
                        .FromSqlInterpolated($"EXEC {SpMemberGetByNo} @MemberNo={memberNo}")
                        .AsNoTracking()
                        .ToListAsync()
                        .ConfigureAwait(false))
                    .FirstOrDefault();
            }
            catch (SqlException ex)
            {
                throw new InvalidOperationException("Fel vid hämtning av medlem (SQL-fel).", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Oväntat fel vid hämtning av medlem.", ex);
            }
        }

        public async Task SaveMemberAsync(Member member)
        {
            if (member is null)
                throw new ArgumentNullException(nameof(member));
            if (string.IsNullOrWhiteSpace(member.MemberNo))
                throw new ArgumentException("MemberNo får inte vara tomt.", nameof(member.MemberNo));
            if (string.IsNullOrWhiteSpace(member.Email))
                throw new ArgumentException("Email får inte vara tomt.", nameof(member.Email));

            int? memberIdParam = member.Id > 0 ? member.Id : (int?)null;

            try
            {
                await _context.Database.ExecuteSqlInterpolatedAsync($@"
                    EXEC {SpMemberSave}
                        @MemberID={memberIdParam},
                        @MemberNo={member.MemberNo},
                        @FullName={member.FullName},
                        @Email={member.Email},
                        @Phone={member.Phone}
                ").ConfigureAwait(false);
            }
            catch (SqlException ex) when (ex.Number == 52001)
            {
                throw new InvalidOperationException("MemberNo måste vara unikt.", ex);
            }
            catch (SqlException ex) when (ex.Number == 52002)
            {
                throw new InvalidOperationException("Email måste vara unikt.", ex);
            }
            catch (SqlException ex)
            {
                throw new InvalidOperationException($"Fel vid sparande av medlem (SQL-fel): {ex.Message}", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Oväntat fel vid sparande av medlem.", ex);
            }
        }

        public async Task<bool> DeleteMemberByNoAsync(string memberNo)
        {
            try
            {
                await _context.Database
                    .ExecuteSqlInterpolatedAsync($"EXEC {SpMemberDeleteByNo} @MemberNo={memberNo}")
                    .ConfigureAwait(false);
                return true;
            }
            catch (SqlException ex) when (ex.Number == 52005)
            {
                return false;
            }
            catch (SqlException ex)
            {
                throw new InvalidOperationException($"Fel vid borttagning av medlem (SQL-fel): {ex.Message}", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Oväntat fel vid borttagning av medlem.", ex);
            }
        }
    }
}



