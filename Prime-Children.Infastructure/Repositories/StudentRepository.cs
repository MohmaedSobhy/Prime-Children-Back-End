using Microsoft.EntityFrameworkCore;
using Prime_Children.Infastructure.Abstract;
using Prime_Children.Infastructure.Repositories;
using Prime_Children_Data.Entity;
using Prime_Children_Infastructure.Data_Base;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Infastructure.repository
{
    public class StudentRepository : GenericRepositoryAsync<Student>, IStudentRepository
    {
        
        public StudentRepository(PrimeChildrenDB context) : base(context)
        {
           
        }

        public IQueryable<Student> GetStudentsByBranchId(int branchId)
        {
            return _context.Students
                .AsNoTracking()
                .Where(s => s.BranchNurseryId == branchId);
        }

        public IQueryable<Student> GetStudentsByParentId(string parentId)
        {
            return _context.Students
                .AsNoTracking()
                .Where(s => s.ParentId == parentId);
        }

        public IQueryable<Student> GetStudentsByRoomId(int roomId)
        {
            return _context.Students
                .AsNoTracking()
                .Where(s => s.RoomId == roomId);
        }

        public IQueryable<Student> GetStudentsInMainNursery(int Id)
        {
            throw new NotImplementedException();
        }

        public IQueryable<Student> GetStudentsNotAssignedToRoomInMyBranch(int branchId)
        {
            return _context.Students
              .AsNoTracking()
              .Where(s => s.BranchNurseryId == branchId && s.RoomId == null);
        }
    }
}
