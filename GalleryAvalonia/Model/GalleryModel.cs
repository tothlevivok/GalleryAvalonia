using Avalonia.Media.Imaging;
using Avalonia.Platform;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace GalleryAvalonia.Model
{

    public class GalleryModel
    {
        private Random _r;
        private List<GalleryPainting> _lista;
        private string[] _adjectives = { "Ethereal", "Fleeting", "Forgotten", "Golden", "Luminous", "Misty", "Nocturnal", "Radiant", "Silent", "Solitary" };

        private string[] _nouns = { "Dream", "Echo", "Garden", "Harbor", "Horizon", "Memory", "Passage", "Reflection", "Twilight", "Whisper" };

        private string[] _painterNames = { "Leonardo da Vinci", "Michelangelo", "Vincent van Gogh", "Claude Monet", "Pablo Picasso" };

        private string[] _artworkConditions = { "Pristine", "Lightly Aged",  "Restored", "Weathered" };

        private int _currentPaintingNumber;

        public event EventHandler<GalleryEventArgs> PaintingChanged;
        public GalleryModel(int numOfPaintings) 
        {
            _r = new Random();
            _lista = new List<GalleryPainting>();
            GenerateGallery(numOfPaintings);
            _currentPaintingNumber = 0;
        }
        
        private void GenerateGallery(int count)
        {

            for (int i = 0; i < count; i++)
            {
                string name = _adjectives[_r.Next(_adjectives.Length)].ToString() + " " + _nouns[_r.Next(_nouns.Length)].ToString();
                string painter = _painterNames[_r.Next(_painterNames.Length)].ToString();
                string condition = _artworkConditions[_r.Next(_artworkConditions.Length)].ToString();
                string price = _r.Next(100, 1000).ToString();
                if (condition == _artworkConditions[0])
                {
                    price = (int.Parse(price) * 10).ToString();
                }

                else if (condition == _artworkConditions[1])
                {
                    price = (int.Parse(price) * 7).ToString();
                }

                else if (condition == _artworkConditions[2])
                {
                    price = (int.Parse(price) * 3).ToString();
                }

                else if (condition == _artworkConditions[3])
                {
                    price = (int.Parse(price) -50).ToString();
                }

                int imgNum = _r.Next(1,7);
                Uri uri = new Uri($"avares://GalleryAvalonia/Assets/Painting{imgNum}.jpg");
                using Stream stream = AssetLoader.Open(uri);
                Bitmap cardImage = new Bitmap(stream);
                GalleryPainting painting = new GalleryPainting(name, painter, condition, price, cardImage);
            
                _lista.Add(painting);
            }
        }

        public GalleryPainting GetPainting(int num)
        {
            if (num < 0 || num >= _lista.Count)
            {
                return _lista[0];
            }
            return _lista[num];
        }

        public void NextPainting()
        {
            if (_currentPaintingNumber < _lista.Count - 1)
            {
                _currentPaintingNumber++;
                PaintingChanged?.Invoke(this, new GalleryEventArgs(GetPainting(_currentPaintingNumber), _currentPaintingNumber));
            }
            if (_currentPaintingNumber == 7)
            {
                return;
            }
        }

        public void PrevPainting()
        {
            if (_currentPaintingNumber > 0)
            {
                _currentPaintingNumber--;
                PaintingChanged?.Invoke(this, new GalleryEventArgs(GetPainting(_currentPaintingNumber), _currentPaintingNumber));
            }
            if (_currentPaintingNumber == 0)
            {
                return;
            }
        }

        public int GetNumberOfPainting()
        {
            return _lista.Count;
        }
    }
}
