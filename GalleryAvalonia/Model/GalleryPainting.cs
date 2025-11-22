using Avalonia.Media.Imaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GalleryAvalonia.Model
{
    public class GalleryPainting
    {
        public string Name { get; }
        public string Creator { get; }
        public string Condition { get; }
        public string Price { get; }
        public Bitmap CardImage { get; }

        public GalleryPainting(string name, string creator, string condition, string price, Bitmap cardImage)
        {
            Name = name;
            Creator = creator;
            Condition = condition;
            Price = price;
            CardImage = cardImage;
        }
    }
}
