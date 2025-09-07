using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CpModel
{
    public class RM99919_FornecedorModel
    {
        
            [Key] public int idFornecedor { get; set; }
            public required string nrCEP { get; set; }
            public required string dsEndereco { get; set; }
            public required string Estado { get; set; }
            public required string Cidade { get; set; }
        
    }
}
