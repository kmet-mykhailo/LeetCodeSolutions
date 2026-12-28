namespace LeetcodeConsoleApp.Solutions.BinarySearch
{
    public class FindPeakElementSolutionV2: ISolution<int[], int>, ISolution
    {
        public void Run()
        {
            int[][] inputs = [
                //[1],
                //[1, 2, 1, 3, 5, 6, 4], 
                //[1, 2, 3, 1]
                //[1,2]
                [-2147483647,-2147483646], // 1
                [3,2,1], // 0
                [1,3,2,1] // 1
            ];
            foreach (var input in inputs)
            {
                int result = Solve(input);
                Console.WriteLine($"Result {result}");
            }
        }
        
        public int Solve(int[] nums)
        {
            var bad = -1;
            var good = nums.Length;
            while(good - bad > 1){
                var mid = bad + (good - bad)/ 2;
                if(mid == nums.Length - 1 || nums[mid + 1] < nums[mid])
                {
                    good = mid;
                } else
                {
                    bad = mid;
                }
            }

            return good;
        }
    }
}
