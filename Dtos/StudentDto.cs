using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentProject.Application.Dtos
{
    public class StudentDto
    {
         
        public int Id { get; set; } // برای ویرایش و نمایش
        public string? Name { get; set; } 
        public int Age { get; set; }
        public string? Major { get; set; } 
    }
}

