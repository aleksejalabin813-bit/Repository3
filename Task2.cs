using System;

class Program
{
    // Размеры поля заданы константами (в циклах используются только GetLength)
    const int MapRows = 5;
    const int MapCols = 5;

    static void Main()
    {
        // Двумерный массив для карты мира
        char[,] map = new char[MapRows, MapCols];

        // Одномерные массивы для инвентаря и лога событий
        string[] inventory = { "Меч новичка", "Зелье здоровья", "Факел" };
        string[] eventLog = new string[4];
        int logIndex = 0;

        // Координаты игрока и врага
        int playerRow = 0;
        int playerCol = 0;
        int playerHp = 100;

        int enemyRow = 2;
        int enemyCol = 3;
        int enemyHp = 40;
        string enemyName = "скелет";

        // Первичное заполнение карты через GetLength(0) и GetLength(1)
        for (int i = 0; i < map.GetLength(0); i++)
        {
            for (int j = 0; j < map.GetLength(1); j++)
            {
                map[i, j] = '.';
            }
        }
        map[playerRow, playerCol] = 'P';
        map[enemyRow, enemyCol] = 'E';

        AddLog(eventLog, ref logIndex, "Игра началась! Вы вошли в подземелье.");

        bool isRunning = true;

        while (isRunning)
        {
            Console.Clear();
            Console.WriteLine("=== ПОДЗЕМЕЛЬЕ v0.3 ===");
            Console.WriteLine($"Здоровье героя: {playerHp} HP | Враг ({enemyName}): {(enemyHp > 0 ? enemyHp + " HP" : "повержен")}");
            Console.WriteLine();

            // Отрисовка карты (строго через GetLength)
            for (int i = 0; i < map.GetLength(0); i++)
            {
                for (int j = 0; j < map.GetLength(1); j++)
                {
                    Console.Write(map[i, j] + " ");
                }
                Console.WriteLine();
            }

            // Вывод инвентаря (строго через Length)
            Console.Write("\nИнвентарь: ");
            for (int i = 0; i < inventory.Length; i++)
            {
                Console.Write(inventory[i]);
                if (i < inventory.Length - 1)
                {
                    Console.Write(", ");
                }
            }
            Console.WriteLine();

            // Вывод журнала событий (строго через Length)
            Console.WriteLine("\nПоследние события:");
            for (int i = 0; i < eventLog.Length; i++)
            {
                if (!string.IsNullOrEmpty(eventLog[i]))
                {
                    Console.WriteLine("- " + eventLog[i]);
                }
            }

            Console.WriteLine("\nКоманды: move [w/a/s/d], attack [цель], heal, exit");
            Console.Write("Введите команду: ");
            string rawInput = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(rawInput))
            {
                continue;
            }

            // Обработка строки: Trim, ToLower и Split
            string cleanInput = rawInput.Trim().ToLower();
            string[] parts = cleanInput.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            string command = parts[0];
            string argument = parts.Length > 1 ? parts[1] : "";

            if (command == "move")
            {
                int nextRow = playerRow;
                int nextCol = playerCol;

                if (argument == "w") nextRow--;
                else if (argument == "s") nextRow++;
                else if (argument == "a") nextCol--;
                else if (argument == "d") nextCol++;
                else
                {
                    AddLog(eventLog, ref logIndex, "Неизвестное направление. Используйте w, a, s или d.");
                    continue;
                }

                // Защита от выхода за границы массива
                if (nextRow < 0 || nextRow >= map.GetLength(0) || nextCol < 0 || nextCol >= map.GetLength(1))
                {
                    AddLog(eventLog, ref logIndex, "Упёрлись в стену! Выход за границы карты невозможен.");
                }
                else if (enemyHp > 0 && nextRow == enemyRow && nextCol == enemyCol)
                {
                    AddLog(eventLog, ref logIndex, "Путь преграждает Скелет! Используйте команду attack.");
                }
                else
                {
                    map[playerRow, playerCol] = '.';
                    playerRow = nextRow;
                    playerCol = nextCol;
                    map[playerRow, playerCol] = 'P';
                    AddLog(eventLog, ref logIndex, $"Герой переместился на клетку ({playerRow}, {playerCol}).");
                }
            }
            else if (command == "attack")
            {
                if (enemyHp <= 0)
                {
                    AddLog(eventLog, ref logIndex, "На карте больше нет живых противников.");
                }
                else if (argument != enemyName)
                {
                    AddLog(eventLog, ref logIndex, "Укажите правильную цель (например: attack скелет).");
                }
                else
                {
                    // Проверка, стоит ли герой рядом с врагом
                    int distance = Math.Abs(playerRow - enemyRow) + Math.Abs(playerCol - enemyCol);
                    if (distance == 1)
                    {
                        enemyHp -= 20;
                        AddLog(eventLog, ref logIndex, "Вы ударили Скелета на 20 урона!");

                        if (enemyHp <= 0)
                        {
                            map[enemyRow, enemyCol] = '.';
                            AddLog(eventLog, ref logIndex, "Скелет повержен! Победа!");
                        }
                        else
                        {
                            playerHp -= 10;
                            AddLog(eventLog, ref logIndex, "Скелет контратаковал на 10 урона!");
                        }
                    }
                    else
                    {
                        AddLog(eventLog, ref logIndex, "Скелет слишком далеко. Подойдите вплотную.");
                    }
                }
            }
            else if (command == "heal")
            {
                if (inventory[1] == "Зелье здоровья")
                {
                    playerHp += 30;
                    inventory[1] = "Пустой флакон";
                    AddLog(eventLog, ref logIndex, "Вы выпили зелье и восстановили 30 HP.");
                }
                else
                {
                    AddLog(eventLog, ref logIndex, "Зелья здоровья больше нет.");
                }
            }
            else if (command == "exit")
            {
                isRunning = false;
            }
            else
            {
                AddLog(eventLog, ref logIndex, $"Неизвестная команда: {command}");
            }

            if (playerHp <= 0)
            {
                Console.Clear();
                Console.WriteLine("Герой пал в бою. Игра окончена.");
                isRunning = false;
            }
        }
    }

    // Запись событий в одномерный массив логов по кругу
    static void AddLog(string[] logs, ref int index, string message)
    {
        logs[index] = message;
        index = (index + 1) % logs.Length;
    }
}