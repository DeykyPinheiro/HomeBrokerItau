# HomeBroker Itaú

API de home broker modular construída com .NET 8, MySQL, Kafka e Quartz.NET.

## Pré-requisitos

- [Docker](https://docs.docker.com/get-docker/) e [Docker Compose](https://docs.docker.com/compose/install/) instalados

Não é necessário ter .NET SDK, MySQL ou Kafka instalados localmente.

## Como rodar

Dentro da pasta `HomeBrokerItau`, execute:

```bash
docker compose up --build
```

Isso irá:

1. Subir o MySQL e aguardar ele ficar saudável
2. Subir o Zookeeper e o Kafka
3. Criar o tópico Kafka `ir-dedo-duro`
4. Rodar as migrations do banco de dados
5. Subir a API

Para rodar em background:

```bash
docker compose up --build -d
```

Para validar que subiu sem intervenção manual:

- `docker compose ps` deve mostrar `api` como **healthy**
- Swagger: `http://localhost:5160/swagger`
- Health: `http://localhost:5160/health/live`
- Kafka UI: `http://localhost:8080`

Para parar tudo:

```bash
docker compose down
```

Para parar e remover os volumes (apaga os dados do banco):

```bash
docker compose down -v
```

## Serviços e portas

| Serviço   | URL / Porta                              | Descrição                        |
|-----------|------------------------------------------|----------------------------------|
| API       | http://localhost:5160                    | API principal                    |
| Swagger   | http://localhost:5160/swagger            | Documentação interativa          |
| Health    | http://localhost:5160/health             | Status geral                     |
| MySQL     | localhost:3307                           | Banco de dados (user: root / password: root) |
| Kafka     | localhost:9092                           | Broker Kafka                     |
| Kafka UI  | http://localhost:8080                    | Interface web do Kafka           |

## Variáveis de ambiente

As variáveis abaixo podem ser sobrescritas criando um arquivo `.env` na pasta `HomeBrokerItau` (há um exemplo em `.env.example`):

```env
MYSQL_ROOT_PASSWORD=root
MYSQL_DATABASE=homebrokeritau
```

## Estrutura dos módulos

```
src/
├── HomeBrokerItau/               # API principal (entry point)
├── HomeBrokerItau.Modules.BuildingBlocks/
├── HomeBrokerItau.Modules.Clientes/  # Clientes.* (Api/Contracts/Domain/Application/Infrastructure)
├── HomeBrokerItau.Modules.Cestas/    # Cestas.* (Api/Contracts/Domain/Application/Infrastructure)
├── HomeBrokerItau.Modules.Compras/
├── HomeBrokerItau.Modules.Cotacoes/
├── HomeBrokerItau.Modules.Custodia/
├── HomeBrokerItau.Modules.Distribuicao/
├── HomeBrokerItau.Modules.IR/
└── HomeBrokerItau.Modules.Rebalanceamento/
```

## Conflito de portas

Se alguma porta já estiver em uso (ex.: `8080`), ajuste no `docker-compose.yml` e atualize os links acima.
