using FilterDTO = Shared.Domain.DTOs.Filter;

namespace Common.Application.Queries.Filters.PersonFilter;
public class GetPersonSearchQueryHandler : IRequestHandler<GetPersonSearchQuery, Response<List<PersonQueryViewModel>>>
{
    public readonly IUnitOfWork _unitOfWork;
    public readonly IMapper _mapper;
    public GetPersonSearchQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }
    public async Task<Response<List<PersonQueryViewModel>>> Handle(GetPersonSearchQuery req, CancellationToken cancellationToken)
    {
        try
        {
            var personRepo = _unitOfWork.Repository<Person>();
            var personDocRepo = _unitOfWork.Repository<PersonDocument>();
            var filter = _mapper.Map<FilterDTO>(req);
            PaginatedData<Person>? filterPerson = null;
            PaginatedData<PersonDocument>? filterPersonWithDoc = null;
            foreach (var filterParam in req.Params)
            {
                switch (filterParam.Key.ToLower())
                {
                    case "documentno":
                        filterPersonWithDoc = await personDocRepo
                        .GetPaginatedListAsync(filter, null, cancellationToken);
                        break;

                    case "firstname":
                        filterPerson = await personRepo
                        .GetPaginatedListAsync(filter, null, cancellationToken);
                        break;
                    case "boid":
                        filterPerson = await personRepo
                        .GetPaginatedListAsync(filter, null, cancellationToken);
                        break;

                }
            }
            var personList = new List<Person>();

            if ((filterPersonWithDoc == null || filterPersonWithDoc.Rows.Count == 0) &&
                (filterPerson == null || filterPerson.Rows.Count == 0))
            {
                return Response<List<PersonQueryViewModel>>.FailureResponse(Errors.NotFound);
            }
            if (filterPersonWithDoc != null && filterPersonWithDoc.Rows.Count > 0)
            {
                if (filterPersonWithDoc.Rows.Count != 0)
                {
                    foreach (var item in filterPersonWithDoc.Rows)
                    {
                        var personDetail = personRepo
                            .GetAll(x => x.Documents.Any(a => a.Id == item.Id), null, x => x.Addresses, x => x.ContactInfos, x => x.Occupations,
                            x => x.Documents, x => x.Relatives).SingleOrDefault();
                        if (personDetail != null)
                        {
                            personList.Add(personDetail);
                        }
                    }
                }
            }
            if (filterPerson != null && filterPerson.Rows.Count > 0)
            {
                foreach (var item in filterPerson.Rows)
                {
                    var personDetail = personRepo
                        .GetAll(x => x.Id == item.Id, null, x => x.Addresses, x => x.ContactInfos, x => x.Occupations,
                        x => x.Documents, x => x.Relatives).SingleOrDefault();
                    if (personDetail != null)
                    {
                        personList.Add(personDetail);
                    }
                }
            }

            var PersonListVM = _mapper.Map<List<PersonQueryViewModel>>(personList);
            return Response<List<PersonQueryViewModel>>.SuccessResponse(PersonListVM);
        }
        catch
        (Exception ex)
        {
            return Response<List<PersonQueryViewModel>>.FailureResponse(Errors.Exception(ex));
        }

    }

}
