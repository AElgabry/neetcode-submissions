public class Solution {
    public int LengthOfLongestSubstring(string s) {
        HashSet<char> window = new HashSet<char>();
    int left = 0;
    int best = 0;

    for (int right = 0; right < s.Length; right++)
    {
        while (window.Contains(s[right]))
        {
            window.Remove(s[left]);
            left++;
        }

        window.Add(s[right]);
        best = Math.Max(best, window.Count);
    }

    return best;
    }
}
