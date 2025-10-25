namespace DiscussingAlgorithims
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int mean(int n) {
                int sum = 0;
                if (n == 0)
                {
                    return 0;
                }
                else
                {
                    for (int i = 0; i < n; i++)
                    {
                        Console.WriteLine("Enter a number: ");
                        int a = int.Parse(Console.ReadLine());
                        sum += a;
                    }
                    int result = sum / n;
                    return result;
                }
            }
            int median(int n)
            {
                if (n == 0)
                {
                    return 0;
                }
                else
                {
                    int[] nums= new int[n];
                    for (int i = 0; i < n; i++)
                    {
                        Console.WriteLine("Enter a number: ");
                        int a = int.Parse(Console.ReadLine());
                        nums[i] = a;
                    }
                    Array.Sort(nums);
                    if (n % 2 == 0)
                    {
                        return (nums[(n / 2)] + nums[(n / 2) - 1]) / 2;
                    }
                    else
                    {
                        return nums[n / 2];
                    }
                }
            }
            int max(int n)
            {
                if (n == 0)
                {
                    return 0;
                }
                else
                {
                    int[] nums = new int[n];
                    for (int i = 0; i < n; i++)
                    {
                        Console.WriteLine("Enter a number: ");
                        int a = int.Parse(Console.ReadLine());
                        nums[i] = a;
                    }
                    Array.Sort(nums);
                    return nums[n-1];
                }
            }
            int min(int n)
            {
                if (n == 0)
                {
                    return 0;
                }
                else
                {
                    int[] nums = new int[n];
                    for (int i = 0; i < n; i++)
                    {
                        Console.WriteLine("Enter a number: ");
                        int a = int.Parse(Console.ReadLine());
                        nums[i] = a;
                    }
                    Array.Sort(nums);
                    return nums[0];
                }
            }
        }
    }
}
