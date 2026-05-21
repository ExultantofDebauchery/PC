using PC.DTOs;
namespace PC.Services;

public interface IDbService
{
    Task<IEnumerable<PcDTO>> GetAll();
    Task<IEnumerable<ComponentDTO>?> GetComponents(int id);
    Task<PcDTO> CreatePc(CreatePcDTO dto);
    Task<bool> DeletePc(int id);
    Task<bool> UpdatePc(int id,CreatePcDTO dto);
}