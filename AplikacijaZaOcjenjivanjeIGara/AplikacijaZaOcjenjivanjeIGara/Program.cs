using AplikacijaZaOcjenjivanjeIGara.Repositories;
using AplikacijaZaOcjenjivanjeIGara.Repositories.Interfaces;
using AplikacijaZaOcjenjivanjeIGara.Services;
using AplikacijaZaOcjenjivanjeIGara.Services.External;
using AplikacijaZaOcjenjivanjeIGara.Services.Interfaces;
using AplikacijaZaOcjenjivanjeIGara.Services.RatingStrategy;
using AplikacijaZaOcjenjivanjeIGara.Services.RegistrationRules;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddRazorPages();

// Data (Singleton so the temp list survives between requests)
builder.Services.AddSingleton<IUserRepository, TempUserRepository>();
builder.Services.AddSingleton<IReviewRepository, TempReviewRepository>();

// Helpers
builder.Services.AddSingleton<IPasswordService, PasswordService>();

// Registration rules
builder.Services.AddScoped<IRegistrationRule, CollegeEmailRule>();
builder.Services.AddScoped<IRegistrationRule, PasswordMatchRule>();
builder.Services.AddScoped<IRegistrationRule, PasswordStrengthRule>();
builder.Services.AddScoped<IRegistrationRule, UniqueEmailRule>();

// Services
builder.Services.AddScoped<IRegistrationService, RegistrationService>();
builder.Services.AddScoped<ILoginService, LoginService>();
builder.Services.AddScoped<IRatingCalculationStrategy, WeightedSegmentRatingStrategy>();
builder.Services.AddSingleton<ExternalTranslationClient>();
builder.Services.AddScoped<ITranslationService, TranslationServiceAdapter>();

// Reputation
builder.Services.AddScoped<IReputationStrategy, WeightedReputationStrategy>();
builder.Services.AddScoped<ReputationCalculator>();

// Recommendations
builder.Services.AddScoped<IRecommendationStrategy, FilterRecommendationStrategy>();
builder.Services.AddScoped<IRecommendationStrategy, TasteRecommendationStrategy>();
builder.Services.AddScoped<IRecommendationStrategy, FriendRecommendationStrategy>();
builder.Services.AddScoped<IRecommendationStrategyFactory, RecommendationStrategyFactory>();
builder.Services.AddScoped<IRecommendationService, RecommendationService>();

var app = builder.Build();

// Configure the HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();

public partial class Program { }
