using StockApp.Repo.Contexts;
using StockApp.Repo.UnitOfWorks;
using StockApp.Service.Concretes;
using StockApp.Service.DTOs;
using StockApp.Service.Interfaces;

namespace StockApp.UI
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Start
            AppDbContext context = new AppDbContext();
            IUnitOfWork unitOfWork = new UnitOfWork(context);
            ICategoryService categoryService = new CategoryService(unitOfWork); // category servisini aldık burda
            ICustomerService customerService = new CustomerService(unitOfWork);
            IProductService productService = new ProductService(unitOfWork);
            ISaleService saleService = new SaleService(unitOfWork);

            Console.Title = "Stok Takip Sistemi"; // consol ekranının üzerininde bu yazıyı yazdırmamıza yarar


            bool exit = false;
            while (!exit)
            {
                Console.WriteLine("\n--- STOK TAKİP SİSTEMİ ---");
                Console.WriteLine("1. Kategori Listele");
                Console.WriteLine("2. Kategori Ekle");
                Console.WriteLine("3. Kategori Sil");
                Console.WriteLine("4. Kategori Güncelle");
                Console.WriteLine("5. Kategori Çöp Kutusundakileri Listele :");
                Console.WriteLine("6. Müşteri Ekle");
                Console.WriteLine("7. Müşteri Listele");
                Console.WriteLine("8. Ürün Ekle");
                Console.WriteLine("9. Ürün Listele");
                Console.WriteLine("10. Stoğa Göre Listele");
                Console.WriteLine("11. Satış Yap");
                Console.WriteLine("12.Satış Listele");
                Console.WriteLine("0. Çıkış");
                Console.Write("Seçiniz: ");
                string input = Console.ReadLine();

                try
                {
                    switch (input)
                    {
                        case "1":
                            Console.WriteLine("\nKategori Listeleme\n");
                            GetAllCategory(categoryService);
                            break;
                        case "2":
                            Console.WriteLine("\nKategori Ekleme\n");
                            Console.Write("Kategori Adı: ");
                            string name = Console.ReadLine();
                            categoryService.Add(name);
                            break;
                        case "3":
                            Console.WriteLine("\nKategori Silme\n");
                            Console.WriteLine("a-Çöp Kutusuna Gönder:");
                            Console.WriteLine("b-Tamamen Sil");
                            Console.Write("Seçim : ");
                            string input3 = Console.ReadLine();
                            Console.Write("Kategori Id");
                            int id = int.Parse(Console.ReadLine());
                            switch (input3)
                            {
                                case "a":
                                    categoryService.Delete(id);
                                    break;
                                case "b":
                                    categoryService.Delete(id, false);
                                    break;
                                default:
                                    break;
                            }

                            break;
                        case "4":
                            Console.WriteLine("\nKategori Güncelle\n");
                            GetAllCategory(categoryService);
                            Console.Write("Güncellemek istediğiniz Id giriniz:");
                            int catId = int.Parse(Console.ReadLine());
                            Console.Write("Güncellemek istediğiniz ismi giriniz : ");
                            string catName = Console.ReadLine();
                            categoryService.Update(catId, catName);

                            break;
                        case "5":
                            Console.Write("\nKategori Çöp Kutusu :\n");
                            foreach (var item in categoryService.GetAllInactive())
                            {
                                Console.Write($"Id: {item.Id} Name: {item.Name}");
                            }
                            Console.Write("Kategori Id Seçin: ");
                            int catId5 = int.Parse(Console.ReadLine());
                            Console.Write("a - Geri Al b - Tamamen Sil: ");
                            string input5 = Console.ReadLine();
                            switch (input5)
                            {
                                case "a":
                                    categoryService.Return(catId5);
                                    break;
                                case "b":
                                    categoryService.Delete(catId5, false);
                                    break;
                                default:
                                    break;
                            }

                            break;
                        case "6":
                            Console.WriteLine("\nMüşteri Ekle\n");
                            Console.Write("Müşteri Adı: ");
                            string firstName6 = Console.ReadLine();
                            Console.Write("Müşteri Soyadı: ");
                            string lastName6 = Console.ReadLine();
                            Console.Write("Müşteri Email: ");
                            string email7 = Console.ReadLine();
                            customerService.Add(new CustomerCreateDTO { FirstName = firstName6, LastName = lastName6, Email = email7 });
                            break;
                        case "7":
                            Console.WriteLine("\nMüşteri Listele:");
                            GetCustomer(customerService);

                            break;
                        case "8":
                            Console.WriteLine("\nÜrün Ekle\n");
                            Console.Write("Ürün Adı: ");
                            string pName8 = Console.ReadLine();
                            Console.Write("Ürün Stok: ");
                            int pStok8 = int.Parse(Console.ReadLine());
                            Console.Write("Ürün Fiyat: ");
                            decimal pPrice8 = decimal.Parse(Console.ReadLine());
                            GetAllCategory(categoryService);
                            Console.Write("Kategori Id: ");
                            int pCatId = int.Parse(Console.ReadLine());
                            productService.Add(new ProductCreateDTO { Name = pName8, Stock = pStok8, UnitPrice = pPrice8, CatId = pCatId });

                            break;
                        case "9":
                            Console.WriteLine("\nÜrün Listele\n");
                            Console.WriteLine("a - Sadece Ürün, b - Kategori Ile");
                            string input9 = Console.ReadLine();
                            switch (input9)
                            {
                                case "a":
                                    foreach (var product in productService.GetAll())
                                    {
                                        Console.WriteLine($"Id: {product.Id} Name: {product.Name} Stock: {product.Stock} Price: {product.UnitPrice}");
                                    }
                                    break;
                                case "b":
                                    foreach (var product in productService.GetAllWithCategory())
                                    {
                                        Console.WriteLine($"Id: {product.Id} Name: {product.Name} Stock: {product.Stock} Price: {product.UnitPrice} Category: {product.CategoryName}");
                                    }

                                    break;

                                default:
                                    break;

                            }
                            break;
                        case "10":
                            Console.WriteLine("\nStoğu Az Olan Ürünleri Getir\n");
                            Console.Write("Stok: ");
                            int stock10 = int.Parse(Console.ReadLine());
                            foreach (var product in productService.GetByStock(stock10)) // paremetreli olduğu için
                            {
                                Console.WriteLine($"Id: {product.Id} Name: {product.Name} Stock: {product.Stock} Price: {product.UnitPrice}");
                            }
                            break;
                        case "11":
                            Console.Title = "Stok Takip Sistemi - Satış Yap Menüsü"; // 11 e geldiğinde değişmesini istiyoruz
                            Console.WriteLine("\nSatış Yap\n");
                            foreach (var product in productService.GetAll())
                            {
                                Console.WriteLine($"Id: {product.Id} Name: {product.Name} Stock: {product.Stock} Price: {product.UnitPrice}");
                            }
                            Console.Write("Urun Id: ");
                            int productId = int.Parse(Console.ReadLine());
                            GetCustomer(customerService);
                            Console.Write("Musteri Id: ");
                            int customerId = int.Parse(Console.ReadLine());
                            Console.Write("Adet: ");
                            int quanttiy = int.Parse(Console.ReadLine());
                            Console.Write("Fiyat: ");
                            decimal price = decimal.Parse(Console.ReadLine());

                            saleService.Add(new SaleCreateDTO { ProductId = productId, CustomerId = customerId, Price = price, Quantity = quanttiy, SaleDate = DateTime.Now });
                            break;
                        case "12":
                            Console.WriteLine("\nSatış Listele\n");
                            Console.WriteLine("a - Hepsini Getir, b - Müşteriye Göre Getir");
                            string input12 = Console.ReadLine();
                            switch (input12)
                            {
                                case "a":
                                    foreach (var sale in saleService.GetAll())
                                    {
                                        Console.WriteLine($"Id: {sale.Id} Product: {sale.ProductName} Customer: {sale.CustomerName} Price: {sale.Price} X Quantity: {sale.Quantity} = {sale.TotalPrice} - Date: {sale.SaleDate}");
                                    }
                                    break;
                                case "b":
                                    GetCustomer(customerService);
                                    Console.Write("Müşteri Id:");
                                    int cusId = int.Parse(Console.ReadLine());
                                    foreach (var sale in saleService.GetAllByCustomerId(cusId))
                                    {
                                        Console.WriteLine($"Id: {sale.Id} Product: {sale.ProductName} Customer: {sale.CustomerName} Price: {sale.Price} X Quantity: {sale.Quantity} = {sale.TotalPrice} - Date: {sale.SaleDate}");
                                    }
                                    break;
                            }
                            break;
                        case "0":
                            Console.WriteLine("Teşekkürler Çıkış Yapılıyor...");
                            return;
                            
                    }
                }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine(ex.Message);
                    Console.ForegroundColor = ConsoleColor.White;
                }
            }

            static void GetAllCategory(ICategoryService categoryService)
            {
                foreach (var item in categoryService.GetAllActive())
                {
                    Console.WriteLine($"Id: {item.Id} Name: {item.Name}");
                }
            }

            static void GetCustomer(ICustomerService customerService)
            {
                foreach (var customer in customerService.GetAll())
                {
                    Console.WriteLine($"Id: {customer.Id} Full Name : {customer.FullName}");
                }
            }
        }
    }
}
