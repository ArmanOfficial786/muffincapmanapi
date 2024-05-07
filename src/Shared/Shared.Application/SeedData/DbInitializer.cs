using System.Text.Json;
using Microsoft.AspNetCore.Builder;
using Shared.Application.Interfaces;
using Shared.Domain.Entities.CommonEntities;
using Appl = Security.Domain.Entities.Application;

namespace Shared.Application.SeedData;


//---------------------------------------------------------
// TODO: Complete Later -----------------------------------
//---------------------------------------------------------

public static class InitialiserExtensions
{
    public static async Task InitialiseDatabaseAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();

        var initialiser = scope.ServiceProvider.GetRequiredService<DbInitializer>();

        await initialiser.SeedAsync();
    }
}

public class DbInitializer
{
    private readonly IUnitOfWork _unitOfWork;
    public DbInitializer(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task SeedAsync()
    {
        try
        {
            await SeedCountries();
        }
        catch
        {
            throw;
        }
    }

    public async Task SeedCountries()
    {
        var countryRepo = _unitOfWork.Repository<Country>();
        using var fs = File.OpenRead("../Shared/Shared.Application/SeedData/Data/countries.json");
        var countries = await JsonSerializer.DeserializeAsync<List<Country>>(
            fs,
            new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase }
        );
        var country = countries!.First();
    }
}

public static class TestInitializer
{
    public static void TestSeed()
    {
        using var fs = File.OpenRead("../Shared/Shared.Application/SeedData/Data/security/applications.json");
        var countries = JsonSerializer.Deserialize<List<Appl>>(
            fs,
            new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase, IncludeFields = true }
        );
        var country = countries!.First();
    }
}




