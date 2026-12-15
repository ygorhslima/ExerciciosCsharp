## **Exercício 02 — Estação de Monitoramento Climático**
**Contexto**

Uma estação meteorológica possui diversos sensores espalhados pela região. O sistema deverá armazenar e analisar as medições realizadas.

**Classe obrigatória:&#x20;**`SensorClimatico`

Atributos:

- Código do sensor.
- Nome da região.
- Temperatura atual.
- Umidade do ar.
- Velocidade do vento.
- Status do sensor.

**Menu do sistema:**

```
======= MONITORAMENTO CLIMÁTICO =======

[1] Registrar sensor
[2] Listar sensores
[3] Registrar nova medição
[4] Pesquisar sensor por código
[5] Exibir temperaturas acima de 35°C
[6] Exibir regiões com baixa umidade
[7] Identificar maior temperatura registrada
[8] Sair

Escolha uma opção:
```

**Requisitos obrigatórios:**

1. Permitir cadastrar até 15 sensores.
2. Registrar novas medições para cada sensor.
3. Identificar regiões com temperatura superior a 35°C.
4. Identificar regiões com umidade inferior a 30%.
5. Encontrar o sensor com a maior temperatura.
6. Calcular a média de temperatura de todos os sensores ativos.
7. Impedir medições em sensores desativados.

**Conceitos trabalhados:** classes, objetos, arrays, métodos com retorno, parâmetros, acumuladores, contadores e condições.

Exemplos de dados da região de pernambuco
Código	Região	Temperatura	Umidade	Vento	Status
101	Recife	32.5°C	65%	18.5 km/h	Ativo
102	Petrolina	38.7°C	25%	12.0 km/h	Ativo
103	Caruaru	29.3°C	45%	20.0 km/h	Ativo-
104	Garanhuns	27.0°C	28%	15.5 km/h	Ativo
105	Olinda	34.2°C	72%	16.0 km/h	Ativo
106	Serra Talhada	39.5°C	22%	10.5 km/h	Ativo
107	Cabo de Santo Agostinho	30.8°C	80%	25.0 km/h	Ativo
108	Arcoverde	35.8°C	35%	14.0 km/h	Inativo
109	Gravatá	26.4°C	55%	19.0 km/h	Ativo
110	Salgueiro	37.2°C	18%	11.0 km/h	Inativ