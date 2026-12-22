using AplikacijaZaOcjenjivanjeIGara.Models;
using AplikacijaZaOcjenjivanjeIGara.Pages;
using AplikacijaZaOcjenjivanjeIGara.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Moq;

namespace AplikacijaZaOcjenjivanjeIGara.Tests.Unit.Pages;

// PageModel klase su "kontroleri" Razor Pagesa: primaju zahtjev i vraćaju rezultat.
internal static class PageTestHelper
{
    public static PageContext CreateContext() =>
        new(new ActionContext(
            new DefaultHttpContext(),
            new RouteData(),
            new Microsoft.AspNetCore.Mvc.RazorPages.CompiledPageActionDescriptor(),
            new ModelStateDictionary()));

    // Stvara PageModel preko DI-a, pa radi bez obzira traži li konstruktor ILogger ili ne
    public static T Create<T>() where T : PageModel
    {
        var services = new ServiceCollection().AddLogging().BuildServiceProvider();
        var page = ActivatorUtilities.CreateInstance<T>(services);
        page.PageContext = CreateContext();
        return page;
    }
}

public class RegisterModelTests
{
    private readonly Mock<IRegistrationService> _registration = new();

    private RegisterModel CreatePage()
    {
        var page = new RegisterModel(_registration.Object)
        {
            FullName = "Ana Anić",
            Email = "ana@algebra.hr",
            Password = "lozinka123",
            ConfirmPassword = "lozinka123",
            PageContext = PageTestHelper.CreateContext()
        };
        return page;
    }

    [Fact]
    public void OnGet_DoesNotThrow()
    {
        var exception = Record.Exception(() => CreatePage().OnGet());

        Assert.Null(exception);
    }

    [Fact]
    public async Task OnPost_InvalidForm_ReturnsPageAndDoesNotCallService()
    {
        var page = CreatePage();
        page.ModelState.AddModelError(nameof(page.Email), "Neispravan e-mail");

        var result = await page.OnPostAsync();

        Assert.IsType<PageResult>(result);
        _registration.Verify(r => r.RegisterAsync(It.IsAny<RegisterRequest>()), Times.Never);
    }

    [Fact]
    public async Task OnPost_ServiceSucceeds_RedirectsToIndex()
    {
        _registration.Setup(r => r.RegisterAsync(It.IsAny<RegisterRequest>()))
                     .ReturnsAsync(OperationResult.Ok());
        var page = CreatePage();

        var result = await page.OnPostAsync();

        var redirect = Assert.IsType<RedirectToPageResult>(result);
        Assert.Equal("/Index", redirect.PageName);
        _registration.Verify(r => r.RegisterAsync(
            new RegisterRequest("Ana Anić", "ana@algebra.hr", "lozinka123", "lozinka123")), Times.Once);
    }

    [Fact]
    public async Task OnPost_ServiceFails_ShowsErrorsOnPage()
    {
        _registration.Setup(r => r.RegisterAsync(It.IsAny<RegisterRequest>()))
                     .ReturnsAsync(OperationResult.Fail(["Greška A", "Greška B"]));
        var page = CreatePage();

        var result = await page.OnPostAsync();

        Assert.IsType<PageResult>(result);
        var errors = page.ModelState[string.Empty]!.Errors.Select(e => e.ErrorMessage);
        Assert.Equal(["Greška A", "Greška B"], errors);
    }
}

public class IndexModelTests
{
    [Fact]
    public void OnGet_DoesNotThrow()
    {
        var page = PageTestHelper.Create<IndexModel>();

        var exception = Record.Exception(() => page.OnGet());

        Assert.Null(exception);
    }
}

public class ErrorModelTests
{
    [Fact]
    public void OnGet_SetsRequestId()
    {
        var page = PageTestHelper.Create<ErrorModel>();
        page.HttpContext.TraceIdentifier = "trace-123";

        page.OnGet();

        Assert.False(string.IsNullOrEmpty(page.RequestId));
        Assert.True(page.ShowRequestId);
    }

    [Fact]
    public void ShowRequestId_FalseWhenEmpty()
    {
        var page = PageTestHelper.Create<ErrorModel>();

        page.RequestId = null;

        Assert.False(page.ShowRequestId);
    }
}
