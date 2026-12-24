public class Solution {
    public bool ContainsDuplicate(int[] nums) {
        int n = nums.Length;
        HashSet <int> v = new HashSet<int> ();

        for(int i =0;i<n;i++){
            if(v.Contains(nums[i])){
                return true;
            }
            v.Add(nums[i]);
        }

        return false;
    }
}