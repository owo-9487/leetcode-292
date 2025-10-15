namespace leetcode_292
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool CanWinNim(int n)
            {
                if (n % 4 == 0)
                    return false;
                return true;
            }
            
            Console.Write("Input: n = ");
            string input = Console.ReadLine();
            int n = int.Parse(input);
            bool result = CanWinNim(n);
            Console.WriteLine($"Output: {result.ToString().ToLower()}");
        }
    }
}
