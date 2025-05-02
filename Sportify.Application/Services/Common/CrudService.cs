using Microsoft.EntityFrameworkCore;
using Sportify.Infrastructure.Persistence;

namespace Sportify.Application.Services.Common;

public interface ICrudService<T> where T : class
{
    Task<IEnumerable<T>> GetAllAsync();
    Task<T?> GetByIdAsync(int id);
    Task<T> CreateAsync(T entity);
    Task<T?> UpdateAsync(int id, T updatedEntity);
    Task<bool> DeleteAsync(int id);
}

public class CrudService<T>(AppDbContext context) : ICrudService<T> where T : class
{
    private readonly AppDbContext _context = context;

    public async Task<IEnumerable<T>> GetAllAsync()
        => await _context.Set<T>().ToListAsync();

    public async Task<T?> GetByIdAsync(int id)
        => await _context.Set<T>().FindAsync(id);

    public async Task<T> CreateAsync(T entity)
    {
        _context.Set<T>().Add(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<T?> UpdateAsync(int id, T updatedEntity)
    {
        var existingEntity = await _context.Set<T>().FindAsync(id);
        if (existingEntity == null) return null;

        _context.Entry(existingEntity).CurrentValues.SetValues(updatedEntity);
        await _context.SaveChangesAsync();
        return existingEntity;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await _context.Set<T>().FindAsync(id);
        if (entity == null) return false;

        _context.Set<T>().Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }
}
