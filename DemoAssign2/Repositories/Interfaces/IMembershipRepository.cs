using DemoAssign2.Enteties;
using System.Linq.Expressions;

namespace DemoAssign2.Repositories.Interfaces
{
    public interface IMembershipRepository
    {
        Task<bool> AnyAsync(Expression<Func<MemberShip,bool>> predicate,CancellationToken ct=default);
    }
}
