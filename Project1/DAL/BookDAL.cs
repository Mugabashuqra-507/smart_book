using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using Project1.Models;

namespace Project1.DAL
{
    public class BookDAL
    {
        private string connectionString;

        public BookDAL()
        {
            connectionString = ConfigurationManager.ConnectionStrings["BookDBConnection"].ConnectionString;
        }

        // Get all books
        public List<Book> GetAllBooks()
        {
            List<Book> books = new List<Book>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Books ORDER BY CreatedDate DESC";
                SqlCommand cmd = new SqlCommand(query, conn);

                try
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        books.Add(new Book
                        {
                            BookId = Convert.ToInt32(reader["BookId"]),
                            Title = reader["Title"].ToString(),
                            Author = reader["Author"].ToString(),
                            Description = reader["Description"].ToString(),
                            Content = reader["Content"].ToString(),
                            CoverImageUrl = reader["CoverImageUrl"].ToString(),
                            Category = reader["Category"].ToString(),
                            CreatedDate = Convert.ToDateTime(reader["CreatedDate"]),
                            UpdatedDate = reader["UpdatedDate"] == DBNull.Value ? null : (DateTime?)reader["UpdatedDate"]
                        });
                    }
                    reader.Close();
                }
                catch (Exception ex)
                {
                    throw new Exception("Error retrieving books: " + ex.Message);
                }
            }

            return books;
        }

        // Get book by ID
        public Book GetBookById(int bookId)
        {
            Book book = null;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Books WHERE BookId = @BookId";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@BookId", bookId);

                try
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        book = new Book
                        {
                            BookId = Convert.ToInt32(reader["BookId"]),
                            Title = reader["Title"].ToString(),
                            Author = reader["Author"].ToString(),
                            Description = reader["Description"].ToString(),
                            Content = reader["Content"].ToString(),
                            CoverImageUrl = reader["CoverImageUrl"].ToString(),
                            Category = reader["Category"].ToString(),
                            CreatedDate = Convert.ToDateTime(reader["CreatedDate"]),
                            UpdatedDate = reader["UpdatedDate"] == DBNull.Value ? null : (DateTime?)reader["UpdatedDate"]
                        };
                    }
                    reader.Close();
                }
                catch (Exception ex)
                {
                    throw new Exception("Error retrieving book: " + ex.Message);
                }
            }

            return book;
        }

        // Add new book
        public int AddBook(Book book)
        {
            int newBookId = 0;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"INSERT INTO Books (Title, Author, Description, Content, CoverImageUrl, Category, CreatedDate) 
                               VALUES (@Title, @Author, @Description, @Content, @CoverImageUrl, @Category, @CreatedDate);
                               SELECT CAST(SCOPE_IDENTITY() as int)";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Title", book.Title);
                cmd.Parameters.AddWithValue("@Author", book.Author);
                cmd.Parameters.AddWithValue("@Description", book.Description ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Content", book.Content ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@CoverImageUrl", book.CoverImageUrl ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Category", book.Category ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@CreatedDate", DateTime.Now);

                try
                {
                    conn.Open();
                    newBookId = (int)cmd.ExecuteScalar();
                }
                catch (Exception ex)
                {
                    throw new Exception("Error adding book: " + ex.Message);
                }
            }

            return newBookId;
        }

        // Update book
        public bool UpdateBook(Book book)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"UPDATE Books 
                               SET Title = @Title, 
                                   Author = @Author, 
                                   Description = @Description, 
                                   Content = @Content, 
                                   CoverImageUrl = @CoverImageUrl, 
                                   Category = @Category,
                                   UpdatedDate = @UpdatedDate
                               WHERE BookId = @BookId";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@BookId", book.BookId);
                cmd.Parameters.AddWithValue("@Title", book.Title);
                cmd.Parameters.AddWithValue("@Author", book.Author);
                cmd.Parameters.AddWithValue("@Description", book.Description ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Content", book.Content ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@CoverImageUrl", book.CoverImageUrl ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Category", book.Category ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@UpdatedDate", DateTime.Now);

                try
                {
                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
                catch (Exception ex)
                {
                    throw new Exception("Error updating book: " + ex.Message);
                }
            }
        }

        // Delete book
        public bool DeleteBook(int bookId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM Books WHERE BookId = @BookId";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@BookId", bookId);

                try
                {
                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
                catch (Exception ex)
                {
                    throw new Exception("Error deleting book: " + ex.Message);
                }
            }
        }

        // Search books
        public List<Book> SearchBooks(string searchTerm)
        {
            List<Book> books = new List<Book>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"SELECT * FROM Books 
                               WHERE Title LIKE @SearchTerm 
                               OR Author LIKE @SearchTerm 
                               OR Description LIKE @SearchTerm
                               ORDER BY CreatedDate DESC";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@SearchTerm", "%" + searchTerm + "%");

                try
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        books.Add(new Book
                        {
                            BookId = Convert.ToInt32(reader["BookId"]),
                            Title = reader["Title"].ToString(),
                            Author = reader["Author"].ToString(),
                            Description = reader["Description"].ToString(),
                            Content = reader["Content"].ToString(),
                            CoverImageUrl = reader["CoverImageUrl"].ToString(),
                            Category = reader["Category"].ToString(),
                            CreatedDate = Convert.ToDateTime(reader["CreatedDate"]),
                            UpdatedDate = reader["UpdatedDate"] == DBNull.Value ? null : (DateTime?)reader["UpdatedDate"]
                        });
                    }
                    reader.Close();
                }
                catch (Exception ex)
                {
                    throw new Exception("Error searching books: " + ex.Message);
                }
            }

            return books;
        }

        // Get books by category
        public List<Book> GetBooksByCategory(string category)
        {
            List<Book> books = new List<Book>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Books WHERE Category = @Category ORDER BY CreatedDate DESC";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Category", category);

                try
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        books.Add(new Book
                        {
                            BookId = Convert.ToInt32(reader["BookId"]),
                            Title = reader["Title"].ToString(),
                            Author = reader["Author"].ToString(),
                            Description = reader["Description"].ToString(),
                            Content = reader["Content"].ToString(),
                            CoverImageUrl = reader["CoverImageUrl"].ToString(),
                            Category = reader["Category"].ToString(),
                            CreatedDate = Convert.ToDateTime(reader["CreatedDate"]),
                            UpdatedDate = reader["UpdatedDate"] == DBNull.Value ? null : (DateTime?)reader["UpdatedDate"]
                        });
                    }
                    reader.Close();
                }
                catch (Exception ex)
                {
                    throw new Exception("Error retrieving books by category: " + ex.Message);
                }
            }

            return books;
        }
    }
}