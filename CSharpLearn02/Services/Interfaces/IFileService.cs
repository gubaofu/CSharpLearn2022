using CSharpLearn02.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpLearn02.Services.Interfaces
{
    public interface IFileService
    {
        Classroom LoadClassroom(string filePath);

        void SaveClassroom(Classroom classroom, string filePath);
    }
}