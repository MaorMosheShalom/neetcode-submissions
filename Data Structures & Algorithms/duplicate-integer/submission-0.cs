public class Solution {
    public bool hasDuplicate(int[] nums) {
        Dictionary<int, bool> numbersPass = new();
        foreach(int num in nums) {
            if(numbersPass.ContainsKey(num))
                return true;
            numbersPass[num] = true;
        }
        return false;
    }
}