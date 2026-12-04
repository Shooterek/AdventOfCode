using System.Security.Cryptography;
using AoE2026.Utils;

namespace AoE2026;

public class Day2 : EntireStringDay
{
    private static string LetterSequence = "roygbv";
    private static string DoubledLetterSequence = LetterSequence + LetterSequence;

    private Dictionary<(char, char), int> mapping = [];
    private List<int> distance = [6, 1, 2, 3, 4, 5];

    public Day2()
    {
        for (int i = 0; i < LetterSequence.Length; i++)
        {
            var counter = distance.Count - i;
            for (int j = 0; j < LetterSequence.Length; j++)
            {
                var startLetter = LetterSequence[i];
                var targetLetter = LetterSequence[j];
                mapping[(startLetter, targetLetter)] = distance[counter++ % distance.Count];
            }
        }
    }

    protected override object FirstTask()
    {
        return GetMaxDistance(this.Input);
    }

    protected override object SecondTask()
    {
        var modifiedInstructions = this.Input
            .Select(x => (x, distance[LetterSequence.IndexOf(x)]))
            .OrderByDescending(x => x.Item2)
            .Select(x => x.Item1);

        return GetMaxDistance(modifiedInstructions);
    }

    private int GetMaxDistance(IEnumerable<char> instructions)
    {
        var maxDistance = 0;
        var currentLetter = LetterSequence[0];
        foreach (var letter in instructions)
        {
            maxDistance += mapping[(currentLetter, letter)];
            currentLetter = letter;
        }

        return maxDistance;
    }
}
