public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs) {
        Dictionary<string, List<string>> groups = new();

        foreach(var str in strs) {
            var key = new string(str.OrderBy(word => word).ToArray());

            if (!groups.ContainsKey(key))
                groups[key] = new List<string>();

            groups[key].Add(str);
        }

        return new List<List<string>>(groups.Values);
    }
}
