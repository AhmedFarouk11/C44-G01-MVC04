using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ikea.Dal.Reposatories.DepartmentRepo
{
    public interface IDepartmentReposatory
    {
        public IEnumerable<Department> GetAll(bool withtracking = false);

        public Department GetById(int id);
        public int Add(Department department);
        public int Update(Department department);
        public int Delete(int id);
    }
}
