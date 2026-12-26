public class Solution {
    public bool IsPalindrome(string s) {
      s = new string(s.Where(char.IsLetterOrDigit).ToArray()).ToLower();
      return s.SequenceEqual(s.Reverse());
    }
}
