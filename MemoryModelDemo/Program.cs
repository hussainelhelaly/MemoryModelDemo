using System.Collections;
using System.Drawing;

namespace MemoryModelDemo
{
    internal class Program
    {
        struct Point
        {
            public int x;
            public int y;
        }
        class classA
        { 
            public int x; 
            public int y; 
        }
        //#1
        public class Wallet
        {
            public string OwnerId;
            public decimal Balance;

            public Wallet(string ownerId, decimal balance)
            {
                OwnerId = ownerId;
                Balance = balance;
            }
        }
        //#2
        static List<Wallet> allWallets = new List<Wallet>
        {
            new Wallet("W1", 250.00m)
        };
        static Wallet? FindWallet(string ownerId)
        {
            foreach (var wallet in allWallets)
            {
                if (wallet.OwnerId == ownerId)
                {
                    return wallet;
                }
            }
            return null;
        }
        static void TryToDouble(int number)
        {
            number *= 2;
            Console.WriteLine($"Number inside the method{number}");
        }
        
        static void Main(string[] args)
        {
            //value type
            int a = 10;
            int b = a;
            b = 99;
            Console.WriteLine(b);
            //Reference Type int
            int[] x = { 1, 2, 3 };
            int[] y = x;
            y[0] = 99;
            Console.WriteLine(x[0]);
            //struct
            Point p1 = new Point { x = 3, y = 4 }; // Struct , copy by value
            Point p2 = p1;
            p2.x = 55;
            Console.WriteLine($"p1.X: {p1.x}, p1.Y: {p1.y}");
            Console.WriteLine($"p2.X: {p2.x}, p2.Y: {p2.y}");
            //static
            int original = 5;
            TryToDouble(original);
            Console.WriteLine(original);
            //Reference Types  string
            string nameA = "Sara";
            string nameB = nameA;    
            nameB = "Mona";                
            Console.WriteLine(nameA);  //return sara
            Console.WriteLine(nameB);  //return mona
            //class
            classA classA = new classA() { x = 1, y = 2 };
            classA classB = classA;
            classB.x = 99;
            Console.WriteLine(classA.x);

            //string s1 = "Cairo";
            //string s2 = s1;
            //s2 = s2 + " City";
            //Console.WriteLine(s2); //Cairo city
            //===============================
            // loop faster
            int[] pricesA = { 10, 20, 30 };
            int[] pricesB = pricesA;
            pricesB[1] = 999;

            int total = 0;
            foreach (int p in pricesA)
            {
                total += p;
            }
            Console.WriteLine(total);
            //===================================
            //BLOCK 3 — Boxing & Unboxing
            int number = 42;
            object boxed = number;          // BOXING: a heap wrapper is allocated to hold a copy of 42
            int unboxed = (int)boxed;       // UNBOXING: the value is copied back out to the stack
            Console.WriteLine($"number: {number}, boxed: {boxed}, unboxed: {unboxed}");
            //================================
            //arraylist don't used
            ArrayList oldSchoolList = new();
            oldSchoolList.Add(1); //boxing
            oldSchoolList.Add(22); //boxing
            oldSchoolList.Add(33); //boxing
            oldSchoolList.Add("Hello");
            int firstBoxed = (int)oldSchoolList[0]; //unboxing

            //foreach (var p in oldSchoolList)
            //{
            //    Console.WriteLine((int)p);
            //}
            //faster this used
            List<int> modernList= new() { 1, 2, 3};
            int firstModern = modernList[0];
            Console.WriteLine(firstModern);
            //=============================
            // public Wallet

            //Wallet missingWallet = FindWallet("Does_NOT_EXIST");
            //Console.WriteLine(missingWallet.Balance); //null

            Wallet trueWallet = FindWallet("W1");
            Console.WriteLine(trueWallet.Balance); // 250.00 true
            // Correct pattern: check for null before using the result
            Wallet? maybeWallet = FindWallet("W1");
            if (maybeWallet == null)
            {
                Console.WriteLine("W1 not found.");
            }
            else
            {
                Console.WriteLine($"W1 balance: {maybeWallet.Balance:C}");
            }
            // "trust me, W1 is always seeded above"
            Wallet confirmedWallet = FindWallet("W1")!;
            Console.WriteLine($"confirmedWallet.Balance (using !): {confirmedWallet.Balance:C}");
            //===========================================================
            //BLOCK 5 — Variable Scope & Lifetime
            int Square(int n)
            {
                int result = n * n;
                return result;
            }
            int squared = Square(6);
            Console.WriteLine(squared);

        }
    }
}
