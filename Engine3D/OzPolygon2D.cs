using LinearAlgebraCsharpe;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Shapes;

namespace Engine3D
{
    public class OzPolygon2D
    {
        public OzPolygon2D(OzPoint2D[] points)
        {
            Points = points;
            _gfxPolygon = new Polygon() { Points = new System.Windows.Media.PointCollection(Points.Length), Fill = new SolidColorBrush(Colors.Red), Stroke = new SolidColorBrush(Colors.Black), StrokeThickness = 1 };
        }
        public OzPoint2D[] Points;
        public Polygon _gfxPolygon;

        public void Init()
        {
            _gfxPolygon.Points.Clear();
            for (int x = 0; x < Points.Length; x++)
            {
                _gfxPolygon.Points.Add(Points[x]);
            }
        }
    }
}
