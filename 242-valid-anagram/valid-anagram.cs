public class Solution {
    public bool IsAnagram(string s, string t) {

        if(s.Length != t.Length)
            return false;

        Dictionary <char , int> v = new Dictionary <char , int> ();

        for(int i =0;i<s.Length;i++){
            if(v.ContainsKey(s[i])){
                v[s[i]]++;
            }else{
                v[s[i]] = 1;
            }
            

            
        }

        for(int i =0;i<t.Length;i++){

            if(!v.ContainsKey(t[i])){
                return false;
            }

            v[t[i]]--;
            if(v[t[i]] == 0){
                v.Remove(t[i]);
            }
        }
        if(v.Count == 0){
            return true;
        }else{
            return false;
        }
    }
}