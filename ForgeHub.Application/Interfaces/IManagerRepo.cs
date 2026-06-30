using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ForgeHub.Application.DTO;

namespace ForgeHub.Application.Interfaces
{
    public interface IManagerRepo
    {
       public void AddManager(ManagerDTO dto);
        List<ManagerDTO> FetchManager();
        public void UpdateManager(ManagerDTO dto);
    }
}
