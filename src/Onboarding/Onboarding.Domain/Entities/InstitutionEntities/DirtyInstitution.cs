    namespace Onboarding.Domain.Entities.InstitutionEntities;

    public class DirtyInstitution : BaseInstitution
    {

        private readonly List<DirtyInstitutionAddress> _institutionAddresses = new();

        [NotMapped]
        public IReadOnlyCollection<DirtyInstitutionAddress> InstitutionAddresses => _institutionAddresses.AsReadOnly();

        private readonly List<DirtyInstitutionContact> _institutionContacts = new();

        [NotMapped]
        public IReadOnlyCollection<DirtyInstitutionContact> InstitutionContacts => _institutionContacts.AsReadOnly();

        private readonly List<DirtyInstitutionContactPerson> _institutionContactPersons = new();

        [NotMapped]
        public IReadOnlyCollection<DirtyInstitutionContactPerson> InstitutionContactPersons=> _institutionContactPersons.AsReadOnly();

        private readonly List<DirtyInstitutionDocument> _institutionDocuments= new();

        [NotMapped]
        public IReadOnlyCollection<DirtyInstitutionDocument> InstitutionDocuments => _institutionDocuments.AsReadOnly();

        public DirtyInstitution(string name, string boid, string? telno, string? pan)
            : base(name, boid, telno, pan)
        {
        }

    #pragma warning disable CS8618
        private DirtyInstitution() { }

    public void AddAddress(DirtyInstitutionAddress address)
    {
        _institutionAddresses.Add(address);
    }
    }
