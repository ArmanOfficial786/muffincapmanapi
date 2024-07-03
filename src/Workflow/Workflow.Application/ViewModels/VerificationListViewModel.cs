namespace Workflow.Application.ViewModels;
public record VerificationListViewModel(
    Guid Id,
    Guid RefId,
    long SubmissionNo,
    string Remarks,
    IEnumerable<ActionViewModel> Actions
);

public class ActionViewModel {
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public ActionType ActionType { get; set; }
    public bool HasRemarks { get; private set; }
    public bool HasDocument { get; private set; }
    public ActionViewModel(Guid id, string name, ActionType actionType, bool hasRemarks = false, bool hasDocument = false)
    {
        Id = id;
        Name = name;
        ActionType = actionType;
        HasRemarks = hasRemarks;
        HasDocument = hasDocument;
    }
}
