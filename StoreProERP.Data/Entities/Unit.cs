using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StoreProERP.Data.Entities
{
    public class Unit
    {
        public int UnitId { get; set; }

        public string UnitCode { get; set; } = string.Empty;

        public string UnitName { get; set; } = string.Empty;

        public string ShortName { get; set; } = string.Empty;

        public string? Description { get; set; }

        public int DecimalPlaces { get; set; } = 2;

        public bool IsActive { get; set; } = true;

        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}
