using System;

namespace PrivateMultipleObjects
{
    struct Time
    {
        public int hr;
        public int min;
        public int sec;

        public Time() { hr = 0; min = 0; sec = 0; }

        public Time(int h, int m, int s) { hr = h; min = m; sec = s; }
    }

    class Video
    {
        protected string title;
        protected string type;
        protected Time runtime;

        public Video()
        {
            title = string.Empty;
            type = string.Empty;
            runtime = new Time();
        }

        public Video(string t, string ty, int h, int m, int s) { title = t; type = ty; runtime = new Time(h, m, s); }

        public virtual void addChange()
        {
            Console.Write("Title = ");
            title = Console.ReadLine();
            Console.Write("Type = ");
            type = Console.ReadLine();
            Console.WriteLine("Runtime: ");
            Console.Write("hr = ");
            runtime.hr = int.Parse(Console.ReadLine());
            Console.Write("min = ");
            runtime.min = int.Parse(Console.ReadLine());
            Console.Write("sec = ");
            runtime.sec = int.Parse(Console.ReadLine());
        }

        public virtual void display()
        {
            Console.WriteLine($"Title: {title}\nType: {type}");
            Console.WriteLine($"Runtime: {runtime.hr}hr {runtime.min}min {runtime.sec}sec");
        }
    }

    class Movie : Video
    {
        protected string genre;
        protected string director;

        public Movie() : base()
        {
            genre = string.Empty;
            director = string.Empty;
        }

        public Movie(string t, string ty, int h, int m, int s, string g, string d) : base(t, ty, h, m, s)
        {
            genre = g;
            director = d;
        }

        public override void addChange()
        {
            base.addChange();
            Console.Write("Genre = ");
            genre = Console.ReadLine();
            Console.Write("Director = ");
            director = Console.ReadLine();
        }

        public override void display()
        {
            base.display();
            Console.WriteLine($"Genre: {genre}\nDirector: {director}");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("How many videos do you want to enter?");
            int maxVids;
            while (!int.TryParse(Console.ReadLine(), out maxVids))
            {
                Console.WriteLine("Please enter a whole number");
            }
            Video[] vids = new Video[maxVids];

            Console.WriteLine("How many movies do you want to enter?");
            int maxMovs;
            while (!int.TryParse(Console.ReadLine(), out maxMovs))
            {
                Console.WriteLine("Please enter a whole number");
            }
            Movie[] movs = new Movie[maxMovs];

            int choice, rec, type;
            int vidCounter = 0, movCounter = 0;
            choice = Menu();
            while (choice != 4)
            {
                Console.WriteLine("Enter 1 for Video or 2 for Movie");
                while (!int.TryParse(Console.ReadLine(), out type))
                {
                    Console.WriteLine("1 = Video, 2 = Movie");
                }

                try
                {
                    switch (choice)
                    {
                        case 1:
                            if (type == 1)
                            {
                                if (vidCounter <= maxVids)
                                {
                                    vids[vidCounter] = new Video();
                                    vids[vidCounter].addChange();
                                    vidCounter++;
                                }
                                else
                                {
                                    Console.WriteLine("The maximum number of videos have been added");
                                }
                            }
                            else
                            {
                                if (movCounter <= maxMovs)
                                {
                                    movs[movCounter] = new Movie();
                                    movs[movCounter].addChange();
                                    movCounter++;
                                }
                                else
                                {
                                    Console.WriteLine("The maximum number of movies have been added");
                                }
                            }
                            break;
                        case 2:
                            Console.Write("Enter the record number you want to change: ");
                            while (!int.TryParse(Console.ReadLine(), out rec))
                            {
                                Console.Write("Enter the record number you want to change: ");
                            }
                            rec--;
                            if (type == 1)
                            {
                                while (rec > vidCounter - 1 || rec < 0)
                                {
                                    Console.Write("The number you entered is out of range, try again: ");
                                    while (!int.TryParse(Console.ReadLine(), out rec))
                                    {
                                        Console.Write("Enter the record number you want to change: ");
                                    }
                                    rec--;
                                }
                                vids[rec].addChange();
                            }
                            else
                            {
                                while (rec > movCounter - 1 || rec < 0)
                                {
                                    Console.Write("The number you entered was out of range, try again: ");
                                    while (!int.TryParse(Console.ReadLine(), out rec))
                                    {
                                        Console.Write("Enter the record number you want to change: ");
                                    }
                                    rec--;
                                }
                                movs[rec].addChange();
                            }
                            break;
                        case 3:
                            if (type == 1)
                            {
                                for (int i = 0; i < vidCounter; i++)
                                {
                                    vids[i].display();
                                }
                            }
                            else
                            {
                                for (int i = 0; i < movCounter; i++)
                                {
                                    movs[i].display();
                                }
                            }
                            break;
                        default:
                            Console.WriteLine("You made an invalid selection, please try again");
                            break;
                    }
                }
                catch (IndexOutOfRangeException e)
                {
                    Console.WriteLine(e.Message);
                }
                catch (FormatException e)
                {
                    Console.WriteLine(e.Message);
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                }
                choice = Menu();
            }
        }

        private static int Menu()
        {
            Console.WriteLine("Please make a selection from the menu");
            Console.WriteLine("1-Add  2-Change  3-Print  4-Quit");
            int selection = 0;
            while (selection < 1 || selection > 4)
                while (!int.TryParse(Console.ReadLine(), out selection))
                    Console.WriteLine("1-Add  2-Change  3-Print  4-Quit");
            return selection;
        }
    }
}
