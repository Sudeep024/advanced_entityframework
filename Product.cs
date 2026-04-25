using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace advanced_entityframework
{
    public  class Product:ITimestampedEntity
    {
        public int Id { get; set; }
        public string Name { get; set; } 
        public decimal Price { get; set; }                           
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
