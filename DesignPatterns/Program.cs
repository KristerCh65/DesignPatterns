// See https://aka.ms/new-console-template for more information

using System;
using DesignPatterns.Factory;
using DesignPatterns.Singleton;

namespace DesignPatterns
{
    class Program
    {
        static void Main(string[] args)
        {
            ////Patron o metodo Singleton
            //var singleton1 = Singleton.Singleton.Instance;
            //var log1 = Log.GetInstance();
            //log1.Write("First log message");
            //log1.Write("Second log message");
            //var a = Singleton.Singleton.Instance;
            //var b = Singleton.Singleton.Instance;
            //Console.WriteLine(ReferenceEquals(a, b

            ////Patron o metodo Factory
            //DesignPatterns.Factory.Factory storeSale = new StoreSaleFactory(10);
            //DesignPatterns.Factory.Factory internetSale = new OnlineSaleFactory(5);
            //ISale sale1 = storeSale.GetSale();
            //sale1.Sell(15);
            //ISale sale2 = internetSale.GetSale();
            //sale2.Sell(15);

            ////Patron o metodo Dependency Injection
            //var beer = new DesignPatterns.DependencyInyection.Beer("Corona", "Cerveceria Hondureña");
            //var drink = new DesignPatterns.DependencyInyection.DrinkWithBeer(200, 50, beer);
            //Console.WriteLine(drink.BuildDrink());

            ////Patron o metodo Repository
            //using (var db = new Models.DesignPatternsContext())
            //{
            //    var brevages = db.BeerBrevages.ToList();
            //    foreach (var b in brevages)
            //    {
            //        Console.WriteLine($"{b.BeerId} {b.Name} {b.Style}");
            //    }

            //    var beerRepo = new Repository.BeerRepository(db);
            //    var newBeer = new Models.BeerBrevage { Name = "Corona", Style = "Pilsner" };
            //    beerRepo.AddBeer(newBeer);
            //    beerRepo.Save();

            //    var beers = beerRepo.GetAllBeers();
            //    foreach (var b in beers)
            //    {
            //        Console.WriteLine($"{b.BeerId} {b.Name} {b.Style}");
            //    }
            //}

            //Patron o metodo Repository con Generic
            using (var db = new Models.DesignPatternsContext())
            {
                var genericRepo = new Repository.RepositoryGeneric<Models.BeerBrevage>(db);
                var newBeer = new Models.BeerBrevage { Name = "Pilsener", Style = "Pilsner" };
                genericRepo.Save();

                foreach (var b in genericRepo.GetAll())
                {
                    Console.WriteLine($"{b.BeerId} {b.Name} {b.Style}");
                }

                var brandRepo = new Repository.RepositoryGeneric<Models.Brand>(db);
                var newBrand = new Models.Brand { Name = "Heineken" };
                brandRepo.Add(newBrand);
                brandRepo.Save();
                foreach (var b in brandRepo.GetAll())
                {
                    Console.WriteLine($"{b.BrandId} {b.Name}");
                }
            }
        }
    }
}
