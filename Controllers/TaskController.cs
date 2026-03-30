using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TaskManagementApp.Data;
using TaskManagementApp.Models;

namespace TaskManagementApp.Controllers
{
    public class TaskController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();
        public ActionResult Index(string searchString)
        {
            var tasks = from t in db.Tasks select t;

            if (!String.IsNullOrEmpty(searchString))
            {
                tasks = tasks.Where(t => t.Title.Contains(searchString));
            }

            return View(tasks.ToList());
        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Create(Task task)
        {
            task.CreatedOn = DateTime.Now;
            task.UpdatedOn = DateTime.Now;

            db.Tasks.Add(task);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        public ActionResult Edit(int id)
        {
            var task = db.Tasks.Find(id);
            return View(task);
        }

        [HttpPost]
        public ActionResult Edit(Task task)
        {
            var existingTask = db.Tasks.Find(task.Id);
            if (existingTask == null)
                return HttpNotFound();

            existingTask.Title = task.Title;
            existingTask.Description = task.Description;
            existingTask.Status = task.Status;
            existingTask.Remarks = task.Remarks;
            existingTask.DueDate = task.DueDate; 
            existingTask.UpdatedOn = DateTime.Now;

            db.SaveChanges();
            return RedirectToAction("Index");
        }

        public ActionResult Delete(int id)
        {
            var task = db.Tasks.Find(id);
            return View(task);
        }

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(int id)
        {
            var task = db.Tasks.Find(id);
            db.Tasks.Remove(task);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        public ActionResult Details(int id)
        {
            var task = db.Tasks.Find(id);
            return View(task);
        }
    }
}