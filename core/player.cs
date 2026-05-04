using System.Collections.Generic;
using GameProject.Models;

namespace GameProject.Core
{
    public class Player
    {
        public List<Toy> Toys { get; set; } = new List<Toy>();
        public Toy CurrentToy { get; set; }
    }
}