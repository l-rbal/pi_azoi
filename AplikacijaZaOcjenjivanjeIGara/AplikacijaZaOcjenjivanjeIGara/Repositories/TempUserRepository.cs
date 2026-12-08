using System.Collections.Concurrent;
using AplikacijaZaOcjenjivanjeIGara.Models;
using AplikacijaZaOcjenjivanjeIGara.Repositories.Interfaces;

namespace AplikacijaZaOcjenjivanjeIGara.Repositories;

// Za testiranje bez baze podataka
public class TempUserRepository : IUserRepository
{
    private readonly ConcurrentDictionary<string, User> _users = new();

    private static string Key(string email) => email.Trim().ToLowerInvariant();

    public Task<User?> GetByEmailAsync(string email) =>
        Task.FromResult(_users.TryGetValue(Key(email), out var user) ? user : null);

    public Task<bool> EmailExistsAsync(string email) =>
        Task.FromResult(_users.ContainsKey(Key(email)));

    public Task AddAsync(User user)
    {
        _users[Key(user.Email)] = user;
        return Task.CompletedTask;
    }
}