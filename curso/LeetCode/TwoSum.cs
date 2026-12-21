/*using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1.LeetCode
{
    class TwoSum
    {
       static void Main(string[] args)
        {
            int[] nums = { 2, 7, 11, 15 };
            int target = 9;
            int[] result = TwoSumMethod(nums, target);
            Console.WriteLine($"[{result[0]}, {result[1]}]");
        }
        public static int[] TwoSumMethod(int[] nums, int target)
        {
            Dictionary<int, int> numDict = new Dictionary<int, int>();
            for (int i = 0; i < nums.Length; i++)
            {
                int complement = target - nums[i];
                if (numDict.ContainsKey(complement))
                {
                    return new int[] { numDict[complement], i };
                }
                if (!numDict.ContainsKey(nums[i]))
                {
                    numDict.Add(nums[i], i);
                }
            }
            throw new ArgumentException("No two sum solution");
        }
    }
}
*/