/* Assignment 5.3.2
2. You are climbing a staircase. It takes n steps to reach the top.
Each time you can either climb 1 or 2 steps. In how many distinct ways can you climb to the top?

Example 1:
Input: n = 2
Output: 2
Explanation: There are two ways to climb to the top.
1. 1 step + 1 step
2. 2 steps

Example 2:
Input: n = 3
Output: 3
Explanation: There are three ways to climb to the top.
1. 1 step + 1 step + 1 step
2. 1 step + 2 steps
3. 2 steps + 1 step
Hint: This problem can be solved using dynamic programming or recursion with memoization. The number of ways to reach the nth step is the sum of the ways to reach the (n-1)th step and the (n-2)th step, which resembles the Fibonacci sequence.
*/

public class Program
{
    public static void Main(string[] args)
    {
        int n1 = 2;
        Console.WriteLine("Ways to climb 2 stairs:");
        Console.WriteLine(countWaysRecursive(n1)); // Output: 2

        int n2 = 3;
        Console.WriteLine("Ways to climb 3 stairs:");
        Console.WriteLine(countWaysRecursive(n2)); // Output: 3

        int n3 = 5;
        Console.WriteLine("Ways to climb 5 stairs:");
        Console.WriteLine(countWaysRecursive(n3)); // Output: 8
    }

    public static int countWaysRecursive(int n)
    {
        if (n == 0 || n == 1) // base cases
        {
            return 1;
        }

        return countWaysRecursive (n - 1) + countWaysRecursive(n - 2); // recursive case
    }
}