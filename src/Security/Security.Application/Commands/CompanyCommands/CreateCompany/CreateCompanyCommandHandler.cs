using System.Web;
using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Security.Application.ViewModels.SeedViewModels;
using Shared.Domain.Entities.LookupEntities;

namespace Security.Application.Commands.CompanyCommands.CreateCompany;

public class CreateCompanyCommandHandler
    : IRequestHandler<CreateCompanyCommand, Response<CompanyViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly UserManager<User> _userManager;
    private readonly ILogger<CreateCompanyCommand> _logger;
    private readonly IMediator _mediator;
    private readonly MailConfig _mailConfig;

    public CreateCompanyCommandHandler(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        UserManager<User> userManager,
        ILogger<CreateCompanyCommand> logger,
        IMediator mediator,
        IOptions<MailConfig> mailOptions
    )
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _userManager = userManager;
        _logger = logger;
        _mediator = mediator;
        _mailConfig = mailOptions.Value;
    }

    public async Task<Response<CompanyViewModel>> Handle(
        CreateCompanyCommand request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var companyRepo = _unitOfWork.Repository<Company>();
            var userStatusRepo = _unitOfWork.Repository<UserStatus>();
            var documentTypeRepo = _unitOfWork.Repository<DocumentType>();
            var relationTypeRepo = _unitOfWork.Repository<RelationType>();
            var occupationTypeRepo = _unitOfWork.Repository<OccupationType>();
            var instDesgRepo = _unitOfWork.Repository<InstitutionDesignation>();

            bool isFirstCompany = !companyRepo.GetAll().Any();
            Company company =
                new(
                    request.EngName,
                    request.NepName,
                    request.EngAddress,
                    request.NepAddress,
                    request.Phone1,
                    request.Phone2,
                    request.Email,
                    request.Url,
                    request.Pan,
                    request.RegNo
                );

            Agent agent =
                new(
                    "Main Agent",
                    "प्रमुख एजेन्ट",
                    request.EngAddress,
                    request.NepAddress,
                    request.Pan,
                    request.RegNo,
                    true,
                    string.Join("", company.EngName.Split(" ")) + "main-agent",
                    null,
                    company
                );

            Branch branch =
                new(
                    "Main Branch",
                    "मु्ख्य शाखा",
                    request.EngAddress,
                    request.NepAddress,
                    agent,
                    true,
                    null
                );

            agent.AddBranch(branch);
            company.AddAgent(agent);

            companyRepo.Insert(company);

            User user =
                new(
                    company,
                    request.MainUserUsername,
                    "Main",
                    null,
                    "User",
                    request.MainUserEmail,
                    request.MainUserContact,
                    null
                );
            user.AddToBranch(branch);
            await _userManager.CreateAsync(user);
            string token = await _userManager.GeneratePasswordResetTokenAsync(user);
            string encodedToken = HttpUtility.UrlEncode(token);
            string encodedEmail = HttpUtility.UrlEncode(request.MainUserEmail);
            var evt = new UserCreatedEvent(
                user.FullName!,
                user.UserName,
                user.Email!,
                _mailConfig.OfficeURL
                    + string.Format(_mailConfig.OfficeNewUserUrl, encodedToken, encodedEmail)
            );

            if (isFirstCompany)
            {
                var documentsTypesSeed =
                    JsonFileReader<DocumentTypeSeedViewModel>.Read(
                        AppDomain.CurrentDomain.BaseDirectory
                            + "/SeedData/Data/Lookup/documentTypes.json"
                    ) ?? [];
                var relationTypesSeed =
                    JsonFileReader<RelationTypeSeedViewModel>.Read(
                        AppDomain.CurrentDomain.BaseDirectory
                            + "/SeedData/Data/Lookup/relationTypes.json"
                    ) ?? [];
                var occupationTypesSeed =
                    JsonFileReader<LookupSeedViewModel>.Read(
                        AppDomain.CurrentDomain.BaseDirectory
                            + "/SeedData/Data/Lookup/occupationTypes.json"
                    ) ?? [];
                var instDesgSeed =
                    JsonFileReader<InstitutionDesignationSeedViewModel>.Read(
                        AppDomain.CurrentDomain.BaseDirectory
                            + "/SeedData/Data/Lookup/institutionDesignations.json"
                    ) ?? [];
                foreach (var dt in documentsTypesSeed)
                {
                    DocumentType newDt =
                        new(
                            company,
                            dt.NameEng,
                            dt.NameAlt,
                            dt.TypeCode,
                            null,
                            dt.Required,
                            dt.HasIssuedBy,
                            dt.HasIssuedDate,
                            dt.Note,
                            dt.Sample
                        );
                    documentTypeRepo.Insert(newDt);
                }
                foreach (var rt in relationTypesSeed)
                {
                    RelationType newRt =
                        new(company, rt.NameEng, rt.NameAlt, null, rt.RelativeTypeCode);
                    relationTypeRepo.Insert(newRt);
                }
                foreach (var ot in occupationTypesSeed)
                {
                    OccupationType newOt = new(company, ot.NameEng, ot.NameAlt, null);
                    occupationTypeRepo.Insert(newOt);
                }
                foreach (var id in instDesgSeed)
                {
                    InstitutionDesignation newId =
                        new(company, id.NameEng, id.NameAlt, id.Description, null);
                    instDesgRepo.Insert(newId);
                }
            }
            await _mediator.Publish(evt);
            _ = await _unitOfWork.SaveChangesAsync(cancellationToken);

            if (isFirstCompany)
            {
                var moduleEnumsToSeed = new List<ModuleEnum>()
                {
                    ModuleEnum.AgentRole,
                    ModuleEnum.UserRole,
                    ModuleEnum.User,
                    ModuleEnum.KYC,
                    ModuleEnum.KYCUpdate,
                    ModuleEnum.UnitPurchase,
                    ModuleEnum.SIPPurchase,
                    ModuleEnum.UnitRedemption,
                    ModuleEnum.SIPRegistration,
                    ModuleEnum.SIPAmendment,
                    ModuleEnum.FundCollection,
                    ModuleEnum.SIPCancellation,
                    ModuleEnum.Workflow,
                    ModuleEnum.CompanySetup,
                    ModuleEnum.AgentSetup,
                    ModuleEnum.SchemeSetup,
                    ModuleEnum.SchemeChargeSetup,
                    ModuleEnum.SchemeParamSetup,
                };

                SeedWorkflowEvent evnt = new(moduleEnumsToSeed, user);
                await _mediator.Publish(evnt);
            }

            return Response<CompanyViewModel>.SuccessResponse(
                _mapper.Map<CompanyViewModel>(company)
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(
                "An Error Occured on {} with Request {}",
                nameof(CreateCompanyCommand),
                request.ToString()
            );
            return Response<CompanyViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
