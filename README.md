# Book Management Application

A Windows Forms desktop application for managing a book collection using **MongoDB** as the database backend. Built with C# / .NET Framework 4.7.2.

---

## Features

- **Read** — load all books from MongoDB and display them in a list
- **Select** — click a record in the list to populate the form fields
- **Edit** — unlock fields to modify the selected record
- **Save** — insert a new book or update the selected one; list refreshes automatically
- **Delete** — remove the selected book with a confirmation prompt

---

## Tech Stack

| Layer | Technology |
|---|---|
| UI | Windows Forms (.NET 4.7.2) |
| Database | MongoDB |
| Driver | MongoDB.Driver 3.8.0 |
| Config | System.Configuration / App.config |

---

## Project Structure

```
BookManagment Aplication/
├── App.config          # Connection string and database settings
├── Book.cs             # MongoDB document model
├── BookService.cs      # Data access layer (CRUD operations)
├── Form1.cs            # Main form logic
├── Form1.Designer.cs   # UI layout (auto-generated)
└── Program.cs          # Application entry point
```

---

## Configuration

All connection settings are in `App.config`:

```xml
<connectionStrings>
  <add name="MongoDB" connectionString="mongodb://127.0.0.1:27017"/>
</connectionStrings>
<appSettings>
  <add key="DatabaseName"   value="bookstore"/>
  <add key="CollectionName" value="books"/>
</appSettings>
```

---

## Database Document Schema

```json
{
  "_id":    "ObjectId",
  "title":  "string",
  "author": "string",
  "genre":  "string",
  "pages":  "string"
}
```

---

## Seed Data (optional)

Paste this into the **MongoDB Shell** (Compass → Open MongoDB Shell) to insert sample records:

```js
db.getSiblingDB("bookstore").books.insertMany([
  { title: "The Hobbit",           author: "J.R.R. Tolkien",     genre: "Fantasy",   pages: "310" },
  { title: "1984",                 author: "George Orwell",      genre: "Dystopia",  pages: "328" },
  { title: "Dune",                 author: "Frank Herbert",      genre: "Sci-Fi",    pages: "412" },
  { title: "The Name of the Wind", author: "Patrick Rothfuss",   genre: "Fantasy",   pages: "662" },
  { title: "Sherlock Holmes",      author: "Arthur Conan Doyle", genre: "Detective", pages: "307" }
])
```

---

## How to Run

1. Make sure MongoDB is running on `127.0.0.1:27017`
2. Open the solution in Visual Studio
3. Build and run (`F5`)
