namespace Onboarding.Application.Commands.PersonRegistration.PersonOccupationCommands.UpdatePersonOccupation;
public record UpdatePersonOccupationCommand : IRequest<Response<PersonQueryViewModel>>
{

    public Guid Id { get; set; }
    public List<UpdatePersonOccupationModel> Occupations { get; set; } = [];
    public UpdatePersonOccupationCommand(Guid id)
    {
        Id = id;
    }

}

public class UpdatePersonOccupationModel
{
    public Guid? Id { get; set; }
    public int SeqNo { get; set; }
    public decimal AnnualIncome { get; set; }
    public Guid OccupationTypeId { get; set; }
    public UpdatePersonOccupationModel(Guid? id, int seqNo, decimal annualIncome, Guid occupationTypeId)
    {
        Id = id;
        SeqNo = seqNo;
        AnnualIncome = annualIncome;
        OccupationTypeId = occupationTypeId;
    }

}
