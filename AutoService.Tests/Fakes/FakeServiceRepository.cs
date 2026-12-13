
using AutoService.Core.Models;
using AutoService.Core.Repositories.Interfaces;

namespace AutoService.Tests.Fakes;

public class FakeServiceRepository : IServiceRepository
{
    private readonly List<Service> _services = new();
    private int _nextId = 1;

    public Task<List<Service>> GetAllAsync()
    {
        return Task.FromResult(_services.ToList());
    }

    public Task<Service?> GetByIdAsync(int id)
    {
        return Task.FromResult(
            _services.FirstOrDefault(x => x.Id == id));
    }

    public Task AddAsync(Service service)
    {
        service.Id = _nextId++;
        _services.Add(service);

        return Task.CompletedTask;
    }

    public Task UpdateAsync(Service service)
    {
        int index = _services.FindIndex(x => x.Id == service.Id);

        if (index >= 0)
            _services[index] = service;

        return Task.CompletedTask;
    }

    public Task DeleteAsync(int id)
    {
        var service = _services.FirstOrDefault(x => x.Id == id);

        if (service is not null)
            _services.Remove(service);

        return Task.CompletedTask;
    }
}
