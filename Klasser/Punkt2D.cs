using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Punkt.Klasser
{
    public class Punkt2D
    {
        protected double x;
        protected double y;

        public double X
        {
            get { return x; }
            set 
            { 
                if (value < 0)
                {
                    throw new ArgumentOutOfRangeException("X koordinaten må ikke være negativ !!!");
                }
                else
                {
                    x = value;
                }
            }
        }

        public double Y
        {
            get { return y; }
            set { y = value; }
        }
        public Punkt2D(double x, double y)
        {
            this.X = x;
            this.Y = y; 
        }

        // Constructor (Function) Overload
        // Her er der lavet en parameterless constructor, som kalder base constructoren
        // i Punkt2D klassen med 0, 0 som parametre. 
        public Punkt2D() : this(0, 0)
        {
        }

        // I metoden herunder laves der operator overload (samme princip som med 
        // function/method overload) på operatoren + for klassen her : Punkt2D.
        // Når der er tale om operator overload, skal det være en static metode,
        // og den skal returnere et objekt af den klasse, som operatoren overloades for.
        public static Punkt2D operator +(Punkt2D p1, Punkt2D p2)
        {
            return new Punkt2D(p1.X + p2.X, p1.Y + p2.Y);
        }

        public virtual double AfstandTilOrigo()
        {
            return Math.Sqrt(x * x + y * y);
        }

        // I klassen Punkt2D er der en ToString metode, som er en override af den ToString metode,
        // som alle klasser i C# har, da de nedarver fra Object klassen.
        // I denne ToString metode udskrives koordinaterne for punktet og afstanden til Origo.
        // I Punkt3D klassen er der også en ToString metode, som også er en override,
        // og her udskrives koordinaterne for punktet i 3D og afstanden til Origo.
        // Så ToString metoden her i Produkt2D klassen overrider altså den ToString metode,
        // som alle klasser i C# har, SAMTIDIG MED at den ToString metode, som er i Punkt3D klassen,
        // overrider ToString metoden her i Punkt2D klassen. 
        // Så der burde altså faktisk stå : public virtual override string ToString()
        // her i Punkt2D klassen, da den både er en override af Object klassens ToString metode,
        // og samtidig er den en virtual metode, som kan overrides i en subklasse (Punkt3D).
        // Med denne syntaks er IKKE lovlig i C#. Så heldigvis virker override og virtual sammen,
        // selvom der ikke står begge dele i samme linje.
        // Så når der står overide => både overide og virtual => virker både opad i
        // arvehierakiet og nedad i arvehierakiet.
        // Og når der står virtual => kun virtual => virker kun nedad i arvehierakiet.
        public override string ToString()
        {
            return $"Koordinaterne for dette punkt (x; y) er : ({x}; {y}). Afstand til Origo er : {this.AfstandTilOrigo():F2}";
        }
    }
}
