using System;
using System.Threading.Tasks;

namespace BattleArena
{
    public static class Program
    {
        public static async Task Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("╔══════════════════════════════════════════╗");
            Console.WriteLine("║   보급품 쟁탈전 서버      ║");
            Console.WriteLine("║   2인 대전 · 먼저 5점 획득               ║");
            Console.WriteLine("╚══════════════════════════════════════════╝");
            Console.ResetColor();
            Console.WriteLine();

            StudentConfig.Verify();

            GameServer server = new GameServer();

            try
            {
                await server.StartAsync();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"[서버 종료] {ex.GetType().Name} : {ex.Message}");
                Console.ResetColor();
                Console.WriteLine();
                Console.WriteLine("아무 키나 누르면 창이 닫힙니다.");
                Console.ReadKey();
            }
        }
    }
}

