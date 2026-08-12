using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Exceptions
{
    public sealed class PriceOutOfRangeBadRequestException
          : BadRequestException
    {
        public PriceOutOfRangeBadRequestException()
            : base("Maximum price cannot be less than minimum price.")
        {
        }
    }
}
