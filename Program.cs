#region Question 1
using System;

class Book
{
    public string Title { get; set; }
    public int Pages { get; set; }
}

class Program
{
    static void Main(string[] args)
    {
        Book book = new Book
        {
            Title = "C# Basics",
            Pages = 250
        };

        object obj = book;

        Console.WriteLine(obj);
    }
}
#endregion


#region Question 2

Book book = new Book();

book.Title = "student";
book.Pages = 250;

Console.WriteLine(book.ToString());
Console.WriteLine(book.Equals(book));
Console.WriteLine(book.GetHashCode());
Console.WriteLine(book.GetType());

#endregion



#region Question 3


int pages = 464;

Console.WriteLine(pages);

#endregion


#region Question 4

try
{
    int result = 10 / 0;
    Console.WriteLine(result);
}
catch
{
    Console.WriteLine("Cannot divide by zero");
}
finally
{
    Console.WriteLine("Done");
}

#endregion



#region Question 5

int pages = 300;

double number = pages;

Console.WriteLine(number);

#endregion



#region Question 6

double price = 49.99;

int number = (int)price;

Console.WriteLine(number);

#endregion



#region Question 7

string pagesText = "464";

int pages = Convert.ToInt32(pagesText);

Console.WriteLine(pages);

#endregion



#region Question 8

string yearText = "2023";

int year = int.Parse(yearText);
Console.WriteLine(year);

string badText = "abc";

int number;

if (int.TryParse(badText, out number))
{
    Console.WriteLine(number);
}
else
{
    Console.WriteLine("Invalid number");
}

#endregion



#region Question 9

int pages = 464;

string pagesText = pages.ToString();

Console.WriteLine(pagesText);
Console.WriteLine(pagesText.GetType());

#endregion


#region Question 10

int copies = 100;

// Boxing
object obj = copies;

// Unboxing
int newCopies = (int)obj;

Console.WriteLine(obj);
Console.WriteLine(newCopies);

#endregion



#region Question 11

int? year = null;

Console.WriteLine(year.HasValue);

year = 2023;

Console.WriteLine(year.Value);

#endregion


#region Question 12

string? reviewer = null;

Console.WriteLine(reviewer == null);

#endregion


#region Question 13

Book? book = null;

Console.WriteLine(book?.Title);

#endregion



#region Question 14

Book? book = null;

string? title = book?.Title;


Console.WriteLine(title ?? "Untitled");


title ??= "Untitled";

Console.WriteLine(title);

#endregion


#region Question 15

string? name = "Ahmed";

string confirmedName = name!;

Console.WriteLine(confirmedName);

#endregion