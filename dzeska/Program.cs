namespace dzeska
{
    class Program
    {
        public class Book : IDisposable
        {
            private string title;
            private string author;
            private int publicationYear;
            private int pageCount;

            private bool disposed = false;

            public string Title
            {
                get { return title; }
                set { title = value; }
            }

            public string Author
            {
                get { return author; }
                set { author = value; }
            }

            public int PublicationYear
            {
                get { return publicationYear; }
                set { publicationYear = value; }
            }

            public int PageCount
            {
                get { return pageCount; }
                set { pageCount = value; }
            }

            public Book(string title, string author, int publicationYear, int pageCount)
            {
                this.title = title;
                this.author = author;
                this.publicationYear = publicationYear;
                this.pageCount = pageCount;
                Console.WriteLine($"Створено книгу: {title}");
            }

            public void DisplayInfo()
            {
                Console.WriteLine($"Назва: {Title}");
                Console.WriteLine($"Автор: {Author}");
                Console.WriteLine($"Рік видання: {PublicationYear}");
                Console.WriteLine($"Кількість сторінок: {PageCount}");
                Console.WriteLine(new string('-', 30));
            }

            ~Book()
            {
                Console.WriteLine($"Фіналізатор викликано для книги: {title}");
                Dispose(false);
            }

            public void Dispose()
            {
                Console.WriteLine($"Dispose викликано для книги: {title}");
                Dispose(true);
                GC.SuppressFinalize(this);
            }

            protected virtual void Dispose(bool disposing)
            {
                if (!disposed)
                {
                    if (disposing)
                    {
                        Console.WriteLine($"Звільнення керованих ресурсів для книги: {title}");
                    }

                    Console.WriteLine($"Звільнення некерованих ресурсів для книги: {title}");

                    disposed = true;
                }
            }
        }

        public class Library : IDisposable
        {
            private List<Book> books;
            private bool disposed = false;

            public Library()
            {
                books = new List<Book>();
                Console.WriteLine("Створено бібліотеку");
            }

            public void AddBook(Book book)
            {
                if (book != null)
                {
                    books.Add(book);
                    Console.WriteLine($"Книгу '{book.Title}' додано до бібліотеки");
                }
            }

            public void AddBook(string title, string author, int year, int pages)
            {
                Book newBook = new Book(title, author, year, pages);
                books.Add(newBook);
            }

            public void DisplayAllBooks()
            {
                Console.WriteLine("\n=== Всі книги в бібліотеці ===");
                if (books.Count == 0)
                {
                    Console.WriteLine("Бібліотека порожня");
                }
                else
                {
                    foreach (var book in books)
                    {
                        book.DisplayInfo();
                    }
                }
                Console.WriteLine($"Загальна кількість книг: {books.Count}");
                Console.WriteLine(new string('=', 40));
            }

            public void Dispose()
            {
                Console.WriteLine("Dispose викликано для бібліотеки");
                Dispose(true);
                GC.SuppressFinalize(this);
            }

            protected virtual void Dispose(bool disposing)
            {
                if (!disposed)
                {
                    if (disposing)
                    {
                        Console.WriteLine("Очищення списку книг...");
                        foreach (var book in books)
                        {
                            book?.Dispose();
                        }

                        books.Clear();
                        books = null;
                    }
                    Console.WriteLine("Ресурси бібліотеки звільнено");

                    disposed = true;
                }
            }
            ~Library()
            {
                Console.WriteLine("Фіналізатор викликано для бібліотеки");
                Dispose(false);
            }
        }


        static void Main(string[] args)
        {
            Console.WriteLine("=== ТЕСТУВАННЯ КЛАСУ BOOK ===\n");

            TestBookRegular();

            Console.WriteLine("\nНатисніть Enter для продовження...");
            Console.ReadLine();

            TestBookWithUsing();

            Console.WriteLine("\nНатисніть Enter для продовження...");
            Console.ReadLine();

            TestLibrary();

            Console.WriteLine("\nНатисніть Enter для завершення...");
            Console.ReadLine();
        }

        static void TestBookRegular()
        {
            Console.WriteLine("--- Тест 1: Звичайне створення книги ---");

            // Створюємо книгу
            Book book1 = new Book("Майстер і Маргарита", "Михайло Булгаков", 1967, 480);
            book1.DisplayInfo();

            // Викликаємо Dispose вручну
            book1.Dispose();

            Console.WriteLine("--- Тест завершено ---\n");
        }

        static void TestBookWithUsing()
        {
            Console.WriteLine("--- Тест 2: Використання блоку using ---");

            // Використовуємо using для автоматичного виклику Dispose
            using (Book book2 = new Book("1984", "Джордж Орвелл", 1949, 328))
            {
                book2.DisplayInfo();
                Console.WriteLine("Всередині блоку using");
            } // Тут автоматично викличеться Dispose

            Console.WriteLine("Після блоку using");
            Console.WriteLine("--- Тест завершено ---\n");
        }

        static void TestLibrary()
        {
            Console.WriteLine("--- Тест 3: Тестування бібліотеки ---\n");

            // Створюємо бібліотеку
            Library library = new Library();

            // Додаємо книги
            library.AddBook(new Book("Тіні забутих предків", "Михайло Коцюбинський", 1911, 200));
            library.AddBook(new Book("Лісова пісня", "Леся Українка", 1911, 150));
            library.AddBook(new Book("Кобзар", "Тарас Шевченко", 1840, 300));

            // Виводимо всі книги
            library.DisplayAllBooks();

            // Викликаємо Dispose для бібліотеки
            library.Dispose();

            Console.WriteLine("\n--- Тест 4: Бібліотека з using ---\n");

            // Використовуємо using для бібліотеки
            using (Library library2 = new Library())
            {
                library2.AddBook("Захар Беркут", "Іван Франко", 1883, 250);
                library2.AddBook("Хіба ревуть воли, як ясла повні?", "Панас Мирний", 1880, 400);

                library2.DisplayAllBooks();

                Console.WriteLine("Всередині блоку using для бібліотеки");
            } // Тут автоматично викличеться Dispose для library2

            Console.WriteLine("Після блоку using для бібліотеки");

            // Примусовий виклик збирача сміття для демонстрації фіналізаторів
            Console.WriteLine("\n--- Примусовий виклик GC ---");
            GC.Collect();
            GC.WaitForPendingFinalizers();
            Console.WriteLine("--- GC завершив роботу ---");
        }
    }