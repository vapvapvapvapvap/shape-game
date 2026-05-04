using GameProject.Properties;

namespace GameProject.Properties
{
    public class Shape : IProperty
    {
        public string Name { get; set; }

        public bool Matches(IProperty other)
        {
            return other is Shape s && s.Name == Name;
        }
    }
}