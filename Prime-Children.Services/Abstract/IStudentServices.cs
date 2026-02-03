using Prime_Children_Data.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Services.Abstract
{
    public interface IStudentServices
    {
        public Task<Student> GetStudentById(int id);
        public Task<Student> CreateStudent(Student student);
        public Task<Student> DeleteStudent(int id);
        public Task<Student> UpdateStudent(Student student);

        public Task<Student> AddStudentToRoom(int roomId, int studentId);

        public Task<IQueryable<Student>> GetStudentsByParentId(string parentId);

        public Task<IQueryable<Student>> GetStudentsNotAssignedToRoomInMyBranch(int branchId);

        public Task<IQueryable<Student>> GetStudentsByBranchId(int branchId);

        public Task<IQueryable<Student>> GetStudentsByRoomId(int roomId);

    }
}
