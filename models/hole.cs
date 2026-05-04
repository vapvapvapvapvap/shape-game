using System.Linq;
using System.Collections.Generic;
using GameProject.Properties;

namespace GameProject.Models
{
    public class Hole
    {
        public List<IProperty> Properties { get; set; } = new List<IProperty>();

        public bool Fits(Toy toy)
        {
            return Properties.All(p => toy.Properties.Any(tp => tp.Matches(p)));
        }
    }
}