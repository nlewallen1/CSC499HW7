public class Solution {
    public int LargestAltitude(int[] gain) {
        int max = 0;
        int curr = 0;
        for (int i = 0; i < gain.Length; i++)
        {
            curr += gain[i];
            if (curr > max)
            {
                max = curr;
            }
        }
        return max;
    }
}