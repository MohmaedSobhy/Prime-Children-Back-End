using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Prime_Children.Data.Entity;
using Prime_Children.Infastructure.Abstract;
using Prime_Children.Services.Abstract;
using Prime_Children_Data.Entity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;

namespace Prime_Children.Services.Services
{
    public class MainNurseryServices : IMainNurseryServices
    {
        private readonly IMainNurseryRepository repository;
        private readonly UserManager<Person> _userManager;
        private readonly string ImagePath;
        private readonly IWebHostEnvironment hostEnvironment;
 
        private readonly IHttpContextAccessor httpContext;


        public MainNurseryServices(IMainNurseryRepository repository,
            UserManager<Person> userManager,
            IWebHostEnvironment hostEnvironment,
            IHttpContextAccessor httpContext)
        {
            this.repository = repository;
            _userManager = userManager;
            this.hostEnvironment = hostEnvironment;
            this.httpContext = httpContext;
            this.ImagePath = $"{hostEnvironment.WebRootPath}/images";

        }
        public  async Task<MainNursery> CreateNursery(MainNursery nursery)
        {
            Person? headManager =  _userManager.Users.FirstOrDefault(u => u.Id == nursery.HeadManagerId);
            if (headManager == null)
            {
                throw new Exception("Head Manager Of Nursery Not Found");
            }
            var isUser = await _userManager.IsInRoleAsync(headManager, UserRoles.HeadManager);
            if (isUser == false) {
                throw new Exception("This not Valid Id For Head Mananger");
            }
            var createdNursery = await repository.AddAsync(nursery);
            return createdNursery;
        }

        public  async Task<MainNursery> DeleteNursery(int Id)
        {
            var nursery = await repository.GetByIdAsync(Id);

            if (nursery == null)
            {
                throw new Exception("Nursery not found.");
            }

             await repository.DeleteAsync(nursery);

             return nursery; 
        }

        public async Task<MainNursery> GetNurseryByHeadManagerId(string Id)
        {
           MainNursery? main=  await repository.GetMainNurseryByHeadManagerIdAsync(Id);
            if(main == null)
            {
                throw new Exception("NO Nursery Assign To Head Manager");
            }
            return main;
        }

        public async Task<MainNursery> GetNurseryById(int Id)
        {
            var mainNursery = await repository.GetByIdAsync(Id);

            if (mainNursery == null)
            {
                throw new Exception($"Nursery with ID {Id} was not found.");
            }
            return mainNursery;
        }
    }
}
