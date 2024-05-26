using System;
using Security.Domain.Entities.BaseEntities;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace MutualFund.Domain.Entities.SchemeEntities;
public class SchemeParameter : AuditableEntity
{

    public Scheme Scheme { get; private set; }
    public string ParameterName { get; private set; }


    public string ParameterValue { get; private set; }

    public SchemeParameter(Scheme scheme,
                           string ParamName,
                           string ParamValue)
    {
        Scheme = scheme;
        ParameterName = ParamName;
        ParameterValue = ParamValue;
    }



#pragma warning disable CS8618
    private SchemeParameter() { }


    public void UpdateSchemeParameter
    (
          string ParamName,
          string ParamValue

    )
    {
        ParameterName = ParamName;
        ParameterValue = ParamValue;
    }
}
