using AplikacijaZaOcjenjivanjeIGara.Models;
using AplikacijaZaOcjenjivanjeIGara.Pages;
using AplikacijaZaOcjenjivanjeIGara.Repositories;
using AplikacijaZaOcjenjivanjeIGara.Services;
using AplikacijaZaOcjenjivanjeIGara.Services.External;
using AplikacijaZaOcjenjivanjeIGara.Services.RatingStrategy;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Moq;
using Xunit;

namespace AplikacijaZaOcjenjivanjeIGara.Tests.Integration;

public class ReviewAndTranslationIntegrationTests
{
    [Fact]
    public async Task ReviewFlow_RealBuilderStrategyAndRepository_PersistsReview()
    {
        var repository = new TempReviewRepository();
        var strategy = new WeightedSegmentRatingStrategy();
        var translator = new TranslationServiceAdapter(new ExternalTranslationClient());

        var httpContext = new DefaultHttpContext();
        var tempData = new TempDataDictionary(httpContext, Mock.Of<ITempDataProvider>());
        var model = new ReviewModel(repository, strategy, translator)
        {
            PageContext = new PageContext { HttpContext = httpContext },
            TempData = tempData,
            GameName = "Baldur's Gate 3",
            Graphics = 9,
            Gameplay = 10,
            Sound = 9,
            Story = 10,
            PcSpecs = "RX 6700 XT, 32GB RAM",
            ReceivedForFree = false,
            Text = "Great RPG experience."
        };

        var postResult = await model.OnPostAsync();
        Assert.IsType<RedirectToPageResult>(postResult);

        var savedReviews = await repository.GetAllAsync();
        Assert.Single(savedReviews);
        Assert.Equal("Baldur's Gate 3", savedReviews[0].GameName);

        var translateResult = await model.OnPostTranslateAsync("hr");
        Assert.IsType<PageResult>(translateResult);
        Assert.Equal("[HR] Great RPG experience.", model.TranslatedPreview);
    }
}
