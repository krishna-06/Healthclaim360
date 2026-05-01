using HealthClaim360.Application.Claims.Commands;
using HealthClaim360.Application.Claims.Handlers;
using HealthClaim360.Application.Claims.Queries;
using HealthClaim360.Domain.Entities;
using HealthClaim360.Domain.Enums;
using HealthClaim360.Domain.Interfaces;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace HealthClaim360.UnitTests;

public class ClaimHandlerTests
{
    private readonly Mock<IUnitOfWork> _mockUnitOfWork;
    private readonly Mock<IClaimRepository> _mockClaimRepo;
    private readonly Mock<IKafkaProducer> _mockKafka;
    private readonly Mock<ILogger<SubmitClaimHandler>> _mockLogger;
    private readonly Mock<ILogger<UpdateClaimStatusHandler>> _mockUpdateLogger;

    public ClaimHandlerTests()
    {
        _mockClaimRepo = new Mock<IClaimRepository>();
        _mockUnitOfWork = new Mock<IUnitOfWork>();
        _mockKafka = new Mock<IKafkaProducer>();
        _mockLogger = new Mock<ILogger<SubmitClaimHandler>>();
        _mockUpdateLogger = new Mock<ILogger<UpdateClaimStatusHandler>>();

        _mockUnitOfWork.Setup(u => u.Claims).Returns(_mockClaimRepo.Object);
        _mockUnitOfWork.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
    }

    [Fact]
    public async Task SubmitClaim_ValidRequest_ReturnsSuccess()
    {
        // Arrange
        var command = new SubmitClaimCommand(
            "MEM-001", "PRV-001", "J06.9", "99213",
            250.00m, DateTime.UtcNow.AddDays(-1), "test-user"
        );

        _mockClaimRepo.Setup(r => r.AddAsync(It.IsAny<Claim>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Claim c, CancellationToken _) => c);

        _mockKafka.Setup(k => k.PublishAsync(It.IsAny<string>(), It.IsAny<object>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var handler = new SubmitClaimHandler(_mockUnitOfWork.Object, _mockKafka.Object, _mockLogger.Object);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.True(result.Success);
        Assert.NotNull(result.Data);
        Assert.StartsWith("CLM-", result.Data.ClaimNumber);
        Assert.Equal("MEM-001", result.Data.MemberId);
        Assert.Equal(ClaimStatus.Submitted, result.Data.Status);
    }

    [Fact]
    public async Task GetClaimById_ExistingClaim_ReturnsClaimDto()
    {
        // Arrange
        var claimId = Guid.NewGuid();
        var claim = new Claim
        {
            Id = claimId,
            ClaimNumber = "CLM-TEST-001",
            MemberId = "MEM-001",
            ProviderId = "PRV-001",
            DiagnosisCode = "J06.9",
            ProcedureCode = "99213",
            ClaimAmount = 250m,
            Status = ClaimStatus.Approved
        };

        _mockClaimRepo.Setup(r => r.GetByIdAsync(claimId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(claim);

        var handler = new GetClaimByIdHandler(_mockUnitOfWork.Object);

        // Act
        var result = await handler.Handle(new GetClaimByIdQuery(claimId), CancellationToken.None);

        // Assert
        Assert.True(result.Success);
        Assert.Equal(claimId, result.Data!.Id);
        Assert.Equal("CLM-TEST-001", result.Data.ClaimNumber);
    }

    [Fact]
    public async Task GetClaimById_NonExistentClaim_ReturnsFailure()
    {
        // Arrange
        _mockClaimRepo.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Claim?)null);

        var handler = new GetClaimByIdHandler(_mockUnitOfWork.Object);

        // Act
        var result = await handler.Handle(new GetClaimByIdQuery(Guid.NewGuid()), CancellationToken.None);

        // Assert
        Assert.False(result.Success);
        Assert.Equal("Claim not found", result.Message);
    }

    [Fact]
    public async Task UpdateClaimStatus_ValidClaim_PublishesToKafka()
    {
        // Arrange
        var claimId = Guid.NewGuid();
        var claim = new Claim { Id = claimId, ClaimNumber = "CLM-TEST-002", Status = ClaimStatus.Submitted };

        _mockClaimRepo.Setup(r => r.GetByIdAsync(claimId, It.IsAny<CancellationToken>())).ReturnsAsync(claim);
        _mockClaimRepo.Setup(r => r.UpdateAsync(It.IsAny<Claim>(), It.IsAny<CancellationToken>())).ReturnsAsync(claim);
        _mockKafka.Setup(k => k.PublishAsync(It.IsAny<string>(), It.IsAny<object>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var handler = new UpdateClaimStatusHandler(_mockUnitOfWork.Object, _mockKafka.Object, _mockUpdateLogger.Object);

        // Act
        var result = await handler.Handle(
            new UpdateClaimStatusCommand(claimId, ClaimStatus.Approved, 200m, null, "admin"),
            CancellationToken.None);

        // Assert
        Assert.True(result.Success);
        Assert.Equal(ClaimStatus.Approved, result.Data!.Status);
        _mockKafka.Verify(k => k.PublishAsync("claims-status-updated", It.IsAny<object>(), It.IsAny<CancellationToken>()), Times.Once);
    }
}
