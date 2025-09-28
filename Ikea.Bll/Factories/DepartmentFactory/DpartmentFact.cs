using Ikea.Bll.Dtos.DepartmentDto;
using Ikea.Dal.Models.Department;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ikea.Bll.Factories.DepartmentFactory
{
    public static class DpartmentFact
    {
        public static DepartmentDto ToDepartmentDto(this Department d) {            
            return new DepartmentDto()
            {
                Id = d.Id,
                Name = d.Name,
                Description = d.Description,
                Code = d.Code
            };
        }
        public static DepartmentDetailsDto ToEntity(this Department d)
        {
            return new DepartmentDetailsDto(d);
        }
        public static Department ToDepartment(this CreatedDeparmentDto dto)
        {
            return new Department()
            {
                Name = dto.Name,
                Description = dto.Description,
                Code = dto.Code,
                CreatedBy = 1,
                CreatedOn = DateTime.Now,
                LastModifiedBy = 1,
                LastModifiedOn = DateTime.Now,
                IsDeleted = false
            };
        }
        public static Department FromUpdated(this UpdatedDepartmentDto dto)
        {
            return new Department()
            {
                Id = dto.Id,
                Name = dto.Name,
                Description = dto.Description,
                Code = dto.Code,
                CreatedBy = 1,
                LastModifiedBy = 1,
                LastModifiedOn = DateTime.Now,
                IsDeleted = false
            };
        }
    }
}
