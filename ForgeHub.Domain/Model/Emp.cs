using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ForgeHub.Domain.Model
{
    public class Emp
    {
        [Key]
        public int eid { get; set; }
        public string ename { get; set; }

        public double esalary { get; set; }

        [ForeignKey("manager")]
        public int mid { get; set; }

        public Manager manager { get; set; }
    }


    // im from test 2


    // I m from Test1 
}
