public class Solution {
    public bool IsAnagram(string s, string t) {
        return s.OrderBy(k => k).SequenceEqual(t.OrderBy(k => k));
    }
}
