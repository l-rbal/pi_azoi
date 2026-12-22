using AplikacijaZaOcjenjivanjeIGara.Models;
using AplikacijaZaOcjenjivanjeIGara.Pages;
using AplikacijaZaOcjenjivanjeIGara.Repositories.Interfaces;
using AplikacijaZaOcjenjivanjeIGara.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Moq;
using System.Globalization;
using Xunit;

namespace AplikacijaZaOcjenjivanjeIGara.Tests.Unit;

public class ReviewPageModelUnitTests
{
    private static ReviewModel CreatePageModel(
        Mock<IReviewRepository> repoMock,
        Mock<IRatingCalculationStrategy> strategyMock,
        Mock<ITranslationService> translatorMock)
    {
        var httpContext = new DefaultHttpContext();
        var tempData = new TempDataDictionary(httpContext, Mock.Of<ITempDataProvider>());
        return new ReviewModel(repoMock.Object, strategyMock.Object, translatorMock.Object)
        {
            PageContext = new PageContext { HttpContext = httpContext },
            TempData = tempData
        };
    }

    [Fact]
    public async Task OnPostAsync_ValidReview_AddsReviewAndCalculatesScoreWithMockedDependencies()
    {
        var repoMock = new Mock<IReviewRepository>();
        var strategyMock = new Mock<IRatingCalculationStrategy>();
        var translatorMock = new Mock<ITranslationService>();

        strategyMock
            .Setup(s => s.CalculateOverallScore(It.IsAny<GameReview>()))
            .Returns(9.2);

        var model = CreatePageModel(repoMock, strategyMock, translatorMock);
        model.GameName = "Portal 2";
        model.Graphics = 9;
        model.Gameplay = 10;
        model.Sound = 9;
        model.Story = 9;
        model.PcSpecs = "RTX 3060";
        model.ReceivedForFree = false;
        model.Text = "Remek-djelo.";

        var result = await model.OnPostAsync();

        Assert.IsType<RedirectToPageResult>(result);
        repoMock.Verify(r => r.AddAsync(It.Is<GameReview>(g => g.GameName == "Portal 2")), Times.Once);
        strategyMock.Verify(s => s.CalculateOverallScore(It.IsAny<GameReview>()), Times.Once);
        var expectedScore = 9.2.ToString("0.0");
        Assert.Contains(expectedScore, model.SuccessMessage);
    }

    [Fact]
    public async Task OnPostTranslateAsync_WhenServiceFails_SetsTranslationError()
    {
        var repoMock = new Mock<IReviewRepository>();
        var strategyMock = new Mock<IRatingCalculationStrategy>();
        var translatorMock = new Mock<ITranslationService>();

        translatorMock
            .Setup(t => t.TranslateAsync("Hello", "hr", It.IsAny<CancellationToken>()))
            .ReturnsAsync(TranslationResult.Fail("Prijevod trenutno nije dostupan."));

        var model = CreatePageModel(repoMock, strategyMock, translatorMock);
        model.Text = "Hello";

        var result = await model.OnPostTranslateAsync("hr");

        Assert.IsType<PageResult>(result);
        Assert.Null(model.TranslatedPreview);
        Assert.Equal("Prijevod trenutno nije dostupan.", model.TranslationError);
    }
}
