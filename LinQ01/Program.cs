using LINQ.DataSources;
using LINQ.Models;
using System.Net.Security;
namespace LinQ01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1 
            //var seaFood = Source.ProductList
            //       . Where(p => p.Category == "Seafood")
            //         .Select(p => (p.ProductName, p.UnitPrice));
            //foreach (var item in seaFood)
            //{
            //    Console.WriteLine($"{item.ProductName}: {item.UnitPrice}");
            //}
            #endregion

            #region Q2
            //var ProductNamess = Source.ProductList
            //                    .Select(S => (S.ProductName));
            //foreach (var item in ProductNamess)
            //{
            //    Console.WriteLine($"{item}");
            //}
            #endregion

            #region Q3
            //var products = Source.ProductList
            //    .OrderBy(S => S.UnitPrice)
            //    .Select(S => (S.ProductName, S.UnitPrice));
            //foreach (var item in products)
            //{
            //    Console.WriteLine($"{item.ProductName}: {item.UnitPrice}");
            //}
            #endregion

            #region Q4
            //var Product = Source.ProductList
            //    .Where(S => S.UnitPrice > 10 && S.UnitPrice < 30)
            //    .Select(S => S.ProductName);
            //foreach (var item in Product)
            //{
            //    Console.WriteLine($"{item}");
            //}
            #endregion

            #region Q5
            //var Products = Source.ProductList
            //                .Where(S => S.Category == "Condiments" && S.UnitPrice > 0)
            //                .Select(S => S.ProductName);
            //foreach (var item in Products)
            //{
            //    Console.WriteLine($"{item}");
            //}
            #endregion

            #region Q6
            //var newanon = Source.ProductList
            //    .Select (S=>new
            //    {
            //    S.ProductName ,
            //    S.UnitPrice ,
            //    StocksTatus = S.UnitsInStock > 0 ? "Available"    : "Out OF Stock "});

            //foreach (var item in newanon)
            //{
            //    Console.WriteLine($"{item}");
            //}
            #endregion

            #region Q7 
            //var ProductsWPosition =Source.ProductList 
            //     .Select ((product, index) => new
            //        {
            //        Index = index,
            //        Name = product.ProductName
            //        });

            //foreach (var item in ProductsWPosition)
            //{
            //    Console.WriteLine($"{item.Index}){item.Name}");
            //}
            #endregion

            #region Q8
            //var result = Source.ProductList.OrderBy(x => x.Category).ThenByDescending(x => x.UnitPrice );
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region Q9
            //var result = Source.ProductList.OrderByDescending(x => x.UnitsInStock)
            //                                .Where(x => x.Category == "Beverages");
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region Q10 
            //var result =
            // from c in Source.CustomerList
            // from o in c.Orders
            // where o.OrderDate >= new DateTime(1997, 1, 1)
            // select new
            // {
            //     c.CustomerID,
            //     o.OrderDate
            // };
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region Q11
            //var result = Source.ProductList.Select((p, index) => new {
            //    Position = index + 1,
            //    p.ProductName
            //});
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion


            #region Q12
            //string[] arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            //var result = arr.OrderBy(x => x.Length)
            //    .ThenBy(x => x, StringComparer.OrdinalIgnoreCase)
            //    .ToArray();

            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region Q13 
            string[] digits = { "zero", "one", "two", "three", "four", "five", "six" };

            var result = digits.Where(x => x.Length >= 2 && x[1] == 'i')
                .Reverse()
                .ToList();

            foreach (var item in result)
            {
                Console.WriteLine(item);
            } 
            #endregion
        }
    }
}
