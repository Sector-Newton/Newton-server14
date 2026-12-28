# server

ent-MiningServer = Высокомощный сервер анализа данных
    .desc = Сервер, который анализирует важные данные корпорации NanoTrasen. Есть возможность улучшения.
ent-MiningServerCircuitboard = Высокомощный сервер анализа данных (машинная плата)
    .desc = Машинная плата для высокомощного сервера анализа данных.
    .suffix = { ent-BaseMachineCircuitboard.suffix }
ent-UpgraderDiskT1 = Блюспейс диск первого уровня
    .desc = Диск, который позволяет улучшить высокомощный сервер, без увеличение затрат на электроэнергию.
ent-UpgraderDiskT2 = Блюспейс диск второго уровня
    .desc = Диск, который позволяет улучшить высокомощный сервер, без увеличение затрат на электроэнергию.
ent-UpgraderDiskT3 = Блюспейс диск третьего уровня
    .desc = Диск, который позволяет улучшить высокомощный сервер, без увеличение затрат на электроэнергию.

mining-server-temperature-text = Температура сервера: { $tempK }K ({ $tempC }°C).

# console

ent-MiningServerConsole = Консоль управления серверами
    .desc = Консоль, которая позволяет управлять вычислительными серверами. Так-же печатает диски данных на продажу.
ent-MiningServerConsoleCircuitboard = Консоль управления серверами (машинная плата)
    .desc = Машинная плата для консоли управления серверами.
    .suffix = { ent-BaseMachineCircuitboard.suffix }

mining-server-console-data-label-null = Данные: 0
mining-server-console-data-label = Данные: { $data }
mining-server-console-title = Консоль управления вычислительными серверами
mining-server-console-refresh-button = Обновить
mining-server-console-print-button = Печать
mining-server-console-server-button = Сервер

mining-server-console-card-id-value = ID: #{ $id }
mining-server-console-card-temperature-value = Температура: { $tempK }K ({ $tempC }°C)
mining-server-console-card-power-value = { $power }%

mining-server-console-card-power-label = Мощность:
mining-server-console-card-mode-label = Режим:
mining-server-console-card-mode-points-label = Очки
mining-server-console-card-mode-data-label = Данные

# disk

ent-ResearchDataDisk = Диск данных
    .desc = Диск, который содержит обработанные данные корпорации NanoTrasen. Можно продать
ent-ResearchDataDisk10 = Диск данных (10000)
    .desc = { ent-ResearchDataDisk.desc }
ent-ResearchDataDiskDEBUG = Диск данных (ДЕБАГ)
    .desc = СРОЧНО! Развернитесь, пройдите до ближайшего департамента администрации и сдайте данный предмет! Иначе вы можете получить наказание в виде ушек и костюма горничной!

research-data-disk-inserted = Вы вставляете диск, добавляя { $data } данных на сервер.

# guide

guide-entry-mining-server = Сервера и данные