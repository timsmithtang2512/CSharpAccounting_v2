/*
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Text_record_demo_v2
{
    class Program
    {
        static void Main(string[] args)
        {
        }
    }
}
*/

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace AccountingSystem
{
    class Program
    {
        static List<Transaction> transactions = new List<Transaction>();

        static void Main(string[] args)
        {
            Load();

            while (true)
            {
                Console.Clear();

                Console.WriteLine("===== 记账系统终结版 =====");
                Console.WriteLine("1. 添加记录");
                Console.WriteLine("2. 查看记录");
                Console.WriteLine("3. 查询分类");
                Console.WriteLine("4. 收支统计");
                Console.WriteLine("5. 金额排序");
                Console.WriteLine("6. 删除记录");
                Console.WriteLine("7. 导出CSV");
                Console.WriteLine("0. 退出");

                Console.Write("选择:");

                switch (Console.ReadLine())
                {
                    case "1":
                        Add();
                        break;

                    case "2":
                        ShowAll();
                        break;

                    case "3":
                        SearchCategory();
                        break;

                    case "4":
                        Statistics();
                        break;

                    case "5":
                        SortByAmount();
                        break;

                    case "6":
                        Delete();
                        break;

                    case "7":
                        ExportCsv();
                        break;

                    case "0":
                        Save();
                        return;
                }
            }
        }

        static void Add()
        {
            try
            {
                Transaction t = new Transaction();

                Console.Write("收入(1) 支出(2): ");

                string type = Console.ReadLine();

                t.Type = type == "1"
                    ? TransactionType.Income
                    : TransactionType.Expense;

                Console.Write("金额: ");
                t.Amount = decimal.Parse(Console.ReadLine());

                Console.Write("分类: ");
                t.Category = Console.ReadLine();

                Console.Write("备注: ");
                t.Remark = Console.ReadLine();

                t.Date = DateTime.Now;

                transactions.Add(t);

                Save();

                Console.WriteLine("添加成功");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            Console.ReadKey();
        }

        static void ShowAll()
        {
            Console.Clear();

            Console.WriteLine(
                "序号\t日期\t\t\t类型\t金额\t分类\t备注");

            for (int i = 0; i < transactions.Count; i++)
            {
                Transaction t = transactions[i];

                Console.WriteLine(
                    (i + 1) + "\t" +
                    t.Date.ToString("yyyy-MM-dd HH:mm") + "\t" +
                    t.Type + "\t" +
                    t.Amount + "\t" +
                    t.Category + "\t" +
                    t.Remark);
            }

            Console.ReadKey();
        }

        static void SearchCategory()
        {
            Console.Write("分类:");

            string category = Console.ReadLine();

            foreach (Transaction t in transactions)
            {
                if (t.Category == category)
                {
                    Console.WriteLine(
                        t.Date.ToString("yyyy-MM-dd") +
                        " " +
                        t.Amount +
                        " " +
                        t.Remark);
                }
            }

            Console.ReadKey();
        }

        static void Statistics()
        {
            decimal income =
                transactions
                .Where(t => t.Type == TransactionType.Income)
                .Sum(t => t.Amount);

            decimal expense =
                transactions
                .Where(t => t.Type == TransactionType.Expense)
                .Sum(t => t.Amount);

            Console.WriteLine();
            Console.WriteLine("总收入: " + income);
            Console.WriteLine("总支出: " + expense);
            Console.WriteLine("结余: " + (income - expense));

            Console.ReadKey();
        }

        static void SortByAmount()
        {
            transactions =
                transactions
                .OrderByDescending(t => t.Amount)
                .ToList();

            Console.WriteLine("已按金额降序排序");

            Console.ReadKey();
        }

        static void Delete()
        {
            ShowAll();

            Console.Write("删除序号:");

            int index =
                int.Parse(Console.ReadLine()) - 1;

            if (index >= 0 &&
                index < transactions.Count)
            {
                transactions.RemoveAt(index);

                Save();

                Console.WriteLine("删除成功");
            }

            Console.ReadKey();
        }

        static void Save()
        {
            List<string> lines =
                new List<string>();

            foreach (Transaction t in transactions)
            {
                lines.Add(
                    t.Date.ToString("o") + "," +
                    t.Type + "," +
                    t.Amount + "," +
                    t.Category + "," +
                    t.Remark);
            }

            File.WriteAllLines(
                "data.csv",
                lines.ToArray());
        }

        static void Load()
        {
            if (!File.Exists("data.csv"))
                return;

            string[] lines =
                File.ReadAllLines("data.csv");

            foreach (string line in lines)
            {
                string[] arr = line.Split(',');

                if (arr.Length < 5)
                    continue;

                Transaction t = new Transaction();

                t.Date =
                    DateTime.Parse(arr[0]);

                t.Type =
                    (TransactionType)
                    Enum.Parse(
                        typeof(TransactionType),
                        arr[1]);

                t.Amount =
                    decimal.Parse(arr[2]);

                t.Category = arr[3];

                t.Remark = arr[4];

                transactions.Add(t);
            }
        }

        static void ExportCsv()
        {
            File.Copy(
                "data.csv",
                "export.csv",
                true);

            Console.WriteLine(
                "已导出 export.csv");

            Console.ReadKey();
        }
    }
}