using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace guzman_larrea_MVC_DragonBallZ.Models
{
    public class Tecnica
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string NombreTecnica { get; set; }
        public string Tipo { get; set; }
        public int NivelDano { get; set; }
        public int GuerreroId { get; set; }

        [ForeignKey("GuerreroId")]
        public virtual Guerrero Guerrero { get; set; }

    }
}