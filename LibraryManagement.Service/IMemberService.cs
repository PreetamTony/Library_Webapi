using LibraryManagement.Models;

namespace LibraryManagement.Service
{
    public interface IMemberService
    {
        Task AddMemberAsync(Member member);
        Task<Member?> GetMemberByIdAsync(int id);
        Task<IEnumerable<Member>> GetAllMembersAsync();
    }
}