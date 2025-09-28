using Ikea.Bll.Dtos.DepartmentDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ikea.Bll.Services
{
    public interface IdepartmentServices
    {
        public IEnumerable<DepartmentDto> GetAll();
        public DepartmentDetailsDto GetById(int id);
        public int AddDepartment(CreatedDeparmentDto dto);
        public int UpdateDepartment(UpdatedDepartmentDto dto);
        public int DeleteDepartment(int id);

    }
}
