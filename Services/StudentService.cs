using StudentProject.Application.Dtos;
using StudentProject.Application.Interfaces;
using StudentProject.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentProject.Application.Services
{

    public class StudentService : IStudentService
    {
            private readonly IStudentRepository _repository;

            public StudentService(IStudentRepository repository)
            {
                _repository = repository;
            }

            public async Task<IEnumerable<StudentDto>> GetAllAsync()
            {
                var students = await _repository.GetAllAsync();
                return students.Select(s => new StudentDto
                {
                    Id = s.Id,
                    Name = s.Name,
                    Age = s.Age,
                    Major = s.Major
                });
            }

            public async Task<StudentDto?> GetByIdAsync(int id)
            {
                var student = await _repository.GetByIdAsync(id);
                if (student == null) return null;

                return new StudentDto
                {
                    Id = student.Id,
                    Name = student.Name,
                    Age = student.Age,
                    Major = student.Major
                };
            }

            public async Task AddAsync(StudentDto studentDto)
            {
                var student = new Student
                {
                    Name = studentDto.Name,
                    Age = studentDto.Age,
                    Major = studentDto.Major
                };
                await _repository.AddAsync(student);
                studentDto.Id = student.Id; // برای بازگشت id جدید
            }

            public async Task UpdateAsync(StudentDto studentDto)
            {
                var student = new Student
                {
                    Id = studentDto.Id,
                    Name = studentDto.Name,
                    Age = studentDto.Age,
                    Major = studentDto.Major
                };
                await _repository.UpdateAsync(student);
            }

            public async Task DeleteAsync(int id)
            {
                await _repository.DeleteAsync(id);
            }
        }
    }


