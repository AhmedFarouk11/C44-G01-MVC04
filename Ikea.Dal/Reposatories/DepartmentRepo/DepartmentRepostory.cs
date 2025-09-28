using Ikea.Dal.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ikea.Dal.Reposatories.DepartmentRepo
{
    public class DepartmentRepostory: IDepartmentReposatory
    {
        private readonly ApplicationDbContext _Context;
        public DepartmentRepostory(ApplicationDbContext context)
        {
            _Context = context;
        }
        public IEnumerable<Department> GetAll(bool withtracking = false)
        {
            if (withtracking)
            {
                return _Context.Departments.ToList();
            }
            else
            {
                return _Context.Departments.AsNoTracking().ToList();
            }
        }

        public Department GetById(int id)
        {
                   var Department = _Context.Departments.Find(id);
                        if (Department == null)
                        {
                            throw new Exception("Department not found");
                        }
                        else
                        {
                            return Department;

            }
        }
        public int Add(Department department)
        {
                          _Context.Departments.Add(department);
                    return  _Context.SaveChanges();

        }
        public int Update(Department department)
        {
          _Context.Departments.Update(department);
                    return  _Context.SaveChanges();
        }

        public int Delete(int id)
        {
            var department = _Context.Departments.Find(id);
                        if (department == null)
                        {
                            throw new Exception("Department not found");
                        }
                        else
                        {
                            
                            _Context.Departments.Remove(department);
                            return  _Context.SaveChanges();
            }
        }

       

       
    }
}
