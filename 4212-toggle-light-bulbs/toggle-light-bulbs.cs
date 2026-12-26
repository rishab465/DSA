public class Solution {
    public IList<int> ToggleLightBulbs(IList<int> bulbs) {
        

        Dictionary <int , int> map = new Dictionary<int , int>();
        List<int> array = new List<int>();
        for(int i =0;i<bulbs.Count;i++){
            if(map.ContainsKey(bulbs[i])){
                map[bulbs[i]]++;
            }else{
                map[bulbs[i]] = 1;
            }
        }

        foreach(var item in map){
            if(item.Value % 2 == 0){
                continue;
            }else{
                array.Add(item.Key);
            }
        }

        array.Sort();

        return array;
    }
}