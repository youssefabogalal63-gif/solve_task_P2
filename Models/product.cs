using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace solve_task_P2.Models
{
    internal class product
    {
        public int ProductId { get; set; }

        [MaxLength(50)]        
        public string Name { get; set; }

        public double Quantity { get; set; }   
        public decimal Price { get; set; }

        [MaxLength(250)]
        public string Description { get; set; }

        public List<sale> Sales { get; set; }



    }
}
