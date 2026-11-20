using UnityEngine;

namespace Sightline
{
    internal static class PhotoArt
    {
        internal enum Surface { Asphalt, Concrete, Plaster, Ceramic, Shutter, Brick }
        static Texture2D[] surfaces;
        static Texture2D shop;
        static Texture2D tree;
        static Texture2D[] snack;
        static Texture2D[] estate;
        static Texture2D[] academy;
        static Texture2D[] venue;
        static Texture2D[] city, vehicle, wear;
        static Texture2D[] details;

        internal static Texture2D[] City => city ?? (city=Slice("CitySurfaces",3,2));
        internal static Texture2D[] Wear => wear ?? (wear=Slice("ClothingSurfaces",3,2));
        internal static Texture2D[] Vehicle => vehicle ?? (vehicle=Slice("VehicleSurfaces",2,2));
        internal static Texture2D[] Venue => venue ?? (venue = Slice("VenueFinishes",3,2));
        internal static Texture2D[] Details => details ?? (details = Slice("ObjectDetails",3,2));
        internal static Texture2D[] Academy => academy ?? (academy = Slice("AcademyPhotos",3,2));
        internal static Texture2D[] Estate => estate ?? (estate = Slice("ApartmentPhotos",3,2));
        internal static Texture2D[] Snack => snack ?? (snack = Slice("SnackPhotos",3,2));

        static Texture2D[] Slice(string source,int columns,int rows)
        {
            var textures = new Texture2D[columns*rows];
            var sheet = Load(source);
            if (sheet == null) return textures;
            for (int row=0; row<rows; row++)
            for (int col=0; col<columns; col++)
                textures[row*columns+col] = Tile(sheet,col,row,columns,rows);
            Object.Destroy(sheet);
            return textures;
        }

        internal static Texture2D GetSurface(Surface surface)
        {
            if (surfaces == null)
            {
                var atlas = Load("DistrictPhotos");
                surfaces = new Texture2D[6];
                if (atlas != null)
                {
                    for (int i = 0; i < surfaces.Length; i++)
                        surfaces[i] = Tile(atlas, i % 3, i / 3, 3, 2);
                    Object.Destroy(atlas);
                }
            }
            return surfaces[(int)surface];
        }

        internal static Texture2D ShopWindow => shop != null ? shop : (shop = Load("StationeryWindow"));

        internal static Texture2D Tree => tree != null ? tree : (tree = Load("StreetTree"));

        internal static Texture2D Load(string resource)
        {
            var source = Resources.Load<TextAsset>(resource);
            if (source == null) return null;
            var texture = new Texture2D(2, 2, TextureFormat.RGBA32, true);
            texture.name = resource;
            if (ImageConversion.LoadImage(texture, source.bytes)) return texture;
            Object.Destroy(texture);
            return null;
        }

        static Texture2D Tile(Texture2D atlas, int column, int row, int columns, int rows)
        {
            int width = atlas.width / columns - 4;
            int height = atlas.height / rows - 4;
            int left = column * (atlas.width / columns) + 2;
            int bottom = (rows - 1 - row) * (atlas.height / rows) + 2;
            var result = new Texture2D(width, height, TextureFormat.RGBA32, true);
            result.wrapMode = TextureWrapMode.Repeat;
            result.anisoLevel = 4;
            result.SetPixels(atlas.GetPixels(left, bottom, width, height));
            result.Apply(true, true);
            return result;
        }
    }
}
