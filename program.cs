using System;
using GameProject.Core;
using GameProject.Factories;

class Program
{
    static void Main()
    {
        var scene = SceneFactory.CreateEasy();

        scene.Player.CurrentToy = scene.Player.Toys[0];

        Console.WriteLine("Попробуем вставить игрушку в отверстие 0:");
        scene.TryPlaceToy(0);

        Console.WriteLine("Счёт: " + scene.Score);
    }
}