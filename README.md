# API de Pagamentos com Mercado Pago

API REST em .NET 10 que gera cobranças PIX e consulta o status do pagamento.

Fiz esse projeto pra estudar integração com gateway de pagamento na prática. Roda no ambiente de teste (sandbox) do Mercado Pago, nenhum valor real é movimentado.

![Swagger](docs/swagger.png)

## Endpoints

| Método | Rota | O que faz |
|--------|------|-----------|
| POST | `/api/v1/pagamentos/pix` | Cria a cobrança e devolve o QR Code |
| GET | `/api/v1/pagamentos/{id}` | Consulta o status |
| GET | `/health` | Health check |

## Criando uma cobrança

```json
POST /api/v1/pagamentos/pix

{
  "valor": 49.90,
  "descricao": "Pedido 1001",
  "referenciaExterna": "PEDIDO-1001",
  "pagador": {
    "email": "teste@email.com",
    "nome": "Joao",
    "sobrenome": "Silva",
    "cpf": "12345678909"
  }
}
```

![POST retornando 201](docs/post-pix-201.png)

A resposta traz o `qrCode` (código copia e cola) e o `qrCodeBase64`, que dá pra jogar direto numa tag img:

```html
<img src="data:image/png;base64,{qrCodeBase64}" />
```

O header `Location` aponta pro endpoint de consulta, então o cliente já sabe onde acompanhar o pagamento.

## Consultando o status

![GET retornando 200](docs/get-pagamento-200.png)

O status vem do Mercado Pago em tempo real: `pending` enquanto ninguém pagou, `approved` depois da transferência, `cancelled` se o QR Code expirar.

## Erros

Todos seguem o mesmo formato:

```json
{
  "mensagem": "Um ou mais campos estão inválidos.",
  "detalhes": ["Valor: O valor deve estar entre R$ 0,01 e R$ 50.000,00."]
}
```

`400` validação ou recusa do Mercado Pago, `404` pagamento inexistente, `502` gateway fora do ar, `500` o resto.

## Rodando

Precisa do [.NET SDK 10](https://dotnet.microsoft.com/download) e de um Access Token de teste do Mercado Pago. Como gerar está em [docs/configuracao-mercado-pago.md](docs/configuracao-mercado-pago.md).

```bash
cd src/ApiPagamentos.Api
dotnet user-secrets init
dotnet user-secrets set "MercadoPago:AccessToken" "TEST-seu-token"
dotnet run
```

Swagger em `http://localhost:5000`.

Se o token não estiver configurado a aplicação nem sobe, e o log da subida mostra qual credencial foi carregada:

```
info: Program[0]
      Mercado Pago: sandbox | token com 73 caracteres
```

## Estrutura

```
src/ApiPagamentos.Api/
├── Configuration/   settings tipados
├── Controllers/     entrada HTTP
├── Middlewares/     tratamento de erro
├── Models/          requests e responses
├── Services/        integração com o SDK
└── Program.cs
```

## Notas

O `PagamentoResponse` existe porque o `Payment` do SDK tem dezenas de campos que não interessam pra quem consome a API. Mapear pra um objeto próprio evita quebrar o contrato quando o SDK mudar.

A criação manda um header de idempotência. Sem isso, um retry ou clique duplo gera duas cobranças.

O tratamento de erro ficou todo no middleware pra não espalhar try/catch pelos controllers. A única exceção é o 404 na consulta, que é tratado no service porque ali "não encontrado" não é erro, é resposta válida.

O `ValidateOnStart` derruba a aplicação se o token não estiver configurado. Prefiro descobrir isso na subida do que num 401 no meio do fluxo.

## Faltando

- Webhook de notificação do Mercado Pago
- Persistência dos pedidos
- Testes
- Docker
