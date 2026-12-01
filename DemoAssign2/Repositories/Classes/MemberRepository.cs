using DemoAssign2.Context;
using DemoAssign2.Enteties;
using DemoAssign2.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;


namespace DemoAssign2.Repositories.Classes
{
    public class MemberRepository:IMemberRepository
    {
        private readonly GymDbContext _dbcontext;

        public MemberRepository(GymDbContext dbcontext)
        {
            _dbcontext = dbcontext;
        }

        public async Task<Member?> FirstOrDefaultAsync(Expression<Func<Member, bool>> predicate, bool tracking = false, CancellationToken ct = default)
        {
            IQueryable<Member> query = tracking ? _dbcontext.Members : _dbcontext.Members.AsNoTracking();
            return await query.FirstOrDefaultAsync(predicate, ct);
        }

        public async Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default)
        {
            return await _dbcontext.Members.AsNoTracking().ToListAsync(ct);
        }

        public async Task<Member?> GetMemberWithCurrentOrUpcomingMembershipAsync(int memberId, DateTime now, CancellationToken ct = default)
        {
            return await _dbcontext.Members
                .AsNoTracking()
                .Include(m => m.MemberSubscriptions
                    .Where(ms => ms.EndDate > now)
                    .OrderBy(ms => ms.StartDate)
                    .Take(1))
                    .ThenInclude(ms => ms.Plan)
                .FirstOrDefaultAsync(m => m.Id == memberId, ct);
        }
    }
}
