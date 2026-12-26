public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs) {
        var res = new Dictionary<string, List<string>>();

        foreach (var item in strs) {
            char[] charAarray = item.ToCharArray();
            Array.Sort(charAarray);
            string sortedS = new string(charAarray);
            if (!res.ContainsKey(sortedS)){
                res[sortedS] = new List<string>();
            }
            res[sortedS].Add(item);
        }
        return res.Values.ToList<List<string>>();
    }
}
