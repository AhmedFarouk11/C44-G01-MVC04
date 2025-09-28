using Ikea.Dal.Models.Department;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ikea.Bll.Dtos.DepartmentDto
{
    public class DepartmentDetailsDto
    {
        public DepartmentDetailsDto(Department department)
        {
            {
                Id = department.Id;
                Name = department.Name;
                Description = department.Description;
                Code = department.Code;
                CreatedOn = DateOnly.FromDateTime(department.CreatedOn);
                CreatedBy = department.CreatedBy;
                LastModifiedOn = DateOnly.FromDateTime(department.LastModifiedOn);
                LastModifiedBy = department.LastModifiedBy;
            }
        }
        public string Name { get; set; }
        public string Code { get; set; }
        public string? Description { get; set; }
        public int Id { get; set; }
        public int CreatedBy { get; set; }
        public DateOnly CreatedOn { get; set; }
        public int LastModifiedBy { get; set; }
        public DateOnly LastModifiedOn { get; set; } 
        
    }
    }


