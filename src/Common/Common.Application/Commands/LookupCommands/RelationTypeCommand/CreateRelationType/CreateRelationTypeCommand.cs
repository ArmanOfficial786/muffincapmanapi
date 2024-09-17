using System.Text.Json.Serialization;

namespace Common.Application.Commands.LookupCommands.RelationTypeCommand.CreateRelationType;
public class CreateRelationTypeCommand : IRequest<Response<RelationTypeViewModel>>
{
    public string NameEng { get; private set; }
    public string NameAlt { get; private set; }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public RelativeTypeEnum RelativeTypeCode {get; set;}

    public CreateRelationTypeCommand(string nameeng, string namealt, RelativeTypeEnum relativeTypeCode)
    {
        NameEng = nameeng;
        NameAlt = namealt;
        RelativeTypeCode = relativeTypeCode;
    }
}
