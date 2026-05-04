using System;
using System.Collections.Generic;
using GameProject.Models;
using GameProject.Enums;

namespace GameProject.Core
{
    public class GameScene
    {
        public Player Player { get; set; }
        public Panel Panel { get; set; }
        public int Score { get; set; }

        public List<ActionType> GetActions()
        {
            return new List<ActionType>
            {
                ActionType.ViewToys,
                ActionType.ViewHoles,
                ActionType.PlaceToy
            };
        }

        public void TryPlaceToy(int holeIndex)
        {
            var toy = Player.CurrentToy;
            var hole = Panel.Holes[holeIndex];

            if (hole.Fits(toy))
            {
                Player.Toys.Remove(toy);
                Score += 10;
                Console.WriteLine("Подходит!");
            }
            else
            {
                Console.WriteLine("Не подходит!");
            }
        }
    }
}