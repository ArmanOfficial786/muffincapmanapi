using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Infrastructure.Data.Configurations.CommonConfigurations.PersonConfigurations;

    internal class PersonBankAccountConfiguration : IEntityTypeConfiguration<PersonBankAccount>
    {
        public void Configure(EntityTypeBuilder<PersonBankAccount> builder)
        {
            builder.ToTable("person_bank_accounts", Schemas.Common);
            //builder.HasKey(x => x.PersonContactId);

        }
    }
