public class Solution {
    public bool hasDuplicate(int[] nums) {
        HashSet<int> numbersPass = new HashSet<int>(nums.Length);
        foreach(int num in nums)
            if(!numbersPass.Add(num))
                return true;
        return false;
    }
}