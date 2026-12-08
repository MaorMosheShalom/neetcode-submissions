public class Solution {
    public bool hasDuplicate(int[] nums) {
        return (new HashSet<int>(nums)).Count != nums.Length;




        /*HashSet<int> numbersPass = new HashSet<int>(nums.Length);
        foreach(int num in nums)
            if(!numbersPass.Add(num))
                return true;
        return false;*/
    }
}