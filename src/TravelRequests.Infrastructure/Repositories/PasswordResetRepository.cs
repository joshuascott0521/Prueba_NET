using Microsoft.EntityFrameworkCore;
using TravelRequests.Domain.Entities;
using TravelRequests.Domain.Interfaces;
using TravelRequests.Infrastructure.Data;

namespace TravelRequests.Infrastructure.Repositories;

public class PasswordResetRepository : IPasswordResetRepository
{
    private readonly ApplicationDbContext _context;

    public PasswordResetRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<PasswordResetCode> CreateAsync(PasswordResetCode resetCode)
    {
        resetCode.CreatedAt = DateTime.UtcNow;
        _context.PasswordResetCodes.Add(resetCode);
        await _context.SaveChangesAsync();
        return resetCode;
    }

    public async Task<PasswordResetCode?> GetValidCodeAsync(string email, string code)
    {
        return await _context.PasswordResetCodes
            .Include(prc => prc.User)
            .FirstOrDefaultAsync(prc => 
                prc.User.Email == email && 
                prc.Code == code && 
                !prc.IsUsed && 
                prc.ExpiresAt > DateTime.UtcNow);
    }

    public async Task MarkAsUsedAsync(int id)
    {
        var resetCode = await _context.PasswordResetCodes.FindAsync(id);
        if (resetCode != null)
        {
            resetCode.IsUsed = true;
            await _context.SaveChangesAsync();
        }
    }

    public async Task DeleteExpiredCodesAsync()
    {
        var expiredCodes = await _context.PasswordResetCodes
            .Where(prc => prc.ExpiresAt < DateTime.UtcNow || prc.IsUsed)
            .ToListAsync();
        
        _context.PasswordResetCodes.RemoveRange(expiredCodes);
        await _context.SaveChangesAsync();
    }
}
