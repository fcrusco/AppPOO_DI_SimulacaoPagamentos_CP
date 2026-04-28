# Sistema de Processamento de Pagamentos

Este projeto é uma aplicação Console em C# desenvolvida para servir como um **exemplo básico e didático de Programação Orientada a Objetos (POO) e Injeção de Dependência (DI)**.

O sistema simula um fluxo de pagamentos (Cartão e Boleto), demonstrando como estruturar código de forma escalável e desacoplada.

## 🚀 Objetivo
O objetivo principal é demonstrar a aplicação de princípios de design de software que facilitam a manutenção e a expansão do código, evitando o acoplamento entre as classes.

## 🏗️ Arquitetura
A aplicação foi construída utilizando os seguintes pilares:

- **Interface (`IPagavel`):** Define um contrato comum para todas as formas de pagamento, garantindo que o sistema saiba *o que* deve ser processado, sem precisar conhecer a implementação interna.
- **Herança e Polimorfismo:** Classes concretas (`PagamentoCartao`, `PagamentoBoleto`) herdam de uma classe base (`PagamentoBase`), permitindo comportamentos específicos mantendo a consistência do sistema.
- **Injeção de Dependência (DI):** A classe `Pedido` recebe a dependência de `IPagavel` via construtor. Isso significa que a lógica de negócio (`Pedido`) não instancie diretamente os modelos, tornando o código muito mais fácil de testar e alterar.

### Por que esta arquitetura é fácil de manter?
A principal vantagem deste design é a **Extensibilidade (Princípio SOLID)**.

Imagine que você precise adicionar uma nova forma de pagamento, como **PIX**:
1. Você não precisa alterar a classe `Pedido` ou a lógica principal do `Program.cs` de forma destrutiva.
2. Basta criar uma nova classe `PagamentoPix` que implemente a interface `IPagavel`.
3. O sistema estará pronto para processar o novo tipo de pagamento imediatamente, mantendo o restante do código intacto.

## 📁 Estrutura de Pastas
- `Interface/`: Contratos e definições de comportamento.
- `Models/`: Entidades e classes concretas de pagamento.
- `Services/`: Lógica de negócio (serviços que orquestram a operação).
- `UI/`: Elementos de interface (Console).

## 🛠️ Tecnologias
- C# (.NET)
- Console Application
- Arquitetura baseada em interfaces e injeção de dependência via construtor.

---

# (ENG) Payment Processing System

This project is a C# Console application developed to serve as a **basic and didactic example of Object-Oriented Programming (OOP) and Dependency Injection (DI)**.

The system simulates a payment flow (Credit Card and Bank Slip), demonstrating how to structure code in a scalable and decoupled way.

## 🚀 Objective
The main goal is to demonstrate the application of software design principles that facilitate code maintenance and expansion, avoiding coupling between classes.

## 🏗️ Architecture
The application was built using the following pillars:

- **Interface (`IPagavel`):** Defines a common contract for all payment methods, ensuring that the system knows *what* should be processed without needing to know the internal implementation.
- **Inheritance and Polymorphism:** Concrete classes (`PagamentoCartao`, `PagamentoBoleto`) inherit from a base class (`PagamentoBase`), allowing for specific behaviors while maintaining system consistency.
- **Dependency Injection (DI):** The `Pedido` class receives the `IPagavel` dependency via constructor. This means that the business logic (`Pedido`) does not directly instantiate the models, making the code much easier to test and modify.

### Why is this architecture easy to maintain?
The main advantage of this design is **Extensibility (SOLID Principle)**.

Imagine you need to add a new payment method, such as **PIX**:
1. You do not need to destructively change the `Pedido` class or the main `Program.cs` logic.
2. Simply create a new `PagamentoPix` class that implements the `IPagavel` interface.
3. The system will be ready to process the new payment type immediately, keeping the rest of the code intact.

## 📁 Folder Structure
- `Interface/`: Contracts and behavior definitions.
- `Models/`: Entities and concrete payment classes.
- `Services/`: Business logic (services that orchestrate the operation).
- `UI/`: Interface elements (Console).

## 🛠️ Technologies
- C# (.NET)
- Console Application
- Architecture based on interfaces and constructor-based dependency injection.

---

# (ESP) Sistema de Procesamiento de Pagos

Este proyecto es una aplicación de consola en C# desarrollada para servir como un **ejemplo básico y didáctico de Programación Orientada a Objetos (POO) e Inyección de Dependencias (DI)**.

El sistema simula un flujo de pagos (Tarjeta y Boleto bancario), demostrando cómo estructurar código de forma escalable y desacoplada.

## 🚀 Objetivo
El objetivo principal es demostrar la aplicación de principios de diseño de software que facilitan el mantenimiento y la expansión del código, evitando el acoplamiento entre clases.

## 🏗️ Arquitectura
La aplicación se construyó utilizando los siguientes pilares:

- **Interfaz (`IPagavel`):** Define un contrato común para todas las formas de pago, garantizando que el sistema sepa *qué* debe ser procesado, sin necesidad de conocer la implementación interna.
- **Herencia y Polimorfismo:** Las clases concretas (`PagamentoCartao`, `PagamentoBoleto`) heredan de una clase base (`PagamentoBase`), permitiendo comportamientos específicos mientras se mantiene la consistencia del sistema.
- **Inyección de Dependencias (DI):** La clase `Pedido` recibe la dependencia de `IPagavel` a través del constructor. Esto significa que la lógica de negocio (`Pedido`) no instancia directamente los modelos, haciendo que el código sea mucho más fácil de probar y modificar.

### ¿Por qué esta arquitectura es fácil de mantener?
La ventaja principal de este diseño es la **Extensibilidad (Principio SOLID)**.

Imagine que necesita agregar una nueva forma de pago, como **PIX**:
1. No necesita alterar la clase `Pedido` ni la lógica principal de `Program.cs` de forma destructiva.
2. Basta con crear una nueva clase `PagamentoPix` que implemente la interfaz `IPagavel`.
3. El sistema estará listo para procesar el nuevo tipo de pago de inmediato, manteniendo el resto del código intacto.

## 📁 Estructura de Carpetas
- `Interface/`: Contratos y definiciones de comportamiento.
- `Models/`: Entidades y clases concretas de pago.
- `Services/`: Lógica de negocio (servicios que orquestran la operación).
- `UI/`: Elementos de interfaz (Consola).

## 🛠️ Tecnologías
- C# (.NET)
- Aplicación de Consola
- Arquitectura basada en interfaces e inyección de dependencias a través del constructor.

---
