using System;
using System.Collections.Generic;
using System.Configuration;
using MongoDB.Driver;

namespace BookManagment_Aplication
{
    // Service layer responsible for all CRUD operations against the MongoDB collection
    internal class BookService
    {
        // Holds a reference to the MongoDB "books" collection
        private readonly IMongoCollection<Book> _books;

        // Constructor reads connection settings from App.config and initialises the collection
        public BookService()
        {
            var connStr    = ConfigurationManager.ConnectionStrings["MongoDB"]?.ConnectionString
                             ?? throw new InvalidOperationException("Connection string 'MongoDB' not found in App.config.");
            var dbName     = ConfigurationManager.AppSettings["DatabaseName"];
            var collName   = ConfigurationManager.AppSettings["CollectionName"];

            var client     = new MongoClient(connStr);
            var database   = client.GetDatabase(dbName);
            _books         = database.GetCollection<Book>(collName);
        }

        // Returns all book documents from the collection
        public List<Book> GetAll()
        {
            return _books.Find(_ => true).ToList();
        }

        // Inserts a new book document into the collection
        public void Insert(Book book)
        {
            _books.InsertOne(book);
        }

        // Replaces an existing book document matched by its Id
        public void Update(Book book)
        {
            var filter = Builders<Book>.Filter.Eq(b => b.Id, book.Id);
            _books.ReplaceOne(filter, book);
        }

        // Deletes the first book document whose title matches the given string
        public void Delete(string title)
        {
            var filter = Builders<Book>.Filter.Eq(b => b.Title, title);
            _books.DeleteOne(filter);
        }
    }
}
