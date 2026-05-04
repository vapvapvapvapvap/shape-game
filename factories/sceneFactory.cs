using GameProject.Core;
using GameProject.Models;
using GameProject.Properties;

namespace GameProject.Factories
{
    public static class SceneFactory
    {
        public static GameScene CreateEasy()
        {
            GameScene scene = new GameScene();

            scene.Player = new Player();
            scene.Panel = new Panel();

            scene.Player.Toys.Add(ToyFactory.Create("Circle"));
            scene.Player.Toys.Add(ToyFactory.Create("Square"));

            scene.Panel.Holes.Add(new Hole
            {
                Properties = { new Shape { Name = "Circle" } }
            });

            scene.Panel.Holes.Add(new Hole
            {
                Properties = { new Shape { Name = "Square" } }
            });

            return scene;
        }
    }
}