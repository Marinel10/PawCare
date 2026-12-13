using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PawCare.Data.Models.Contracts
{
    public interface ISoftDeleteableEntity
    {
        bool IsDeleted { get; set; }
    }
}
