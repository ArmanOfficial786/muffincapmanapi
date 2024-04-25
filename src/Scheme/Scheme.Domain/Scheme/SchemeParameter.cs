using System.Diagnostics.CodeAnalysis;

namespace Scheme.Domain.Scheme;
public class SchemeParameter : BaseDatedEntity
{
    [Key]
    public int CompanyId { get; set; }
    [Key]
    public Guid SchemeId { get; set; }
    [NotNull]
    public string ParameterName { get; set; }
    [NotNull]

    public string ParameterValue { get; set; }

    public SchemeParameter(string ParamName,
                           string ParamValue)
    {
        ParameterName = ParamName;
        ParameterValue = ParamValue;
    }

#pragma warning disable CS8618 
    private SchemeParameter() { }
}
