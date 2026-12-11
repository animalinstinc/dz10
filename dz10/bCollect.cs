using System;

delegate int BookComparer(Book a, Book b);

class BookCollection
{
    private Book[] books;

    public BookCollection(Book[] books)
    {
        this.books = books;
    }

    public void Sort(BookComparer compare)
    {
        for (int i = 0; i < books.Length - 1; i++)
        {
            for (int j = 0; j < books.Length - 1 - i; j++)
            {
                if (compare(books[j], books[j + 1]) > 0)
                {
                    Book temp = books[j];
                    books[j] = books[j + 1];
                    books[j + 1] = temp;
                }
            }
        }
    }

    public void Print()
    {
        for (int i = 0; i < books.Length; i++)
        {
            Console.WriteLine(books[i]);
        }
        Console.WriteLine();
    }
}