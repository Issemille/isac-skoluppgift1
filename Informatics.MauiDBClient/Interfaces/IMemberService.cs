using Informatics.MauiDBClient.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Informatics.MauiDBClient.Interfaces
{
    public interface IMemberService
    {
        Task<IEnumerable<Member>> GetMembersAsync();
        Task<Member?> GetMemberByNoAsync(string memberNo);
        Task SaveMemberAsync(Member member);          
        Task<bool> DeleteMemberByNoAsync(string memberNo);
    }
}

