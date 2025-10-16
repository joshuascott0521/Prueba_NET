using Microsoft.EntityFrameworkCore;
using TravelRequests.Domain.Entities;
using TravelRequests.Domain.Interfaces;
using TravelRequests.Infrastructure.Data;

namespace TravelRequests.Infrastructure.Repositories;

public class TravelRequestRepository : ITravelRequestRepository
{
    private readonly ApplicationDbContext _context;

    public TravelRequestRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<TravelRequest?> GetByIdAsync(int id)
    {
        return await _context.TravelRequests
            .Include(tr => tr.User)
            .FirstOrDefaultAsync(tr => tr.Id == id);
    }

    public async Task<IEnumerable<TravelRequest>> GetAllAsync()
    {
        return await _context.TravelRequests
            .Include(tr => tr.User)
            .ToListAsync();
    }

    public async Task<IEnumerable<TravelRequest>> GetByUserIdAsync(int userId)
    {
        return await _context.TravelRequests
            .Include(tr => tr.User)
            .Where(tr => tr.UserId == userId)
            .ToListAsync();
    }

    public async Task<TravelRequest> CreateAsync(TravelRequest travelRequest)
    {
        travelRequest.CreatedAt = DateTime.UtcNow;
        _context.TravelRequests.Add(travelRequest);
        await _context.SaveChangesAsync();
        return travelRequest;
    }

    public async Task UpdateAsync(TravelRequest travelRequest)
    {
        travelRequest.UpdatedAt = DateTime.UtcNow;
        _context.TravelRequests.Update(travelRequest);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var travelRequest = await _context.TravelRequests.FindAsync(id);
        if (travelRequest != null)
        {
            _context.TravelRequests.Remove(travelRequest);
            await _context.SaveChangesAsync();
        }
    }
}
