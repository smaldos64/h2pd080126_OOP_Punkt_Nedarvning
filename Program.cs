using Punkt.Klasser;

namespace Punkt
{
    public enum PunktDimensioner
    {
        ToDimensionel,
        TreDimensionel
    }

    internal class Program
    {
        static List<Punkt2D> punktList = new List<Punkt2D>();
        // Key er en string (det brugeren taster)
        // Value er en Action (selve funktionen der skal køres)
        static Dictionary<char, Action> menuValg = new Dictionary<char, Action>();

        static void Main(string[] args)
        {
            MakeDictionary();
            Menu1();
        }

        public static bool PointCoordinatesAreAllZero(double x, double y, double z = 0)
        {
            if ( (0 == x) && (0 == y) && (0 == z) )
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        
        public static void MakeDictionary()
        {
            menuValg.Add('1', InsertPoint2D);
            menuValg.Add('2', InsertPoint3D);
            menuValg.Add('3', AddAllPoints2D);
            menuValg.Add('4', AddAllPoints3D);
            menuValg.Add('5', PrintPoints);
            menuValg.Add('6', () => Console.WriteLine("Programmet afsluttes..."));
        }

        public static void Menu1()
        {
            char valg;
            do
            {
                Console.Clear();
                Console.WriteLine("Menu 1");
                Console.WriteLine("");
                Console.WriteLine("1 : Indsætte 2-dimensionel punkt");
                Console.WriteLine("2 : Indsætte 3-dimensionel punkt");
                Console.WriteLine("3 : Lægge alle 2-dimensionelle punkter sammen");
                Console.WriteLine("4 : Lægge alle 3-dimensionelle punkter sammen");
                Console.WriteLine("5 : Udskriv alle punkter");
                Console.WriteLine("6 : Afslut Program");
                Console.Write("Indtast dit valg : ");
                valg = Console.ReadKey(true).KeyChar;
                Console.WriteLine("");

                //switch (valg)
                //{
                //    case '1':
                //        InsertPoint2D();
                //        break;
                //    case '2':
                //        InsertPoint3D();
                //        break;
                //    case '3':
                //        AddAllPoints2D();
                //        break;
                //    case '4':
                //        AddAllPoints3D();
                //        break;
                //    case '5':
                //        PrintPoints();
                //        break;
                //    case '6':
                //        Console.WriteLine("");
                //        Console.WriteLine("Programmet afsluttes...");
                //        break;
                //}
                // Tjek om input findes i vores Dictionary
                if (menuValg.ContainsKey(valg))
                {
                    // Kør funktionen tilknyttet den pågældende key
                    menuValg[valg].Invoke();
                }
            } while (valg >= '1' && valg <= '5');
        }

        public static void InsertPoint(PunktDimensioner dimension = PunktDimensioner.ToDimensionel)
        {
            bool inputOK = false;

            while (!inputOK)
            {
                try
                {
                    Console.WriteLine("");
                    if (PunktDimensioner.TreDimensionel == dimension)
                    {
                        Console.WriteLine("Indsæt 3-dimensionel punkt");
                    }
                    else
                    {
                        Console.WriteLine("Indsæt 2-dimensionel punkt");
                    }
                    Console.WriteLine("");
                    Console.Write("Indtast x koordinat : ");
                    double x = Convert.ToDouble(Console.ReadLine());
                    Console.Write("Indtast y koordinat : ");
                    double y = Convert.ToDouble(Console.ReadLine());

                    if (PunktDimensioner.TreDimensionel == dimension)
                    {
                        Console.Write("Indtast z koordinat : ");
                        double z = Convert.ToDouble(Console.ReadLine());

                        Punkt3D p3d;
                        if (PointCoordinatesAreAllZero(x, y, z))
                        {
                            p3d = new Punkt3D();
                        }
                        else
                        {
                            p3d = new Punkt3D(x, y, z);
                        }
                        punktList.Add(p3d);
                    }
                    else
                    {
                        Punkt2D p2d;
                        if (PointCoordinatesAreAllZero(x, y))
                        {
                            p2d = new Punkt2D();
                        }
                        else
                        {
                            p2d = new Punkt2D(x, y);
                        }
                        punktList.Add(p2d);
                    }
                    inputOK = true;
                }
                catch (FormatException ex)
                {
                    Console.WriteLine("Du skal indtaste et tal. Prøv igen...");
                }
                catch (ArgumentOutOfRangeException ex)
                {
                    Console.WriteLine(ex.Message);
                }
                finally
                {
                    Console.Write("Tryk på en tast for at fortsætte...");
                    Console.ReadKey();
                }
            }
        }

        public static void InsertPoint2D()
        {
            InsertPoint();
            //bool inputOK = false;

            //while (!inputOK)
            //{
            //    try
            //    {
            //        Console.WriteLine("");
            //        Console.WriteLine("Indsæt 2-dimensionel punkt");
            //        Console.WriteLine("");
            //        Console.Write("Indtast x koordinat : ");
            //        double x = Convert.ToDouble(Console.ReadLine());
            //        Console.Write("Indtast y koordinat : ");
            //        double y = Convert.ToDouble(Console.ReadLine());
            //        Punkt2D p2d = new Punkt2D(x, y);
            //        punktList.Add(p2d);
            //        inputOK = true;
            //    }
            //    catch (FormatException ex)
            //    {
            //        Console.WriteLine("Du skal indtaste et tal. Prøv igen...");
            //    }
            //    catch (ArgumentOutOfRangeException ex)
            //    {
            //        Console.WriteLine(ex.Message);
            //    }
            //    finally
            //    {
            //        Console.Write("Tryk på en tast for at fortsætte...");
            //        Console.ReadKey();
            //    }
            //}
        }

        public static void InsertPoint3D()
        {
            InsertPoint(PunktDimensioner.TreDimensionel);
            //Console.WriteLine("Indsætte 3-dimensionel punkt");
            //Console.WriteLine("");
            //Console.Write("Indtast x koordinat : ");
            //double x = Convert.ToDouble(Console.ReadLine());
            //Console.Write("Indtast y koordinat : ");
            //double y = Convert.ToDouble(Console.ReadLine());
            //Console.Write("Indtast z koordinat : ");
            //double z = Convert.ToDouble(Console.ReadLine());
            //Punkt3D p3d = new Punkt3D(x, y, z);
            //punktList.Add(p3d);
        }

        public static void PrintPoints()
        {
            Console.WriteLine("Udskriv alle punkter");
            Console.WriteLine("");
            foreach (var punkt in punktList)
            {
                Console.WriteLine(punkt.ToString());
            }
            Console.WriteLine($"Samlet antal punkter : {punktList.Count}");
            Console.WriteLine("");
            Console.WriteLine("Tryk på en tast for at fortsætte...");
            Console.ReadKey();
        }

        public static void AddAllPoints2D()
        {
            Punkt2D sum = new Punkt2D(0, 0);
            int count = 0;

            Console.WriteLine("Lægge alle 2-dimensionelle punkter sammen");
            Console.WriteLine("");
            
            foreach (Punkt2D punkt in punktList)
            {
                if (punkt.GetType() == typeof(Punkt2D))
                {
                    sum += punkt;
                    count++;
                }
            }
            Console.WriteLine($"Summen af alle 2-dimensionelle punkter er");
            Console.WriteLine($"{sum}");
            Console.WriteLine($"Antal 2-dimensionelle punkter : {count} ");
            Console.WriteLine("");
            Console.WriteLine("Tryk på en tast for at fortsætte...");
            Console.ReadKey();
        }

        public static void AddAllPoints3D()
        {
            Punkt3D sum = new Punkt3D(0, 0, 0);
            List<Punkt3D> punkt3DList = new List<Punkt3D>();
            punkt3DList = punktList.OfType<Punkt3D>().ToList();
            int count = 0;

            Console.WriteLine("Lægger alle 3-dimensionelle punkter sammen");
            Console.WriteLine("");
            
            foreach (Punkt3D punkt in punkt3DList)
            {
                if (punkt.GetType() == typeof(Punkt3D))
                {
                    sum += punkt;
                    count++;
                }
            }
            Console.WriteLine($"Summen af alle 3-dimensionelle punkter er");
            Console.WriteLine($"{sum}");
            Console.WriteLine($"Antal 3-dimensionelle punkter : {count} ");
            Console.WriteLine("");
            Console.WriteLine("Tryk på en tast for at fortsætte...");
            Console.ReadKey();
        }
    }
}
