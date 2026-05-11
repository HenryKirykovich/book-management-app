using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace BookManagment_Aplication
{
    // Model class representing a single book document stored in MongoDB
    public class Book
    {
        [BsonId] // attribute to specify that this property is the primary key in MongoDB
        public ObjectId Id { get; set; }

        [BsonElement("title")] // attribute to specify the field name in MongoDB
        public string Title { get; set; }

        [BsonElement("author")] // attribute to specify the field name in MongoDB
        public string Author { get; set; }

        [BsonElement("genre")] // attribute to specify the field name in MongoDB
        public string Genre { get; set; }

        // "Pages" stores the page count (or publication year) as a string for flexibility
        [BsonElement("pages")] // attribute to specify the field name in MongoDB
        public string Pages { get; set; }
    }
}
