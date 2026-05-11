using System;
using System.Collections.Generic;
using System.Configuration;
using MongoDB.Driver;

namespace BookManagment_Aplication
{
    internal class BookService
    {
        private readonly IMongoCollection<Book> _books;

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

        public List<Book> GetAll()
        {
            return _books.Find(_ => true).ToList();
        }

        public void Insert(Book book)
        {
            _books.InsertOne(book);
        }

        public void Update(Book book)
        {
            var filter = Builders<Book>.Filter.Eq(b => b.Id, book.Id);
            _books.ReplaceOne(filter, book);
        }

        public void Delete(string title)
        {
            var filter = Builders<Book>.Filter.Eq(b => b.Title, title);
            _books.DeleteOne(filter);
        }
    }
}
