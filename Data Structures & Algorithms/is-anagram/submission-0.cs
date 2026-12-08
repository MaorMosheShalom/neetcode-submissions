public class Solution {
    public bool IsAnagram(string s, string t) {
        if(s.Length != t.Length) return false;
        
        ///Option A:
        // a-z 26 letters.
        // array the size of 26 each cell is a leeter by the order of the aplhabetic.
        // letter-'a' is the number of the cell
        // first input adding second substracting but no under 0;
        
        int[] lettersCounter = new int[26];
        foreach(char c in s)
            lettersCounter[c-'a'] = lettersCounter[c-'a'] + 1;
        foreach(char c in t){
            if(lettersCounter[c-'a'] <= 0) return false;
            lettersCounter[c-'a'] = lettersCounter[c-'a'] - 1;
        }
        return true;
        


        // Option B:
        // Dictionary<string, int> letterOnTimes
        // on the first input adding on the secend input substructing and see no result is under 0;


    }
}
