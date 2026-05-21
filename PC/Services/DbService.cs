using Microsoft.EntityFrameworkCore;
using PC.DTOs;
using PC.Data;
using PC.Entities;

namespace PC.Services;

public class DbService:IDbService
{
    private readonly AppDbContext _dbContext;
    public DbService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IEnumerable<PcDTO>> GetAll()
    {
        return await _dbContext.Pcs.Select(p=>new PcDTO()
        {
            Id = p.Id,
            Name = p.Name,
            Weight = p.Weight,
            Warranty =  p.Warranty,
            CreatedAt = p.CreatedAt,
            Stock =  p.Stock,
        }).ToListAsync();
    }

    public async Task<IEnumerable<ComponentDTO>?> GetComponents(int id)
    {
        var pc = await _dbContext.Pcs.Include(p => p.PcComponents).ThenInclude(pc => pc.Component).ThenInclude(c=>c.ComponentType)
            .Include(p => p.PcComponents).ThenInclude(pc => pc.Component).ThenInclude(c=>c.ComponentManufacturer)
            .FirstOrDefaultAsync(p => p.Id == id);
        if (pc == null)
        {
            return null;
        }

        return pc.PcComponents.Select(pc => new ComponentDTO
        {
           Code = pc.Component.Code,
           Name=pc.Component.Name,
           Type=pc.Component.ComponentType.Name,
           Manufacturer = pc.Component.ComponentManufacturer.FullName,
           Amount = pc.Amount
           
        });
    }

    public async Task<PcDTO> CreatePc(CreatePcDTO dto)
    {
        var pc = new Pc
        {
            Name = dto.Name,
            Weight = dto.Weight,
            Warranty = dto.Warranty,
            CreatedAt = dto.CreatedAt,
            Stock = dto.Stock,
        };
        _dbContext.Pcs.Add(pc);
        await  _dbContext.SaveChangesAsync();
        return new PcDTO
        {
            Id = pc.Id,
            Name = pc.Name,
            Weight = pc.Weight,
            Warranty = pc.Warranty,
            CreatedAt = pc.CreatedAt,
            Stock = pc.Stock,
        };
    }

    public async Task<bool> DeletePc(int id)
    {
        var pc = await _dbContext.Pcs.FindAsync(id);
        if (pc == null)
        {
            return false;
        }
        _dbContext.Pcs.Remove(pc);
        await  _dbContext.SaveChangesAsync();
        return true;
    }

    public async Task<bool> UpdatePc(int id, CreatePcDTO dto)
    {
        var pc = await _dbContext.Pcs.FindAsync(id);
        if (pc == null)
        {
            return false;
        }
        pc.Name=dto.Name;
        pc.Weight = dto.Weight;
        pc.Warranty = dto.Warranty;
        pc.CreatedAt = dto.CreatedAt;
        pc.Stock = dto.Stock;
        await  _dbContext.SaveChangesAsync();
        return true;
    }
}