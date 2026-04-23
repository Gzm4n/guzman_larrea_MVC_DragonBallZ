using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace guzman_larrea_MVC_DragonBallZ.Models
{
    public class Guerrero
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Nombre { get; set; }
        public string Raza { get; set; }
        public int NivelPoder { get; set; }
        public string Transformacion { get; set; }




    }
}