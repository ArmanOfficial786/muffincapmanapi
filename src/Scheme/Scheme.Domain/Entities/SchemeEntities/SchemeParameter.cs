using Security.Domain.Entities.BaseEntities;

namespace MutualFund.Domain.Entities.SchemeEntities;
public class SchemeParameter : AuditableEntity
{

    public Scheme Scheme { get; private set; }
    public string ParameterName { get; private set; }


    public string ParameterValue { get; private set; }

    public SchemeParameter(
                            string ParamName,
                           string ParamValue,
                           Scheme scheme)
    {
        ParameterName = ParamName;
        ParameterValue = ParamValue;
        Scheme = scheme;
    }

#pragma warning disable CS8618 
    private SchemeParameter() { }
}
