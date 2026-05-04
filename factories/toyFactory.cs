using GameProject.Models;
using GameProject.Properties;

namespace GameProject.Factories
{
    public static class ToyFactory
    {
        public static Toy Create(string shape)
        {
            Toy toy = new Toy();
            toy.Properties.Add(new Shape { Name = shape });
            return toy;
        }
    }
}