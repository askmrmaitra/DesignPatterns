namespace DecoratorDesignPattern
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Without Pattern
            //Product product = new Product { Name = "Laptop", Price = 1200 };

            //// Display product with reviews
            //ProductWithReviews productWithReviews = new ProductWithReviews(product, "Excellent quality!");
            //Console.WriteLine(productWithReviews.GetProductDetails());

            //// Display product with discount
            //ProductWithDiscount productWithDiscount = new ProductWithDiscount(product, 10);
            //Console.WriteLine(productWithDiscount.GetProductDetails());
            #endregion


            #region With Pattern
            ////With Decorator 
            //IProduct product = new Product { Name = "Laptop", Price = 1200 };

            //// Apply review decorator
            //IProduct productWithReviews = new ReviewDecorator(product, "Excellent quality!");
            //Console.WriteLine(productWithReviews.GetProductDetails());

            //// Apply discount decorator
            //IProduct productWithDiscount = new DiscountDecorator(product, 10);
            //Console.WriteLine(productWithDiscount.GetProductDetails());

            //// Apply both decorators
            //IProduct productWithReviewsAndDiscount = new DiscountDecorator(new ReviewDecorator(product, "Excellent quality!"), 10);
            //Console.WriteLine(productWithReviewsAndDiscount.GetProductDetails());

            #endregion



        }
    }

    #region Without using Decorator 
    public class Product
    {
        public string Name { get; set; }
        public decimal Price { get; set; }

        public string GetProductDetails()
        {
            return $"Product: {Name}, Price: {Price}";
        }
    }

    public class ProductWithReviews
    {
        private readonly Product _product;
        public string Reviews { get; set; }

        public ProductWithReviews(Product product, string reviews)
        {
            _product = product;
            Reviews = reviews;
        }

        public string GetProductDetails()
        {
            return $"{_product.GetProductDetails()}, Reviews: {Reviews}";
        }
    }

    public class ProductWithDiscount
    {
        private readonly Product _product;
        public decimal Discount { get; set; }

        public ProductWithDiscount(Product product, decimal discount)
        {
            _product = product;
            Discount = discount;
        }

        public string GetProductDetails()
        {
            return $"{_product.GetProductDetails()}, Discount: {Discount}%";
        }
    }

    #endregion

    #region With Decorator 
    //public interface IProduct
    //{
    //    string GetProductDetails();
    //}

    //public class Product : IProduct
    //{
    //    public string Name { get; set; }
    //    public decimal Price { get; set; }

    //    public string GetProductDetails()
    //    {
    //        return $"Product: {Name}, Price: {Price}";
    //    }
    //}

    //public abstract class ProductDecorator : IProduct
    //{
    //    protected readonly IProduct _product;

    //    protected ProductDecorator(IProduct product)
    //    {
    //        _product = product;
    //    }

    //    public abstract string GetProductDetails();
    //}

    //public class ReviewDecorator : ProductDecorator
    //{
    //    private readonly string _reviews;

    //    public ReviewDecorator(IProduct product, string reviews) : base(product)
    //    {
    //        _reviews = reviews;
    //    }

    //    public override string GetProductDetails()
    //    {
    //        return $"{_product.GetProductDetails()}, Reviews: {_reviews}";
    //    }
    //}

    //public class DiscountDecorator : ProductDecorator
    //{
    //    private readonly decimal _discount;

    //    public DiscountDecorator(IProduct product, decimal discount) : base(product)
    //    {
    //        _discount = discount;
    //    }

    //    public override string GetProductDetails()
    //    {
    //        return $"{_product.GetProductDetails()}, Discount: {_discount}%";
    //    }
    //}


    #endregion 
}
