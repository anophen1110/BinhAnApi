using FluentValidation.Results;
using System.Threading.Tasks;

namespace EA.NetDevPack.Data
{
    public interface IUnitOfWork
    {
        Task<bool> Commit();
        Task BeginAsync(CancellationToken ct = default);
        Task SaveChanges(CancellationToken ct = default);
        Task<ValidationResult> CommitAsync(CancellationToken ct = default);
        Task RollbackAsync();
    }
}