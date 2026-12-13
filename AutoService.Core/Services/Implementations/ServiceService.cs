
using AutoService.Core.Models;
using AutoService.Core.Repositories.Interfaces;
using AutoService.Core.Services.Interfaces;

namespace AutoService.Core.Services.Implementations;

public class ServiceService : IServiceService
{
    private readonly IServiceRepository _serviceRepository;

    public ServiceService(IServiceRepository serviceRepository)
    {
        _serviceRepository = serviceRepository;
    }

    public Task<List<Service>> GetAllAsync()
    {
        return _serviceRepository.GetAllAsync();
    }

    public async Task<Service?> GetByIdAsync(int id)
    {
        if (id <= 0)
            throw new ArgumentException("Некорректный идентификатор услуги.");

        return await _serviceRepository.GetByIdAsync(id);
    }

    public async Task AddAsync(Service service)
    {
        ArgumentNullException.ThrowIfNull(service);

        ValidateService(service);

        await _serviceRepository.AddAsync(service);
    }

    public async Task UpdateAsync(Service service)
    {
        ArgumentNullException.ThrowIfNull(service);

        if (service.Id <= 0)
            throw new ArgumentException("Некорректный идентификатор услуги.");

        var existingService = await _serviceRepository.GetByIdAsync(service.Id);

        if (existingService is null)
            throw new InvalidOperationException("Услуга не найдена.");

        ValidateService(service);

        await _serviceRepository.UpdateAsync(service);
    }

    public async Task DeleteAsync(int id)
    {
        if (id <= 0)
            throw new ArgumentException("Некорректный идентификатор услуги.");

        var service = await _serviceRepository.GetByIdAsync(id);

        if (service is null)
            throw new InvalidOperationException("Услуга не найдена.");

        if (service.OrderServices.Count > 0)
            throw new InvalidOperationException(
                "Нельзя удалить услугу, которая используется в заявках.");

        await _serviceRepository.DeleteAsync(id);
    }


    private static void ValidateService(Service service)
    {
        if (string.IsNullOrWhiteSpace(service.Name))
            throw new ArgumentException("Название услуги обязательно.");

        if (service.Price <= 0)
            throw new ArgumentException("Цена услуги должна быть больше нуля.");

        decimal roundedPrice = decimal.Round(
            service.Price,
            2,
            MidpointRounding.AwayFromZero);

        if (roundedPrice <= 0)
            throw new ArgumentException(
                "Цена услуги должна быть не меньше 0,01.");

        service.Name = service.Name.Trim();
        service.Price = roundedPrice;
    }

}
