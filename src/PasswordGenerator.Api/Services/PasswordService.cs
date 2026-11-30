using Microsoft.EntityFrameworkCore;
using PasswordGenerator.Api.Data;

namespace PasswordGenerator.Api.Services;

public class PasswordService
{
    private readonly AppDbContext _context;
    private readonly PasswordGenerator _passwordGenerator;

    public PasswordService(AppDbContext context, PasswordGenerator passwordGenerator)
    {
        _context = context;
        _passwordGenerator = passwordGenerator;
    }

    public async Task<PasswordEntry> GenerateAndSaveAsync(int? length = null)
    {
        var entry = new PasswordEntry
        {
            Value = _passwordGenerator.Generate(length)
        };

        _context.PasswordEntries.Add(entry);
        await _context.SaveChangesAsync();

        return entry;
    }

    public Task<PasswordEntry?> GetByIdAsync(Guid id)
    {
        return _context.PasswordEntries.SingleOrDefaultAsync(entry => entry.Id == id);
    }
}
