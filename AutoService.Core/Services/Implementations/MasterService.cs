
using AutoService.Core.Models;
using AutoService.Core.Repositories.Interfaces;
using AutoService.Core.Services.Interfaces;

namespace AutoService.Core.Services.Implementations;

public class MasterService : IMasterService
{
    private readonly IMasterRepository _masterRepository;

    public MasterService(IMasterRepository masterRepository)
    {
        _masterRepository = masterRepository;
    }

    public Task<List<Master>> GetAllAsync()
    {
        return _masterRepository.GetAllAsync();
    }

    public async Task<Master?> GetByIdAsync(int id)
    {
        if (id <= 0)
            throw new ArgumentException("Некорректный идентификатор мастера.");

        return await _masterRepository.GetByIdAsync(id);
    }

    public async Task AddAsync(Master master)
    {
        ArgumentNullException.ThrowIfNull(master);

        ValidateMaster(master);

        await _masterRepository.AddAsync(master);
    }

    public async Task UpdateAsync(Master master)
    {
        ArgumentNullException.ThrowIfNull(master);

        if (master.Id <= 0)
            throw new ArgumentException("Некорректный идентификатор мастера.");

        var existingMaster = await _masterRepository.GetByIdAsync(master.Id);

        if (existingMaster is null)
            throw new InvalidOperationException("Мастер не найден.");

        ValidateMaster(master);

        await _masterRepository.UpdateAsync(master);
    }

    public async Task DeleteAsync(int id)
    {
        if (id <= 0)
            throw new ArgumentException("Некорректный идентификатор мастера.");

        var master = await _masterRepository.GetByIdAsync(id);

        if (master is null)
            throw new InvalidOperationException("Мастер не найден.");

        if (master.RepairOrders.Count > 0)
            throw new InvalidOperationException(
                "Нельзя удалить мастера, который используется в заявках.");

        await _masterRepository.DeleteAsync(id);
    }

    private static void ValidateMaster(Master master)
    {
        if (string.IsNullOrWhiteSpace(master.LastName))
            throw new ArgumentException("Фамилия мастера обязательна.");

        if (string.IsNullOrWhiteSpace(master.FirstName))
            throw new ArgumentException("Имя мастера обязательно.");

        if (string.IsNullOrWhiteSpace(master.Specialization))
            throw new ArgumentException("Специализация мастера обязательна.");

        master.LastName = master.LastName.Trim();
        master.FirstName = master.FirstName.Trim();
        master.Specialization = master.Specialization.Trim();
    }
}
