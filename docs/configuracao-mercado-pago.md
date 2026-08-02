# Credenciais do Mercado Pago

Como conseguir o Access Token que a API usa. Tudo no ambiente de teste, sem movimentar dinheiro real.

## Criando a aplicação

No [painel de desenvolvedor](https://www.mercadopago.com.br/developers/panel/app), em Integrações, crie uma aplicação com estas opções:

- Tipo de pagamento: **Pagamentos online**, com desenvolvimento próprio
- API: **API de Pagamentos**

Sobre essa última escolha: o Mercado Pago recomenda a API de Orders, mais nova. Fui de API de Pagamentos porque é a que o SDK .NET expõe pelo `PaymentClient`, tem bem mais material disponível e resolve o caso de uma transação por solicitação, que é o escopo aqui.

## Public Key não é Access Token

Com a aplicação criada, o menu lateral separa credenciais de teste e de produção. Em **Credenciais de teste** aparecem dois valores:

![Credenciais de teste](credenciais-de-teste.png)

**Public Key** é pública e vai no front, usada pra tokenizar cartão. **Access Token** é secreto, fica só no backend, e é ele que autentica as chamadas na API.

Copiei a Public Key por engano e passei um tempo achando que era problema no SDK. A resposta do Mercado Pago é `401 authorization value not present`, que não ajuda em nada. Jeito rápido de diferenciar: a Public Key é `TEST-` seguido de um UUID, 41 caracteres no total. O Access Token tem uns 70 e é dividido em blocos numéricos.

Foi por isso que a aplicação passou a logar o tamanho do token na subida.

## Guardando o token

```bash
cd src/ApiPagamentos.Api
dotnet user-secrets init
dotnet user-secrets set "MercadoPago:AccessToken" "TEST-seu-token"
```

![user-secrets](user-secrets.png)

O User Secrets grava fora da pasta do projeto, em `%APPDATA%\Microsoft\UserSecrets\`, então não tem risco de subir junto com o código. O `appsettings.json` versionado fica com o campo vazio, só documentando a estrutura.

Pra conferir o que está gravado:

```bash
dotnet user-secrets list
```

Detalhe que me pegou: o binder de configuração ignora chaves que não batem com nenhuma propriedade, sem avisar. Se escrever `AcessToken` em vez de `AccessToken`, o valor é salvo e simplesmente nunca é lido.
