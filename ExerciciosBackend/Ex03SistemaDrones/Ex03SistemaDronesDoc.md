### **1. Sistema de Gerenciamento de Drones**

Desenvolva uma API para administrar drones utilizados em operações de 
entrega.


**Model: Drone**

| Propriedade     | Tipo     |
| --------------- | -------- |
| Id              | int      |
| Codigo          | string   |
| Modelo          | string   |
| Fabricante      | string   |
| CapacidadeCarga | decimal  |
| NivelBateria    | int      |
| Status          | string   |
| DataCadastro    | DateTime |

**Model: OperacaoEntrega**

| Propriedade   | Tipo      |
| ------------- | --------- |
| Id            | int       |
| DroneId       | int       |
| Destino       | string    |
| PesoCarga     | decimal   |
| DataInicio    | DateTime  |
| DataConclusao | DateTime? |
| Status        | string    |

Relacionamento: um Drone pode possuir várias OperacoesEntrega ao longo do tempo.

Funcionalidades:

- Cadastrar drones.
- Listar drones.
- Buscar drone por código.
- Atualizar informações.
- Excluir drones.
- Recarregar bateria.
- Iniciar e finalizar operações de entrega.
- Identificar drones com bateria baixa.

Regras de negócio:

- Um drone não pode iniciar uma entrega com bateria abaixo de 20%.
- Um drone em operação não pode iniciar outra entrega.
- Cada drone possui um limite de capacidade de carga.
