using StudentProject.Application.Dtos;
using StudentProject.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentProject.Application.Interfaces
{
    public interface IStudentService
    {
            Task<IEnumerable<StudentDto>> GetAllAsync();
            Task<StudentDto?> GetByIdAsync(int id);
            Task AddAsync(StudentDto studentDto);
            Task UpdateAsync(StudentDto studentDto);
            Task DeleteAsync(int id);
        
    }
}
