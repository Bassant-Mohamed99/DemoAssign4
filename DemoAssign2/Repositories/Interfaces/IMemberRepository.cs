using DemoAssign2.Enteties;
using System.Linq.Expressions;

namespace DemoAssign2.Repositories.Interfaces
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default);
        Task<Member?> FirstOrDefaultAsync(Expression<Func<Member, bool>> predicate,bool tracking =false,CancellationToken ct=default);
        Task<Member?> GetMemberWithCurrentOrUpcomingMembershipAsync(int memberId,DateTime now, CancellationToken ct = default);

    }
}
