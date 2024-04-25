namespace MutualFund.Domain.Entities.SchemeEntities;
public class SchemeParameter : BaseDatedEntity
{

    public Company Company { get; private set; }

    public Scheme Scheme { get; private set; }

    public string ParameterName { get; private set; }


    public string ParameterValue { get; private set; }

    public SchemeParameter(Company company,
                            Scheme scheme,
                            string ParamName,
                           string ParamValue)
    {
        ParameterName = ParamName;
        ParameterValue = ParamValue;
        Company = company;
        Scheme = scheme;
    }

#pragma warning disable CS8618 
    private SchemeParameter() { }
}
