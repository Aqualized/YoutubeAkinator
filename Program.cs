using System.Text.Json;

namespace YoutubeAkinator;

public class Node
{
    public int Id { get; set; }
    public string Text { get; set; }
    public Node? YesNode { get; set; }
    public Node? NoNode { get; set; }

    public Node(string text, int id, Node? yesNode, Node? noNode)
    {
        Text = text;
        Id = id;
        YesNode = yesNode;
        NoNode = noNode;
    }

    public bool IsLeaf => YesNode == null && NoNode == null;
}

public class YoutubeAkinator
{
    private const string DbPath = "Baza.json";
    private List<string> reasoningPath = new();

    public Node LoadOrCreateDefault()
    {
        if (File.Exists(DbPath))
        {
            string json = File.ReadAllText(DbPath);
            var root = JsonSerializer.Deserialize<Node>(json, new JsonSerializerOptions
            {
                IncludeFields = true,
                WriteIndented = true
            });
            if (root != null) return root;

            Console.WriteLine("Файл базы знаний повреждён. Создаю новую базу...");
        }

        var nodePewDiePie = new Node("PewDiePie", 3, null, null);
        var nodePenguinz0 = new Node("penguinz0", 4, null, null);
        var nodeDougDoug = new Node("DougDoug", 5, null, null);
        var nodeAppoh = new Node("Appoh", 6, null, null);
        var nodeNotGaming = new Node("Это не игровой YouTube-канал", 2, null, null);

        var nodeExperimentsQuestion = new Node(
            "Канал известен необычными экспериментами и челленджами с играми?",
            7, nodeDougDoug, nodeAppoh);

        var nodeSarcasticQuestion = new Node(
            "Канал известен саркастическим стилем комментариев?",
            8, nodePenguinz0, nodeExperimentsQuestion);

        var nodePopularQuestion = new Node(
            "Канал очень популярен (более 100 миллионов подписчиков)?",
            9, nodePewDiePie, nodeSarcasticQuestion);

        Node rootDefault = new Node("Это игровой YouTube-канал?", 1, nodePopularQuestion, nodeNotGaming);



        Save(rootDefault);
        return rootDefault;
    }

    private void Save(Node root)
    {
        var json = JsonSerializer.Serialize(root, new JsonSerializerOptions
        {
            IncludeFields = true,
            WriteIndented = true
        });

        File.WriteAllText(DbPath, json);
    }

    private void WaitEnter()
    {
        Console.WriteLine("\nНажмите Enter, чтобы вернуться в меню...");
        while (Console.ReadKey(true).Key != ConsoleKey.Enter) { }
    }

    private bool IsYes(string? input)
    {
        if (input == null) return false;
        string trimmed = input.Trim().ToLower();
        return trimmed == "д" || trimmed == "да" || trimmed == "y" || trimmed == "yes";
    }
    
    private bool IsNo(string? input)
    {
        if (input == null) return false;
        string trimmed = input.Trim().ToLower();
        return trimmed == "н" || trimmed == "нет" || trimmed == "n" || trimmed == "no";
    }

    public void ChooseMode(Node root)
    {
        while (true)
        {
            Console.Clear();
            Console.Write("Выберите режим:" +
                "\n1. Играть" +
                "\n2. Показать всю базу знаний" +
                "\n3. Показать конкретный элемент базы знаний" +
                "\n4. Закончить игру" +
                "\nВаш выбор:\t");
            var input = Console.ReadLine();
            if (input == "1")
            {
                Console.Clear();
                StartGame(root);
            }
            else if (input == "2")
            {
                Console.Clear();
                PrintKnowledgeBase(root);
            }
            else if (input == "3")
            {
                Console.Clear();
                PrintSpecificElement(root);
            }
            else if (input == "4")
            {
                Console.Clear();
                Console.WriteLine("До свидания!");
                break;
            }
        }
    }

    public void StartGame(Node root)
    {
        Console.WriteLine("Добро пожаловать в Акинатор по отгадыванию YouTube-каналов!");
        while (true)
        {
            Console.Write("Вы готовы начать? y/n: ");
            var input = Console.ReadLine();
            if (IsYes(input))
            {
                reasoningPath.Clear();
                var curNode = root;
                Console.WriteLine();

                while (!curNode.IsLeaf)
                {
                    Console.Write($"{curNode.Text} y/n: ");
                    input = Console.ReadLine();

                    if (IsYes(input))
                    {
                        reasoningPath.Add($"{curNode.Text} → ДА");
                        curNode = curNode.YesNode;
                    }
                    else if (IsNo(input))
                    {
                        reasoningPath.Add($"{curNode.Text} → НЕТ");
                        curNode = curNode.NoNode;
                    }
                    else
                    {
                        Console.WriteLine($"Неправильный ввод! Попробуйте снова.");
                    }
                }

                string finalQuestion = $"Отлично! Я отгадал! Вы загадали {curNode.Text}! Я прав? y/n: ";
                Console.WriteLine();
                Console.Write(finalQuestion);

                while (true)
                {
                    input = Console.ReadLine();
                    if (IsYes(input))
                    {
                        Console.WriteLine("Я сейчас плачу от радости!");

                        Console.Write("\nХочешь узнать, почему я сделал такой вывод? y/n: ");
                        var ans = Console.ReadLine();
                        if (IsYes(ans))
                        {
                            Console.WriteLine("\n=== Анализ моего решения ===");
                            foreach (var step in reasoningPath)
                                Console.WriteLine(step);
                            Console.WriteLine($"Следовательно: {curNode.Text}");
                        }

                        WaitEnter();
                        return;
                    }
                    else if (IsNo(input))
                    {
                        Console.Write("Какой правильный ответ? ");
                        string newAnswer = Console.ReadLine()?.Trim() ?? "";

                        Console.Write("Введите вопрос, который отличает ваш вариант от моего: ");
                        string newQuestion = Console.ReadLine()?.Trim() ?? "";

                        string branch;
                        string yesOrNoPrompt = $"Для ответа \"{newAnswer}\" правильный вариант — ДА или НЕТ? y/n: ";
                        while (true)
                        {
                            Console.Write(yesOrNoPrompt);
                            input = Console.ReadLine();
                            if (IsYes(input)) { branch = "yes"; break; }
                            else if (IsNo(input)) { branch = "no"; break; }
                            else
                            {
                                Console.WriteLine("Неправильный ввод! Попробуйте снова.");
                            }
                        }

                        int newId = GenerateNewId(root);
                        var newNode = new Node(newAnswer, newId, null, null);

                        int oldId = curNode.Id;
                        string oldText = curNode.Text;

                        curNode.Text = newQuestion;
                        curNode.YesNode = branch == "yes" ? newNode : new Node(oldText, oldId, null, null);
                        curNode.NoNode = branch == "no" ? newNode : new Node(oldText, oldId, null, null);

                        Save(root);
                        Console.WriteLine("\nСпасибо! Я обучился новому YouTube-каналу!");
                        WaitEnter();
                        return;
                    }
                    else
                    {
                        Console.WriteLine("Неправильный ввод! Попробуйте снова.");
                        Console.Write(finalQuestion);
                    }
                }
            }
            else if (IsNo(input))
            {
                WaitEnter();
                return;
            }
            else
            {
                Console.WriteLine("Неправильный ввод! Попробуйте снова.");
            }
        }
    }

    private int GenerateNewId(Node root)
    {
        int maxId = 0;
        void Traverse(Node n)
        {
            maxId = Math.Max(maxId, n.Id);
            if (n.YesNode != null) Traverse(n.YesNode);
            if (n.NoNode != null) Traverse(n.NoNode);
        }
        Traverse(root);
        return maxId + 1;
    }

    private void PrintKnowledgeBase(Node root)
    {
        Console.WriteLine("=== База знаний ===");
        PrintNodeRecursive(root, "", true, "");
        WaitEnter();
    }

    private void PrintNodeRecursive(Node node, string indent, bool isLast, string branchLabel)
    {
        bool isRoot = string.IsNullOrEmpty(indent);
        var connector = isRoot ? "" : (isLast ? "└─ " : "├─ ");
        var label = string.IsNullOrEmpty(branchLabel) ? "" : $"({branchLabel}) ";

        if (node.IsLeaf)
        {
            Console.WriteLine($"{indent}{connector}{label}[{node.Id}] Ответ: {node.Text}");
            return;
        }

        Console.WriteLine($"{indent}{connector}{label}[{node.Id}] Вопрос: {node.Text}");

        var childIndent = indent + (isLast ? "   " : "│  ");
        var children = new List<(Node node, string label)>();
        if (node.YesNode != null) children.Add((node.YesNode, "Да"));
        if (node.NoNode != null) children.Add((node.NoNode, "Нет"));

        for (int i = 0; i < children.Count; i++)
        {
            var child = children[i];
            PrintNodeRecursive(child.node, childIndent, i == children.Count - 1, child.label);
        }
    }

    private void PrintSpecificElement(Node root)
    {
        while (true)
        {
            Console.Write("Введите id элемента для поиска (или пусто для выхода):\t");
            var input = Console.ReadLine()?.Trim();

            if (string.IsNullOrEmpty(input)) return;

            if (!int.TryParse(input, out var id))
            {
                ClearLastLine();
                Console.Write("Неправильный ввод! ");
                continue;
            }

            var found = FindNodeById(root, id);
            if (found == null)
            {
                Console.WriteLine($"\nЭлемент с id {id} не найден в базе знаний.");
            }
            else
            {
                Console.WriteLine("\nНайден элемент:");
                Console.WriteLine($"Id: {found.Id}");
                Console.WriteLine($"Тип: {(found.IsLeaf ? "Ответ" : "Вопрос")}");
                Console.WriteLine($"Текст: {found.Text}");
                if (!found.IsLeaf)
                {
                    Console.WriteLine($"Да: {(found.YesNode != null ? $"[{found.YesNode.Id}] {found.YesNode.Text}" : "(нет)")}");
                    Console.WriteLine($"Нет: {(found.NoNode != null ? $"[{found.NoNode.Id}] {found.NoNode.Text}" : "(нет)")}");
                }
            }
            WaitEnter();
            return;
        }
    }

    private Node? FindNodeById(Node node, int id)
    {
        if (node.Id == id) return node;
        Node? found = null;
        if (node.YesNode != null) found = FindNodeById(node.YesNode, id);
        if (found == null && node.NoNode != null) found = FindNodeById(node.NoNode, id);
        return found;
    }

    private static void ClearLastLine()
    {
        int currentLineCursor = Console.CursorTop - 1;
        Console.SetCursorPosition(0, currentLineCursor);
        Console.Write(new string(' ', Console.WindowWidth));
        Console.SetCursorPosition(0, currentLineCursor);
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;
        
        YoutubeAkinator akinator = new YoutubeAkinator();
        Node root = akinator.LoadOrCreateDefault();
        akinator.ChooseMode(root);
    }
}
