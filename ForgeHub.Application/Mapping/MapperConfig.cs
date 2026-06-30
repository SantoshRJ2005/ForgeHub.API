using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using ForgeHub.Application.DTO;
using ForgeHub.Domain.Model;

namespace ForgeHub.Application.Mapping
{
    public class MapperConfig : Profile
    {
        public MapperConfig()
        {
            CreateMap<Manager, ManagerDTO>().ReverseMap();
        }
    }
}
