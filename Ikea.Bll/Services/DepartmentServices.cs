using Ikea.Bll.Dtos.DepartmentDto;
using Ikea.Bll.Factories.DepartmentFactory;
using Ikea.Dal.Models.Department;
using Ikea.Dal.Reposatories.DepartmentRepo;
using Microsoft.EntityFrameworkCore.Storage.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ikea.Bll.Services
{
    public class DepartmentServices :IdepartmentServices
    {
        private readonly IDepartmentReposatory _repostory;
        public DepartmentServices(IDepartmentReposatory repostory)
        {
            _repostory = repostory;
        }
        public IEnumerable<DepartmentDto> GetAll()
        {
             var Departments = _repostory.GetAll();
            
            List<DepartmentDto> MapDepartments = new List<DepartmentDto>();
            foreach (var dept in Departments) 
            {
                var MapDepart = dept.ToDepartmentDto();
                MapDepartments.Add(MapDepart);
            }
            return MapDepartments;
        }
        public DepartmentDetailsDto GetById(int id)
        {
            var department = _repostory.GetById(id);
            if (department is null)
                return null;
            else
            {
                var DepartmentToReturn = department.ToEntity();
                
               
                return DepartmentToReturn;
            }
        }
        public int AddDepartment(CreatedDeparmentDto dto) 
        {
            var dept = dto.ToDepartment();
           return _repostory.Add(dept);

        }
        public int UpdateDepartment(UpdatedDepartmentDto dto) 
        {
            var dept = dto.FromUpdated();
            return _repostory.Update(dept);
        }
        public int DeleteDepartment(int id)
        {
            return _repostory.Delete(id);
        }

    }
}
