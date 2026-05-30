using System.ComponentModel;
using System.Drawing;
using System.Security.AccessControl;
using System.Security.Cryptography.X509Certificates;
// classtask-1
// List<Person> people = new List<Person>
// {
//     new Person { Name = "Usmon", Age = 18 },
//     new Person { Name = "Ali", Age = 20 },
//     new Person { Name = "Madina", Age = 19 },
//     new Person { Name = "Zafar", Age = 22 },
//     new Person { Name = "Nilufar", Age = 17 },
//     new Person { Name = "Rustam", Age = 21 },
//     new Person { Name = "Shabnam", Age = 18 },
//     new Person { Name = "Firdavs", Age = 23 },
//     new Person { Name = "Malika", Age = 20 },
//     new Person { Name = "Jasur", Age = 19 }
// };

// List<Car> cars = new List<Car>
// {
//     new Car { Model = "BMW M5", Year = 2022 },
//     new Car { Model = "Toyota Camry", Year = 2020 },
//     new Car { Model = "Mercedes C200", Year = 2021 },
//     new Car { Model = "Audi A6", Year = 2019 },
//     new Car { Model = "Kia K5", Year = 2023 },
//     new Car { Model = "Hyundai Sonata", Year = 2022 },
//     new Car { Model = "Chevrolet Malibu", Year = 2018 },
//     new Car { Model = "Tesla Model S", Year = 2024 },
//     new Car { Model = "Lexus RX", Year = 2021 },
//     new Car { Model = "Honda Accord", Year = 2020 }
// };

// 1
// method syntax
// var filteredPeople = people.AsParallel()
//                             .Where(x => x.Age > 30);
// foreach (var item in filteredPeople)
// {
//     System.Console.WriteLine($"{item.Name} {item.Age}");
// }

// // query syntax
// var filteredPeople2 = from p in people
//                         .AsParallel()
//                         where(p.Age > 3)
//                         select p;

// foreach (var item in filteredPeople2)
// {
//     System.Console.WriteLine($"{item.Name} {item.Age}");
// }

// 2
// method syntax
// var GroupByAge = people.AsParallel()
//                 .GroupBy(x => x.Age);
// foreach (var item in GroupByAge)
// {
//     System.Console.WriteLine(item.Key);
//     foreach (var person in item)
//     {
//         System.Console.WriteLine(person.Name);
//     }
// }

// // query syntax
// var GroupByAge2 = from p in people.AsParallel()
//                     .GroupBy(p => p.Age)
//                   select p;

// foreach (var item in GroupByAge2)
// {
//     System.Console.WriteLine(item.Key);
//     foreach (var person in item)
//     {
//         System.Console.WriteLine(person.Name);
//     }
// }

// 3
// method syntax
// var TopFiveOldPeople = people.AsParallel()
//                         .OrderByDescending(x => x.Age)
//                         .Take(5);
// foreach (var item in TopFiveOldPeople)
// {
//     System.Console.WriteLine($"{item.Name} {item.Age}");
// }
// System.Console.WriteLine();

// // query syntax
// var TopFiveOldPeople2 = from p in people.AsParallel()
//                         .OrderByDescending(x => x.Age)
//                         .Take(5)
//                         select p;
// foreach (var item in TopFiveOldPeople2)
// {
//     System.Console.WriteLine($"{item.Name} {item.Age}");
// }

// 4

// 5
// method syntax
// var GroupByYear = cars.AsParallel()
//                     .GroupBy(x => x.Year);
// foreach (var item in GroupByYear)
// {
//     System.Console.WriteLine(item.Key);
//     foreach (var car in item)
//     {
//         System.Console.WriteLine($"{car.Model} {car.Color} {car.Year} {car.Price}");
//     }
// }System.Console.WriteLine();

// // query syntax
// var GroupByYear2 = from p in cars.AsParallel()
//                     .GroupBy(x => x.Year)
//                     select p;
// foreach (var item in GroupByYear2)
// {
//     System.Console.WriteLine(item.Key);
//     foreach (var car in item)
//     {
//         System.Console.WriteLine($"{car.Model} {car.Color} {car.Year} {car.Price}");
//     }
// }  

// classtask-2
List<Car> cars = new List<Car>
{
    new Car { Model = "BMW M5", Price = 85000, Color = "Black", Year = 2022 },
    new Car { Model = "Toyota Camry", Price = 30000, Color = "White", Year = 2020 },
    new Car { Model = "Mercedes C200", Price = 60000, Color = "Silver", Year = 2021 },
    new Car { Model = "Audi A6", Price = 55000, Color = "Gray", Year = 2019 },
    new Car { Model = "Kia K5", Price = 28000, Color = "Blue", Year = 2023 },
    new Car { Model = "Hyundai Sonata", Price = 27000, Color = "Red", Year = 2022 },
    new Car { Model = "Chevrolet Malibu", Price = 25000, Color = "Black", Year = 2018 },
    new Car { Model = "Tesla Model S", Price = 95000, Color = "White", Year = 2024 },
    new Car { Model = "Lexus RX", Price = 70000, Color = "Silver", Year = 2021 },
    new Car { Model = "Honda Accord", Price = 32000, Color = "Blue", Year = 2020 }
};

List<Order> orders = new List<Order>
{
    new Order { Customer = "Usmon", Value = 1200 },
    new Order { Customer = "Ali", Value = 950 },
    new Order { Customer = "Madina", Value = 2100 },
    new Order { Customer = "Zafar", Value = 1800 },
    new Order { Customer = "Nilufar", Value = 750 },
    new Order { Customer = "Rustam", Value = 3200 },
    new Order { Customer = "Shabnam", Value = 1400 },
    new Order { Customer = "Firdavs", Value = 2800 },
    new Order { Customer = "Malika", Value = 1100 },
    new Order { Customer = "Jasur", Value = 500 }
};

List<Employee> employees = new List<Employee>
{
    new Employee { Name = "Usmon", Department = "IT", Position = "Backend Developer" },
    new Employee { Name = "Ali", Department = "HR", Position = "Manager" },
    new Employee { Name = "Madina", Department = "Finance", Position = "Accountant" },
    new Employee { Name = "Zafar", Department = "IT", Position = "Frontend Developer" },
    new Employee { Name = "Nilufar", Department = "Marketing", Position = "SMM Manager" },
    new Employee { Name = "Rustam", Department = "IT", Position = "DevOps Engineer" },
    new Employee { Name = "Shabnam", Department = "HR", Position = "Recruiter" },
    new Employee { Name = "Firdavs", Department = "Finance", Position = "Financial Analyst" },
    new Employee { Name = "Malika", Department = "Marketing", Position = "Designer" },
    new Employee { Name = "Jasur", Department = "IT", Position = "QA Engineer" }
};

// 1

// 1.1
// method syntax
// var averageOfCars = cars.AsParallel()
//                     .Average(x => x.Price);
// System.Console.WriteLine(averageOfCars);

// // query syntax
// var averageOfCars2 = (from c in cars.AsParallel()
//                     select c.Price).Average();
// System.Console.WriteLine(averageOfCars2);

// // 1.2
// var carsOverThenAvg = cars.AsParallel()
//                         .Where(x => x.Price > averageOfCars);
// foreach (var item in carsOverThenAvg)
// {
//     System.Console.WriteLine($"{item.Model} {item.Color} {item.Year} {item.Price}");
// } System.Console.WriteLine();

// // query syntax
// var carsOverThenAvg2 = from c in cars.AsParallel()
//                         .Where(x => x.Price > averageOfCars)
//                         select c;
// foreach (var item in carsOverThenAvg2)
// {
//     System.Console.WriteLine($"{item.Model} {item.Color} {item.Year} {item.Price}");
// }

// // 1.3
// // method syntax
// var sumOfFilteredCars = carsOverThenAvg.AsParallel()
//                         .Sum(x => x.Price);
// System.Console.WriteLine(sumOfFilteredCars);

// // query syntax
// var sumOfFilteredCars2 = (from c in carsOverThenAvg2.AsParallel()
//                         select c.Price).Sum();
// System.Console.WriteLine(sumOfFilteredCars2);

// 2

// 2.1
// method syntax
// var groupByCustomer = orders.AsParallel()
//                         .GroupBy(x => x.Customer);
// foreach (var item in groupByCustomer)
// {
//     System.Console.WriteLine(item.Key);
//     foreach (var customer in item)
//     {
//         System.Console.WriteLine($"{customer.Value}");
//     }
// } System.Console.WriteLine();

// // query syntax
// var groupByCustomer2 = from o in orders.AsParallel()
//                         .GroupBy(x => x.Customer)
//                         select o;
// foreach (var item in groupByCustomer2)
// {
//     System.Console.WriteLine(item.Key);
//     foreach (var customer in item)
//     {
//         System.Console.WriteLine($"{customer.Value}");
//     }
// }

// 2.2
// method syntax
// var sumOfOrders = orders.AsParallel()
//                     .Sum(x => x.Value);
// System.Console.WriteLine(sumOfOrders);
// System.Console.WriteLine();

// // syntax query    
// var sumOfOrders2 = (from o in orders.AsParallel()
//                     select o.Value).Sum();
// System.Console.WriteLine(sumOfOrders2);

// 2.3
// method syntax
// var countOfOrders = orders.AsParallel()
//                     .Count();
// System.Console.WriteLine(countOfOrders);
// System.Console.WriteLine();

// // query syntax
// var countOfOrders2 = (from o in orders.AsParallel()
//                         select o).Count();
// System.Console.WriteLine(countOfOrders2);

// 2.4
// method syntax
// var averageOfOrders = orders.AsParallel()
//                         .Average(x => x.Value);
// System.Console.WriteLine(averageOfOrders);
// System.Console.WriteLine();

// // query syntax
// var averageOfOrders2 = (from o in orders.AsParallel()
//                         select o.Value).Average();
// System.Console.WriteLine(averageOfOrders2);

// 3

// 3.1
// method syntax
// var topTenCars = cars.AsParallel().AsOrdered()
//                     .OrderByDescending(x => x.Price)
//                     .Take(10);
// foreach (var item in topTenCars)
// {
//     System.Console.WriteLine($"{item.Model} {item.Color} {item.Year} {item.Price}");
// } System.Console.WriteLine();

// // query syntax
// var topTenCars2 = from c in cars.AsParallel().AsOrdered()
//                     .OrderByDescending(x => x.Price)
//                     .Take(10)
//                     select c;
// foreach (var item in topTenCars2)
// {
//     System.Console.WriteLine($"{item.Model} {item.Color} {item.Year} {item.Price}");
// }


// 4
// method syntax
// var uniqueColors = cars.AsParallel()
//                     .Select(x => x.Color)
//                     .Distinct();
// foreach (var item in uniqueColors)
// {
//     System.Console.WriteLine(item);
// } System.Console.WriteLine();

// // query syntax
// var uniqueColors2 = (from c in cars.AsParallel()
//                     select c.Color).Distinct();
// foreach (var item in uniqueColors2)
// {
//     System.Console.WriteLine(item);
// }

// 5

// 5.1
// method syntax
// var groupByDepartment = employees.AsParallel()
//                         .GroupBy(x => x.Department);
// foreach (var item in groupByDepartment)
// {
//     System.Console.WriteLine($"{item.Key}");
//     foreach (var dep in item)
//     {
//         System.Console.WriteLine($"{dep.Name} {dep.Position}");
//     }
// }

// // query syntax
// var groupByDepartment2 = from e in employees.AsParallel()
//                             .GroupBy(x => x.Department)
//                             select e;
// foreach (var item in groupByDepartment2)
// {
//     System.Console.WriteLine($"{item.Key}");
//     foreach (var dep in item)
//     {
//         System.Console.WriteLine($"{dep.Name} {dep.Position}");
//     }
// }

// 5.2
// method syntax
// var groupByPosition = employees.AsParallel()
//                         .GroupBy(x => x.Position);
// foreach (var item in groupByPosition)
// {
//     System.Console.WriteLine($"{item.Key}");
//     foreach (var dep in item)
//     {
//         System.Console.WriteLine($"{dep.Name} {dep.Department}");
//     }
// }

// // query syntax
// var groupByPosition2 = from e in employees.AsParallel()
//                             .GroupBy(x => x.Position)
//                             select e;
// foreach (var item in groupByPosition2)
// {
//     System.Console.WriteLine($"{item.Key}");
//     foreach (var dep in item)
//     {
//         System.Console.WriteLine($"{dep.Name} {dep.Department}");
//     }
// }

// 5.3
// method syntax
// var groupByName = employees.AsParallel()
//                         .GroupBy(x => x.Name);
// foreach (var item in groupByName)
// {
//     System.Console.WriteLine($"{item.Key}");
//     foreach (var dep in item)
//     {
//         System.Console.WriteLine($"{dep.Position} {dep.Department}");
//     }
// }

// // query syntax
// var groupByName2 = from e in employees.AsParallel()
//                             .GroupBy(x => x.Name)
//                             select e;
// foreach (var item in groupByName2)
// {
//     System.Console.WriteLine($"{item.Key}");
//     foreach (var dep in item)
//     {
//         System.Console.WriteLine($"{dep.Position} {dep.Department}");
//     }
// }