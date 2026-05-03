using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryCatalog
{
  public class Book
        {
            
            private string isbn;
            private string title;
            private string author;
            private int yearPublished;
            public string ISBN
            {
                get { return isbn; }
                set { isbn = value; }
            }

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

            public int YearPublished
            {
                get { return yearPublished; }
                set { yearPublished = value; }
            }

            public Book()
            {
              
            }

            
            public Book(string isbn, string title, string author)
            {
                this.isbn = isbn;
                this.title = title;
                this.author = author;
            }

           
            public Book(string isbn, string title, string author, int yearPublished)
            {
                this.isbn = isbn;
                this.title = title;
                this.author = author;
                this.yearPublished = yearPublished;
            }

           
            public string GetDetails()
            {
                return "ISBN: " + ISBN + "\n" +
                       "Title: " + Title + "\n" +
                       "Author: " + Author + "\n" +
                       "Year: " + YearPublished;
            }

            
            public string BorrowCopy()
            {
                return Title + " has been borrowed.";
            }

            // Method for returning
            public string ReturnCopy()
            {
                return Title + " has been returned.";
            }
        }
    }

