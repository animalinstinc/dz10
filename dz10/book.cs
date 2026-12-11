using System;

class Book
{
    private string title;
    private string author;
    private string publisher;

    public Book(string title, string author, string publisher)
    {
        this.title = title;
        this.author = author;
        this.publisher = publisher;
    }

    public string GetTitle()
    {
        return title;
    }

    public string GetAuthor()
    {
        return author;
    }

    public string GetPublisher()
    {
        return publisher;
    }

    public override string ToString()
    {
        return title + " | " + author + " | " + publisher;
    }
}