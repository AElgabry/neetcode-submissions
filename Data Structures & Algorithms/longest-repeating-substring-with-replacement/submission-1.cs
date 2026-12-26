public class Solution {
    public int CharacterReplacement(string s, int k) {
        var dic = new Dictionary<char,int>();
        int left = 0;
        int max = 0;
        
        for(int right = 0 ; right < s.Length ; right++)
        {
            if(dic.ContainsKey(s[right]))
            {
                dic[s[right]]++;
            }
            else
            {
                dic.Add(s[right] , 1);
            }
            int windowLength = right+1-left;
            if(windowLength - dic.Max(v=>v.Value)<=k)
            {
                max= Math.Max(max, windowLength);
            }
            else
            {
                dic[s[left]]--;
                left++;
            }

        }
        return max;

    }
}
