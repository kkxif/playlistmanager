using System;
using System.Collections.Generic;
using System.Linq;

namespace playlistsongs
{
    class Program
    {
        static void Main()
        {
            Playlist playlist = new Playlist();
            CSVRead.LoadSongs("songs_dataset.csv", playlist);

            bool running = true;

            while (running)
            {
                ShowMenu();
                Console.Write("Choice: ");
                string input = Console.ReadLine();

                switch (input)
                {
                    case "1": playlist.PlayNext(); break;
                    case "2": playlist.PlayPrevious(); break;
                    case "3": playlist.ShowAll(); break;
                    case "4":
                        Console.Write("Enter title: ");
                        int pos = playlist.FindByTitle(Console.ReadLine());
                        Console.WriteLine(pos >= 0 ? $"Found at {pos}" : "Not found");
                        break;
                    case "5": playlist.SortArtist(); break;
                    case "6": playlist.SortDuration(); break;
                    case "7": playlist.Shuffle(); break;
                    case "8": playlist.AddManual(); break;
                    case "9":
                        Console.Write("Title: ");
                        playlist.DeleteByTitle(Console.ReadLine());
                        break;
                    case "10":
                        Console.Write("Position: ");
                        playlist.DeleteByIndex(int.Parse(Console.ReadLine()));
                        break;
                    case "11":
                        Console.Write("Enter genre: ");
                        playlist.DisplayByGenre(Console.ReadLine());
                        break;
                        running = false; break;
                    case "12":
                        playlist.ShowTotalDuration();
                        break;

                    case "13":
                        running = false; break;

                    default: Console.WriteLine("Invalid option."); break;
                }
            }
        }

        static void ShowMenu()
        {
            Console.WriteLine("\n--- Playlist Menu ---");
            Console.WriteLine("1. Play next");
            Console.WriteLine("2. Play previous");
            Console.WriteLine("3. Show all songs");
            Console.WriteLine("4. Search song");
            Console.WriteLine("5. Sort by artist");
            Console.WriteLine("6. Sort by duration");
            Console.WriteLine("7. Shuffle playlist");
            Console.WriteLine("8. Add new song");
            Console.WriteLine("9. Delete by title");
            Console.WriteLine("10. Delete by position");
            Console.WriteLine("11. Display songs by genre");
            Console.WriteLine("12. Show total playlist duration");
            Console.WriteLine("13. Exit");


        }
    }

    public class Song
    {
        public Song Next { get; set; }

        public string Title { get; set; }
        public string Artist { get; set; }
        public string Album { get; set; }
        public string Genre { get; set; }
        public int LengthSeconds { get; set; }

        public Song(string artist, string title, string album, int seconds, string genre)
        {
            Artist = artist;
            Title = title;
            Album = album;
            LengthSeconds = seconds;
            Genre = genre;
        }

        public override string ToString()
        {
            return $"{Title} - {Artist} | {Album} | {LengthSeconds}s | {Genre}";
        }
    }

    public class Playlist
    {
        private Song start;
        private Song current;


        public void PlayNext()
        {
            current = current == null ? start : current.Next;

            Console.WriteLine(current != null
                ? $"Now playing: {current}"
                : "End of playlist reached.");
        }

        public void PlayPrevious()
        {
            if (current == null || current == start)
            {
                Console.WriteLine("No previous song.");
                return;
            }

            Song node = start;
            while (node.Next != current)
                node = node.Next;

            current = node;
            Console.WriteLine($"Now playing: {current}");
        }

        

        public void AddSong(Song song)
        {
            if (start == null)
            {
                start = song;
                return;
            }

            Song node = start;
            while (node.Next != null)
                node = node.Next;

            node.Next = song;
        }

        public void AddManual()
        {
            Console.Write("Title: ");
            string title = Console.ReadLine();

            Console.Write("Artist: ");
            string artist = Console.ReadLine();

            Console.Write("Album: ");
            string album = Console.ReadLine();

            Console.Write("Duration (seconds): ");
            int seconds = int.Parse(Console.ReadLine());

            Console.Write("Genre: ");
            string genre = Console.ReadLine();

            AddSong(new Song(artist, title, album, seconds, genre));
        }

        public void DeleteByTitle(string title)
        {
            if (start == null) return;

            if (start.Title.Equals(title, StringComparison.OrdinalIgnoreCase))
            {
                start = start.Next;
                return;
            }

            Song node = start;
            while (node.Next != null && !node.Next.Title.Equals(title, StringComparison.OrdinalIgnoreCase))
                node = node.Next;

            if (node.Next != null)
                node.Next = node.Next.Next;
        }

        public void DeleteByIndex(int index)
        {
            if (index < 0 || start == null) return;

            if (index == 0)
            {
                start = start.Next;
                return;
            }

            Song node = start;
            for (int i = 0; i < index - 1 && node.Next != null; i++)
                node = node.Next;

            if (node.Next != null)
                node.Next = node.Next.Next;
        }

       

        public void ShowAll()
        {
            Song node = start;

            if (node == null)
            {
                Console.WriteLine("Playlist empty.");
                return;
            }

            while (node != null)
            {
                Console.WriteLine(node);
                node = node.Next;
            }
        }

        public int FindByTitle(string title)
        {
            Song node = start;
            int pos = 0;

            while (node != null)
            {
                if (node.Title.Equals(title, StringComparison.OrdinalIgnoreCase))
                    return pos;

                node = node.Next;
                pos++;
            }
            return -1;
        }

        

        public void SortArtist()
        {
            Rebuild(GetAll().OrderBy(s => s.Artist).ToList());
        }

        public void SortDuration()
        {
            Rebuild(GetAll().OrderBy(s => s.LengthSeconds).ToList());
        }

        public void Shuffle()
        {
            var list = GetAll();
            Random r = new Random();

            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = r.Next(i + 1);
                (list[i], list[j]) = (list[j], list[i]);
            }

            Rebuild(list);
        }

      
        private List<Song> GetAll()
        {
            List<Song> songs = new List<Song>();
            Song node = start;

            while (node != null)
            {
                songs.Add(node);
                node = node.Next;
            }
            return songs;
        }

        private void Rebuild(List<Song> songs)
        {
            start = null;
            current = null;

            foreach (Song s in songs)
            {
                s.Next = null;
                AddSong(s);
            }
        }

        public void ShowTotalDuration()
        {
            int totalSeconds = 0;
            Song node = start;

            while (node != null)
            {
                totalSeconds += node.LengthSeconds;
                node = node.Next;
            }

            int minutes = totalSeconds / 60;
            int seconds = totalSeconds % 60;

            Console.WriteLine($"Total playlist duration: {minutes}m {seconds}s");
        }
        public void DisplayByGenre(string genre)
        {
            Song node = start;
            bool found = false;

            while (node != null)
            {
                if (node.Genre.Equals(genre, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine(node);
                    found = true;
                }
                node = node.Next;
            }

            if (!found)
                Console.WriteLine("No songs found for that genre.");
        }




    }
}
    

