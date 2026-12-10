


namespace test3
{
    abstract class Advertisement_category {
        string category_ID="";
        string name="";
        string description="";

        public Advertisement_category(string _category_ID, string _name, string _description)
        {
            category_ID= _category_ID;
            name= _name;
            description= _description;
        }

        public string categoryID {
            set { category_ID = value; }
            get { return category_ID; }
        }
        public string Name {
            set { name = value; }
            get { return name; }
        }
        public string Description {
            set { description = value; }
            get { return description; }
        }

        public string getCategoryID() {return category_ID;}
        public string getName() {return name;}
        public string getDescription() {return description;}


        public abstract void analyze();


        public abstract void adjustStrategy();



        public override string ToString()
        {
            return $"ID: {categoryID}\n" +
            $"Name: {Name}\n" +
            $"Description: {Description}\n";
        }

    }



    class Online_Advertisement : Advertisement_category {
        public Online_Advertisement(string _category_ID, string _name,
        string _description) : base(_category_ID, _name, _description)
        {

        }

        public void trackEngagement() {
            Console.WriteLine($"Analyzing user engagement for Online Advertisement {Name} (ID: {categoryID})...\n");
            Console.WriteLine($"Engagement rates analyzed successfully for Online Advertisement {Name} (ID: {categoryID})!\n");
        }

        public override void analyze()
        {
            trackEngagement();
        }

        public override void adjustStrategy()
        {
            Console.WriteLine("Online Strategy Adjustment:");
            Console.WriteLine("- Optimizing ad keywords");
            Console.WriteLine("- Increasing social media exposure");
        }



        public override string ToString()
        {
            return $"\n[Online Advertisement]\n" + base.ToString();

        }
    }


    class Print_Advertisement : Advertisement_category {
        public Print_Advertisement(string _category_ID, string _name, string _description) : base(_category_ID, _name, _description)
        {

        }

        public void analyzeResponse() {
            Console.WriteLine($"Analyzing audience response for Print Advertisement {Name} (ID: {categoryID})...\n");
            Console.WriteLine($"Engagement rates analyzed successfully for Print Advertisement {Name} (ID: {categoryID})!\n");
        }

        public override void analyze()
        {

            analyzeResponse();
        }

        public override void adjustStrategy()
        {
            Console.WriteLine("Print Strategy Adjustment:");
            Console.WriteLine("- Selecting better magazine placement");
            Console.WriteLine("- Improving visual design");
        }



        public override string ToString()
        {
            return $"\n[Print Advertisement]\n" + base.ToString() ;

        }

    }


    class Advertisement_Manager {

        List<Advertisement_category> ads = new List<Advertisement_category>();

        public Advertisement_category this[string id]
        {
            get
            {
                foreach (var ad in ads)
                {
                    if (ad.categoryID == id)
                    return ad;
                }
                return null;
            }
        }

        public void creatAdvertisement()
        {
            Console.WriteLine("Choose advertisement type: 1. Online 2. Print");
            Console.Write("Enter advertisement type: ");
            int type=Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter advertisement name: ");
            string name=Console.ReadLine();
            Console.Write("Enter advertisement ID: ");
            string ID=Console.ReadLine();
            Console.Write("Enter advertisement description: ");
            string description=Console.ReadLine(); Console.WriteLine("");


            if (type == 1)
            {
                Online_Advertisement ob1=new Online_Advertisement (ID,name,description);
                ads.Add(ob1);
                Console.WriteLine($"Online Advertisement {name} (ID: {ID}) created successfully!\n");
            }

            else if (type == 2)
            {
                Print_Advertisement ob1 = new Print_Advertisement(ID, name, description);
                ads.Add(ob1);
                Console.WriteLine($"Print Advertisement {name} (ID: {ID}) created successfully!\n");
            }
        }


        public void viewAdvertisementDetails()
        {
            Console.WriteLine("1. view all advertisements");
            Console.WriteLine("2. view specific advertisement by ID");
            Console.Write("Enter your choice: ");
            int choice=Convert.ToInt32(Console.ReadLine());
            if (choice == 1)
            {
                foreach(var ad in ads)
                {
                    Console.WriteLine(ad);
                    Console.WriteLine ("---------------------------------------------------------------------------------------");
                }
            }

            else if(choice == 2)
            {
                Console.Write("Enter advertisement ID: ");
                string id=Console.ReadLine();

                Advertisement_category ad = this[id];

                if (ad != null)
                Console.WriteLine(ad);
                else
                Console.WriteLine("Advertisement not found!");
            }

            else {
                Console.WriteLine("Invalid choice!");

            }

            if (ads.Count == 0)
            {
                Console.WriteLine("No advertisements available!");
                return;
            }
        }

        public void analyzePerformance()
        {
            Console.Write("Enter advertisement ID: ");
            string id = Console.ReadLine();
            Advertisement_category ad = this[id];

            if (ad != null)
            ad.analyze();
            else
            Console.WriteLine("Advertisement not found!");
        }

        public void adjustCampaignStrategy()
        {

            Console.Write("Enter advertisement ID: ");
            string id = Console.ReadLine();

            Advertisement_category ad = this[id];

            if (ad != null)
            ad.adjustStrategy();
            else
            Console.WriteLine("Advertisement not found!");

        }



        public void run()
        {
            Console.WriteLine("Welcome to Advertisement System!\n");
            Console.WriteLine("1. Create Advertisement");
            Console.WriteLine("2. View Advertisement Details");
            Console.WriteLine("3. Analyze Performance");
            Console.WriteLine("4. Adjust Campaign Strategy");
            Console.WriteLine("5. Exit");

            while (true)
            {
                Console.Write("\nEnter Your Choice: ");
                int choice=Convert.ToInt32(Console.ReadLine()); Console.WriteLine("");
                switch (choice)

                {
                    case 1:
                    Console.WriteLine("Creating Advertisement: ");
                    creatAdvertisement();
                    break;

                    case 2:
                    Console.WriteLine("Viewing Advertisement Details: ");
                    viewAdvertisementDetails();
                    break;

                    case 3:
                    Console.WriteLine("Analyzing Performance: ");
                    analyzePerformance();
                    break;

                    case 4:
                    Console.WriteLine("Adjust Campaign Strategy: ");
                    adjustCampaignStrategy();
                    break;

                    case 5:
                    Console.WriteLine("Exiting Advertisement Tracker System. Goodbye!");
                    return;

                    default:
                    Console.WriteLine("Invalid choice!");
                    break;
                }
            }

        }

    }



    class program
    {
        static void Main()
        {
            Advertisement_Manager ob = new Advertisement_Manager();
            ob.run();
        }
    }
}
