public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        int n = nums.Length ;
        Dictionary<int , int> map = new Dictionary<int , int> ();
        List<int> v = new List<int>();
        for(int i =0;i<n;i++){
            if(map.ContainsKey(target - nums[i])){
                v.Add(i);
                v.Add(map[target - nums[i]]);
            }

            map[nums[i]] = i;
         }
        return v.ToArray();
    }
}