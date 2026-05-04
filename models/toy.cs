using System.Collections.Generic;
using GameProject.Properties;

namespace GameProject.Models
{
    public class Toy
    {
        public List<IProperty> Properties { get; set; } = new List<IProperty>();
    }
}