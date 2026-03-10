using Core.Application.Abstractions;
using Core.Application.DTOs;
using Core.Domain;

namespace Core.Application.Services;

/// <summary>
/// Service for managing liabilities
/// </summary>
public interface ILiabilityService
{
    Task<LiabilityDto> CreateLiabilityAsync(CreateLiabilityRequest request);
    Task<LiabilityDto?> GetLiabilityAsync(string id);
    Task<IEnumerable<LiabilityDto>> GetAllLiabilitiesAsync();
    Task UpdateLiabilityAsync(string id, CreateLiabilityRequest request);
    Task DeleteLiabilityAsync(string id);
}

/// <summary>
/// Liability service implementation
/// </summary>
public class LiabilityService : ILiabilityService
{
    private readonly IUnitOfWork _unitOfWork;

    public LiabilityService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<LiabilityDto> CreateLiabilityAsync(CreateLiabilityRequest request)
    {
        // Check if currency already exists in database, otherwise create new
        var currency = await _unitOfWork.Currencies.GetByCodeAsync(request.CurrencyCode);
        if (currency == null)
        {
            currency = new Currency(request.CurrencyCode, request.CurrencyCode);
            await _unitOfWork.Currencies.AddAsync(currency);
        }

        var liability = new Liability
        {
            Name = request.Name,
            Currency = currency,
            Balance = request.Balance
        };

        await _unitOfWork.Liabilities.AddAsync(liability);
        await _unitOfWork.SaveChangesAsync();

        return MapToDto(liability);
    }

    public async Task<LiabilityDto?> GetLiabilityAsync(string id)
    {
        var liability = await _unitOfWork.Liabilities.GetByIdAsync(id);
        return liability == null ? null : MapToDto(liability);
    }

    public async Task<IEnumerable<LiabilityDto>> GetAllLiabilitiesAsync()
    {
        var liabilities = await _unitOfWork.Liabilities.GetAllAsync();
        return liabilities.Select(MapToDto);
    }

    public async Task UpdateLiabilityAsync(string id, CreateLiabilityRequest request)
    {
        var liability = await _unitOfWork.Liabilities.GetByIdAsync(id);
        if (liability == null)
            throw new InvalidOperationException("Liability not found.");

        // Check if currency already exists in database, otherwise create new
        var currency = await _unitOfWork.Currencies.GetByCodeAsync(request.CurrencyCode);
        if (currency == null)
        {
            currency = new Currency(request.CurrencyCode, request.CurrencyCode);
            await _unitOfWork.Currencies.AddAsync(currency);
        }

        liability.Name = request.Name;
        liability.Currency = currency;
        liability.Balance = request.Balance;

        await _unitOfWork.Liabilities.UpdateAsync(liability);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task DeleteLiabilityAsync(string id)
    {
        await _unitOfWork.Liabilities.DeleteAsync(id);
        await _unitOfWork.SaveChangesAsync();
    }

    private LiabilityDto MapToDto(Liability liability)
    {
        return new LiabilityDto
        {
            Id = liability.Id,
            Name = liability.Name,
            CurrencyCode = liability.Currency.Code,
            Balance = liability.Balance
        };
    }
}

