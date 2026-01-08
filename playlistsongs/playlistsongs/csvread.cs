using System;
using System.IO;

namespace playlistsongs
{
    public static class CSVRead
    {
        public static void LoadSongs(string filename, Playlist playlist)
        {
            if (!File.Exists(filename))
            {
                Console.WriteLine("CSV file not found.");
                return;
            }

            using (StreamReader reader = new StreamReader(filename))
            {
                SkipHeader(reader);

                while (!reader.EndOfStream)
                {
                    string[] row = reader.ReadLine().Split(',');
                    playlist.AddSong(CreateSong(row));
                }
            }
        }

        private static void SkipHeader(StreamReader reader)
        {
            if (!reader.EndOfStream)
                reader.ReadLine();
        }

        private static Song CreateSong(string[] data)
        {
            string title = data[1].Trim();
            string artist = data[2].Trim();
            string album = data[3].Trim();
            string genre = data[5].Trim();

            string[] time = data[4].Split(':');
            int seconds = int.Parse(time[0]) * 60 + int.Parse(time[1]);

            return new Song(artist, title, album, seconds, genre);
        }
    }
}
