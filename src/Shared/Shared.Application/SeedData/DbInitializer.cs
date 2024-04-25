using System.Text.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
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
        using FileStream fs = File.OpenRead("../Shared/Shared.Application/SeedData/Data/countries.json");
        List<Country>? countries = await JsonSerializer.DeserializeAsync<List<Country>>(
            fs,
            new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase }
        );
        Country country = countries!.First();
    }
}

public static class TestInitializer
{
    public static void TestSeed()
    {
        using FileStream fs = File.OpenRead("../Shared/Shared.Application/SeedData/Data/security/applications.json");
        List<Appl>? countries = JsonSerializer.Deserialize<List<Appl>>(
            fs,
            new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase, IncludeFields = true }
        );
        Appl country = countries!.First();
    }
}




