using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Wikimedia.Models;
using DAL;

namespace Wikimedia.Controllers
{
    public class MediasController : Controller
    {
        public enum SortMode
        {
            Title,
            Date
        }

        private void InitSessionVariables()
        {
            if (Session["Search"] == null) Session["Search"] = false;
            if (Session["SearchString"] == null) Session["SearchString"] = "";
            if (Session["SortMode"] == null) Session["SortMode"] = SortMode.Title;
        }

        public ActionResult ToggleSearch()
        {
            Session["Search"] = !(bool)Session["Search"];
            return RedirectToAction("Index");
        }

        public ActionResult SetSortMode(int mode)
        {
            Session["SortMode"] = (SortMode)mode;
            return RedirectToAction("Index");
        }

        public ActionResult SetSearchString(string value)
        {
            Session["SearchString"] = value;
            return RedirectToAction("Index");
        }

        public ActionResult About()
        {
            return View();
        }

        public ActionResult Index()
        {
            InitSessionVariables();
            return View();
        }

        public ActionResult GetMedias(bool forceRefresh = false)
        {
            IEnumerable<Media> result = null;
            if (forceRefresh || DB.Media.HasChanged)
            {
                bool search = (bool)Session["Search"];
                string searchString = (string)Session["SearchString"];
                SortMode sortMode = (SortMode)Session["SortMode"];

                if (search)
                    result = DB.Media.ToList().Where(c => c.Title.ToLower().Contains(searchString));
                else
                    result = DB.Media.ToList();

                if (sortMode == SortMode.Date)
                    result = result.OrderByDescending(c => c.PublishDate);
                else
                    result = result.OrderBy(c => c.Title);

                return PartialView("MediaListItems", result);
            }
            return null;
        }

        public ActionResult GetMediasCategoriesList()
        {
            return PartialView("MediaCategoryList",
                DB.Media.ToList()
                    .GroupBy(m => m.Category)
                    .Select(g => g.First()));
        }

        public ActionResult Delete()
        {
            int id = Session["CurrentContactId"] != null ? (int)Session["CurrentContactId"] : 0;
            if (id != 0)
                DB.Media.Delete(id);

            return RedirectToAction("Index");
        }

        public ActionResult Details(int id)
        {
            Session["CurrentContactId"] = id;
            var media = DB.Media.Get(id);
            if (media == null) return RedirectToAction("Index");
            return View(media);
        }

        public ActionResult Create()
        {
            return View(new Media());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Media media)
        {
            DB.Media.Add(media);
            return RedirectToAction("Index");
        }

        public ActionResult Edit()
        {
            int id = Session["CurrentContactId"] != null ? (int)Session["CurrentContactId"] : 0;
            if (id != 0)
            {
                Media media = DB.Media.Get(id);
                if (media != null)
                    return View(media);
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken()]
        public ActionResult Edit(Media media)
        {
            int id = Session["CurrentContactId"] != null ? (int)Session["CurrentContactId"] : 0;

            Media stored = DB.Media.Get(id);
            if (stored != null)
            {
                media.Id = id; // patch the Id
                DB.Media.Update(media);
            }
            return RedirectToAction("Details/" + id);
        }
    }
}