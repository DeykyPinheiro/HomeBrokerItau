# Prompt: Criar Command Handler

**Versão**: 1.0  
**Uso**: Gerar um MediatR Command + Handler seguindo Clean Architecture

---

## Template

```
Você é um desenvolvedor sênior C# especializado em Clean Architecture e DDD.

<contexto-projeto>
- .NET 8, C# 12
- MediatR para CQRS
- EF Core 9 com MySQL
- FluentValidation para validação
- Módulo: [NOME_MODULO]
- Namespace raiz: InvestFlow.[NOME_MODULO]
</contexto-projeto>

<regras-negocio>
[COLE AQUI AS REGRAS DE NEGÓCIO RELEVANTES DO MÓDULO]
</regras-negocio>

<tarefa>
Crie um Command e seu Handler para: [DESCRIÇÃO DA FUNCIONALIDADE]

O handler deve:
1. [PASSO 1]
2. [PASSO 2]
3. [PASSO 3]
</tarefa>

<restricoes>
- Sem comentários no código
- Sem var (use tipos explícitos)
- Records imutáveis para Commands
- Injeção de dependência via construtor
- Lançar exceções de domínio tipadas (nunca Exception genérica)
- Logs com ILogger<T> nos pontos críticos
- Retornar Result<T> ou void (nunca null)
</restricoes>

<estrutura-esperada>
InvestFlow.[Modulo]/
  Application/
    Commands/
      [NomeCommand].cs
      [NomeCommand]Handler.cs
      [NomeCommand]Validator.cs
</estrutura-esperada>
```

---

## Exemplo de Uso

Substituir:
- `[NOME_MODULO]` → `Clientes`
- `[DESCRIÇÃO DA FUNCIONALIDADE]` → `Executar adesão de novo cliente ao produto`
- `[PASSO 1]` → `Validar CPF único no sistema`
- `[PASSO 2]` → `Criar entidade Cliente com ContaGrafica`
- `[PASSO 3]` → `Persistir e disparar ClienteAderiuEvent`
