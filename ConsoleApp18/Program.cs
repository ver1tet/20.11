using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;

public class Poem
{
    public string Title { get; set; }
    public string Author { get; set; }
    public int Year { get; set; }
    public string Text { get; set; }
    public string Theme { get; set; }

    public Poem(string title, string author, int year, string text, string theme)
    {
        Title = title;
        Author = author;
        Year = year;
        Text = text;
        Theme = theme;
    }

    public override string ToString()
    {
        return $"{Title} | {Author} | {Year} | {Theme}\n{Text}";
    }


    public string ToFileString()
    {
        return $"{Title}|||{Author}|||{Year}|||{Theme}|||{Text}";
    }

    public static Poem FromFileString(string line)
    {
        var parts = line.Split("|||");
        return new Poem(parts[0], parts[1], int.Parse(parts[2]), parts[4], parts[3]);
    }
}


public class PoemCollection
{
    private List<Poem> poems = new();

    public void AddPoem(Poem poem) => poems.Add(poem);

    public void RemovePoem(string title)
    {
        poems.RemoveAll(p => p.Title.Equals(title, StringComparison.OrdinalIgnoreCase));
    }

    public void EditPoem(string title, Poem newPoem)
    {
        for (int i = 0; i < poems.Count; i++)
        {
            if (poems[i].Title.Equals(title, StringComparison.OrdinalIgnoreCase))
            {
                poems[i] = newPoem;
                return;
            }
        }
    }

    public List<Poem> Search(string pattern)
    {
        var regex = new Regex(pattern, RegexOptions.IgnoreCase);
        var result = new List<Poem>();
        foreach (var poem in poems)
        {
            if (regex.IsMatch(poem.Title) ||
                regex.IsMatch(poem.Author) ||
                regex.IsMatch(poem.Text) ||
                regex.IsMatch(poem.Theme))
            {
                result.Add(poem);
            }
        }
        return result;
    }

    public void SaveToFile(string path)
    {
        var lines = new List<string>();
        foreach (var poem in poems)
            lines.Add(poem.ToFileString());
        File.WriteAllLines(path, lines);
    }

    public void LoadFromFile(string path)
    {
        if (!File.Exists(path)) return;
        var lines = File.ReadAllLines(path);
        poems.Clear();
        foreach (var line in lines)
            poems.Add(Poem.FromFileString(line));
    }

    public void ShowAll()
    {
        foreach (var poem in poems)
            Console.WriteLine(poem + "\n");
    }
}

class Program
{
    static void Main()
    {
        var collection = new PoemCollection();

        collection.AddPoem(new Poem(
            "Сонце", "Іван Франко", 1898,
            "Сонце сходить, пташки співають",
            "Природа"
        ));
        collection.AddPoem(new Poem(
            "Надія", "Леся Українка", 1903,
            "Моя душа прагне світла",
            "Почуття"
        ));

        Console.WriteLine("=== Всі вірші ===");
        collection.ShowAll();

        Console.WriteLine("=== Пошук 'світла' ===");
        var searchResults = collection.Search("світла");
        foreach (var poem in searchResults)
            Console.WriteLine(poem + "\n");

        collection.EditPoem("Надія", new Poem(
            "Надія", "Леся Українка", 1903,
            "Моя душа прагне миру",
            "Почуття"
        ));

        collection.RemovePoem("Сонце");

        collection.SaveToFile("poems.txt");

        var loadedCollection = new PoemCollection();
        loadedCollection.LoadFromFile("poems.txt");

        Console.WriteLine("=== Завантажено з файлу ===");
        loadedCollection.ShowAll();
    }
}
