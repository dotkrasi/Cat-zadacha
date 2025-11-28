using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kotki.Data.Entities
{
    public class Cat
    {
        public Guid ID { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public string ImageUrl { get; set; }
        [ForeignKey("Breed")]
        public Guid BreedID { get; set; }
        public Breed Breed { get; set; }
    }
}
