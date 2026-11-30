public class Solution
{
    public string MergeAlternately(string word1, string word2)
    {
        StringBuilder sb = new StringBuilder();

        int i;

        for (i = 0; i < Math.Min(word1.Length, word2.Length); i++)
        {
            sb.Append(word1[i]);
            sb.Append(word2[i]);
        }

        if (word1.Length > word2.Length)
        {
            sb.Append(word1.Substring(i));
        }
        else if (word2.Length > word1.Length)
        {
            sb.Append(word2.Substring(i));
        }

        return sb.ToString();
    }
}