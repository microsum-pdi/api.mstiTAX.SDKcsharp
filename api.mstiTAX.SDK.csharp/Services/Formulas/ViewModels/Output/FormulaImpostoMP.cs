using MessagePack;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace api.mstiTAX.SDK.csharp.Services.Formulas.ViewModels.Input
{
    [MessagePackObject]
    public class FormulaImpostoMP
    {

        [Key(0)]
        public string Id { get; set; }

        [Key(1)]
        public string Nome { get; set; }

        [Key(2)]
        public string Padrao { get; set; }

        [Key(3)]
        public string Descricao { get; set; }

        [Key(4)]
        public string Expressao { get; set; }
    }
}
