public class Solution {
    public bool IsAnagram(string s, string t) {
 s = s.ToLower();
t = t.ToLower();

if (s.Length != t.Length)
{
    return false;
}

Dictionary<char, int> dict = new Dictionary<char, int>();

foreach (char c in s)
{
    if (!dict.ContainsKey(c))
    {
        dict.Add(c, 1);
    }
    else
    {
        dict[c]++;
    }
}


foreach (char c in t)
{
    if (!dict.ContainsKey(c) || dict[c] == 0)
    {
        return false;
    }
    
    dict[c]--;
}
    
return true;
}
}