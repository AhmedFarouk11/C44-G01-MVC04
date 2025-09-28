using Humanizer;
using Ikea.Bll.Dtos.DepartmentDto;
using Ikea.Bll.Services;
using Ikea.Pl.ViewModels.DepartmrntVms;
using Microsoft.AspNetCore.Mvc;

namespace Ikea.Pl.Controllers
{
    public class DepartmentController : Controller
    {
        private readonly IdepartmentServices departmentservices;
        private readonly ILogger<DepartmentController> logger;
        private readonly IWebHostEnvironment webHost;

        public DepartmentController(IdepartmentServices department, ILogger<DepartmentController> logger, IWebHostEnvironment webHost)
        {
            this.departmentservices = department;
            this.logger = logger;
            this.webHost = webHost;
        }
        public IActionResult Index()
        {
            var departments = departmentservices.GetAll();
            return View(departments);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(CreatedDeparmentDto dto)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    int res = departmentservices.AddDepartment(dto);
                    if (res > 0)
                    {
                        return RedirectToAction("Index");
                    }
                    else
                    {
                        ModelState.AddModelError("", "Something Went Wrong");
                        return View(dto);
                    }
                }
                catch (Exception ex)
                {
                    if (webHost.IsDevelopment())
                    {
                        logger.LogError(ex.Message);
                        return View(dto);
                    }
                    else
                    {
                        throw;
                    }


                }

            }
            else
            {
                return View(dto);
            }

        }
        [HttpGet]
        public IActionResult Details([FromRoute] int? id)
        {
            if (id == null)
                return BadRequest();
            var department = departmentservices.GetById(id.Value);
            if (department == null)
                return NotFound();
            return View(department);
        }
        public IActionResult Edit([FromRoute] int? id)
        {

            {
                if (id == null)
                    return BadRequest();
                var department = departmentservices.GetById(id.Value);
                if (department == null)
                    return NotFound();

                var ViewDepartment = new DepartmrntViewModel()
                {
                    ID = department.Id,
                    Name = department.Name,
                    Description = department.Description,
                    Code = department.Code

                };
                return View(ViewDepartment);
            }


        }
        [HttpPost]
        public IActionResult Edit([FromRoute] int? id, DepartmrntViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);
            var Department = new UpdatedDepartmentDto()
            {
                Id = id.Value,
                Name = model.Name,
                Description = model.Description,
                Code = model.Code
            };
            try
            {
                int res = departmentservices.UpdateDepartment(Department);
                if (res > 0)
                {
                    return RedirectToAction("Index");
                }
                else
                {
                    ModelState.AddModelError("", "Something Went Wrong");
                    return View(model);
                }
            }
            catch (Exception ex)
            {
                if (webHost.IsDevelopment())
                {
                    logger.LogError(ex.Message);
                    return View(model);
                }
                else
                {
                    throw;
                }


            }

        }

        [HttpGet]
        public IActionResult Delete(int? id)
        {
            if (id == null)
                return BadRequest();
            var department = departmentservices.GetById(id.Value);
            if (department == null)
                return NotFound();
            return View(department);

        }
        [HttpPost]
        public IActionResult Delete([FromRoute] int? id, DepartmentDto model)
        {
            if (id == null)
                return BadRequest();
            try
            {
                int res = departmentservices.DeleteDepartment(id.Value);
                if (res > 0)
                {
                    return RedirectToAction("Index");
                }
                else
                {
                    ModelState.AddModelError("", "Something Went Wrong");
                    return View(model);
                }
            }
            catch (Exception ex)
            {
                if (webHost.IsDevelopment())
                {
                    logger.LogError(ex.Message);
                    return View(model);
                }
                else
                {
                    throw;
                }
            }
        }
    }
} 

