using Sportify.Domain.Entities;
using Sportify.Domain.Interface;
using Sportify.Infrastructure.Data.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sportify.Infrastructure.Repository
{
    public class FacilityRepository : GenericRepository<Facility>, IFacilityAvailabilityRepository
    {
        public FacilityRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
