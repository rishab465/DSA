public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        int n = nums.Length ;
        List<int> v = new List<int>();
        for(int i=0;i<n;i++){
            for(int j = i+1;j<n;j++){
                if(nums[i] + nums[j] == target){
                    v.Add(i);
                    v.Add(j);
                }
            }
        }
        return v.ToArray();
    }
}