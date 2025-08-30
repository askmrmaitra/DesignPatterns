namespace FactoryPattern
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Without Factory
            ////Problem: Client code needs to know the exact class to instantiate, 
            ////    leading to tight coupling and reduced flexibility.
            //var cat = new Cat();
            //var dog = new Dog();
            //Console.WriteLine(cat.Speak());
            //Console.WriteLine(dog.Speak());
            #endregion

            #region With Factory
            //// Usage
            //var cat = AnimalFactory.CreateAnimal("Cat");
            //var dog = AnimalFactory.CreateAnimal("Dog");
            //Console.WriteLine(cat.Speak());
            //Console.WriteLine(dog.Speak());
            #endregion

            #region Example 2: Without Factory 
            //// Usage 
            //var electronics = new Electronics();
            //Console.WriteLine(electronics.GetDetails());

            //var clothing = new Clothing();
            //Console.WriteLine(clothing.GetDetails());

            //var furniture = new Furniture();
            //Console.WriteLine(furniture.GetDetails());
            #endregion

            #region Example 2: With Factory
            // Usage in different parts of the application
            ProductFactory productFactory = new ProductFactory();

            IProduct product1 = productFactory.GetProduct("ELECTRONICS");
            Console.WriteLine(product1.GetDetails());

            IProduct product2 = productFactory.GetProduct("CLOTHING");
            Console.WriteLine(product2.GetDetails());

            IProduct product3 = productFactory.GetProduct("FURNITURE");
            Console.WriteLine(product3.GetDetails());
            #endregion
            Console.ReadKey();
        }
    }

    #region Design without Factory
    //public class Cat
    //{
    //    public string Speak() => "Meow";
    //}

    //public class Dog
    //{
    //    public string Speak() => "Bark";
    //}
    #endregion

    #region With Factory 
    //public interface IAnimal
    //{
    //    string Speak();
    //}

    //public class Cat : IAnimal
    //{
    //    public string Speak() => "Meow";
    //}

    //public class Dog : IAnimal
    //{
    //    public string Speak() => "Bark";
    //}

    //public class AnimalFactory
    //{
    //    public static IAnimal CreateAnimal(string type)
    //    {
    //        return type switch
    //        {
    //            "Cat" => new Cat(),
    //            "Dog" => new Dog(),
    //            _ => throw new ArgumentException("Invalid type"),
    //        };
    //    }
    //}
    #endregion

    #region Example 2: Without Factory 


    //public interface IProduct
    //{
    //    string GetDetails();
    //}

    //public class Electronics : IProduct
    //{
    //    public string GetDetails()
    //    {
    //        return "Category: Electronics, Product: Laptop";
    //    }
    //}

    //public class Clothing : IProduct
    //{
    //    public string GetDetails()
    //    {
    //        return "Category: Clothing, Product: T-Shirt";
    //    }
    //}

    //public class Furniture : IProduct
    //{
    //    public string GetDetails()
    //    {
    //        return "Category: Furniture, Product: Sofa";
    //    }
    //}
    #endregion

    #region Example 2: Good Design with Factory Pattern 
    public interface IProduct
    {
        string GetDetails();
    }

    public class Electronics : IProduct
    {
        public string GetDetails()
        {
            return "Category: Electronics, Product: Laptop";
        }
    }

    public class Clothing : IProduct
    {
        public string GetDetails()
        {
            return "Category: Clothing, Product: T-Shirt";
        }
    }

    public class Furniture : IProduct
    {
        public string GetDetails()
        {
            return "Category: Furniture, Product: Sofa";
        }
    }

    // Factory class to create product objects
    public class ProductFactory
    {
        public IProduct GetProduct(string productType)
        {
            if (productType == null)
            {
                return null;
            }
            if (productType.Equals("ELECTRONICS", StringComparison.OrdinalIgnoreCase))
            {
                return new Electronics();
            }
            else if (productType.Equals("CLOTHING", StringComparison.OrdinalIgnoreCase))
            {
                return new Clothing();
            }
            else if (productType.Equals("FURNITURE", StringComparison.OrdinalIgnoreCase))
            {
                return new Furniture();
            }
            return null;
        }
    }

    #endregion
}
