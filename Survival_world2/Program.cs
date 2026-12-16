using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Survival_world2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.Unicode;

            int playerHealth = 100, maxHealth = 100, eat = 100, maxEat = 100, gold = 0,
                posX = 0, posY = 0, turns = 0;

            int mapWidth = 30, mapHeight = 15;
            int hudPosition = mapHeight + 3;
            int inputPosition = hudPosition + 3;
            int inventoryOffset = mapWidth + 2;

            Random rnd = new Random();

            // карта
            char[,] mapGrid = new char[mapHeight, mapWidth];
            for (int y = 0; y < mapGrid.GetLength(0); y++)
            {
                for (int x = 0; x < mapGrid.GetLength(1); x++)
                {
                    mapGrid[y, x] = '#';
                }
            }

            // сундуки
            int boxCount = 15;
            int[] boxX = new int[boxCount];
            int[] boxY = new int[boxCount];
            bool[] boxAlive = new bool[boxCount];

            for (int b = 0; b < boxX.Length; b++)
            {
                int attempt = 0;
                while (attempt < 200)
                {
                    int x = rnd.Next(0, mapWidth);
                    int y = rnd.Next(0, mapHeight);
                    bool free = true;
                    if (x == posX && y == posY) free = false;
                    for (int k = 0; k < b; k++)
                        if (boxX[k] == x && boxY[k] == y) free = false;
                    if (free)
                    {
                        boxX[b] = x;
                        boxY[b] = y;
                        boxAlive[b] = true;
                        break;
                    }
                    attempt++;
                }
            }

            // мобы
            int mob = 10;
            int[] skelletX = new int[mob];
            int[] skelletY = new int[mob];
            bool[] mobAlive = new bool[mob];

            for (int m = 0; m < skelletX.Length; m++)
            {
                int attempt = 0;
                while (attempt < 200)
                {
                    int x = rnd.Next(0, mapWidth);
                    int y = rnd.Next(0, mapHeight);
                    bool free = true;
                    if (x == posX && y == posY) free = false;
                    for (int a = 0; a < m; a++)
                        if (skelletX[a] == x && skelletY[a] == y) free = false;
                    for (int b = 0; b < boxX.Length; b++)
                        if (boxAlive[b] && boxX[b] == x && boxY[b] == y) free = false;
                    if (free)
                    {
                        skelletX[m] = x;
                        skelletY[m] = y;
                        mobAlive[m] = true;
                        break;
                    }
                    attempt++;
                }
            }

            // === ДОБАВЛЕНО: здоровье мобов ===
            int[] mobHealth = new int[mob];
            for (int m = 0; m < mobHealth.Length; m++)
            {
                if (mobAlive[m]) mobHealth[m] = rnd.Next(15, 26);
            }

            // инвентарь: "название;тип;эффект;количество"
            string[] inventory = new string[10];

            // база предметов
            string[] itemsDatabase = {
    "яблоко;еда;5",
    "хлеб;еда;10",
    "мясо;еда;20",
    "рыба;еда;15",
    "старая монета;ресурс;5",
    "золотой слиток;ресурс;25"
};

            string[] messages = new string[2] { "", "" };

            Console.Clear();

            for (int v = 0; v < mapGrid.GetLength(0); v++)
            {
                for (int n = 0; n < mapGrid.GetLength(1); n++)
                {
                    Console.ForegroundColor = ConsoleColor.DarkGreen;
                    Console.Write(mapGrid[v, n]);
                    Console.ResetColor();
                }
                Console.WriteLine();
            }

            // сундуки
            for (int b = 0; b < boxX.Length; b++)
            {
                if (!boxAlive[b]) continue;
                Console.SetCursorPosition(boxX[b], boxY[b]);
                Console.ForegroundColor = ConsoleColor.DarkBlue;
                Console.Write('☐');
                Console.ResetColor();
            }

            // мобы
            for (int m = 0; m < skelletX.Length; m++)
            {
                if (!mobAlive[m]) continue;
                Console.SetCursorPosition(skelletX[m], skelletY[m]);
                Console.ForegroundColor = ConsoleColor.DarkRed;
                Console.Write('K');
                Console.ResetColor();
            }

            // игрок
            Console.SetCursorPosition(posX, posY);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write('H');
            Console.ResetColor();

            while (true)
            {
                // инвентарь справа
                for (int i = 0; i < inventory.Length; i++)
                {
                    Console.SetCursorPosition(inventoryOffset, i);
                    string output;
                    if (string.IsNullOrWhiteSpace(inventory[i]))
                    {
                        output = "[]".PadRight(40);
                    }
                    else
                    {
                        string[] info = inventory[i].Split(';');
                        if (info.Length >= 4)
                        {
                            output = $"{info[0].Trim()} [{info[1].Trim().ToLower()}] +{info[2].Trim()} x{info[3].Trim()}".PadRight(40);
                        }
                        else
                        {
                            output = inventory[i].PadRight(40);
                        }
                    }
                    Console.Write($"{i} - {output}");
                }

                // лог
                string m0 = messages[0];
                if (m0.Length > 76) m0 = m0.Substring(0, 76);
                string m1 = messages[1];
                if (m1.Length > 76) m1 = m1.Substring(0, 76);
                Console.SetCursorPosition(0, mapHeight);
                Console.Write(m0.PadRight(76));
                Console.SetCursorPosition(0, mapHeight + 1);
                Console.Write(m1.PadRight(76));

                Console.SetCursorPosition(0, hudPosition);
                Console.Write(new string(' ', 76));
                Console.SetCursorPosition(0, hudPosition);
                Console.WriteLine($" Здоровье:{playerHealth}/{maxHealth}  Голод:{eat}/{maxEat}  Золото:{gold} ");
                Console.SetCursorPosition(0, hudPosition + 1);
                Console.Write("====================================================================");

                // подсказка
                Console.SetCursorPosition(0, inputPosition);
                Console.Write(new string(' ', 76));
                Console.SetCursorPosition(0, inputPosition);
                Console.Write("W/A/S/D-ход 0-9-предмет F-атака Q-выход: ");

                // ВВОД
                var key = Console.ReadKey();
                int dirX = 0, dirY = 0;
                int inventoryOption = -1;

                // выход
                if (key.Key == ConsoleKey.Q || key.Key == ConsoleKey.Escape)
                {
                    Console.SetCursorPosition(0, inputPosition + 2);
                    Console.Write("Выход из игры...");
                    return;
                }
                else if (key.Key == ConsoleKey.D)
                {
                    if (posX >= mapGrid.GetLength(1) - 1) continue;
                    dirX = 1;
                }
                else if (key.Key == ConsoleKey.A)
                {
                    if (posX <= 0) continue;
                    dirX = -1;
                }
                else if (key.Key == ConsoleKey.W)
                {
                    if (posY <= 0) continue;
                    dirY = -1;
                }
                else if (key.Key == ConsoleKey.S)
                {
                    if (posY >= mapGrid.GetLength(0) - 1) continue;
                    dirY = 1;
                }
                // использование предмета цифрой 0-9
                else if (int.TryParse(key.KeyChar.ToString(), out inventoryOption))
                {
                    if (inventoryOption >= 0 && inventoryOption < inventory.Length &&
                        !string.IsNullOrWhiteSpace(inventory[inventoryOption]))
                    {
                        string[] info = inventory[inventoryOption].Split(';');
                        if (info.Length >= 4)
                        {
                            string itemName = info[0].Trim();
                            string itemType = info[1].Trim().ToLower();
                            int effect = 0;
                            int amount = 0;
                            int.TryParse(info[2].Trim(), out effect);
                            int.TryParse(info[3].Trim(), out amount);

                            amount--;
                            if (amount <= 0)
                            {
                                inventory[inventoryOption] = "";
                            }
                            else
                            {
                                info[3] = amount.ToString();
                                inventory[inventoryOption] = string.Join(";", info);
                            }

                            if (itemType == "еда")
                            {
                                eat += effect;
                                if (eat > maxEat) eat = maxEat;
                                messages[1] = messages[0];
                                messages[0] = $"Съедено: {itemName} (+{effect} голода)";
                            }
                            else if (itemType == "ресурс")
                            {
                                gold += effect;
                                messages[1] = messages[0];
                                messages[0] = $"Продано: {itemName} (+{effect} золота)";
                            }
                            else
                            {
                                messages[1] = messages[0];
                                messages[0] = $"Использовано: {itemName}";
                            }
                        }
                    }
                    continue;
                }
                // === ДОБАВЛЕНО: атака моба по F ===
                else if (key.Key == ConsoleKey.F)
                {
                    int targetMob = -1;
                    int[] adx = { 0, 1, -1, 0, 0 };
                    int[] ady = { 0, 0, 0, 1, -1 };

                    for (int d = 0; d < 5; d++)
                    {
                        int checkX = posX + adx[d];
                        int checkY = posY + ady[d];
                        if (checkX < 0 || checkX >= mapWidth || checkY < 0 || checkY >= mapHeight) continue;

                        for (int m = 0; m < skelletX.Length; m++)
                        {
                            if (mobAlive[m] && skelletX[m] == checkX && skelletY[m] == checkY)
                            {
                                targetMob = m;
                                break;
                            }
                        }
                        if (targetMob >= 0) break;
                    }

                    if (targetMob >= 0)
                    {
                        int damage = rnd.Next(3, 8);
                        mobHealth[targetMob] -= damage;
                        messages[1] = messages[0];
                        messages[0] = $"Атака! Моб -{damage} HP (осталось {Math.Max(0, mobHealth[targetMob])})";

                        if (mobHealth[targetMob] <= 0)
                        {
                            mobAlive[targetMob] = false;
                            int mobX = skelletX[targetMob];
                            int mobY = skelletY[targetMob];

                            if (!(mobX == posX && mobY == posY))
                            {
                                Console.SetCursorPosition(mobX, mobY);
                                Console.ForegroundColor = ConsoleColor.DarkGreen;
                                Console.Write(mapGrid[mobY, mobX]);
                                Console.ResetColor();
                            }

                            int reward = rnd.Next(5, 16);
                            gold += reward;
                            messages[1] = messages[0];
                            messages[0] = $"Моб повержен! +{reward} золота";
                        }
                    }
                    else
                    {
                        messages[1] = messages[0];
                        messages[0] = "Рядом нет моба для атаки";
                    }

                    continue;
                }
                else
                {
                    continue;
                }

                // ДВИЖЕНИЕ
                int oldX = posX, oldY = posY;
                posX += dirX;
                posY += dirY;

                // перерисовка старой позиции (что там на самом деле?)
                Console.SetCursorPosition(oldX, oldY);
                bool drewOld = false;

                for (int m = 0; m < skelletX.Length; m++)
                {
                    if (mobAlive[m] && skelletX[m] == oldX && skelletY[m] == oldY)
                    {
                        Console.ForegroundColor = ConsoleColor.DarkRed;
                        Console.Write('K');
                        Console.ResetColor();
                        drewOld = true;
                        break;
                    }
                }
                if (!drewOld)
                {
                    for (int b = 0; b < boxX.Length; b++)
                    {
                        if (boxAlive[b] && boxX[b] == oldX && boxY[b] == oldY)
                        {
                            Console.ForegroundColor = ConsoleColor.DarkBlue;
                            Console.Write('☐');
                            Console.ResetColor();
                            drewOld = true;
                            break;
                        }
                    }
                }
                if (!drewOld)
                {
                    Console.ForegroundColor = ConsoleColor.DarkGreen;
                    Console.Write(mapGrid[oldY, oldX]);
                    Console.ResetColor();
                }

                // новая позиция игрока
                Console.SetCursorPosition(posX, posY);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write('H');
                Console.ResetColor();

                // ГОЛОД
                turns++;
                if (turns % 3 == 0) eat = eat - 1;
                if (eat <= 0)
                {
                    Console.SetCursorPosition(0, inputPosition + 2);
                    Console.Write("Персонаж умер от голода.");
                    return;
                }

                // СТОЛКНОВЕНИЕ С МОБОМ
                for (int m = 0; m < skelletX.Length; m++)
                {
                    if (mobAlive[m] && posX == skelletX[m] && posY == skelletY[m])
                    {
                        int damage = rnd.Next(2, 6);
                        playerHealth -= damage;
                        messages[1] = messages[0];
                        messages[0] = $"Столкновение с мобом! -{damage} HP";
                        if (playerHealth <= 0)
                        {
                            playerHealth = 0;
                            Console.SetCursorPosition(0, inputPosition + 2);
                            Console.Write("Вы мертвы.");
                            return;
                        }
                        break;
                    }
                }

                // ПОДБОР СУНДУКА
                for (int b = 0; b < boxX.Length; b++)
                {
                    if (boxAlive[b] && posX == boxX[b] && posY == boxY[b])
                    {
                        boxAlive[b] = false;
                        int dropType = rnd.Next(1, 4);

                        switch (dropType)
                        {
                            case 1:
                            case 3:
                                {
                                    // ищем еду в базе
                                    string baseItem = itemsDatabase[rnd.Next(0, itemsDatabase.Length)];
                                    string[] baseParts = baseItem.Split(';');
                                    int safety = 0;
                                    while (baseParts.Length < 3 || baseParts[1].Trim().ToLower() != "еда")
                                    {
                                        if (safety++ > 20) break;
                                        baseItem = itemsDatabase[rnd.Next(0, itemsDatabase.Length)];
                                        baseParts = baseItem.Split(';');
                                    }

                                    string foodName = baseParts[0].Trim();
                                    int foodEffect = int.Parse(baseParts[2].Trim());
                                    int foodAmount = rnd.Next(3, 10);

                                    // ищем слот: существующий с таким же или свободный
                                    int targetSlot = -1;
                                    for (int i = 0; i < inventory.Length; i++)
                                    {
                                        if (string.IsNullOrWhiteSpace(inventory[i]))
                                        {
                                            targetSlot = i;
                                            break;
                                        }
                                        string[] existing = inventory[i].Split(';');
                                        if (existing.Length >= 4 &&
                                            existing[0].Trim() == foodName &&
                                            existing[1].Trim().ToLower() == "еда")
                                        {
                                            int cur = int.Parse(existing[3].Trim());
                                            existing[3] = (cur + foodAmount).ToString();
                                            inventory[i] = string.Join(";", existing);
                                            targetSlot = -2;
                                            break;
                                        }
                                    }

                                    if (targetSlot == -1)
                                    {
                                        messages[1] = messages[0];
                                        messages[0] = "Инвентарь полон!";
                                    }
                                    else if (targetSlot >= 0)
                                    {
                                        inventory[targetSlot] = $"{foodName};еда;{foodEffect};{foodAmount}";
                                        messages[1] = messages[0];
                                        messages[0] = $"Сундук: {foodName} x{foodAmount} → в инвентарь";
                                    }
                                    else
                                    {
                                        messages[1] = messages[0];
                                        messages[0] = $"Сундук: {foodName} x{foodAmount} → в инвентарь (сумма)";
                                    }

                                    if (dropType == 3)
                                    {
                                        int goldAdd = rnd.Next(3, 11);
                                        gold += goldAdd;
                                        messages[1] = messages[0];
                                        messages[0] = $"Сундук: {foodName} x{foodAmount} + золото +{goldAdd}";
                                    }
                                    break;
                                }
                            case 2:
                                {
                                    int goldAdd = rnd.Next(5, 21);
                                    gold += goldAdd;
                                    messages[1] = messages[0];
                                    messages[0] = $"Сундук: золото +{goldAdd}";
                                    break;
                                }
                        }
                    }
                }
            }
        }
    }
}
