using Prime_Children.Infastructure.Repositories;
using Prime_Children_Data.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Infastructure.Abstract
{
    public interface IStudentRepository : IGenericRepositoryAsync<Student>
    {
        public IQueryable<Student> GetStudentsByParentId(string parentId);

        public IQueryable<Student> GetStudentsNotAssignedToRoomInMyBranch(int branchId);

        public IQueryable<Student> GetStudentsByBranchId(int branchId);

        public IQueryable<Student> GetStudentsInMainNursery(int Id);

        public IQueryable<Student> GetStudentsByRoomId(int roomId);

    }
}
