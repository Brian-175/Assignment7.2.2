using System.Globalization;

class Program
{
    static void Main(string[] args)
    {
        string s = "AEApUe";
        Console.WriteLine(s);
        Console.WriteLine(VowelReverse(s));

    }

    static string VowelReverse(string s)
    {
        char[] chars = s.ToCharArray();
        int left = 0;
        int right = chars.Length - 1;

        while (left < right)
        {
            
            while (left < right && !IsVowel(chars[left]))
                left++;

            
            while (left < right && !IsVowel(chars[right]))
                right--;

            
            if (left < right)
            {
                char temp = chars[left];
                chars[left] = chars[right];
                chars[right] = temp;

                left++;
                right--;
            }
        }

        return new string(chars);
    }

    static bool IsVowel(char c)
    {
        char lower = char.ToLower(c);
        return lower == 'a' || lower == 'e' || lower == 'i' || lower == 'o' || lower == 'u';
    }
}
