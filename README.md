# TopFive - Sistema de Compra Programada de Ações (Desafio Técnico)

## Visão Geral
Este projeto implementa um sistema de compra programada baseado em uma cesta recomendada de 5 ações (Top Five), utilizando:
- .NET 8 (C#)
- MySQL (EF Core Migrations)
- Kafka (via Docker)
- Swagger/OpenAPI

A arquitetura segue separação em camadas:
- **TopFive.API**: Controllers, Contracts (DTOs), Middlewares
- **TopFive.Application**: Services, Regras de caso de uso, Abstrações (interfaces)
- **TopFive.Domain**: Entidades e Enums (modelo de domínio)
- **TopFive.Infrastructure**: EF Core, Repositories, Configurations, Migrations
- **TopFive.Worker**: Futuro agendador/motor (execução do motor de compra/rebalanceamento)

> Regras de referência: o projeto segue fielmente o ERD e os contratos de API fornecidos no material do desafio.

---

## Funcionalidades implementadas até agora

### 1) Admin - Cesta Top Five
- Cadastro/alteração de cesta com validações (percentuais, 5 ativos, etc.)
- Consulta de cesta atual / histórico (conforme contratos fornecidos)

### 2) Importação de Cotações (COTAHIST B3)
- Importação de arquivos `COTAHIST_DyyyyMMdd.TXT` a partir da pasta `cotacoes/`
- Parse do layout posicional (245 chars), processando apenas `TIPREG = 01`
- Filtros aplicados conforme especificação:
  - `CODBDI` permitido: `02` (lote padrão) e `96` (fracionário)
  - `TPMERC` permitido: `010` (vista) e `020` (fracionário)
- Preços com 2 casas decimais implícitas (`valor / 100`)
- Persistência em `Cotacoes` no MySQL
- Índice único (`DataPregao`, `Ticker`) para evitar duplicidade

### 3) Admin - Conta Master (Custódia Master)
Endpoint:
- `GET /api/admin/conta-master/custodia`

Retorna:
- Dados da Conta Master
- Lista de ativos residuais em custódia master (posição atual)
- `valorTotalResiduo` calculado por `valorAtual * quantidade`

**Observação importante sobre o campo `origem`:**
O contrato de exemplo exibe um campo `origem` por item (ex.: `"Residuo distribuicao 2026-02-05"`), porém **o diagrama ER fornecido não prevê persistência desse campo** na tabela `Custodias`.
Para manter fidelidade ao diagrama (sem adicionar colunas/tabelas extras), o sistema monta `origem` de forma **derivada**, utilizando `DataUltimaAtualizacao`:
- `origem = "Residuo distribuicao {DataUltimaAtualizacao:yyyy-MM-dd}"`

---

## Como rodar o projeto

### Subir infraestrutura (MySQL + Kafka)
```bash
docker compose up -d