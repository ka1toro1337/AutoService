
using AutoService.Core.Models;
using AutoService.Core.Repositories.Interfaces;

namespace AutoService.Tests.Fakes;

public class FakeMasterRepository : IMasterRepository
{
    private readonly List<Master> _masters = new();
    private int _nextId = 1;

    public Task<List<Master>> GetAllAsync()
    {
        return Task.FromResult(_masters.ToList());
    }

    public Task<Master?> GetByIdAsync(int id)
    {
        return Task.FromResult(
            _masters.FirstOrDefault(x => x.Id == id));
    }

    public Task AddAsync(Master master)
    {
        master.Id = _nextId++;
        _masters.Add(master);

        return Task.CompletedTask;
    }

    public Task UpdateAsync(Master master)
    {
        var index = _masters.FindIndex(x => x.Id == master.Id);

        if (index >= 0)
            _masters[index] = master;

        return Task.CompletedTask;
    }

    public Task DeleteAsync(int id)
    {
        var master = _masters.FirstOrDefault(x => x.Id == id);

        if (master is not null)
            _masters.Remove(master);

        return Task.CompletedTask;
    }
}
