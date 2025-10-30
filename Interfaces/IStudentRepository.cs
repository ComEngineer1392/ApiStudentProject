using StudentProject.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentProject.Application.Interfaces
{
    public interface IStudentRepository
    {
            Task<IEnumerable<Student>> GetAllAsync();
            Task<Student?> GetByIdAsync(int id);
            Task AddAsync(Student student);
            Task UpdateAsync(Student student);
            Task DeleteAsync(int id);
        

    }
}
