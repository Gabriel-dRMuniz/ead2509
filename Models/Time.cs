using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization; 

namespace ApiFut.Models
{
    public class Time
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Nome { get; set; } = string.Empty;

        [Required]
        public int LigaId { get; set; }

        [JsonIgnore] 
        public Liga? Liga { get; set; }
    }
}
