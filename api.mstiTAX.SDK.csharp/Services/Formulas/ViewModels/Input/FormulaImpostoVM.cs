using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace api.mstiTAX.SDK.csharp.Services.Formulas.ViewModels.Input
{
    public class FormulaImpostoVM
    {

        [JsonProperty(Order = 1)]
        public string Id { get; set; }

        [JsonProperty(Order = 2)]
        public string Nome { get; set; }

        public string Padrao { get; set; }

        [JsonProperty(Order = 4)]
        public string Descricao { get; set; }

        [JsonProperty(Order = 5)]
        public string Expressao { get; set; }

    }
}
