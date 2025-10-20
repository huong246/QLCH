using BaiTapSql.Models;
using Microsoft.EntityFrameworkCore;

namespace BaiTapSql.Data;

public class DataSeeder
{
    public static async Task Seed(IApplicationBuilder applicationBuilder)
    {
        using var serviceScope = applicationBuilder.ApplicationServices.CreateScope();
        var dbContext = serviceScope.ServiceProvider.GetService<QLCHDbContext>();
        if (dbContext == null) return;
            
        await dbContext.Database.EnsureCreatedAsync();
            
        //customer

        // --- SEED CUSTOMER ---
        if (!await dbContext.Customers.AnyAsync())
        {
            var listCustomer = new List<Customer>()
            {
                new Customer()
                {
                    Address = "HN", Email = "1234341Huo@gmail.com", Orders = new List<Order>(), Phone = "0912345678",
                    RegistrationDate = DateTime.UtcNow, FullName = "1234567", Reviews = new List<Review>()
                },
                new Customer()
                {
                    Address = "HN1", Email = "12314341Hu1@gmail.com", Orders = new List<Order>(), Phone = "0912345618",
                    RegistrationDate = DateTime.UtcNow, FullName = "1234567", Reviews = new List<Review>()
                },
                new Customer()
                {
                    Address = "HN", Email = "1223434Hu2@gmail.com", Orders = new List<Order>(), Phone = "0912345678",
                    RegistrationDate = DateTime.UtcNow, FullName = "1234567", Reviews = new List<Review>()
                },
                new Customer()
                {
                    Address = "HN", Email = "1234334H3u@gmail.com", Orders = new List<Order>(), Phone = "0912345678",
                    RegistrationDate = DateTime.UtcNow, FullName = "1234567", Reviews = new List<Review>()
                },
                new Customer()
                {
                    Address = "HN", Email = "12344634Hu4@gmail.com", Orders = new List<Order>(), Phone = "0912345678",
                    RegistrationDate = DateTime.UtcNow, FullName = "1234567", Reviews = new List<Review>()
                },
                new Customer()
                {
                    Address = "HN", Email = "1234346Hu5@gmail.com", Orders = new List<Order>(), Phone = "0912345678",
                    RegistrationDate = DateTime.UtcNow, FullName = "1234567", Reviews = new List<Review>()
                },
                new Customer()
                {
                    Address = "HN", Email = "12342434Hu@gmail.com", Orders = new List<Order>(), Phone = "0912345678",
                    RegistrationDate = DateTime.UtcNow, FullName = "1234567", Reviews = new List<Review>()
                },
                new Customer()
                {
                    Address = "HN", Email = "123434Hu6@gmail.com", Orders = new List<Order>(), Phone = "0912345678",
                    RegistrationDate = DateTime.UtcNow, FullName = "1234567", Reviews = new List<Review>()
                },
                new Customer()
                {
                    Address = "HN", Email = "12343478Hu7@gmail.com", Orders = new List<Order>(), Phone = "0912345678",
                    RegistrationDate = DateTime.UtcNow, FullName = "1234567", Reviews = new List<Review>()
                },
                new Customer()
                {
                    Address = "HN", Email = "1238434Hu8@gmail.com", Orders = new List<Order>(), Phone = "0912345678",
                    RegistrationDate = DateTime.UtcNow, FullName = "1234567", Reviews = new List<Review>()
                },
                new Customer()
                {
                    Address = "HN", Email = "1234348Hu9@gmail.com", Orders = new List<Order>(), Phone = "0912345678",
                    RegistrationDate = DateTime.UtcNow, FullName = "1234567", Reviews = new List<Review>()
                },
                new Customer()
                {
                    Address = "HN", Email = "12348734Hu0@gmail.com", Orders = new List<Order>(), Phone = "0912345678",
                    RegistrationDate = DateTime.UtcNow, FullName = "1234567", Reviews = new List<Review>()
                },
            };
            dbContext.Customers.AddRange(listCustomer);
            await dbContext.SaveChangesAsync();
            
        }


        if (!await dbContext.Categories.AnyAsync())
        {
            var listCategories = new List<Category>()
            {
                new Category()
                {
                    CategoryName = "Kỹ năng", Description = "Các chủ đề liên quan đến Kỹ năng",
                },
                new Category()
                {
                    CategoryName = "Văn học", Description = "Các chủ đề liên quan đến Văn học",
                },
                new Category()
                {
                    CategoryName = "Công nghệ", Description = "Các chủ đề lin quan đến Công nghệ",
                },
                new Category()
                {
                    CategoryName = "Thiếu nhi", Description = "Các chủ đề lin quan đến Thiếu nhi",
                }
            };
            await dbContext.Categories.AddRangeAsync(listCategories);
            await dbContext.SaveChangesAsync();
        }
            
        //categories
        /*
        var listCategories = new List<Category>()
        {
            new Category()
            {
                CategoryName = "Kỹ năng", Description = "Các chủ đề liên quan đến Kỹ năng",
            },
            new Category()
            {
                CategoryName = "Văn học", Description = "Các chủ đề liên quan đến Văn học",
            },
            new Category()
            {
                CategoryName = "Công nghệ", Description = "Các chủ đề lin quan đến Công nghệ",
            },
            new Category()
            {
                CategoryName = "Thiếu nhi", Description = "Các chủ đề lin quan đến Thiếu nhi",
            }
        };
        var existingCategories = await dbContext.Categories.Select(c => c.CategoryId).ToListAsync();
        var newCategories = listCategories.Where(c=> !existingCategories.Contains(c.CategoryId)).ToList();
        if (newCategories.Count == 0) return;
        dbContext.Categories.AddRange(newCategories);
        await dbContext.SaveChangesAsync();*/

            
            
        //
        if (!await dbContext.Books.AnyAsync())
        {
             var categories = await dbContext.Categories.ToListAsync();
             if(!categories.Any())  return;
             var random = new Random();
             var numberOfBooks = 30;
             var listBooks = new List<Book>();
             for (int i = 1; i <= numberOfBooks; i++)
             {
                 listBooks.Add(new Book
                 {
                     Title = $"Sách Mẫu {i}",
                     Author = $"Tác Giả {i % 5 + 1}",
                     Category = categories[random.Next(categories.Count)],
                     Price = random.Next(50, 300) * 1000,
                     StockQuantity = random.Next(10, 100),
                     PublicationYear = random.Next(2010, 2025)
                 });
             } 
             await dbContext.Books.AddRangeAsync(listBooks); 
             await dbContext.SaveChangesAsync();
        }


        if (!await dbContext.Orders.AnyAsync())
        {
            var customers = await dbContext.Customers.ToListAsync();
            var books = await dbContext.Books.ToListAsync();
            var random = new Random();
            var ordersToSeed = new List<Order>();

            for (int i = 0; i < 20; i++)
            {
                var randomCustomer = customers[random.Next(customers.Count)];
                var newOrder = new Order
                {
                    Customer = randomCustomer,
                    OrderDate = DateTime.UtcNow.AddDays(-random.Next(1, 365)),
                    Status = "Completed",
                    OrderDetails = new List<OrderDetail>()
                };

                int itemsInOrder = random.Next(1, 6);
                for (int j = 0; j < itemsInOrder; j++)
                {
                    var randomBook = books[random.Next(books.Count)];
                    newOrder.OrderDetails.Add(new OrderDetail
                    {
                        Book = randomBook,
                        Quantity = random.Next(1, 4),
                        UnitPrice = randomBook.Price ?? 0
                    });
                }
                newOrder.TotalAmount = newOrder.OrderDetails.Sum(d => d.Quantity * d.UnitPrice);
                ordersToSeed.Add(newOrder);
            }
            await dbContext.Orders.AddRangeAsync(ordersToSeed);
            await dbContext.SaveChangesAsync();
        }

        if (!await dbContext.Reviews.AnyAsync())
        {
            var customers = await dbContext.Customers.ToListAsync();
            var books = await dbContext.Books.ToListAsync();
            if (!customers.Any() || !books.Any())
            {
                return;
            }
            var randomForReview = new Random();
            var listReviews = new List<Review>();
            var contentReview = new List<string>()
            {
                "good, good, good",
                "good, good, goods",
                "goods, good, goods",
                "good, goods, good",
                "good, good, goods",
                "good, good, good1",
                "good, good, good2",
                "good, good, good3",

            };
            var numberOfReviews = 12;
            for (int i = 0; i < numberOfReviews; i++)
            {
                var randomCustomer = customers[randomForReview.Next(customers.Count)];
                var randomBook = books[randomForReview.Next(books.Count)];
                var newReview = new Review()
                {
                    Customer = randomCustomer,
                    Book = randomBook,
                    Rating = (sbyte)randomForReview.Next(1, 6),
                    Comment = contentReview[randomForReview.Next(contentReview.Count)],
                    ReviewDate = DateTime.UtcNow.AddDays(-randomForReview.Next(1, 365)),
                };
                listReviews.Add(newReview);
            }

            await dbContext.Reviews.AddRangeAsync(listReviews);
            await dbContext.SaveChangesAsync();
        }
    }
    
}