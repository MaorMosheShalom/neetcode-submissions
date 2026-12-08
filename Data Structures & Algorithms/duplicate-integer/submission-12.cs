public class Solution {
    public bool hasDuplicate(int[] nums) {
        HashSet<int> numbersPass = new HashSet<int>(nums.Length);
        for(int i = 0; i < nums.Length; i++)
            if(!numbersPass.Add(nums[i]))
                return true;
        return false;
    }
}