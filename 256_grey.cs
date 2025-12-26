using System.Collections.Generic;
using Avalonia.Media;
using Geometry;

namespace GeometryPainting
{
    public static class SegmentExtensions // Extensions - потому что содержит методы расширения 
    {
        private static readonly Dictionary<Segment, Color> SegmentColors = new Dictionary<Segment, Color>(); // segment - отрезок; color - его цвет 

        public static Color GetColor(this Segment segment) // метод расширения позволяет работать с классом segment 
        {
            if (SegmentColors.TryGetValue(segment, out Color color)) // TryGetValue это метод словаря Dictionary, который принимает либо true либо false
            {
                return color; // возращает цвет для отрезка 
            }
            return Colors.Black;  // если цвет не задан 
        }

        public static void SetColor(this Segment segment, Color color)
        {
            SegmentColors[segment] = color; // запоминает цвет для отрезка 
        }
    }
}

// цель задачи  добавить внешние (методы расширения) методы, которые выглядят, как будто они часть Segment
