using Dapper;
using HealthClaim360.Domain.Entities;
using HealthClaim360.Domain.Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace HealthClaim360.Infrastructure.Repositories;

public class ClaimRepository : IClaimRepository
{
    private readonly ClaimDbContext _context;
    private readonly string _connectionString;

    public ClaimRepository(ClaimDbContext context, IConfiguration configuration)
    {
        _context = context;
        _connectionString = configuration.GetConnectionString("DefaultConnection")!;
    }

    public async Task<Claim?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => await _context.Claims.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

    public async Task<Claim?> GetByClaimNumberAsync(string claimNumber, CancellationToken cancellationToken = default)
        => await _context.Claims.FirstOrDefaultAsync(c => c.ClaimNumber == claimNumber, cancellationToken);

    public async Task<IEnumerable<Claim>> GetAllAsync(CancellationToken cancellationToken = default)
        => await _context.Claims.OrderByDescending(c => c.SubmittedDate).ToListAsync(cancellationToken);

    public async Task<IEnumerable<Claim>> GetByMemberIdAsync(string memberId, CancellationToken cancellationToken = default)
    {
        // Using Dapper for complex queries — performance optimized
        using var connection = new SqlConnection(_connectionString);
        var sql = @"SELECT * FROM Claims 
                    WHERE MemberId = @MemberId 
                    ORDER BY SubmittedDate DESC";
        var result = await connection.QueryAsync<Claim>(sql, new { MemberId = memberId });
        return result;
    }

    public async Task<Claim> AddAsync(Claim claim, CancellationToken cancellationToken = default)
    {
        await _context.Claims.AddAsync(claim, cancellationToken);
        return claim;
    }

    public async Task<Claim> UpdateAsync(Claim claim, CancellationToken cancellationToken = default)
    {
        _context.Claims.Update(claim);
        return await Task.FromResult(claim);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var claim = await GetByIdAsync(id, cancellationToken);
        if (claim is null) return false;
        _context.Claims.Remove(claim);
        return true;
    }
}

public class UnitOfWork : IUnitOfWork
{
    private readonly ClaimDbContext _context;
    public IClaimRepository Claims { get; }

    public UnitOfWork(ClaimDbContext context, IClaimRepository claimRepository)
    {
        _context = context;
        Claims = claimRepository;
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => await _context.SaveChangesAsync(cancellationToken);
}
