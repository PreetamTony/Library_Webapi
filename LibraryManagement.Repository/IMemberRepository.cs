using LibraryManagement.Models;

namespace LibraryManagement.Repository
{
    public interface IMemberRepository
    {
        Task AddMemberAsync(Member member);
        Task<Member?> GetMemberByIdAsync(int id);
        Task<IEnumerable<Member>> GetAllMembersAsync();
    }
}