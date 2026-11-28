using SSO.Domain.Interfaces;
using SSO.Domain.Models;

namespace SSO.Domain.Management.Interfaces
{
    public interface IUserRepository : IRepository<ApplicationUser>, IRangeRepository<ApplicationUser>
    {
        Task<ApplicationUser> GetByUsername(string username);

        Task ChangePassword(ApplicationUser applicationUser, string password, ApplicationUser? author = null, object? args = null);

        Task<IEnumerable<Application>> GetApplications(Guid userId, Guid? realmId);

        Task<IEnumerable<Group>> GetGroups(Guid userId, Guid? realmId);

        Task<IEnumerable<Realm>> GetRealms(Guid userId);
    }
}
