using classtask;

Car car1 = new Car()
{
    Model = "Mersedes",
    Name = "CLS 63",
    HorsePower = 900,
    Price = 750000000,
};


var phone1 = new Phone()
{
    Brand = "Samsung",
    Name = "S 24 ultra",
    Memory = 512,
    Price = 13000
};

var shop1 = new Shop();

shop1.AddProduct(car1);
shop1.AddProduct(phone1);
// shop1.AddProduct(car1);

shop1.PrintProductList();

shop1.RemoveProduct(car1);

shop1.PrintProductList();
