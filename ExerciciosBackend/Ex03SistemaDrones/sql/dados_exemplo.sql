INSERT INTO "Drone"
    ("Codigo", "Modelo", "Fabricante", "CapacidadeCarga", "NivelBateria", "Status", "DataCadastro")
VALUES
    ('DRN001', 'Phantom 4', 'DJI', 2.5, 95, 'Disponivel', NOW()),
    ('DRN002', 'Mavic 3', 'DJI', 3.0, 80, 'EmOperacao', NOW()),
    ('DRN003', 'Autel EVO II', 'Autel', 2.0, 15, 'Disponivel', NOW()),
    ('DRN004', 'Matrice 300', 'DJI', 5.0, 100, 'Disponivel', NOW()),
    ('DRN005', 'Anafi AI', 'Parrot', 1.5, 60, 'EmOperacao', NOW()),
    ('DRN006', 'EVO Max 4T', 'Autel', 4.0, 45, 'Manutencao', NOW()),
    ('DRN007', 'Mavic 2 Pro', 'DJI', 2.0, 10, 'Disponivel', NOW()),
    ('DRN008', 'Matrice 30', 'DJI', 4.5, 90, 'Disponivel', NOW());


INSERT INTO "OperacaoEntrega"
    ("DroneId", "Destino", "PesoCarga", "DataInicio", "DataConclusao", "Status")
VALUES
    (2, 'Rua das Flores, 120 - Recife', 1.5, '2026-12-01 08:00:00', NULL, 'EmAndamento'),

    (5, 'Avenida Boa Viagem, 450 - Recife', 1.0, '2026-12-01 09:00:00', NULL, 'EmAndamento'),

    (1, 'Rua do Sol, 85 - Olinda', 2.0, '2026-11-30 10:00:00', '2026-11-30 10:25:00', 'Concluida'),

    (4, 'Avenida Agamenon Magalhães, 900 - Recife', 4.0, '2026-11-30 11:00:00', '2026-11-30 11:40:00', 'Concluida'),

    (3, 'Rua Nova, 200 - Jaboatão dos Guararapes', 1.0, '2026-11-29 14:00:00', '2026-11-29 14:35:00', 'Cancelada'),

    (8, 'Rua do Comércio, 300 - Paulista', 3.5, '2026-11-29 15:00:00', '2026-11-29 15:45:00', 'Concluida');


    SELECT * FROM "Drone";
    SELECT * FROM "OperacaoEntrega";

