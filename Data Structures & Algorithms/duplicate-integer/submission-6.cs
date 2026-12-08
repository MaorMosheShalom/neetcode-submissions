public class Solution {
    public bool hasDuplicate(int[] nums) {
        HashSet<int> numbersPass = new(nums.Length);
        for(int i = 0; i < nums.Length; i++) {
            if(numbersPass.Contains(nums[i]))
                return true;
            numbersPass.Add(nums[i]);
        }
        return false;
    }
}