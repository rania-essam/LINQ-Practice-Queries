using L2O___D09;
using System.ComponentModel;
using System.Diagnostics.Metrics;
using System.Globalization;
using System.Linq;
using System.Net.WebSockets;
using System.Xml.Linq;

namespace linq2
{
    static public class Program
    {
        static void Main()
        {
            #region Practice 

            // returns a list of objects 

            //        var res = ListGenerators.ProductList.Filter(product => product.ProductName.Length <= 6);

            //foreach(var item in res) // list of obejcts 
            //{
            //    Console.WriteLine(item);
            //}


            // returns list of attributes 
            //var res1 = ListGenerators.ProductList.Choose(pr => pr.UnitsInStock > 0? $" {pr.UnitsInStock} units In Stock" : "Out of Stock");

            //foreach(var item in res1)
            //{
            //    Console.WriteLine(item);
            //}

            ////============================================================================================================

            //var res2 = ListGenerators.ProductList.Choose(pr => pr.UnitsInStock > 10 ? pr.ProductName : "Not Enough stock for collaboration"); // returns all items or a string not enough

            //// pipeline 
            //var res3 = ListGenerators.ProductList.Filter(pr => pr.UnitsInStock > 10).Choose(pr => pr.ProductName); // returns only matched items , saves memory and string allocations

            //foreach (var item in res2)
            //{
            //    Console.WriteLine(item);
            //}
            //Console.WriteLine("========================================================");
            //foreach (var item in res3)
            //{
            //    Console.WriteLine(item);
            //}

            ////============================================================================================================
            // Query Expression vs Query Operators

            // You can merge between the two styles of writing queries



            #endregion


            #region  Task


            //            Console.WriteLine("=============================== LINQ - Restriction Operators  ========================================");

            #region Restriction Operators
            //          IEnumerable<Product> products =  ListGenerators.ProductList.Where(p => p.UnitsInStock == 0);

            //           Console.WriteLine("============================  1 - Out of Stock Products =============================== ");
            //           foreach (Product product in products)
            //           {
            //               Console.WriteLine(product);
            //           }

            //           Console.WriteLine("============================  2  =============================== ");

            //           IEnumerable<Product> products1 = ListGenerators.ProductList.Where(p => p.UnitsInStock > 0 && p.UnitPrice > 3);

            //           foreach (Product product in products1)
            //           {
            //               Console.WriteLine(product);
            //           }

            //           Console.WriteLine("============================  3  =============================== ");

            //           string[] Arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            //           int[] nums = {0,1,2,3,4,5,6,7,8,9 };

            //           // length < actual value 

            //           IEnumerable<string> res = Arr.Where(( str , index )=> str.Length < nums[index] );

            //           foreach (string str in res)
            //           {
            //               Console.WriteLine(str);
            //           }

            #endregion


            //            Console.WriteLine("=============================== LINQ - Element Operators ===========");

            #region Element Operators

            //            Product p = ListGenerators.ProductList.FirstOrDefault(p=>p.UnitsInStock==0);
            //          // Product p2 = ListGenerators.ProductList.Where(p => p.UnitsInStock == 0).FirstOrDefault();  doing extra work xxxx

            //             Console.WriteLine(p);
            //           //  Console.WriteLine(p2);
            //            p = ListGenerators.ProductList.FirstOrDefault(p => p.UnitPrice > 1000);

            //           Console.WriteLine(p == null ? "NULL " : p );

            //           int[] Arr2 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //           int num = Arr2.Where( num => num > 5).Skip(1).FirstOrDefault();

            //           Console.WriteLine(num);

            //           Console.WriteLine("=============================== LINQ - Set Operators ================================");


            //           IEnumerable<string> cats =ListGenerators.ProductList.Select(p => p.Category).Distinct();
            //           foreach (string str in cats)
            //           {
            //               Console.WriteLine(str);
            //           }

            //           // unique first letter 


            //           IEnumerable<char> firstP = ListGenerators.ProductList.Select(p => p.ProductName[0]);
            //           IEnumerable<char> firstC = ListGenerators.CustomerList.Select(c => c.CompanyName[0]);

            //           IEnumerable<char> chlist = firstP.Union(firstC); // union --->  combines  and remove duplicates 

            //           Console.WriteLine("============================================ 2 ===============================");
            //           foreach (char ch in chlist)
            //           {
            //               Console.Write(ch);
            //           }

            //           Console.WriteLine();

            //           Console.WriteLine("============================================ 3 ===============================");
            //           var r = ListGenerators.ProductList.Select(p => p.ProductName[0])
            //              .Intersect(
            //               ListGenerators.CustomerList.Select(c => c.CompanyName[0])
            //               );

            //           foreach (char ch in r)
            //           {
            //               Console.Write(ch);
            //           }
            //           Console.WriteLine();



            //           r = ListGenerators.ProductList.Select(p => p.ProductName[0])
            //      .Except(
            //       ListGenerators.CustomerList.Select(c => c.CompanyName[0])
            //       );

            //           foreach (char ch in r)
            //           {
            //               Console.Write(ch);
            //           }

            // // Containing duplicates so use concat
            // var r3 = ListGenerators.ProductList.Select(p => p.ProductName.Substring(p.ProductName.Length-3))
            //.Concat(
            // ListGenerators.CustomerList.Select(c => c.CompanyName.Substring(c.CompanyName.Length-3))
            // );

            //           foreach(string st in r3)
            //               Console.WriteLine(st);

            #endregion

            //       Console.WriteLine("======================== LINQ - Aggregate Operators =================");

            #region Aggregate Operators

            //        int[] Arr4 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //        int cnt =Arr4.Count((num) => num % 2 != 0);

            //        Console.WriteLine("---- 1 - ");

            //        Console.WriteLine($"Num of Odd numbers = {cnt}");

            //        //customer , list of its orders 

            //        var res = ListGenerators.CustomerList.Select(c => new { c, c.Orders });
            //        Console.WriteLine("---- 2 - ");

            //        //foreach ( var an in res)
            //        //{
            //        //    Console.WriteLine($"{an.c } ");
            //        //    foreach (var o in an.Orders) Console.WriteLine(o);
            //        //}

            //        Console.WriteLine("---- 3 - ");

            //        var result = ListGenerators.ProductList.GroupBy(p => p.Category)
            //            .Select(g => new
            //            {
            //                Cateogry = g.Key,
            //                Count = g.Count()
            //            });

            //        foreach (var item in result)
            //        {
            //            Console.WriteLine($"{item.Cateogry} - {item.Count}");
            //        }

            //        Console.WriteLine("---- 4 - ");
            //        int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //       int total = Arr.Sum();
            //        Console.WriteLine($"Total numbers in the array = {total}");

            //        string[] names = File.ReadAllLines("dictionary_english.txt").ToArray();


            //        Console.WriteLine("---- 5 - ");
            //        int numofchars = 0;
            //        foreach (var n in names) numofchars += n.Length;

            //        Console.WriteLine($"Total num of chars in names array = {numofchars}");

            //        Console.WriteLine("---- 6 - ");

            //       var r = ListGenerators.ProductList.GroupBy(c => c.Category)
            //            .Select(
            //             group =>
            //             new
            //             {
            //                 Category = group.Key,
            //                 TotalUnitsInSTOCK = group.Sum( P=>P.UnitsInStock)
            //             }
            //            );

            //        foreach (var item in r)
            //        {
            //            Console.WriteLine($"Category: {item.Category}, Total Units In Stock: {item.TotalUnitsInSTOCK}");

            //        }

            //        // min length 
            //        Console.WriteLine("----  7 - ");

            //        string s = names.OrderBy(str => str.Length).FirstOrDefault();
            //        Console.WriteLine($"The Shortest string = {s}");
            //        Console.WriteLine("----  8 - ");


            //        var rr = ListGenerators.ProductList.GroupBy(c => c.Category)
            //             .Select(
            //              group => group.Min(p=>p.UnitPrice) );

            //        Console.WriteLine($"The Cheapets Price {rr.FirstOrDefault()}");

            //        Console.WriteLine("----  9 - ");
            //        var Catsgroups= from p in ListGenerators.ProductList
            //                    group p by p.Category into grp
            //                    let CheapestPrice = grp.Min(g => g.UnitPrice)
            //                    from pro in grp
            //                    where pro.UnitPrice == CheapestPrice
            //                    select pro;

            //        foreach(var grp in Catsgroups)
            //          Console.WriteLine($"Product with The Cheapets Price in the Cateogry {grp.Category} is  {grp.ProductName}");


            //        Console.WriteLine("----  10 - ");
            //        string s2 = names.OrderByDescending(str => str.Length).FirstOrDefault();
            //        Console.WriteLine($"The Longest string = {s}");


            //        Console.WriteLine("----  11 - ");

            //        var m1 = ListGenerators.ProductList.GroupBy(c => c.Category)
            //             .Select(
            //              group => group.Max(p => p.UnitPrice));

            //        Console.WriteLine($"The Most Expensive  Price {rr.FirstOrDefault()}");

            //        Console.WriteLine("----  12 - ");

            //        var Catsgroup = from p in ListGenerators.ProductList
            //                         group p by p.Category into grp
            //                         let CheapestPrice = grp.Max(g => g.UnitPrice)
            //                         from pro in grp
            //                         where pro.UnitPrice == CheapestPrice
            //                         select pro;

            //        foreach (var grp in Catsgroup)
            //            Console.WriteLine($"Product with The Most Expensive Price in the Cateogry {grp.Category} is  {grp.ProductName}");


            //        Console.WriteLine("----  13 - ");

            //        int avglength = (int)names.Average(st => st.Length);

            //        Console.WriteLine($" the average length of the words in dictionary_english.txt {avglength}");

            //        Console.WriteLine("----  14 - ");


            // var r3 = ListGenerators.ProductList
            // .GroupBy(p => p.Category)
            // .Select(grp => new
            //{
            //    Category = grp.Key,
            //    AvgPrice = grp.Average(p => p.UnitPrice)
            //});


            //        foreach (var item in r3)
            //        {
            //            Console.WriteLine($"Category: {item.Category}, Avg Price: {item.AvgPrice:F2}");
            //        }


            #endregion


            //     Console.WriteLine("======================== LINQ - Ordering operators =================");

            #region Ordering operators
            //  Console.WriteLine("---- 1 - ");

            //  var res1 = ListGenerators.ProductList.OrderBy(p => p.ProductName);
            //  foreach (var p in res1)
            //      Console.WriteLine(p.ProductName);


            //  Console.WriteLine("---- 2 - ");

            //    string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            //   Array.Sort(Arr, StringComparer.OrdinalIgnoreCase);

            //  foreach (var st in Arr)
            //      Console.WriteLine(st);

            //  Console.WriteLine("---- 3 - ");

            //  var RES2 =  ListGenerators.ProductList.OrderByDescending(p => p.UnitsInStock);
            //  foreach (var order in RES2){
            //      Console.WriteLine(order);
            //  }



            //  Console.WriteLine("---- 4 - ");

            //  string[] nums = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };

            //  //sort by - length  overload sort

            //  //use compare to

            //  Array.Sort(nums, (w1, w2) => w1.Length.CompareTo(w2.Length));

            //  /*
            //   This version of Array.Sort takes two things:

            //      1 - The array (nums)
            //      2 - A rule for comparing two items
            //  */

            //  foreach (var s in nums)
            //      Console.WriteLine(s);
            //  // - alphaptically  normal sort

            //  nums.Sort();

            //  foreach (var s in nums)
            //      Console.WriteLine(s);

            //  Console.WriteLine("---- 5 - ");


            //  string[] words = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            //  // sort first by word length and then by case-insensitive alphabetical order

            //  Array.Sort(words,
            //      (w1, w2) =>
            //      {
            //          int compare_res=w1.Length.CompareTo(w2.Length);//if [ -1  , w1 < w2] , [ 1  ,  w1 > w2 ] , [0,w1==w1]

            //          if (compare_res != 0) // if same length the sort by case insenstive  , if not return the result
            //              return compare_res;

            //          return string.Compare(w1, w2, StringComparison.OrdinalIgnoreCase);
            //      }


            //      );



            //  foreach (var w in words)
            //      Console.WriteLine(w);

            //  Console.WriteLine("---- 7 - ");
            //  // 7.Sort first by word length and then by a case -insensitive descending sort of the words in an array.

            //  Array.Sort(words,
            //      (w1, w2) =>
            //      {
            //        int com_res=  w1.Length.CompareTo(w2.Length);
            //        if(com_res != 0)
            //              return com_res;

            //          return string.Compare(w2, w1, StringComparison.OrdinalIgnoreCase); 
            //      }

            //      );


            //  foreach(var w in words)
            //      Console.WriteLine(w);
            //  Console.WriteLine("---- 6 - ");

            //  //6. Sort a list of products, first by category, and then by unit price, from highest to lowest.

            //  var res4 = ListGenerators.ProductList.OrderBy(p => p.Category).ThenByDescending(p => p.UnitPrice);

            //  foreach (var p in res4)
            //      Console.WriteLine($"{p.Category} - {p.ProductName} - {p.UnitPrice}");

            //  Console.WriteLine("---- 8 - ");

            //var res5=  nums.Where((num) => num[1]=='i' )
            //               .Reverse()
            //               .ToList();
            //  foreach(var num in res5)
            //          Console.WriteLine(num);


            #endregion



            //    Console.WriteLine("======================== LINQ - Partitioning Operators=================");

            #region Partitioning
            // Console.WriteLine("---- 1 - ");
            //var res1 = ListGenerators.CustomerList.Where(cus => cus.Country == "Denmark").Take(3);
            // foreach (var cus in res1)
            //     Console.WriteLine(cus);


            // //var allcus = ListGenerators.CustomerList.Select(c => new { c.Country, c.City }).ToList();
            // //foreach (var cus in allcus)
            // //    Console.WriteLine(cus);

            // Console.WriteLine("---- 2 - ");

            //var res2 = ListGenerators.CustomerList.Where(c => c.Country== "Denmark").Select(cus => cus.Orders).Take(2);

            // foreach (var cusorders in res2)
            // {
            //     Console.WriteLine("cusorder");
            //     foreach(var order in cusorders)
            //         Console.Write(order);

            //     Console.WriteLine();
            // }




            //  Console.WriteLine("---- 3 - ");
            // int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //  var res3 = numbers.TakeWhile((num , index)=> num > index);
            // foreach (var item in res3)
            // {
            //     Console.WriteLine(item);
            // }

            // Console.WriteLine("---- 4  - ");

            // var res4 = numbers.Where(num => num % 3 == 0);
            // foreach (var item in res4)
            // {
            //     Console.WriteLine(item);
            // }

            //  Console.WriteLine("---- 5  - ");


            // var res5 = numbers.TakeWhile((num, index) => num < index);
            // foreach (var item in res5)
            // {
            //     Console.WriteLine(item);
            // }


            #endregion

            //   Console.WriteLine("======================== LINQ - Projection Operators=================");

            #region Projection Operators
            // Console.WriteLine("---- 1 - ");

            // var res = ListGenerators.ProductList.Select(p => p.ProductName);
            // foreach (var item in res)
            // {
            //     Console.WriteLine(item);
            // }

            // Console.WriteLine("---- 2 - ");

            // string[] words = { "aPPLE", "BlUeBeRrY", "cHeRry" };

            // var res2 = words.Select(str => new { lower = str.ToLower() , upper = str.ToUpper() });
            // foreach (var word in res2)
            // {
            //     Console.WriteLine(word);
            // }
            // Console.WriteLine("---- 3 - ");
            // var res3 = ListGenerators.ProductList.Select(p => new { Price = p.UnitPrice });

            // foreach (var item in res3)
            // {
            //     Console.WriteLine(item);
            // }

            // Console.WriteLine("---- 4 ------ ");

            // int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            // var match = Arr.Select((num, i) => num == i ? "True":"False");
            // foreach (var item in match)
            // {
            //     Console.WriteLine(item);
            // }

            // Console.WriteLine("---- 5 ------ ");

            // int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
            // int[] numbersB = { 1, 3, 5, 7, 8 };

            // var res4 = numbersA.SelectMany(numa => numbersB, (f, s) => new { f, s })
            //     .Where(pair => pair.f < pair.s);

            // foreach (var item in res4)
            // {
            //     Console.WriteLine(item);
            // }

            // Console.WriteLine("---- 6 ------ ");
            //var res5 = ListGenerators.CustomerList.SelectMany(cus => cus.Orders)
            //     .Where(order => order.Total < 500);

            // foreach (var item in res5)
            // {
            //     Console.WriteLine(item);
            // }

            // Console.WriteLine("---- 7 ------ ");

            // var res6 = ListGenerators.CustomerList.SelectMany(cus => cus.Orders)
            //  .Where(order => order.OrderDate.Year >= 1998);
            // foreach (var item in res6)
            // {
            //     Console.WriteLine(item);
            // }


            #endregion


            Console.WriteLine("======================== LINQ - Quantifiers ( Any , All , Contains ) =================");

            #region Quantifiers&Grouping 

            Console.WriteLine("---- 1 - ");

            string[] dictionarywords = File.ReadAllLines("dictionary_english.txt");

            var contains_ei = dictionarywords.Any(word => word.Contains("ei"));
            if (contains_ei)
                Console.WriteLine("Contains ");
            else Console.WriteLine("Doesn’t Exist ");


            Console.WriteLine("---- 2 - ");

            var res = ListGenerators.ProductList
                .GroupBy(p => p.Category)
                .Where(g => g.Any(p => p.UnitsInStock == 0));


            res.ToList().ForEach(g =>
            {
                Console.WriteLine($"Category: {g.Key}");
                g.ToList().ForEach(p =>
                    Console.WriteLine($"  {p.ProductName} - Stock: {p.UnitsInStock}"));
            });
            var res2 = ListGenerators.ProductList
          .GroupBy(p => p.Category)
          .Where(g => g.All(p => p.UnitsInStock != 0));


             Console.WriteLine("---- 3 - ");

            res2.ToList().ForEach(g =>
            {
                Console.WriteLine($"Category: {g.Key}");
                g.ToList().ForEach(p =>
                    Console.WriteLine($"  {p.ProductName} - Stock: {p.UnitsInStock}"));
            });


           Console.WriteLine("---- 4 - ");


            int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            var res4 = Arr.GroupBy(num => num % 5);

            foreach (var g in res4)
            {
                Console.WriteLine($"remainder {g.Key} : {string.Join(" ", g)}");
            }



            // Console.WriteLine("---- 5 - ");
            var wordgrps = dictionarywords.GroupBy(w => char.ToLower(w[0]));

            foreach (var g in wordgrps)
            {
                Console.WriteLine($" {g.Key} : {g.Count()} words ");
            }

            // Console.WriteLine("---- 6  - ");

            string[] Arr2 = { "from   ", " salt", " earn ", "  last   ", " near ", " form  " };

            var r =Arr2.GroupBy(w => w , new AnagramComparer());

            r.ToList().ForEach(g =>
            {
                Console.WriteLine(string.Join("  ", g.Select(w => w.Trim())));
            });

            #endregion












            #endregion




        }
    }


    class AnagramComparer : IEqualityComparer<string>
    {
        private string Normalize(string s) =>
            new string(s.Trim().ToLower().OrderBy(c => c).ToArray());

        public bool Equals(string x, string y) =>
            Normalize(x) == Normalize(y);

        public int GetHashCode(string obj) =>
            Normalize(obj).GetHashCode();
    }



}
