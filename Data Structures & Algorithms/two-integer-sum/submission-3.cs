public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        Dictionary<int, int> visited = new();

        for (int i = 0; i < nums.Length; i++) {
            int complement = target - nums[i];
            if (visited.TryGetValue(complement, out int previousIndex)) {
                return new int[] { previousIndex, i };
            }

            visited[nums[i]] = i;
        }
        return Array.Empty<int>();
    }
}
