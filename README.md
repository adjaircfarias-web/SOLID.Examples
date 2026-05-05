# SOLID Examples

Este projeto contém exemplos práticos dos cinco princípios **SOLID** de design orientado a objetos, implementados em C#. O objetivo é demonstrar cada princípio de forma clara e objetiva, facilitando o entendimento e a aplicação no dia a dia do desenvolvimento de software.

## O que é SOLID?

**SOLID** é um acrônimo criado por Robert C. Martin (Uncle Bob) que reúne cinco princípios fundamentais de design de software orientado a objetos. Seguir esses princípios resulta em código mais coeso, desacoplado, testável e fácil de manter e evoluir.

---

## Os Cinco Princípios

### S — Single Responsibility Principle (Princípio da Responsabilidade Única)

> *"Uma classe deve ter um, e somente um, motivo para mudar."*

Cada classe deve ser responsável por apenas uma parte do comportamento do sistema. Quando uma classe acumula múltiplas responsabilidades, qualquer mudança em uma delas pode impactar as demais, tornando o código frágil e difícil de manter.

📂 [`SOLID.Examples/SRP`](./SOLID.Examples/SRP)

---

### O — Open/Closed Principle (Princípio Aberto/Fechado)

> *"Entidades de software devem ser abertas para extensão, mas fechadas para modificação."*

O comportamento de uma classe deve poder ser estendido sem que seja necessário alterar seu código-fonte original. Isso geralmente é alcançado por meio de abstrações (interfaces e classes abstratas).

📂 `SOLID.Examples/OCP` *(em breve)*

---

### L — Liskov Substitution Principle (Princípio da Substituição de Liskov)

> *"Objetos de uma subclasse devem poder substituir objetos da superclasse sem alterar a corretude do programa."*

Uma classe derivada deve ser substituível por sua classe base. Violações desse princípio indicam que a hierarquia de herança foi mal projetada.

📂 `SOLID.Examples/LSP` *(em breve)*

---

### I — Interface Segregation Principle (Princípio da Segregação de Interfaces)

> *"Clientes não devem ser forçados a depender de interfaces que não utilizam."*

Interfaces grandes e genéricas devem ser divididas em interfaces menores e mais específicas. Assim, cada cliente depende apenas do contrato que realmente precisa.

📂 `SOLID.Examples/ISP` *(em breve)*

---

### D — Dependency Inversion Principle (Princípio da Inversão de Dependência)

> *"Módulos de alto nível não devem depender de módulos de baixo nível. Ambos devem depender de abstrações."*

Dependências concretas devem ser invertidas para depender de abstrações. Isso desacopla os módulos e facilita a substituição de implementações, especialmente em testes.

📂 `SOLID.Examples/DIP` *(em breve)*

---

## Estrutura do Projeto

```
SOLID.Examples/
├── SRP/    # Single Responsibility Principle
├── OCP/    # Open/Closed Principle          (em breve)
├── LSP/    # Liskov Substitution Principle  (em breve)
├── ISP/    # Interface Segregation Principle (em breve)
└── DIP/    # Dependency Inversion Principle (em breve)
```

## Tecnologias

- [.NET 10](https://dotnet.microsoft.com/)
- C# 13

## Licença

[MIT](./LICENSE)
