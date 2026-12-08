public class Solution {
    public bool hasDuplicate(int[] nums) {
        Dictionary<int, bool> numbersPass = new();
        for(int i = 0; i < nums.Length; i++) {
            if(numbersPass.ContainsKey(nums[i]))
                return true;
            numbersPass[nums[i]] = true;
        }
        return false;
    }
}