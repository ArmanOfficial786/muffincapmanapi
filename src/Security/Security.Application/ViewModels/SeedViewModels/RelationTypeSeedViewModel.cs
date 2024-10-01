using System.Text.Json.Serialization;
using Shared.Domain.Enums;

namespace Security.Application.ViewModels.SeedViewModels;

public class RelationTypeSeedViewModel : LookupSeedViewModel
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public RelativeTypeEnum RelativeTypeCode { get; set; }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public Gender Gender { get; set; }

    public RelationTypeSeedViewModel(
        RelativeTypeEnum relativeTypeCode,
        string nameEng,
        string nameAlt
    )
        : base(nameEng, nameAlt)
    {
        RelativeTypeCode = relativeTypeCode;
    }
}
