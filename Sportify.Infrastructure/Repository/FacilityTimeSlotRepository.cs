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
    public class FacilityTimeSlotRepository : GenericRepository<FacilityTimeSlot>, IFacilityTimeSlotRepository
    {
        public FacilityTimeSlotRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
