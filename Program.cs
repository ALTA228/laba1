using System;
using System.Linq;

class Program
{
    static void Main()
    {
        string s1 = "курінь";
        string reversed = new string(s1.Reverse().ToArray());
        Console.WriteLine("1. Рядок: " + s1);
        Console.WriteLine(s1 == reversed ? "Це паліндром" : "Не паліндром");

        string s2 = "абпаваа";
        char lastChar = s2[s2.Length - 1];
        string result = s2.Replace(lastChar.ToString(), "!!");
        Console.WriteLine("\n2. Рядок до: " + s2);
        Console.WriteLine("Рядок після: " + result);

        string sentence = "Це просте завдання для перевірки алгоритму";
        string[] words = sentence.Split(new[] { ' ', ',', '.', '!', '?' }, StringSplitOptions.RemoveEmptyEntries);
        string longest = words.OrderByDescending(w => w.Length).First();
        Console.WriteLine("\n3. Речення: " + sentence);
        Console.WriteLine("Найдовше слово: " + longest);

        string firstSentence = "Сонце світить дуже яскраво";
        string secondSentence = "Програмування робить життя цікавішим";

        string[] w1 = firstSentence.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        string[] w2 = secondSentence.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        var newSentence = w1.Where((word, index) => index % 2 == 0)
                            .Concat(w2.Where((word, index) => index % 2 == 1));

        Console.WriteLine("\n4. Перше речення: " + firstSentence);
        Console.WriteLine("   Друге речення: " + secondSentence);
        Console.WriteLine("   Нова фраза: " + string.Join(" ", newSentence));
    }
}
