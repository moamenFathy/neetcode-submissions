public class Solution {
    public List<List<int>> ThreeSum(int[] nums) {
Array.Sort(nums);
    var result = new List<List<int>>();

    for (int i = 0; i < nums.Length - 2; i++) {
        // لو الرقم المثبت أكبر من 0، مستحيل المجموع يوصل 0 بعد كده
        if (nums[i] > 0) break;

        // تخطي التكرار للرقم الأول
        if (i > 0 && nums[i] == nums[i - 1]) continue;

        int left = i + 1;
        int right = nums.Length - 1;

        while (left < right) {
            int sum = nums[i] + nums[left] + nums[right];

            if (sum == 0) {
                result.Add(new List<int> { nums[i], nums[left], nums[right] });

                // تخطي التكرار لـ left و right
                while (left < right && nums[left] == nums[left + 1]) left++;
                while (left < right && nums[right] == nums[right - 1]) right--;

                // نتحرك للخطوة اللي بعدها
                left++;
                right--;
            } else if (sum < 0) {
                left++;  // محتاجين نكبر المجموع
            } else {
                right--; // محتاجين نصغر المجموع
            }
        }
    }

    return result;
    }
}
