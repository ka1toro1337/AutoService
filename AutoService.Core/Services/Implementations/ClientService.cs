
using AutoService.Core.Models;
using AutoService.Core.Repositories.Interfaces;
using AutoService.Core.Services.Interfaces;

namespace AutoService.Core.Services.Implementations;

public class ClientService : IClientService
{
    private readonly IClientRepository _clientRepository;

    public ClientService(IClientRepository clientRepository)
    {
        _clientRepository = clientRepository;
    }

    public async Task<List<Client>> GetAllAsync()
    {
        return await _clientRepository.GetAllAsync();
    }

    public async Task<Client?> GetByIdAsync(int id)
    {
        if (id <= 0)
            throw new ArgumentException("Некорректный идентификатор клиента.");

        return await _clientRepository.GetByIdAsync(id);
    }

    public async Task<List<Client>> SearchAsync(string searchTerm)
    {
        return await _clientRepository.SearchAsync(searchTerm);
    }

    public async Task AddAsync(Client client)
    {
        ArgumentNullException.ThrowIfNull(client);

        ValidateClient(client);

        await _clientRepository.AddAsync(client);
    }

    public async Task UpdateAsync(Client client)
    {
        ArgumentNullException.ThrowIfNull(client);

        if (client.Id <= 0)
            throw new ArgumentException("Некорректный идентификатор клиента.");

        ValidateClient(client);

        var existingClient = await _clientRepository.GetByIdAsync(client.Id);

        if (existingClient is null)
            throw new InvalidOperationException("Клиент не найден.");

        await _clientRepository.UpdateAsync(client);
    }

    public async Task DeleteAsync(int id)
    {
        if (id <= 0)
            throw new ArgumentException("Некорректный идентификатор клиента.");

        var client = await _clientRepository.GetByIdAsync(id);

        if (client is null)
            throw new InvalidOperationException("Клиент не найден.");

        if (client.Cars.Count > 0)
            throw new InvalidOperationException(
                "Нельзя удалить клиента, у которого есть автомобили.");

        if (client.RepairOrders.Count > 0)
            throw new InvalidOperationException(
                "Нельзя удалить клиента, у которого есть заявки.");

        await _clientRepository.DeleteAsync(id);
    }

    private static void ValidateClient(Client client)
    {
        if (string.IsNullOrWhiteSpace(client.LastName))
            throw new ArgumentException("Фамилия обязательна.");

        if (string.IsNullOrWhiteSpace(client.FirstName))
            throw new ArgumentException("Имя обязательно.");

        if (string.IsNullOrWhiteSpace(client.Phone))
            throw new ArgumentException("Телефон обязателен.");

        string phone = client.Phone.Trim();

        bool hasInvalidCharacters = phone.Any(c =>
            !char.IsDigit(c) &&
            c != '+' &&
            c != ' ' &&
            c != '(' &&
            c != ')' &&
            c != '-');

        if (hasInvalidCharacters)
            throw new ArgumentException("Телефон содержит недопустимые символы.");

        int digitCount = phone.Count(char.IsDigit);

        if (digitCount < 10)
            throw new ArgumentException(
                "Телефон должен содержать минимум 10 цифр.");
    }
}
