using System.Collections.Generic;
using System.Formats.Asn1;
using System.Linq;
using System.Threading.Channels;
using static DemoG01.Data.ListGenerator;

namespace S2_Linq
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Element Operators
            #region Problem 1
            //var result = ProductList.First(P => P.UnitsInStock == 0);
            //Console.WriteLine(result);
            #endregion

            #region Problem 2
            //var result = ProductList?.FirstOrDefault(P => P.UnitPrice > 1000, null);
            //Console.WriteLine(result);
            #endregion

            #region Problem 3
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var result = Arr.Where(a => a > 5).Skip(1).Take(1);
            //Console.WriteLine(result.First());
            #endregion
            #endregion

            #region Aggregate Operators
            #region Problem 1
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //int result = Arr.Where(a => a % 2 != 0).Count();
            //Console.WriteLine(result);
            #endregion

            #region Problem 2
            //var result = from C in CustomerList
            //             group C by C.CustomerID
            //             into Customers
            //             select new
            //             {
            //                 Customer_ID = Customers.Key,
            //                 Count_Of_Orders = Customers.Count()
            //             };
            //foreach(var customer in result)
            //{
            //    Console.WriteLine(customer);
            //}
            #endregion

            #region Problem 3
            //var result = from C in ProductList
            //             group C by C.Category
            //             into Categories
            //             select new
            //             {
            //                 Category = Categories.Key,
            //                 Number_Of_Products = Categories.Count()
            //             };
            //foreach(var category in result)
            //{
            //    Console.WriteLine(category);
            //}
            #endregion

            #region Problem 4
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //int sum = Arr.Sum();
            //Console.WriteLine(sum);
            #endregion

            #region Problem 5
            //string filePath = "dictionary_english.txt";
            //string fileContent = File.ReadAllText(filePath);
            //string[] words = fileContent.Split('\n', StringSplitOptions.RemoveEmptyEntries);
            //Console.WriteLine(words.Length);
            //int count = 0;
            //foreach(string word in words)
            //{
            //    count += word.Length;
            //}
            //Console.WriteLine(count);
            #endregion

            #region Problem 6
            //string filePath = "dictionary_english.txt";
            //string fileContent = File.ReadAllText(filePath);
            //string[] words = fileContent.Split('\n', StringSplitOptions.RemoveEmptyEntries);
            //int MinLength = words.Min(w => w.Length);
            //Console.WriteLine(MinLength);
            #endregion

            #region Problem 7
            //string filePath = "dictionary_english.txt";
            //string fileContent = File.ReadAllText(filePath);
            //string[] words = fileContent.Split('\n', StringSplitOptions.RemoveEmptyEntries);
            //int MaxLength = words.Max(w => w.Length);
            //Console.WriteLine(MaxLength);
            #endregion

            #region Problem 8
            //string filePath = "dictionary_english.txt";
            //string fileContent = File.ReadAllText(filePath);
            //string[] words = fileContent.Split('\n', StringSplitOptions.RemoveEmptyEntries);
            //int AvgLength = (int)words.Average(w => w.Length);
            //Console.WriteLine(AvgLength);
            #endregion

            #region Problem 9
            //var result = from P in ProductList
            //             group P by P.Category
            //             into Category
            //             let StockUnits = Category.Sum(p => p.UnitsInStock)
            //             select new
            //             {
            //                 Category = Category.Key,
            //                 Total_Units_In_Stock = StockUnits
            //             };
            //foreach(var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region Problem 10
            //var result = from P in ProductList
            //             group P by P.Category
            //             into Category
            //             let cheapest = Category.Min(p => p.UnitPrice)
            //             select new
            //             {
            //                 Category = Category.Key,
            //                 Cheapest_Product_In_Category = cheapest
            //             };
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region Problem 11
            //var result = from P in ProductList
            //             group P by P.Category
            //             into Category
            //             let cheapest = Category.MinBy(p => p.UnitPrice)
            //             select new
            //             {
            //                 Category = Category.Key,
            //                 Cheapest_Product = cheapest
            //             };
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //    Console.WriteLine();
            //}
            #endregion

            #region Problem 12
            //var result = from P in ProductList
            //             group P by P.Category
            //             into Category
            //             let expensive = Category.Max(p => p.UnitPrice)
            //             select new
            //             {
            //                 Category = Category.Key,
            //                 most_expensive_Product_In_Category = expensive
            //             };
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region Problem 13
            //var result = from P in ProductList
            //             group P by P.Category
            //             into Category
            //             let expensive = Category.MaxBy(p => p.UnitPrice)
            //             select new
            //             {
            //                 Category = Category.Key,
            //                 most_expensive_Product_In_Category = expensive
            //             };
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //    Console.WriteLine();
            //}
            #endregion

            #region Problem 14
            //var result = from P in ProductList
            //             group P by P.Category
            //             into Category
            //             let average = Category.Average(p => p.UnitPrice)
            //             select new
            //             {
            //                 Category = Category.Key,
            //                 Average_Product_Price_In_Category = average
            //             };
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            #endregion

            #region Set Operators
            #region Problem 1
            ////var result = from P in ProductList
            ////             select P.Category;
            ////var distinct = result.Distinct();
            //var distinct = ProductList?.Select(p=>p.Category).Distinct();
            //foreach( var item in distinct?? Enumerable.Empty<object>())
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region Problem 2
            //List<char> Pname = ProductList.Select(p => p.ProductName[0]).ToList();
            //List<char> Cname = CustomerList.Select(c => c.CustomerName[0]).ToList();
            //var result = Pname.Union(Cname).ToList();
            //foreach(var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region Problem 3
            //List<char> Pname = ProductList.Select(p => p.ProductName[0]).ToList();
            //List<char> Cname = CustomerList.Select(c => c.CustomerName[0]).ToList();
            //var result = Pname.Intersect(Cname).ToList();
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region Problem 4
            //List<char> Pname = ProductList.Select(p => p.ProductName[0]).ToList();
            //List<char> Cname = CustomerList.Select(c => c.CustomerName[0]).ToList();
            //var result = Pname.Except(Cname).ToList();
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region Problem 5
            //var Pname = ProductList.Select(P => P.ProductName.TakeLast(3).ToArray());
            //var Cname = CustomerList.Select(C => C.CustomerName.TakeLast(3).ToArray());
            //var result = Pname.Concat(Cname);
            //foreach (var item in Pname)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            #endregion

            #region Partitioning Operators
            #region Problem 1
            //var result = CustomerList.Where(C => C.Country == "Washington").Select(C => C.Orders.Take(3));
            //if (!result.Any())
            //{
            //    Console.WriteLine("No orders where country is Washington");
            //    return;
            //}
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region Problem 2
            //var result = CustomerList.Where(C => C.Country == "Washington").Select(C => C.Orders.Skip(2));
            //if (!result.Any())
            //{
            //    Console.WriteLine("No orders where country is Washington");
            //    return;
            //}
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region Problem 3
            //int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var result = numbers.TakeWhile((n, i) => n > i);
            //foreach(var n in result)
            //{
            //    Console.WriteLine(n);
            //}
            #endregion

            #region Problem 4
            //int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var result = numbers.Where(n => n! % 3 == 0);
            //foreach(int n in result)
            //{
            //    Console.WriteLine(n);
            //}
            #endregion

            #region Problem 5
            //int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var result = numbers.Where((n, i) => n<i).ToList();
            //foreach (int n in result)
            //{
            //    Console.WriteLine(n);
            //}
            #endregion
            #endregion

            #region Quantifiers
            #region Problem 1
            //string filePath = "dictionary_english.txt";
            //string fileContent = File.ReadAllText(filePath);
            //string[] words = fileContent.Split('\n', StringSplitOptions.RemoveEmptyEntries);
            //bool result = words.Any(w => w.Contains("ei"));
            //Console.WriteLine(result);
            #endregion

            #region Problem 2
            //var result = from P in ProductList
            //             group P by P.Category
            //             into Category
            //             where Category.Any(P=>P.UnitsInStock==0)
            //             select Category;
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item.Key);
            //    foreach(var i in item)
            //    {
            //        Console.WriteLine(i);
            //    }
            //}
            #endregion

            #region Problem 3
            //var result = from P in ProductList
            //             group P by P.Category
            //             into Category
            //             where Category.All(P => P.UnitsInStock > 0)
            //             select Category;
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item.Key);
            //    foreach (var i in item)
            //    {
            //        Console.WriteLine(i);
            //    }
            //}
            #endregion
            #endregion

            #region Grouping Operators
            #region Problem 1
            //List<int> numbers = new List<int> { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15 };
            //var result = from n in numbers
            //             let remainder = (n % 5)
            //             group n by remainder
            //             into grouped
            //             select grouped;
            //foreach(var item in result)
            //{
            //    Console.WriteLine($"Numbers with remainder of {item.Key} when divided by 5:");
            //    foreach(var n in item)
            //    {
            //        Console.WriteLine(n);
            //    }
            //}
            #endregion

            #region Problem 2
            //string filePath = "dictionary_english.txt";
            //string fileContent = File.ReadAllText(filePath);
            //string[] words = fileContent.Split('\n', StringSplitOptions.RemoveEmptyEntries);
            //var result = from W in words
            //             group W by W[0]
            //             into grouped
            //             select grouped;
            //foreach( var pair in result)
            //{
            //    Console.WriteLine($"Letter : {pair.Key}");
            //    foreach( var pair2 in pair)
            //    {
            //        Console.WriteLine(pair2);
            //    }
            //}
            #endregion

            #region Problem 3
            //string[] Arr = { "from", "salt", "earn", "last", "near", "form" };
            //var result = from w in Arr
            //             let compare = new string(w.OrderBy(c=>c, new StringCustomComparer()).ToArray())
            //             group w by compare
            //             into grouped
            //             select grouped;
            //foreach(var item in result)
            //{
            //    Console.WriteLine($"Group {item.Key}:");
            //    foreach(var item2 in item)
            //    {
            //        Console.WriteLine(item2);
            //    }
            //}
            #endregion
            #endregion
        }
    }
}
