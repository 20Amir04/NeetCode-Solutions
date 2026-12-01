public class Solution {
    public bool hasDuplicate(int[] nums) {
         int n = nums.Length;
  HashSet<int> unics = new HashSet<int>();

  for (int i = 0; i < n; i++)
  {
      unics.Add(nums[i]);
  }

  if (unics.Count == n)
  {
      return false;
  }
  else
  {
      return true;
  } 
    }
}