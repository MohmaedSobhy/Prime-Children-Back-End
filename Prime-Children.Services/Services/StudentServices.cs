using Prime_Children.Infastructure.Abstract;
using Prime_Children.Services.Abstract;
using Prime_Children_Data.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Services.Services
{
    public class StudentServices : IStudentServices
    {
        private readonly IStudentRepository studentRepository;
        private readonly IParentRepository parentRepository;
        private readonly IBranchNurseryRepository branchNursery;
        private readonly IMainNurseryRepository mainNurseryRepository;
        private readonly IRoomRepository roomRepository;
        public StudentServices(IStudentRepository studentRepository,
            IParentRepository parentRepository,
            IBranchNurseryRepository branchNursery,
            IMainNurseryRepository mainNurseryRepository,
            IRoomRepository roomRepository)
        {
            this.studentRepository = studentRepository;
            this.parentRepository = parentRepository;
            this.branchNursery = branchNursery;
            this.mainNurseryRepository = mainNurseryRepository;
            this.roomRepository = roomRepository;
        }

        public async Task<Student> AddStudentToRoom(int roomId, int studentId)
        {

            var room = await roomRepository.GetByIdAsync(roomId);
            if (room == null)
                throw new InvalidOperationException($"Room does not exist.");

            
            var student = await studentRepository.GetByIdAsync(studentId);


            if (student == null)
                throw new InvalidOperationException($"Student  Id does not exist.");

            if (student.BranchNurseryId != room.BranchNurseryId)
            {
                throw new InvalidOperationException($"Room does not exist For This Nursery");

            }

            student.RoomId = room.Id;
            student.Room = room;

            await studentRepository.UpdateAsync(student);
           
            return student;
        }

        public async Task<Student> CreateStudent(Student student)
        {
            if (student == null)
                throw new ArgumentNullException(nameof(student));

            // Validate Parent
            var parent = await parentRepository.GetByIdAsync(student.ParentId);
            if (parent == null)
                throw new Exception("Invalid Parent Id. Parent does not exist.");

            // Validate Branch
            var branch = await branchNursery.GetByIdAsync(student.BranchNurseryId);
            if (branch == null)
                throw new Exception("Invalid Branch Nursery Id. Branch does not exist.");
            if(branch.Id != parent.BranchNurseryId)
            {
                throw new InvalidOperationException("Invalid Branch Nursery Id");
            }
           var result=  await studentRepository.AddAsync(student);
            if (result == null)
                throw new InvalidOperationException("Failed to create the student.");

            return student;
        }

        public async Task<Student> DeleteStudent(int id)
        {
            if (id <= 0)
                throw new Exception("Invalid Student Id.");

            var student = await studentRepository.GetByIdAsync(id);
            if (student == null)
                throw new Exception("Student not found.");
            await studentRepository.DeleteAsync(student);

            return student;  
        }

        public async Task<Student> GetStudentById(int id)
        {
            if (id <= 0)
                throw new Exception("Invalid Student Id.");

            var student = await studentRepository.GetByIdAsync(id);

            if (student == null)
                throw new Exception("Student not found.");

            return student;
        }

        public async Task<IQueryable<Student>> GetStudentsByBranchId(int branchId)
        {
            var branch = await branchNursery.GetByIdAsync(branchId);
            if (branch == null)
                throw new Exception("Invalid Branch Nursery Id. Branch does not exist.");

            return studentRepository.GetStudentsByBranchId(branchId);
        }

        public async Task<IQueryable<Student>> GetStudentsByParentId(string parentId)
        {
            var parent = await parentRepository.GetByIdAsync(parentId);
            if (parent == null)
                throw new Exception("Invalid Parent Id. Parent does not exist.");


            return studentRepository.GetStudentsByParentId(parentId);
        }

        public Task<IQueryable<Student>> GetStudentsByRoomId(int roomId)
        {
            throw new NotImplementedException();
        }

        public async Task<IQueryable<Student>> GetStudentsNotAssignedToRoomInMyBranch(int branchId)
        {
            var branch = await branchNursery.GetByIdAsync(branchId);
            if (branch == null)
                throw new Exception("Invalid Branch Nursery Id. Branch does not exist.");
            return studentRepository.GetStudentsNotAssignedToRoomInMyBranch(branchId);
        }

        public Task<Student> UpdateStudent(Student student)
        {
            throw new NotImplementedException();
        }
    }
}
