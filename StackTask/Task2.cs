using System.Text;

namespace StackTask;

internal static class Task2
    {
        public static void Run()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("=== Завдання 2: Обхід бінарного дерева (Inorder Traversal) ===");
            Console.WriteLine("Введіть вузли дерева у рівневому порядку (через пробіл, використовуйте 'null' для відсутніх):");
            Console.WriteLine("Наприклад: 1 null 2 3");

            string line = Console.ReadLine();
            TreeNode root = BuildTreeFromLevelOrder(line);

            List<int> result = InorderTraversal(root);

            Console.WriteLine("Inorder обхід:");
            Console.WriteLine("[ " + string.Join(", ", result) + " ]");
        }

     
        public static List<int> InorderTraversal(TreeNode root)
        {
            List<int> result = new List<int>();
            Stack<TreeNode> stack = new Stack<TreeNode>();
            TreeNode current = root;

            while (current != null || stack.Count > 0)
            {
               
                while (current != null)
                {
                    stack.Push(current);
                    current = current.left;
                }

               
                current = stack.Pop();
                result.Add(current.val);

               
                current = current.right;
            }

            return result;
        }

      
        private static TreeNode BuildTreeFromLevelOrder(string line)
        {
            if (string.IsNullOrWhiteSpace(line))
                return null;

            string[] parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0 || IsNullToken(parts[0]))
                return null;

            TreeNode root = new TreeNode(int.Parse(parts[0]));
            Queue<TreeNode> queue = new Queue<TreeNode>();
            queue.Enqueue(root);

            int i = 1;
            while (queue.Count > 0 && i < parts.Length)
            {
                TreeNode current = queue.Dequeue();

                
                if (i < parts.Length && !IsNullToken(parts[i]))
                {
                    current.left = new TreeNode(int.Parse(parts[i]));
                    queue.Enqueue(current.left);
                }
                i++;

               
                if (i < parts.Length && !IsNullToken(parts[i]))
                {
                    current.right = new TreeNode(int.Parse(parts[i]));
                    queue.Enqueue(current.right);
                }
                i++;
            }

            return root;
        }

        private static bool IsNullToken(string s)
        {
            return s.Equals("null", StringComparison.OrdinalIgnoreCase);
        }
    }

   
    public class TreeNode
    {
        public int val;
        public TreeNode left;
        public TreeNode right;
        public TreeNode(int val = 0, TreeNode left = null, TreeNode right = null)
        {
            this.val = val;
            this.left = left;
            this.right = right;
        }
    }