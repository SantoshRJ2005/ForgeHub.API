using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ForgeHub.Domain.Model
{
    public class Manager
    {
        [Key]
        public int mid { get; set; }
        public string mname { get; set; }
        public List<Emp> emp { get; set; }
    }
}
