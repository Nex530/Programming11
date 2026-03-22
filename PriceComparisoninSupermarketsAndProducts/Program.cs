using System.Runtime.CompilerServices;

namespace PriceComparisoninSupermarketsAndProducts
{
    internal class Program
    {
        enum TypeQ
        {
            g,
            mL,
            kg,
            L
        }
        class Product
        {
            private string ProdName;
            private string UniqueNum;
            private int Quantity;
            private TypeQ TypeOfQuantity;
            private string ProdDescription;

            public Product(string ProdName, string UniqueNum, int Quantity, TypeQ TypeOfQuantity, string ProdDescription)
            {
                this.ProdName = ProdName;
                this.UniqueNum = UniqueNum;
                this.Quantity = Quantity;
                this.TypeOfQuantity = TypeOfQuantity;
                this.ProdDescription = ProdDescription;
            }

            public string getProdName()
            {
                return this.ProdName;
            }
            public string getUniqueNum()
            {
                return UniqueNum;
            }
            public TypeQ getTypeOfQuantity()
            {
                return TypeOfQuantity;
            }
            public int getQuantity()
            {
                return Quantity;
            }
            public string getProdDescription()
            {
                return this.ProdDescription;
            }

            public void print()
            {
                Console.WriteLine("Product: " + "\n" + ProdName + "\n" + UniqueNum  + "\n" + Quantity + " "+TypeOfQuantity + "\n" + ProdDescription); 
            }
        }

        class ProductStock
        {
            private Product product;
            private int count; // int: –2147483648 to 2147483647; uint: 0 to 4294967295
            private double price;
            public ProductStock(Product product, int count, double price)
            {
                this.product = product;
                this.count = count;
                if (count < 0)
                {
                    this.count = 0;
                    Console.WriteLine("Incorrect count number");
                }

                this.price = price;
            }
            public Product getProduct()
            {
                return this.product;
            }
            public int getCount() { return count; }
            public double getPrice() { return price; }

            public void addToCount(int adding)
            {
                this.count += adding;
            }

            public void print()
            {
                Console.WriteLine("Product stock: ");
                product.print();
                Console.WriteLine("Product price: " + price);
                Console.WriteLine("Product count: " + count);
                
            }
        }

        class Supermarket
        {
            private string supermarketName;
            private string supermarketAdress;
            private List<ProductStock> stock;//(склад)

            public Supermarket(string supermarketName, string supermarketAdress, List<ProductStock> stock)
            {
                this.supermarketName = supermarketName;
                this.supermarketAdress = supermarketAdress;
                this.stock = stock;
            }
            public Supermarket(string supermarketName, string supermarketAdress)
            {
                this.supermarketName = supermarketName;
                this.supermarketAdress = supermarketAdress;
                this.stock = new List<ProductStock>();
            }

            public string getSupermarketName() { return supermarketName; }
            public string getSupermarketAdress() { return supermarketAdress; }
            public List<ProductStock> getStock() { return stock; }


            public void addProduct(ProductStock prstock) //product s kod 1100 cafe, br 10, cena 5 evro
            {
                //proverka imame li veche producta
                string UniqueNumber = prstock.getProduct().getUniqueNum();
                bool sreshtane = false;
                foreach (ProductStock x in stock)
                {
                    if (x.getProduct().getUniqueNum() == UniqueNumber)
                    {
                        sreshtane = true;
                        break;
                    }
                }

                if (sreshtane)
                {
                    for (int i = 0; i < stock.Count; i++)
                    {
                        if (stock.ElementAt(i).getProduct().getUniqueNum() == UniqueNumber)
                        {
                            stock.ElementAt(i).addToCount(prstock.getCount());
                        }
                    }
                }

                else
                {
                    stock.Add(prstock);
                }


            }
            public void print()
            {
                Console.WriteLine("Supermarket info: " + supermarketName + ", " + supermarketAdress);
                foreach (ProductStock y in stock)
                {
                    y.print();
                }
            }

        }
            static void Main(string[] args)
            {
                Product pr1 = new Product("Apples", "012129219", 1, TypeQ.kg, "this is a bio apple.");
                // pr1.print();
                ProductStock prs1 = new ProductStock(pr1, 1000, 6.5);//dostavka
                //prs1.print();

            Supermarket fantastiko1 = new Supermarket("Fantastiko", "st.Aleksandur Pushkin 64");
            fantastiko1.addProduct(prs1);

           

            Product pr2 = new Product("Velingrad", "9222927333", 500, TypeQ.mL, "this is water");
            ProductStock prs2 = new ProductStock(pr2, 300, 0.5);
            fantastiko1.addProduct(prs2);
            fantastiko1.addProduct(prs1);
            fantastiko1.print();
        }
        }
    }
