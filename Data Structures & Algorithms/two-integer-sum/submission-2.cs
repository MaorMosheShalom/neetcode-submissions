public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        Dictionary<int, int> numToIdx = new();
        for (int i = 0; i < nums.Length; i++) {
            if(numToIdx.ContainsKey(target - nums[i]))
                return new int[] {numToIdx[target - nums[i]], i};
            numToIdx[nums[i]] = i;
        }
        return new int[0];
    }
}
