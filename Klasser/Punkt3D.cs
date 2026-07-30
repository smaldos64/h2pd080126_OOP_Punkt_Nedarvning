using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Punkt.Klasser
{
    public class Punkt3D : Punkt2D
    {
        private double z;

        public double Z
        {
            get { return z; }
            set { z = value; }
        }
        public Punkt3D(double x, double y, double z) : base(x, y)
        {
            this.Z = z;
        }

        // Constructor (Function) Overload
        // Her er der lavet en parameterless constructor, som kalder base constructoren
        // i Punkt2D klassen med 0, 0 som parametre.   
        public Punkt3D() : base(0, 0)
        {
            this.Z = 0;
        }

        // I metoden herunder laves der operator overload (samme princip som med 
        // function/method overload) på operatoren + for klassen her : Punkt3D.
        // Når der er tale om operator overload, skal det være en static metode,
        // og den skal returnere et objekt af den klasse, som operatoren overloades for.
        public static Punkt3D operator +(Punkt3D p1, Punkt3D p2)
        {
            //return new Punkt3D(p1.X + p2.X, p1.Y + p2.Y, p1.Z + p2.Z);
            Punkt2D punkt2D = (Punkt2D)p1 + (Punkt2D)p2;
            // Her kaldes + operator overload metoden for Punkt2D klassen,
            // som returnerer et Punkt2D objekt.

            return new Punkt3D(punkt2D.X, punkt2D.Y, p1.Z + p2.Z);
        }

        public override double AfstandTilOrigo()
        {
            return (Math.Sqrt(Math.Pow(base.AfstandTilOrigo(), 2) + Z * Z));
            //return Math.Sqrt(x * x + y * y + z * z);
        }

        public override string ToString()
        {
            return $"Koordinaterne for dette punkt (x; y; z) er : ({x}; {y}; {z}). Afstand til Origo er : {this.AfstandTilOrigo():F2}";
        }
    }
}
