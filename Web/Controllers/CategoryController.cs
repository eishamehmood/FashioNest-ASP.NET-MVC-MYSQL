using Application.UseCases;
using Domain.Entity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Web.Controllers
{
    [Authorize(Policy = "AdminPolicy")]
    public class CategoryController : Controller
    {
        private readonly EntityService<Category> repo_category;
        private readonly ILogger<HomeController> _logger;


        //Dependency Injection in controller(Use cases Application)
        public CategoryController(EntityService<Category> re, ILogger<HomeController> logger)
        {
            repo_category=re;
            _logger = logger;
        }


        [HttpGet]
        public ActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Category_AddData(string Id, string Type)
        {
            Category category = new Category();
            category.Id = Id;
            category.Type = Type;

            //CategoryRepository repository = new CategoryRepository();
            //IRepository<Category> repository = new DapperRepository<Category>();
            repo_category.Add(category);

            return View();
        }

        //public IActionResult ViewCategories()
        //{
        //    CategoryRepository repository = new CategoryRepository();
        //    return View(repository.GetCategories());
        //}

        [HttpGet]
        public ActionResult Delete_Category()
        {
            //CategoryRepository repository = new CategoryRepository();
            //IRepository<Category> repository = new DapperRepository<Category>();
            return View(repo_category.Get_All().ToList());
        }

        [HttpPost]
        public ActionResult Delete_successfull(string Id)
        {
            //CategoryRepository repository = new CategoryRepository();
            //IRepository<Category> repository = new DapperRepository<Category>();
            repo_category.Delete(Id);

            return View("Delete_successfull");
        }

        [HttpGet]
        public ActionResult Category_Update()
        {
            //CategoryRepository repository = new CategoryRepository();
            //IRepository<Category> repository = new DapperRepository<Category>();
            return View(repo_category.Get_All().ToList());

        }

        [HttpPost]
        public ActionResult Upadte_successfull(string Id, string Type)
        {
            Category category = new Category();
            category.Id = Id;
            category.Type = Type;

            //CategoryRepository repository = new CategoryRepository();
            //IRepository<Category> repository = new DapperRepository<Category>();
            repo_category.Update(category);

            return View("Upadte_successfull");
        }

    }
}
