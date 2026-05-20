using LibraryManagement.Models;
using LibraryManagement.Repository;

namespace LibraryManagement.Service
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;

        public MemberService(IMemberRepository memberRepository)
        {
            _memberRepository = memberRepository;
        }

        public async Task AddMemberAsync(Member member)
        {
            if (string.IsNullOrWhiteSpace(member.FullName))
            {
                throw new ArgumentException("Member full name should not be empty.");
            }
            if (string.IsNullOrWhiteSpace(member.Email))
            {
                throw new ArgumentException("Email should not be empty.");
            }
            if (string.IsNullOrWhiteSpace(member.PhoneNumber))
            {
                throw new ArgumentException("Phone number should not be empty.");
            }

            await _memberRepository.AddMemberAsync(member);
        }

        public async Task<Member?> GetMemberByIdAsync(int id)
        {
            var member = await _memberRepository.GetMemberByIdAsync(id);
            
            if (member == null)
            {
                throw new KeyNotFoundException($"Member with ID {id} not found.");
            }

            return member;
        }
        public async Task<IEnumerable<Member>> GetAllMembersAsync()
        {
            return await _memberRepository.GetAllMembersAsync();
        }
    }
}