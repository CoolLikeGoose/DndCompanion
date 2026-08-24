using DndCompanion.Application.Abstractions.Identity;
using DndCompanion.Application.Abstractions.Persistence;
using DndCompanion.Application.Features.Monsters.AddBestiaryEntry;
using DndCompanion.Application.Features.Monsters.AddMonster;
using Domain.Entities;
using Moq;

namespace DndCompanion.Application.Tests.Monsters;

public class AddMonsterServiceTests
{
    private readonly Mock<ISessionRepository> _sessionRepository = new();
    private readonly Mock<IBestiaryRepository> _bestiaryRepository = new();
    private readonly Mock<ICurrentUser> _currentUser = new();
    private readonly AddMonsterService _service;

    public AddMonsterServiceTests()
    {
        var addBestiaryEntryService = new AddBestiaryEntryService(_bestiaryRepository.Object);
        _service = new AddMonsterService(_sessionRepository.Object, addBestiaryEntryService, _currentUser.Object);

        _bestiaryRepository
            .Setup(x => x.GetBestiaryEntriesAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);
    }

    private static Session CreateSessionWithRepository(Mock<ISessionRepository> repo)
    {
        var session = Session.Create(Guid.NewGuid(), "Master");
        repo.Setup(x => x.FindByIdWithMonstersAsync(session.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(session);
        return session;
    }

    [Fact]
    public async Task Fails_WhenSessionNotFound()
    {
        _sessionRepository
            .Setup(x => x.FindByIdWithMonstersAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Session?)null);

        var result = await _service.ExecuteAsync(
            new AddMonsterCommand(Guid.NewGuid(), "Goblin", 10));

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task CreatesMonster_InDefaultBattle_WhenBattleIdNotProvided()
    {
        var session = CreateSessionWithRepository(_sessionRepository);

        var result = await _service.ExecuteAsync(new AddMonsterCommand(session.Id, "Goblin", 10));

        Assert.True(result.IsSuccess);
        Assert.Equal(session.DefaultBattleId, result.Monster!.BattleId);
    }

    [Fact]
    public async Task CreatesMonster_InSpecifiedBattle_WhenBattleIdProvided()
    {
        var session = CreateSessionWithRepository(_sessionRepository);
        var battle = session.AddBattle("Boss Fight");

        var result = await _service.ExecuteAsync(
            new AddMonsterCommand(session.Id, "Goblin", 10, BattleId: battle.BattleId));

        Assert.True(result.IsSuccess);
        Assert.Equal(battle.BattleId, result.Monster!.BattleId);
    }

    [Fact]
    public async Task Fails_WhenBattleIdNotFoundInSession()
    {
        var session = CreateSessionWithRepository(_sessionRepository);

        var result = await _service.ExecuteAsync(
            new AddMonsterCommand(session.Id, "Goblin", 10, BattleId: Guid.NewGuid()));

        Assert.False(result.IsSuccess);
        _sessionRepository.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task DoesNotLinkBestiary_WhenSaveToBestiaryFalse()
    {
        var session = CreateSessionWithRepository(_sessionRepository);

        var result = await _service.ExecuteAsync(
            new AddMonsterCommand(session.Id, "Goblin", 10, SaveToBestiary: false));

        Assert.Null(result.Monster!.BestiaryEntryId);
        _bestiaryRepository.Verify(x => x.AddToBestiaryAsync(It.IsAny<BestiaryEntry>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task DoesNotLinkBestiary_WhenSaveToBestiaryTrue_ButUserNotAuthenticated()
    {
        var session = CreateSessionWithRepository(_sessionRepository);
        _currentUser.Setup(x => x.UserId).Returns((Guid?)null);

        var result = await _service.ExecuteAsync(
            new AddMonsterCommand(session.Id, "Goblin", 10, SaveToBestiary: true));

        Assert.True(result.IsSuccess);
        Assert.Null(result.Monster!.BestiaryEntryId);
        _bestiaryRepository.Verify(x => x.AddToBestiaryAsync(It.IsAny<BestiaryEntry>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task LinksBestiaryEntry_WhenSaveToBestiaryTrue_AndUserAuthenticated()
    {
        var session = CreateSessionWithRepository(_sessionRepository);
        _currentUser.Setup(x => x.UserId).Returns(Guid.NewGuid());

        var result = await _service.ExecuteAsync(
            new AddMonsterCommand(session.Id, "Goblin", 10, SaveToBestiary: true));

        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Monster!.BestiaryEntryId);
        _bestiaryRepository.Verify(x => x.AddToBestiaryAsync(It.IsAny<BestiaryEntry>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CreatesMonster_WithoutBestiaryLink_WhenDuplicateNameExists()
    {
        var session = CreateSessionWithRepository(_sessionRepository);
        var masterId = Guid.NewGuid();
        _currentUser.Setup(x => x.UserId).Returns(masterId);

        var existingEntry = BestiaryEntry.Create(masterId, "Goblin", 10);
        _bestiaryRepository
            .Setup(x => x.GetBestiaryEntriesAsync(masterId, It.IsAny<CancellationToken>()))
            .ReturnsAsync([existingEntry]);

        var result = await _service.ExecuteAsync(
            new AddMonsterCommand(session.Id, "Goblin", 10, SaveToBestiary: true));

        Assert.True(result.IsSuccess);
        Assert.Null(result.Monster!.BestiaryEntryId);
    }

    [Fact]
    public async Task SavesSessionChanges_Once_WhenSuccessful()
    {
        var session = CreateSessionWithRepository(_sessionRepository);

        await _service.ExecuteAsync(new AddMonsterCommand(session.Id, "Goblin", 10));

        _sessionRepository.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}