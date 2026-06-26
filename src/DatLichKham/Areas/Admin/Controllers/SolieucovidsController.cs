using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using DatLichKham.Models;

namespace DatLichKham.Areas.Admin.Controllers
{
    public class SolieusController : Controller
    {
        private modelWeb db = new modelWeb();

        // GET: Admin/Solieus
        public ActionResult Index()
        {
            return View(db.Solieus.ToList());
        }

        // GET: Admin/Solieus/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Solieu Solieu = db.Solieus.Find(id);
            if (Solieu == null)
            {
                return HttpNotFound();
            }
            return View(Solieu);
        }

        // GET: Admin/Solieus/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Admin/Solieus/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "IDThongkecovid,Quocgia,Socanhiem,Dangdieutri,Khoi,Tuvong,Ghichu")] Solieu Solieu)
        {
            if (ModelState.IsValid)
            {
                db.Solieus.Add(Solieu);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(Solieu);
        }

        // GET: Admin/Solieus/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Solieu Solieu = db.Solieus.Find(id);
            if (Solieu == null)
            {
                return HttpNotFound();
            }
            return View(Solieu);
        }

        // POST: Admin/Solieus/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "IDThongkecovid,Quocgia,Socanhiem,Dangdieutri,Khoi,Tuvong,Ghichu")] Solieu Solieu)
        {
            if (ModelState.IsValid)
            {
                db.Entry(Solieu).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(Solieu);
        }

        // GET: Admin/Solieus/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Solieu Solieu = db.Solieus.Find(id);
            if (Solieu == null)
            {
                return HttpNotFound();
            }
            return View(Solieu);
        }

        // POST: Admin/Solieus/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Solieu Solieu = db.Solieus.Find(id);
            db.Solieus.Remove(Solieu);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
