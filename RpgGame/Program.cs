using RpgGame.Managers;

namespace RpgGame
{
    internal class Program
    {
        static void Main(string[] args)
        {
            RpgGame.UI.Ui.Init();
            GameManager game = new GameManager();
            game.StartGame();
        }
    }
}