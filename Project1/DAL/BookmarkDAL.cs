using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using Project1.Models;

namespace Project1.DAL
{
    public class BookmarkDAL
    {
        private string connectionString;

        public BookmarkDAL()
        {
            connectionString = ConfigurationManager.ConnectionStrings["BookDBConnection"].ConnectionString;
        }

        // Add bookmark
        public bool AddBookmark(int userId, int bookId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                // Check if already bookmarked
                if (IsBookmarked(userId, bookId))
                {
                    return false;
                }

                string query = @"INSERT INTO Bookmarks (UserId, BookId, CreatedDate) 
                               VALUES (@UserId, @BookId, @CreatedDate)";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@UserId", userId);
                cmd.Parameters.AddWithValue("@BookId", bookId);
                cmd.Parameters.AddWithValue("@CreatedDate", DateTime.Now);

                try
                {
                    conn.Open();
                    int result = cmd.ExecuteNonQuery();
                    return result > 0;
                }
                catch (Exception)
                {
                    return false;
                }
            }
        }

        // Remove bookmark
        public bool RemoveBookmark(int userId, int bookId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM Bookmarks WHERE UserId = @UserId AND BookId = @BookId";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@UserId", userId);
                cmd.Parameters.AddWithValue("@BookId", bookId);

                try
                {
                    conn.Open();
                    int result = cmd.ExecuteNonQuery();
                    return result > 0;
                }
                catch (Exception)
                {
                    return false;
                }
            }
        }

        // Check if book is bookmarked by user
        public bool IsBookmarked(int userId, int bookId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT COUNT(*) FROM Bookmarks WHERE UserId = @UserId AND BookId = @BookId";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@UserId", userId);
                cmd.Parameters.AddWithValue("@BookId", bookId);

                try
                {
                    conn.Open();
                    int count = (int)cmd.ExecuteScalar();
                    return count > 0;
                }
                catch (Exception)
                {
                    return false;
                }
            }
        }

        // Get all bookmarked books for a user
        public List<Book> GetUserBookmarks(int userId)
        {
            List<Book> books = new List<Book>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"SELECT b.* FROM Books b
                               INNER JOIN Bookmarks bm ON b.BookId = bm.BookId
                               WHERE bm.UserId = @UserId
                               ORDER BY bm.CreatedDate DESC";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@UserId", userId);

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
                catch (Exception)
                {
                    // Return empty list on error
                }
            }

            return books;
        }

        // Get bookmark count for a book
        public int GetBookmarkCount(int bookId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT COUNT(*) FROM Bookmarks WHERE BookId = @BookId";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@BookId", bookId);

                try
                {
                    conn.Open();
                    return (int)cmd.ExecuteScalar();
                }
                catch (Exception)
                {
                    return 0;
                }
            }
        }
    }
}