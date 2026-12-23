public class Solution {
    public bool IsPalindrome(string s) {
        List <char> v = new List<char>();

        for(int k=0;k<s.Length;k++){
            if(char.IsLetterOrDigit(s[k])){
                v.Add(char.ToLower(s[k]));
            }
        }

        int i = 0;
        int j = v.Count - 1;

        while(i<j){
            if(v[i] != v[j]){
                return false;
            }
            i++;
            j--;
        }

        return true;



    }
}