## SDK C# para integração com a ami.TAX

SDK em C# para integração com a API ami.TAX.

**Funcionalidades disponíveis:**

- Cadastro de fórmulas de impostos

- Cadastro de regras fiscais da NF-e

- Cadastro de regras fiscais da NFC-e

- Cálculo de impostos da NF-e

- Cálculo de impostos da NFC-e

**Impostos Calculados pela API**

`ICMS` - Imposto sobre Circulação de Mercadorias e Serviços

`ICMS ST` - Substituição Tributária do ICMS

`ICMS DIFAL` - Diferencial de Alíquotas do ICMS

`ISS` - Imposto Sobre Serviços

`IPI` - Imposto sobre Produtos Industrializados

`II` - Imposto de Importação

`PIS` - Programa de Integração Social

`COFINS` - Contribuição para o Financiamento da Seguridade Social

**Dependências**
- Dotnet 6.0

----

###Tabela de Conteúdo
[TOC]

----

###1. Configuração do Ambiente

Antes de executar qualquer operação com a API ami.TAX, é necessário executar a configuração do ambiente. Caso contrário, ao tentar consumir qualquer um dos serviços, será lançada a Exception:

>Necessário executar a configuração do ambiente (ConfigAmbienteSDKServices.ConfigurarAmbiente(new ConfigAmbienteSDK())), antes de comunicar com a API ami.TAX.

Para configurar o ambiente de execução do SDK, basta usar o seguinte serviço:

````csharp
ConfigAmbienteSDKServices.ConfiguraAmbiente(new ConfigAmbienteSDK()
{
	Token: "Informe o token da empresa",
	URL: "Informe a url da ami.TAX"
});
````

----

###2. Operações com Fórmulas

Operações para manipular as Fórmulas de Cálculo de Impostos usadas .

####2.1. Inclusão de uma nova Fórmula
````csharp
// Configuração do ambiente
_ = ConfigAmbienteSDKServices.ConfiguraAmbiente(token,url);

// Nova fórmula
FormulaImpostoVM novaFormula = new()
{
     Nome = "Cálculo Fórmula Teste",
     Padrao = "Não",
     Descricao = "Nova fórmula de teste",
     Expressao = "Arredonda((Item.Quantidade *  Item.ValorUnitario - Item.Desconto) , 2)"
};

var result = await FormulasImpostosServices.Incluir(novaFormula);

if(result.HttpStatusCode == EHttpStatusCode.OK)
{
	Console.WriteLine("Fórmula cadastrada com sucesso");
}
````
####2.2 Atualização de uma fórmula
````csharp
// Configuração do ambiente
_ = ConfigAmbienteSDKServices.ConfiguraAmbiente(token,url);

//  Fórmula a ser atualizada
FormulaImpostoVM formula = new()
{
     Id = "Id da fórmula",
     Nome = "Cálculo Fórmula Teste",
     Padrao = "Não",
     Descricao = "Nova fórmula de teste",
     Expressao = "Arredonda((Item.Quantidade *  Item.ValorUnitario - Item.Desconto) , 2)"
};

//Atualização da fórmula
var result = await FormulasImpostosServices.Atualizar(formula);

if(result.HttpStatusCode == EHttpStatusCode.OK)
{
	Console.WriteLine("Fórmula atualizada com sucesso");
}
````
####2.3 Duplicação de uma fórmula
````csharp
// Configuração do ambiente
_ = ConfigAmbienteSDKServices.ConfiguraAmbiente(token,url);

//Duplica uma fórmula passando seu Id
var result = await FormulasImpostosServices.Duplicar(id);

if(result.HttpStatusCode == EHttpStatusCode.OK)
{
	Console.WriteLine("Fórmula duplicada com sucesso");
}
````

####2.4 Obter todas as fórmulas cadastradas

Nesse caso, a consulta das fórmulas usa os parâmetros `limit`, `skip` e `filter` para restringir o resultado. O parâmetro `limit` está relacionado à quantidade de fórmulas que se deseja ver por página. O parâmetro `skip` faz referência ao número da página que se deseja ver na consulta (a primeira página tem indice zero). E por fim, o parâmetro `filter` diz respeito ao filtro que o usuário deseja usar para buscar um grupo menor de resultados. Esse filtro irá pesquisar fórmulas cujo `Nome` ou a `Descricao` contenham a expressão do parâmetro `filter`.

````csharp
// Configuração do ambiente
_ = ConfigAmbienteSDKServices.ConfiguraAmbiente(token,url);

// Parâmetros da consulta
int limit = 100;
int skip = 0;
string filter = "";

//Consulta usando os parâmetros
var result = await FormulasImpostosServices.GetAll(limit,skip,filter);

if(result.HttpStatusCode == EHttpStatusCode.OK)
{
	Console.WriteLine("Fórmulas encontradas com sucesso");
}
````

Uma opção mais simplificada dessa consulta seria usar o método `GetAll()` sem parâmetros pois os valores padrões são os passados no exemplo acima.

####2.5 Obter uma Fórmula específica
````csharp
// Configuração do ambiente
_ = ConfigAmbienteSDKServices.ConfiguraAmbiente(token,url);

//Consulta de uma fórmula passando seu Id
var result = await FormulasImpostosServices.GetById(id);

if(result.HttpStatusCode == EHttpStatusCode.OK)
{
	Console.WriteLine("Fórmula encontrada com sucesso");
}
````
####2.6 Excluir uma fórmula
````csharp
// Configuração do ambiente
_ = ConfigAmbienteSDKServices.ConfiguraAmbiente(token,url);

//Deletar uma fórmula passando seu Id
var result = await FormulasImpostosServices.Delete(id);

if(result.HttpStatusCode == EHttpStatusCode.OK)
{
	Console.WriteLine("Fórmula deletada com sucesso");
}
````
Para manter a integridade dos dados, essa consulta pode falhar se caso a fórmula que se deseja excluir estiver sendo usada no cálculo de algum imposto para NF-e ou NFC-e.

####2.7 Carga inicial das Fórmulas Padrões

Esse serviço basicamente cadastra as fórmulas padrões para cálculos dos impostos mencionados no início da documentação. Para um melhor entendimento dessas fórmulas, segue abaixo uma tabela dos impostos implementados:

| Imposto | Descrição|
| ------------- | ------------- |
| CredICMSSN | Valor crédito do ICMS que pode ser aproveitado nos termos do art. 23 da LC 123 (Simples Nacional) |
| ICMS | Imposto sobre Circulação de Mercadorias e Serviços |
| ICMS_ST | Substituição Tributária do ICMS |
| ICMS DIFAL | Diferencial de Alíquotas do ICMS |
| IPI | Imposto sobre Produtos Industrializados |
| PIS | Programa de Integração Social |
| COFINS | Contribuição para o Financiamento da Seguridade Social |
|II | Imposto de Importação |
| ISSQN | Imposto Sobre Serviços de Qualquer Natureza |

````csharp
// Configuração do ambiente
_ = ConfigAmbienteSDKServices.ConfiguraAmbiente(token,url);

//Cadastro da carga inicial de Fórmulas Padrões
var result = await FormulasImpostosServices.IncluirFormulasPadroes();

if(result.HttpStatusCode == EHttpStatusCode.OK)
{
	Console.WriteLine("Fórmulas cadastradas com sucesso");
}
````

####2.8 Excluir as Fórmulas Padrões
````csharp
// Configuração do ambiente
_ = ConfigAmbienteSDKServices.ConfiguraAmbiente(token,url);

//Deletar as fórmulas padrões
var result = await FormulasImpostosServices.ExcluirFormulasPadroes();

if(result.HttpStatusCode == EHttpStatusCode.OK)
{
	Console.WriteLine("Fórmulas deletadas com sucesso");
}
````

----

###3. Operações com Regras Fiscais para NF-e/NFC-e

Operações para manipular as Regras Fiscais tanto para NF-e quanto para NFC-e. Nos exemplos de cada serviço, foram feitos casos para ambos os documentos fiscais de forma a deixar mais claro o entendimento.

####3.1. Inclusão de uma nova Regra

Como o payload de uma Regra Fiscal é um pouco extenso, uma abordagem mais fácil para definir qual regra incluir seria usar um dos JSON's de exemplo para preencher a váriavel `jsonData`  e posteriormente usar um conversor, como o [JsonConvert](https://www.newtonsoft.com/json/help/html/t_newtonsoft_json_jsonconvert.htm) por exemplo, para deserializar os dados na ViewModel RegraFiscalVM. A forma de usar os serviços para cada tipo de DF-e é a mesma, mudando apenas o nome do serviço a ser chamado e o JSON para carregamento da Regra.

````csharp
// Configuração do ambiente
_ = ConfigAmbienteSDKServices.ConfiguraAmbiente(token,url);

// Nova Regra Fiscal
string jsonData = @"Colar JSON";
RegraFiscalVM novaRegra = JsonConvert.DeserializeObject<RegraFiscalVM>(jsonData);

// Inclusão da nova regra para NFC-e
var resultNFCe = await NFCeRegrasFiscaisServices.Incluir(novaRegra);

// Inclusão da nova regra para NF-e
var resultNFe = await NFeRegrasFiscaisServices.Incluir(novaRegra);
````
####3.2. Atualização de uma Regra

Da mesma forma que o serviço anterior, foi usada a dinâmica do JSON para facilitar o preenchimento do payload a ser enviado. Porém, como a Regra Fiscal já precisa existir, uma forma mais simples seria consumir primeiramente o serviço de Consulta de Regras Fiscais([3.4.](#3.4. Obter todas as Regras cadastradas)) para obter o JSON de uma regra já cadastrada. Após isso, basta seguir o exemplo abaixo.

````csharp
// Configuração do ambiente
_ = ConfigAmbienteSDKServices.ConfiguraAmbiente(token,url);

// Regra Fiscal já existente
string jsonData = @"Colar JSON";
RegraFiscalVM novaRegra = JsonConvert.DeserializeObject<RegraFiscalVM>(jsonData);

// Inclusão da nova regra para NFC-e
var resultNFCe = await NFCeRegrasFiscaisServices.Incluir(novaRegra);

// Inclusão da nova regra para NF-e
var resultNFe = await NFeRegrasFiscaisServices.Incluir(novaRegra);
````
####3.3. Duplicação de uma Regra
````csharp
// Configuração do ambiente
_ = ConfigAmbienteSDKServices.ConfiguraAmbiente(token,url);

//Duplica uma regra para NFC-e passando seu Id
var resultNFCe = await NFCeRegrasFiscaisServices.Duplicar(id);

//Duplica uma Regra para NF-e passando seu Id
var resultNFe = await NFeRegrasFiscaisServices.Duplicar(id);
````
####3.4. Obter todas as Regras cadastradas
````csharp
// Configuração do ambiente
_ = ConfigAmbienteSDKServices.ConfiguraAmbiente(token,url);

// Parâmetros da consulta
int limit = 100;
int skip = 0;
string filter = "";

//Consulta usando os parâmetros
var resultNFCe = await NFCeRegrasFiscaisServices.GetAll(limit,skip,filter);

var resultNFe = await NFeRegrasFiscaisServices.GetAll(limit,skip,filter);
````
Nesse caso, o parâmetro `filter` realiza pesquisas nos campos `Descricao` e `EmbasamentoLegal` da Regra Fiscal.

####3.5. Obter uma Regra específica
````csharp
// Configuração do ambiente
_ = ConfigAmbienteSDKServices.ConfiguraAmbiente(token,url);

//Consulta de uma Regra passando seu Id
var resultNFCe = await NFCeRegrasFiscaisServices.GetById(id);

var resultNFe = await NFeRegrasFiscaisServices.GetById(id);
````
####3.6. Excluir uma Regra
````csharp
// Configuração do ambiente
_ = ConfigAmbienteSDKServices.ConfiguraAmbiente(token,url);

//Exclusão de uma Regra passando seu Id
var resultNFCe = await NFCeRegrasFiscaisServices.Delete(id);

var resultNFe = await NFeRegrasFiscaisServices.Delete(id);
````
####3.7. Carga inicial das Regras Padrões

Injeção da carga inicial das Regras Fiscais Padrões de cada DF-e.

````csharp
// Configuração do ambiente
_ = ConfigAmbienteSDKServices.ConfiguraAmbiente(token,url);

//Cadastro das Regras Padrões
var resultNFCe = await NFCeRegrasFiscaisServices.IncluirRegrasPadroes();

var resultNFe = await NFeRegrasFiscaisServices.IncluirRegrasPadroes();
````
####3.8. Excluir as Regras Padrões

Exclusão das Regras Fiscais Padrões de cada DF-e.

````csharp
// Configuração do ambiente
_ = ConfigAmbienteSDKServices.ConfiguraAmbiente(token,url);

//Exclusão das Regras Padrões
var resultNFCe = await NFCeRegrasFiscaisServices.ExcluirRegrasPadroes();

var resultNFe = await NFeRegrasFiscaisServices.ExcluirRegrasPadroes();
````

-----

###4. Cálculo de Impostos

Operação de Cálculo de Impostos para cada DF-e. Basicamente, esse serviço recebe um payload contendo a Operação Comercial que foi feita e aplicando as Regras Fiscais e Fórmulas de Impostos implementadas anteriormente,  obtém os Impostos da Operação que são mencionados no início da documentação.

Usando a mesma lógica implementada na inclusão de Regras Fiscais, foram anexados JSON's de exemplo que pode ser usado para carregar o payload da Operação.

````csharp
// Configuração do ambiente
_ = ConfigAmbienteSDKServices.ConfiguraAmbiente(token,url);

// Operação Comercial
string jsonData = @"Colar JSON";
OperacaoComercialVM operacao = JsonConvert.DeserializeObject<OperacaoComercialVM>(jsonData);

// Cálculo de Impostos para NFC-e
var resultNFCe = await NFCeImpostosServices.CalcularImpostos(operacao);

// Cálculo de Impostos para NF-e
var resultNFe = await NFeImpostosServices.CalcularImpostos(operacao);
````

Ao analisar a resposta dessa operação, é possível ver quais Regras Fiscais foram aplicadas em cada um dos Itens da Operação Comercial e quais Regras foram aplicadas de forma global.  Além disso, na resposta também é possível ver os valores de cada imposto calculado por item assim como os totais.

Para um entendimento melhor das entidades usadas, foi deixado um breve resumo de cada campo em cada ViewModel usada nos serviços.

