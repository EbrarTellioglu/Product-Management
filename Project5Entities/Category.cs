using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project5Entities
{
    public class Category:IEntity
    {
        public int CategoryId { get; set; }
        public string CName { get; set; }
    }
}
