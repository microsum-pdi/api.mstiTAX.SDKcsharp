namespace api.mstiTAX.SDK.csharp.Resources
{
    public class TaxResources
    {
        //Validações do cliente da API
        public const string ClienteNaoPreenchido = "O cliente deve ser preenchido";
        public const string ClienteBdNaoConfigurado = "Acesso ao banco de dados do cliente deve ser configurado";

        public const string ClienteBdLoginNaoConfigurado = "Nesessário configurar o usuário (MongoDB:user) e senha (MongoDB:pass) do banco de dados no arquivo 'appsettings.json'";

        public const string ClienteTokenInexistente = "Não foi encontrado um cliente para o token especificado";

        public const string TokenAdmNecessario = "Operação permitida apenas para usuário administrativo";

        //Mensagens do cadastro de fórmulas        
        public const string ViolacaoFormulaPadrao = "Não é possível cadastrar ou editar fórmulas padrões";
        public const string FormulaNomeInvalido = "O nome da fórmula deve ser preenchido";
        public const string FormulaNomeDuplicado = "Já existe uma fórmula cadastrada com esse nome";
        public const string FormulaViolacaoDeNomeReservado = "A palavra reservada 'MSTI-' não deve ser utilizada no início do nome da fórmula";
        public const string FormulaDescricaoInvalida = "A descrição da fórmula deve ser preenchida";
        public const string FormulaExpressaoInvalida = "A expressão da fórmula deve ser preenchida";
        public const string FormulaExpressaoCaracterInvalido = "O caracter '=' não pode ser utilizado na expressão da fórmula";
        public const string FormulaInvalida = "Deve ser enviado um objeto no formato [FormulaImpostoVM]";
        public const string FormulaNaoEncontrada = @"Não foi possível encontrar uma fórmula através do id fornecido";
        public const string DescricaoDaFormulaNaoPreenchida = "A descrição da fórmula deve ser preenchida";
        public const string ExpressaoDaFormulaNaoPreenchida = "A expressao da fórmula deve ser preenchida";
        public const string FormulaCadastrarSucesso = "Fórmula cadastrada com sucesso";
        public const string FormulaExcluirSucesso = "Fórmula excluída com sucesso";
        public const string FormulaAtualizarSucesso = "Fórmula atualizada com sucesso";
        public const string FormulaExcluirFalha = "Não foi possível excluir a fórmula especificada";
        public const string CargaInicialFormulasPadroesSucesso = "Carga inicial de fórmulas, executada com sucesso!";
        public const string CargaInicialFormulasPadroesFalha = "Erro ao executar a carga inicial de fórmulas";
        public const string ExclusaoFormulasPadroesSucesso = "Exclusão das fórmulas padrões executada com sucesso!";
        public const string ExclusaoFormulasPadroesFalha = "Erro ao excluir as fórmulas padrões";
        public const string FormulaPadraoEditarFalha = "Não é possível editar uma fórmula padrão. Em vez disso, duplique-a.";
        public const string FormulaPadraoExcluirFalha = "Não é possível excluir uma fórmula padrão.";
        public const string FormulaViolacaoAtualizacaoResponsavel = "O responsável pela atualização da fórmula, deve ser preenchido com um valor diferente de 'MICROSUM TECNOLOGIA'";

        //Mensagens do cadastro de regras
        public const string RegraDescricaoDuplicada = "Já existe uma regra cadastrada com essa descrição";
        public const string RegraPadraoSimNaoInvalido = "Deve ser informado o valor 'Não' ou 'Sim'";
        public const string NCMPreenchidoIncorretamente = "NCM do item deve possuir até 8 caracteres numéricos";
        public const string ViolacaoRegraPadrao = "Não é possível cadastrar ou editar regras padrões";
        public const string RegraMuitoGenerica = "Para melhorar o desempenho, pelo menos um item do cenário fiscal, ou do item fiscal, deve ser preenchido";
        public const string AmbienteDoClienteNaoConfigurado = "Necessário configurar dados de acesso ao banco de dados do cliente";
        public const string IdInvalido = @"Deve ser informado um Id de 24 caracteres no padrão hexadecimal (^[a-fA-F0-9]+$)";
        public const string RegraViolacaoDeDescricaoReservadaMSTI = "A palavra reservada 'MSTI-' não deve ser utilizada no início da descrição da regra";
        public const string RegraViolacaoDeDescricaoCaractereSeparador = "O caractere especial '█' não deve ser utilizado na descrição da regra";
        public const string RegraFiscalNaoEncontrada = @"Não foi possível encontrar uma regra fiscal através do id fornecido";
        public const string DescricaoDaRegraNaoPreenchida = "A descrição da regra deve ser preenchida";
        public const string VigenciaInicioDaRegraNaoPreenchida = "A data de início da vigência da regra deve ser preenchida";
        public const string VigenciaFimDaRegraNaoPreenchida = "A data final da vigência da regra deve ser preenchida";
        public const string ManipuladoresDaRegraNaoPreenchidos = "Não foi informado nenhum manipulador para a regra. Obrigatório informar pelo menos 1 manipulador";
        public const string RegraCadastrarSucesso = "Regra cadastrada com sucesso";
        public const string RegraExcluirSucesso = "Regra excluída com sucesso";
        public const string RegraAtualizarSucesso = "Regra atualizada com sucesso";
        public const string RegraExcluirFalha = "Não foi possível excluir a regra especificada";
        public const string CargaInicialRegrasPadroesSucesso = "Carga inicial de regras tributárias, executada com sucesso!";
        public const string CargaInicialRegrasPadroesFalha = "Erro ao executar a carga inicial de regras tributárias";
        public const string ExclusaoRegrasPadroesSucesso = "Exclusão das regras padrões executada com sucesso!";
        public const string ExclusaoRegrasPadroesFalha = "Erro ao excluir as regras padrões";
        public const string RegraPadraoEditarFalha = "Não é possível editar uma regra padrão. Em vez disso, duplique-a.";
        public const string RegraSalvarFalha = "Erro ao salvar a regra fiscal";
        public const string RegraSalvarFalhaNoProcessamento = "Houve um erro ao tentar executar o processamento da regra fiscal";
        public const string RegraPadraoExcluirFalha = "Não é possível excluir uma regra padrão.";
        public const string RegraViolacaoAtualizacaoResponsavel = "O responsável pela atualização da regra, deve ser preenchido com um valor diferente de 'MICROSUM TECNOLOGIA'";
        public const string RegraNaoPodeEvitarASiMesma = "Uma regra não pode evitar a si mesma. Verifique a lista de exceções (EvitarRegras).";

        //Validações das aplicações de regras
        public const string SemRegrasDoTipoAliquota = "Não é possível calcular impostos, pois não foi encontrada nenhuma regra de manipulação de alíquotas, compatível com a operação comercial";
        public const string SemRegrasDoTipoBaseDeCalculo = "Não é possível calcular impostos, pois não foi encontrada nenhuma regra de manipulação de bases de cálculos, compatível com a operação comercial";

        //Validações da operação comercial
        public const string OperacaoComercialInvalida = "Deve ser enviado um objeto no formato [OperacaoComercialVM]";
        public const string OperacaoComercialIdentificadaDuplicacaoDeItem = "Numeração de itens em duplicidade";

        //Validações do cadastro de regras da NF-e
        public const string NFeRegraInvalida = "Deve ser enviado um objeto no formato [RegraFiscalNFeVM]";

        //Validações do cadastro de regras da NFC-e
        public const string NFCeRegraInvalida = "Deve ser enviado um objeto no formato [RegraFiscalNFCeVM]";

        //Validações dos manipuladores fiscais
        public const string ManipuladorCampoNaoPreenchido = "O nome do campo a ser alterado deve ser informado";
        public const string ManipuladorValorNaoPreenchido = "O valor a ser atribuido ao campo deve ser informado";
        public const string ManipuladorValorCaracterInvalido = "O caracter '=' não pode ser utilizado nos manipuladores da regra";

        //Validações do cenario fiscal
        public const string CenarioFiscalNaoInformaco = "O cenário fiscal deve ser preenchido";
        public const string CenarioFiscalFinalidadeIncorreta = "A finalidade da emissão deve ser um dos seguintes valores: 1, 2, 3 ou 4";
        public const string CenarioFiscalDestinacaoIncorreta = "A destinacao das mercadorias deve ser um dos seguintes valores: 1 ou 2";
        public const string CenarioFiscalLocalDestinacaoIncorreta = "O local de destinação das mercadorias deve ser um dos seguintes valores: 1, 2, ou 3";
        public const string CenarioFiscalOperacaoIncorreta = "A operação deve ser um dos seguintes valores: 0 ou 1";
        public const string CenarioFiscalOperacaoInternacional = "Deve ser informado se trata-se de uma operação internacional: 'Sim' ou 'Não'";

        //Validações do cadastro de regras da NFS-e
        public const string NFSeRegraInvalida = "Deve ser enviado um objeto no formato [RegraFiscalNFSeVM]";

        //Validações da NFSe
        public const string NFSeCenarioFiscalNaoInformaco = "O cenário fiscal deve ser preenchido";
        public const string NFSeCodigoCidadeIncorreto = "O código da cidade deve ser preenchido com 7 caracteres numéricos [Tabela IBGE]";
        public const string NFSeCodigoPaisIncorreto = "O código do país deve ser preenchido com 4 caracteres numéricos [Tabela BACEN]";
        public const string NFSePessoaTipoIncorreto = "O tipo da pessoa, deve ser preenchido com um dos valores: 'Física' ou 'Jurídica'";
        public const string NFSePrestadorNaoInformado = "Dados do prestador do serviço devem ser informados";
        public const string NFSeTomadorNaoInformado = "Dados do tomador do serviço devem ser informados";

        //Validações do emitente da operação comercial
        public const string RemetenteUFPreenchidoIncorretamente = "UF do emitente preenchida incorretamente";
        public const string RemetenteContribuintePreenchidoIncorretamente = "Deve ser informado se o emitente é contribuinte do ICMS ou não";
        public const string RemetenteRegimeTributarioPreenchidoIncorretamente = "Regime tributário do emitente preenchido incorretamente. Valores possíveis: 1, 2 ou 3";
        public const string RemetenteIndicadorDaIeIncorreto = "Indicador da ID do emitente preenchido incorretamente. Valores possíveis: 1, 2 ou 9";
        public const string RemetenteIndicadorCumulatividade = "O emitente não pode ser optante pelos dois regimes de apuração ao mesmo tempo ('Lucro Real ou Presumido Cumulativo' e 'Lucro Real Não Cumulativo').";
        public const string RemetenteLucroRealCumulativoIncorreto = "Deve ser informado se o emitente é do lucro real cumulativo: 'Sim' ou 'Não'";
        public const string RemetenteLucroRealNaoCumulativoIncorreto = "Deve ser informado se o emitente é do lucro real não cumulativo: 'Sim' ou 'Não'";
        public const string RemetenteIndustrialOuEquiparadoIncorreto = "Deve ser informado se o emitente é industrial o equiparado: 'Sim' ou 'Não'";

        //Validações do destinatário da operação comercial
        public const string DestinatarioUFPreenchidoIncorretamente = "UF do destinatário preenchida incorretamente";
        public const string DestinatarioContribuintePreenchidoIncorretamente = "Deve ser informado se o destinatário é contribuinte do ICMS ou não";
        public const string DestinatarioRegimeTributarioPreenchidoIncorretamente = "Regime tributário do destinatário preenchido incorretamente. Valores possíveis: 1, 2 ou 3";
        public const string DestinatarioIndicadorDaIeIncorreto = "Indicador da ID do destinatário preenchido incorretamente. Valores possíveis: 1, 2 ou 9";

        //Validações do item comercial da operação comercial
        public const string ItemNaoInformado = "Deve ser enviado pelo menos 1 item para calcular impostos";
        public const string ItemComercialNumeroItemPreenchidoIncorretamente = "Número do item comercial preenchido incorretamente";
        public const string ItemComercialCodigoPreenchidoIncorretamente = "Código do item comercial preenchido incorretamente";
        public const string ItemComercialOrigemPreenchidoIncorretamente = "Origem do item comercial preenchido incorretamente";
        public const string ItemComercialNCMPreenchidoIncorretamente = "NCM do item comercial deve possuir 8 caracteres numéricos";
        public const string ItemComercialQuantidadePreenchidaIncorretamente = "Quantidade do item comercial preenchida incorretamente";
        public const string ItemComercialValorUnitarioPreenchidoIncorretamente = "Valor unitário do item comercial preenchido incorretamente";
        public const string ItemComercialSeguroPreenchidoIncorretamente = "Seguro do item comercial preenchido incorretamente";
        public const string ItemComercialFretePreenchidoIncorretamente = "Frete do item comercial preenchido incorretamente";
        public const string ItemComercialDespesasPreenchidoIncorretamente = "Despesas do item comercial preenchido incorretamente";
        public const string ItemComercialDespesasAduaneirasPreenchidoIncorretamente = "Despesas aduaneiras do item comercial preenchido incorretamente";
        public const string ItemComercialDescontoPreenchidoIncorretamente = "Desconto do item comercial preenchido incorretamente";

        //IBPT
        public const string IBPTAtualizarItensSucesso = "Registros IBPT atualizados com sucesso";
        public const string IBPTAtualizarItensCSVInvalido = "Arquivo CSV inválido: Cabeçalho incorreto";
        public const string IBPTAtualizarItensCSVNull = "Arquivo CSV inválido: Arquivo nulo";
        public const string IBPTAtualizarItensCSVErro = "Erro ao atualizar registros IBPT";
    }
}
