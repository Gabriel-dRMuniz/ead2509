using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ApiFut.DTOS
{
public class TimeReadDto
{
    public int Id { get; set; }
    public string Nome { get; set; }
    public int LigaId { get; set; }
    public string LigaNome { get; set; }
}

}