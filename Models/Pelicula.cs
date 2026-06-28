using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace MVCconBD.Models
{
    public class Pelicula
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El título es obligatorio")]
        [DisplayName("Título")]
        public string? Titulo { get; set; }

        [DisplayName("Año")]
        [DataType(DataType.Date)]
        public DateTime Anio { get; set; }

        [Required(ErrorMessage = "El género es obligatorio")]
        [DisplayName("Género")]
        public string? Genero { get; set; }

        [DisplayName("Recaudación")]
        public decimal Recaudacion { get; set; }

        [DisplayName("Director")]
        public string? Director { get; set; }

        [DisplayName("Sinopsis")]
        public string? Sinopsis { get; set; }

        [DisplayName("Duración (minutos)")]
        public int? Duracion { get; set; }

        [DisplayName("Calificación")]
        [Range(0, 10, ErrorMessage = "La calificación debe estar entre 0 y 10")]
        public decimal? Calificacion { get; set; }
    }
}