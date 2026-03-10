using Core.Application.Abstractions;
using Core.Application.DTOs;
using Core.Domain;

namespace Core.Application.Services;

/// <summary>
/// Service for managing assets
/// </summary>
public interface IAssetService
{
    Task<AssetDto> CreateAssetAsync(CreateAssetRequest request);
    Task<AssetDto?> GetAssetAsync(string id);
    Task<IEnumerable<AssetDto>> GetAllAssetsAsync();
    Task UpdateAssetAsync(string id, CreateAssetRequest request);
    Task DeleteAssetAsync(string id);
}

/// <summary>
/// Asset service implementation
/// </summary>
public class AssetService : IAssetService
{
    private readonly IUnitOfWork _unitOfWork;

    public AssetService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<AssetDto> CreateAssetAsync(CreateAssetRequest request)
    {
        // Check if currency already exists in database, otherwise create new
        var currency = await _unitOfWork.Currencies.GetByCodeAsync(request.CurrencyCode);
        if (currency == null)
        {
            currency = new Currency(request.CurrencyCode, request.CurrencyCode);
            await _unitOfWork.Currencies.AddAsync(currency);
        }

        var asset = new Asset
        {
            Name = request.Name,
            Currency = currency,
            Balance = request.Balance
        };

        await _unitOfWork.Assets.AddAsync(asset);
        await _unitOfWork.SaveChangesAsync();

        return MapToDto(asset);
    }

    public async Task<AssetDto?> GetAssetAsync(string id)
    {
        var asset = await _unitOfWork.Assets.GetByIdAsync(id);
        return asset == null ? null : MapToDto(asset);
    }

    public async Task<IEnumerable<AssetDto>> GetAllAssetsAsync()
    {
        var assets = await _unitOfWork.Assets.GetAllAsync();
        return assets.Select(MapToDto);
    }

    public async Task UpdateAssetAsync(string id, CreateAssetRequest request)
    {
        var asset = await _unitOfWork.Assets.GetByIdAsync(id);
        if (asset == null)
            throw new InvalidOperationException("Asset not found.");

        // Check if currency already exists in database, otherwise create new
        var currency = await _unitOfWork.Currencies.GetByCodeAsync(request.CurrencyCode);
        if (currency == null)
        {
            currency = new Currency(request.CurrencyCode, request.CurrencyCode);
            await _unitOfWork.Currencies.AddAsync(currency);
        }

        asset.Name = request.Name;
        asset.Currency = currency;
        asset.Balance = request.Balance;

        await _unitOfWork.Assets.UpdateAsync(asset);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task DeleteAssetAsync(string id)
    {
        await _unitOfWork.Assets.DeleteAsync(id);
        await _unitOfWork.SaveChangesAsync();
    }

    private AssetDto MapToDto(Asset asset)
    {
        return new AssetDto
        {
            Id = asset.Id,
            Name = asset.Name,
            CurrencyCode = asset.Currency.Code,
            Balance = asset.Balance
        };
    }
}

