# Teste Kyly

## Sobre o projeto

Este projeto foi desenvolvido como resposta ao desafio técnico proposto pela Kyly.

O desafio consistiu em implementar a lógica da classe `GerenciadorEstoque`, responsável por consultar saldos, verificar a disponibilidade de produtos em estoque e gerar um resumo das informações cadastradas.

Busquei desenvolver a solução de forma simples, organizada e de fácil entendimento, seguindo os requisitos propostos.

## Métodos implementados

### EstoqueDisponivel(string referencia, int quantidadeRequerida)

Verifica se existe quantidade suficiente em estoque para atender à solicitação.

* Retorna `true` quando há estoque suficiente.
* Retorna `false` quando a referência não existe ou quando a quantidade disponível é insuficiente.

### GetSaldo(string referencia)

Retorna o saldo da referência informada. Caso a referência não seja encontrada, o método retorna `0`.

### ToString()

Gera um resumo contendo todas as referências cadastradas e seus respectivos saldos de estoque.

Exemplo:

```text
Referência: A345 Saldo: 98
Referência: B456 Saldo: 15
```