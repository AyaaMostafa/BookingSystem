using Sportify.Domain.Interface;
using Sportify.Infrastructure.Data.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sportify.Infrastructure.Repository
{
    public class FacilityAvailabilityRepository : GenericRepository<FacilityAvailabilityRepository>, IFacilityAvailabilityRepository
    {
        public FacilityAvailabilityRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
