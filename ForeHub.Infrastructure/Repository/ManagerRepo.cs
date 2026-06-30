using ForgeHub.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ForgeHub.Application.DTO;
using ForgeHub.Infrastructure.Data;
using AutoMapper;
using ForgeHub.Domain.Model;
namespace ForgeHub.Infrastructure.Repository
{
    public class ManagerRepo : IManagerRepo
    {
       public readonly ApplicationDbContext db;
        private readonly IMapper Mapper;

        public ManagerRepo(ApplicationDbContext db,IMapper mapper)
        {
            this.db = db;
            this.Mapper = mapper;
        }

        public void AddManager(ManagerDTO dto)
        {
            var m = Mapper.Map<Manager>(dto);

            db.managers.Add(m);
            db.SaveChanges();
        }
        public List<ManagerDTO> FetchManager()
        {
            
            var data = db.managers.ToList();
            return Mapper.Map<List<ManagerDTO>>(data);
        }

        public void UpdateManager(ManagerDTO dto)
        {
            var data = Mapper.Map<Manager>(dto);
            db.managers.Update(data);
            db.SaveChanges();
        }
    }
}
