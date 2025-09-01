using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Contracts.Persistence;
using Domain.Models;
using Infrastrucrure.Common;

namespace Infrastrucrure.Repository
{
    
    public class IDCardRepository : Repository<IDCard>, IIDCardRepository
    {
        public IDCardRepository(SchoolDbContext schoolDb) : base(schoolDb)
        {

        }
        public SchoolDbContext SchoolDbContext { get { return (SchoolDbContext)context; } }
    }
}
