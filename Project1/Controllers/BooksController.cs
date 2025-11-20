using System;
using System.Web.Mvc;
using Project1.DAL;
using Project1.Models;

namespace Project1.Controllers
{
    public class BooksController : Controller
    {
        private BookDAL bookDAL = new BookDAL();

        // GET: Books
        public ActionResult Index(string searchTerm)
        {
            try
            {
                var books = string.IsNullOrEmpty(searchTerm)
                    ? bookDAL.GetAllBooks()
                    : bookDAL.SearchBooks(searchTerm);

                ViewBag.SearchTerm = searchTerm;
                return View(books);
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View();
            }
        }

        // GET: Books/Details/5
        public ActionResult Details(int id)
        {
            try
            {
                var book = bookDAL.GetBookById(id);
                if (book == null)
                {
                    return HttpNotFound();
                }
                return View(book);
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View();
            }
        }

        // GET: Books/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Books/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Book book)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    int newBookId = bookDAL.AddBook(book);
                    TempData["SuccessMessage"] = "Book added successfully!";
                    return RedirectToAction("Details", new { id = newBookId });
                }
                return View(book);
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View(book);
            }
        }

        // GET: Books/Edit/5
        public ActionResult Edit(int id)
        {
            try
            {
                var book = bookDAL.GetBookById(id);
                if (book == null)
                {
                    return HttpNotFound();
                }
                return View(book);
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View();
            }
        }

        // POST: Books/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Book book)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    bool success = bookDAL.UpdateBook(book);
                    if (success)
                    {
                        TempData["SuccessMessage"] = "Book updated successfully!";
                        return RedirectToAction("Details", new { id = book.BookId });
                    }
                    else
                    {
                        ViewBag.Error = "Failed to update book.";
                    }
                }
                return View(book);
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View(book);
            }
        }

        // GET: Books/Delete/5
        public ActionResult Delete(int id)
        {
            try
            {
                var book = bookDAL.GetBookById(id);
                if (book == null)
                {
                    return HttpNotFound();
                }
                return View(book);
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View();
            }
        }

        // POST: Books/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            try
            {
                bool success = bookDAL.DeleteBook(id);
                if (success)
                {
                    TempData["SuccessMessage"] = "Book deleted successfully!";
                    return RedirectToAction("Index");
                }
                else
                {
                    ViewBag.Error = "Failed to delete book.";
                    return View();
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View();
            }
        }

        // GET: Books/Category/Programming
        public ActionResult Category(string category)
        {
            try
            {
                var books = bookDAL.GetBooksByCategory(category);
                ViewBag.Category = category;
                return View("Index", books);
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View("Index");
            }
        }
    }
}