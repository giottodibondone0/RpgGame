using RpgGame.Managers;

namespace RpgGame
{
    internal class Program
    {
        static void Main(string[] args)
        {
            GameManager game = new GameManager();
            game.StartGame();
        }
    }
}