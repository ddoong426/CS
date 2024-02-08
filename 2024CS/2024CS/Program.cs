using System.Collections.Specialized;
using System.Diagnostics;
using System.Numerics;

namespace _2024CS
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 숫자 맞추기 게임

            // 간단하게 이 게임이 숫자 맞추기 게임이다 라는 것을
            // 보여줄 수 있는 숫자 1을 누르면 게임시작,
            // 숫자 2를 누르면 게임 종료 (Title 구현)

            // 메인 로직

            // 동적으로 할당 받은 데이터를 바탕으로 반복문을 사용해서 입력 받은

            // 숫자가 클 때 : "입력 받은 숫자가 정해진 값 보다 큽니다."

            // 숫자가 작을 때 : "입력 받은 숫자가 정해진 값 보다 작습니다."

            // 남은 횟수가 n번 남았습니다.

            // n번안에 성공하면 반복문 탈출, 게임 클리어 로직 작성.

            // 실패 -> 게임 패배 로직 작성.
            Random random = new Random();
            List<int> list = new List<int>();
            int Life = 8, value = random.Next() % 100 + 1, input = -1, count = 0;
            bool Clear = false;
            Console.WriteLine("      WELCOME !");
            Console.WriteLine("|:               :|");
            Console.WriteLine("|: 1. Game Start :|");
            Console.WriteLine("|:               :|");
            Console.WriteLine("|: else. Exit    :|");
            Console.Write(">> ");

            string N = Console.ReadLine();
            Console.Clear();
            if(N != "1")
            {
                Console.Write("게임을 종료합니다.");
                System.Environment.Exit(0);
            }

            while (Life != 0 && input != value)
            {
                Console.WriteLine($"남은 생명 : {Life}");
                Console.Write(">> ");
                string Input = Console.ReadLine();
                input = int.Parse(Input);
                list.Add(input);
                if (value == input) Clear = true;
                else if (value > input && Life > 1) Console.WriteLine("입력 받은 숫자가 정해진 값 보다 작습니다.");
                else if (value < input && Life > 1) Console.WriteLine("입력 받은 숫자가 정해진 값 보다 큽니다.");
                Life--;  count++;
            }

            Console.Clear();

            if (!Clear)
            {
                Console.WriteLine("생명을 다 소진하였습니다.");
                Console.WriteLine("게임에서 패배하였습니다.");
            }
            else Console.WriteLine("게임에서 승리하였습니다.");

            Console.WriteLine($"\n정답 <{value}>");

            Console.WriteLine(" ::입력 기록::");
            for(int i = 0; i < count; i++)
                Console.Write($"{list[i]} ");
           
        }
    }
}