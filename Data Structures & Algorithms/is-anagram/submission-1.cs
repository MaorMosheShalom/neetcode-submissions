public class Solution {
    public bool IsAnagram(string s, string t) {
        if(s.Length != t.Length) return false;
        
        ///Option A:
        // a-z 26 letters.
        // array the size of 26 each cell is a leeter by the order of the aplhabetic.
        // letter-'a' is the number of the cell
        // first input adding second substracting but no under 0;
        
        int[] lettersCounter = new int[26];
        for(int i = 0; i < s.Length; i++)
            lettersCounter[s[i]-'a'] = lettersCounter[s[i]-'a'] + 1;
        for(int i = 0; i < t.Length; i++){
            if(lettersCounter[t[i]-'a'] <= 0) return false;
            lettersCounter[t[i]-'a'] = lettersCounter[t[i]-'a'] - 1;
        }
        return true;
        


        // Option B:
        // Dictionary<string, int> letterOnTimes
        // on the first input adding on the secend input substructing and see no result is under 0;


    }
}
