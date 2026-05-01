using HealthClaim360.Domain.Entities;

namespace HealthClaim360.Domain.Interfaces;

public interface IClaimRepository
{
    Task<Claim?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Claim?> GetByClaimNumberAsync(string claimNumber, CancellationToken cancellationToken = default);
    Task<IEnumerable<Claim>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<Claim>> GetByMemberIdAsync(string memberId, CancellationToken cancellationToken = default);
    Task<Claim> AddAsync(Claim claim, CancellationToken cancellationToken = default);
    Task<Claim> UpdateAsync(Claim claim, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}

public interface IKafkaProducer
{
    Task PublishAsync<T>(string topic, T message, CancellationToken cancellationToken = default);
}

public interface IUnitOfWork
{
    IClaimRepository Claims { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
