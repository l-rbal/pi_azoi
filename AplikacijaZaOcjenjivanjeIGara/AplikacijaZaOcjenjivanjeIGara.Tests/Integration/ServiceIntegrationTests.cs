using AplikacijaZaOcjenjivanjeIGara.Models;
using AplikacijaZaOcjenjivanjeIGara.Services;
using AplikacijaZaOcjenjivanjeIGara.Services.Interfaces;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;

namespace AplikacijaZaOcjenjivanjeIGara.Tests.Integration;

// Integracija backend sloja: servisi se dohvaćaju iz PRAVOG DI containera aplikacije (Program.cs),
// pa se testira i da je sve ispravno registrirano i povezano – bez ijednog mocka.
public class ServiceIntegrationTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    private static string UniqueEmail() => $"student{Guid.NewGuid():N}@algebra.hr";

    [Fact]
    public async Task RegisteredUser_CanLogInWithCorrectPasswordOnly()
    {
        using var scope = factory.Services.CreateScope();
        var registration = scope.ServiceProvider.GetRequiredService<IRegistrationService>();
        var login = scope.ServiceProvider.GetRequiredService<ILoginService>();
        var email = UniqueEmail();

        var result = await registration.RegisterAsync(new RegisterRequest("Ana Anić", email, "lozinka123", "lozinka123"));

        Assert.True(result.Success);
        Assert.NotNull(await login.ValidateCredentialsAsync(email, "lozinka123"));
        Assert.Null(await login.ValidateCredentialsAsync(email, "kriva1234"));
    }

    [Fact]
    public async Task Registration_RunsAllRealRules()
    {
        using var scope = factory.Services.CreateScope();
        var registration = scope.ServiceProvider.GetRequiredService<IRegistrationService>();

        var result = await registration.RegisterAsync(new RegisterRequest("Ana", "ana@gmail.com", "abc", "xyz"));

        Assert.False(result.Success);
        Assert.Equal(3, result.Errors.Count); // domena + podudaranje + jačina
    }

    [Fact]
    public void ReputationCalculator_FromContainer_UsesConfiguredWeightedStrategy()
    {
        using var scope = factory.Services.CreateScope();
        var calculator = scope.ServiceProvider.GetRequiredService<ReputationCalculator>();

        var score = calculator.Calculate(new ReputationInput(3, 10, 2));

        Assert.Equal(29, score); // WeightedReputationStrategy: 3*5 + 10*2 - 2*3
    }

    [Fact]
    public void ReputationCalculator_WithRealStrategies_SwitchesResult()
    {
        var calculator = new ReputationCalculator(new WeightedReputationStrategy());
        var input = new ReputationInput(3, 10, 2);

        var weighted = calculator.Calculate(input);
        calculator.SetStrategy(new SimpleReputationStrategy());
        var simple = calculator.Calculate(input);

        Assert.Equal(29, weighted);
        Assert.Equal(8, simple);
    }

    [Fact]
    public void Repository_IsSingleton_SameInstanceAcrossScopes()
    {
        using var scope1 = factory.Services.CreateScope();
        using var scope2 = factory.Services.CreateScope();

        var repo1 = scope1.ServiceProvider.GetRequiredService<AplikacijaZaOcjenjivanjeIGara.Repositories.Interfaces.IUserRepository>();
        var repo2 = scope2.ServiceProvider.GetRequiredService<AplikacijaZaOcjenjivanjeIGara.Repositories.Interfaces.IUserRepository>();

        Assert.Same(repo1, repo2);
    }

    [Fact]
    public void TopListQueryBuilder_ProducesQueryUsableByOtherLayers()
    {
        var query = new TopListQueryBuilder().WithTag("NO-AI").RatedBy(ReviewerType.SocialStudent).Build();

        Assert.Equal(ReviewerType.SocialStudent, query.ReviewerType);
        Assert.Contains("NO-AI", query.Tags);
    }
}
