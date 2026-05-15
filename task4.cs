using System;
using System.Collections;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Hashtable catalog = new Hashtable();

        while (true)
        {
            Console.WriteLine("\n=-=-=-=-= КАТАЛОГ CD =-=-=-=-=");
            Console.WriteLine("1 - Додати диск");
            Console.WriteLine("2 - Видалити диск");
            Console.WriteLine("3 - Додати пісню");
            Console.WriteLine("4 - Видалити пісню");
            Console.WriteLine("5 - Переглянути весь каталог");
            Console.WriteLine("6 - Переглянути диск");
            Console.WriteLine("7 - Пошук пісень виконавця");
            Console.WriteLine("0 - Вихід");
            Console.WriteLine("=-=-=-=-=-=-=-=-=-=-=-=-=-=-=");
            Console.Write("\nВаш вибір: ");
            string choice = Console.ReadLine();

            switch (choice) {
                case "1": AddDisk(catalog); break; // ДОДАТИ ДИСК
                case "2": RemoveDisk(catalog); break; // ВИДАЛИТИ ДИСК
                case "3": AddSong(catalog); break; // ДОДАТИ ПІСНЮ
                case "4": RemoveSong(catalog); break; // ВИДАЛИТИ ПІСНЮ
                case "5": ShowCatalog(catalog); break; // ВЕСЬ КАТАЛОГ
                case "6": ShowDisk(catalog); break; // ОКРЕМИЙ ДИСК
                case "7": FindArtist(catalog); break; // ПОШУК ВИКОНАВЦЯ
                case "0": return; // ВИХІД
                default: Console.WriteLine("Невірний вибір!"); break; //ІНШЕ ЗНАЧЕННЯ
            }
        }
    }

    // ДОДАТИ ДИСК - РЕАЛІЗАЦІЯ
    static void AddDisk(Hashtable catalog)
    {
        Console.Write("Введіть назву диска: ");
        string diskName = Console.ReadLine();

        if (catalog.ContainsKey(diskName))
        {
            Console.WriteLine("Такий диск вже існує!");
            return;
        }

        catalog[diskName] = new ArrayList();

        Console.WriteLine("Диск додано.");
    }

    // ВИДАЛИТИ ДИСК - РЕАЛІЗАЦІЯ
    static void RemoveDisk(Hashtable catalog)
    {
        Console.Write("Введіть назву диска: ");
        string diskName = Console.ReadLine();

        if (catalog.ContainsKey(diskName))
        {
            catalog.Remove(diskName);
            Console.WriteLine("Диск видалено.");
        }
        else
        {
            Console.WriteLine("Диск не знайдено.");
        }
    }

    // ДОДАТИ ПІСНЮ - РЕАЛІЗАЦІЯ
    static void AddSong(Hashtable catalog)
    {
        Console.Write("Введіть назву диска: ");
        string diskName = Console.ReadLine();

        if (!catalog.ContainsKey(diskName))
        {
            Console.WriteLine("Диск не знайдено.");
            return;
        }

        Console.Write("Назва пісні: ");
        string song = Console.ReadLine();

        Console.Write("Виконавець: ");
        string artist = Console.ReadLine();

        ArrayList songs = (ArrayList)catalog[diskName];

        songs.Add(song + " - " + artist);

        Console.WriteLine("Пісню додано.");
    }

    // ВИДАЛИТИ ПІСНЮ - РЕАЛІЗАЦІЯ
    static void RemoveSong(Hashtable catalog)
    {
        Console.Write("Введіть назву диска: ");
        string diskName = Console.ReadLine();

        if (!catalog.ContainsKey(diskName))
        {
            Console.WriteLine("Диск не знайдено.");
            return;
        }

        ArrayList songs = (ArrayList)catalog[diskName];

        Console.Write("Введіть назву пісні: ");
        string songName = Console.ReadLine();
        bool found = false;
        for (int i = 0; i < songs.Count; i++)
        {
            string song = (string)songs[i];
            if (song.StartsWith(songName + " - "))
            {
                songs.RemoveAt(i);
                found = true;
                Console.WriteLine("Пісню видалено.");
                break;
            }
        }
        if (!found) { Console.WriteLine("Пісню не знайдено."); }
    }

    // ВЕСЬ КАТАЛОГ - РЕАЛІЗАЦІЯ
    static void ShowCatalog(Hashtable catalog)
    {
        if (catalog.Count == 0)
        {
            Console.WriteLine("Каталог порожній.");
            return;
        }

        Console.WriteLine("\n=-=-=-=-= ВЕСЬ КАТАЛОГ =-=-=-=-=");

        foreach (DictionaryEntry entry in catalog)
        {
            Console.WriteLine($"\nДиск: {entry.Key}");

            ArrayList songs = (ArrayList)entry.Value;

            if (songs.Count == 0)
            {
                Console.WriteLine("  Немає пісень.");
            }
            else
            {
                foreach (string song in songs)
                {
                    Console.WriteLine("  " + song);
                }
            }
        }
    }

    // ОКРЕМИЙ ДИСК - РЕАЛІЗАЦІЯ
    static void ShowDisk(Hashtable catalog)
    {
        Console.Write("Введіть назву диска: ");
        string diskName = Console.ReadLine();

        if (!catalog.ContainsKey(diskName))
        {
            Console.WriteLine("Диск не знайдено.");
            return;
        }

        Console.WriteLine($"\nДиск: {diskName}");

        ArrayList songs = (ArrayList)catalog[diskName];

        if (songs.Count == 0)
        {
            Console.WriteLine("Немає пісень.");
        }
        else
        {
            foreach (string song in songs)
            {
                Console.WriteLine(song);
            }
        }
    }

    // ПОШУК ВИКОНАВЦЯ - РЕАЛІЗАЦІЯ
    static void FindArtist(Hashtable catalog)
    {
        Console.Write("Введіть виконавця: ");
        string artist = Console.ReadLine();

        bool found = false;

        Console.WriteLine("\nРезультати пошуку:\n");

        foreach (DictionaryEntry entry in catalog)
        {
            string diskName = (string)entry.Key;

            ArrayList songs = (ArrayList)entry.Value;

            foreach (string song in songs)
            {
                if (song.ToLower().Contains(artist.ToLower()))
                {
                    Console.WriteLine($"Диск: {diskName}");
                    Console.WriteLine($"Пісня: {song}\n");

                    found = true;
                }
            }
        }

        if (!found)
        {
            Console.WriteLine("Нічого не знайдено.");
        }
    }
}