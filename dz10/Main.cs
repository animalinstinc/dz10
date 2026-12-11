using System;

class Program
{
    static int CompareByTitle(Book a, Book b)
    {
        return string.Compare(a.GetTitle(), b.GetTitle());
    }

    static int CompareByAuthor(Book a, Book b)
    {
        return string.Compare(a.GetAuthor(), b.GetAuthor());
    }

    static int CompareByPublisher(Book a, Book b)
    {
        return string.Compare(a.GetPublisher(), b.GetPublisher());
    }

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Book[] arr = new Book[11];
        arr[0] = new Book("Тихий Дон", "Шолохов", "Художественная литература");
        arr[1] = new Book("Отцы и дети", "Тургенев", "Азбука");
        arr[2] = new Book("Герой нашего времени", "Лермонтов", "Эксмо");
        arr[3] = new Book("Анна Каренина", "Толстой", "АСТ");
        arr[4] = new Book("Мёртвые души", "Гоголь", "Просвещение");
        arr[5] = new Book("Обломов", "Гончаров", "Азбука");
        arr[6] = new Book("Бесы", "Достоевский", "Эксмо");
        arr[7] = new Book("Белая гвардия", "Булгаков", "АСТ");
        arr[8] = new Book("Капитанская дочка", "Пушкин", "Просвещение");
        arr[9] = new Book("Ревизор", "Гоголь", "Художественная литература");
        arr[10] = new Book("Идиот", "Достоевский", "Азбука");

        BookCollection collection = new BookCollection(arr);

        Console.WriteLine("Исходный порядок:");
        collection.Print();

        BookComparer byTitle = new BookComparer(CompareByTitle);
        collection.Sort(byTitle);
        Console.WriteLine("По названию:");
        collection.Print();

        BookComparer byAuthor = new BookComparer(CompareByAuthor);
        collection.Sort(byAuthor);
        Console.WriteLine("По автору:");
        collection.Print();

        BookComparer byPublisher = new BookComparer(CompareByPublisher);
        collection.Sort(byPublisher);
        Console.WriteLine("По издательству:");
        collection.Print();
    }
}