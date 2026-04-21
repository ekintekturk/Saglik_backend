using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tekturk.Core.Utilities.Results;
using Tekturk.Domain.Entities;

namespace Tekturk.Business.Abstract
{
    public interface IPrescriptionService
    {
        Task<IResult> AddAsync(Prescription prescription);
    }
}
