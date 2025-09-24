using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace ApiFut.DTOS
{
public class TimeCreateDto
{
    [Required]
    public string Nome { get; set; }

    [Required]
    public int LigaId { get; set; }
}

}