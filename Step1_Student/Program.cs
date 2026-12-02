using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Security.AccessControl;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Step1_Student
{
	internal class Program
	{
		private static string file = Environment.CurrentDirectory + "\\students.json";
		private static List<Student> students;
		static async Task Main(string[] args)
		{
			try
			{
				Console.WriteLine("欢迎使用学生成绩管理系统！");
				Console.WriteLine("list：显示所有学生" + Environment.NewLine +
					"sort：按成绩降序排列" + Environment.NewLine +
					"group：按班级分组，显示每个班级的平均分" + Environment.NewLine +
					"top：显示成绩前N名的学生" + Environment.NewLine +
					"load：读取学生信息表" + Environment.NewLine +
					"exit：退出程序");
				while (true)
				{
					try
					{
						InputCommand input = CommandParser.ParseCommandType(Console.ReadLine());
						switch (input.Command)
						{
							case CommandTypeEnum.list:
								List();
								break;
							case CommandTypeEnum.sort:
								Sort();
								break;
							case CommandTypeEnum.group:
								Group();
								break;
							case CommandTypeEnum.top:
								Top((int)input.Arg);
								break;
							case CommandTypeEnum.load:
								students = await StudentsLoader.Load(file);
								Console.WriteLine("加载完成");
								break;
							case CommandTypeEnum.test:
								Test();
								break;
							case CommandTypeEnum.exit:
								throw new ExitCommandException();
						}
					}
					catch (ExitCommandException)
					{
						Environment.ExitCode = 0;
						return;
					}
					catch (JsonException)
					{
						Console.WriteLine("JSON文件加载失败，请检查：文件内容是否正确、是否拥有访问权限");
					}
					catch (Exception ex) 
					{
						Console.WriteLine(ex);
					}
				}
			}
			catch (Exception)
			{
				Environment.ExitCode = 1;
			}
		}
		private static void List()
		{
			if (students != null)
			{
				foreach (var item in students)
				{
					Console.WriteLine(item);
				}
			}
			else
			{
				Console.WriteLine("请先使用 load 命令加载数据。");
			}
		}
		private static void Sort()
		{
			if (students != null)
			{
				var list = students.OrderByDescending(x => x.Score);
				foreach(var item in list)
				{
					Console.WriteLine(item);
				}
			}
			else
			{
				Console.WriteLine("请先使用 load 命令加载数据。");
			}
		}
		private static void Group() 
		{ 
			if(students != null)
			{
				var result = students.GroupBy(x => x.ClassName).Select(g => new { ClassName = g.Key, Avg = g.Average(o => o.Score) });
				foreach (var item in result)
				{
					Console.WriteLine($"班级：{item.ClassName}\t平均分：{item.Avg:F2}");
				}
			}
			else
			{
				Console.WriteLine("请先使用 load 命令加载数据。");
			}
		}
		private static void Top(int num)
		{
			if (students != null)
			{
				var list = students.OrderByDescending(x => x.Score).Take(num);
				foreach(var item in list)
				{
					Console.WriteLine(item);
				}
			}
			else
			{
				Console.WriteLine("请先使用 load 命令加载数据。");
			}
		}
		private static void Test()
		{
			Console.WriteLine("这是一条测试信息。");
		}
	}
	public class Student
	{
		public string Name { get; set; }
		public string ClassName {  get; set; }
		public int Score { get; set; }
		public override string ToString()
		{
			return String.Format("姓名：{0}\t班级：{1}\t分数：{2}",Name,ClassName,Score);
		}
	}
	public enum CommandTypeEnum
	{
		list,
		sort,
		group,
		top,
		load,
		test,
		exit
	}
	public class ExitCommandException : Exception
	{
		public ExitCommandException():base("程序退出")
		{

		}
	}
	public static class StudentsLoader
	{
		public static async Task<List<Student>> Load(string file) {
			List<Student> result;
			using (var fs = new FileStream(file,FileMode.Open,FileAccess.Read,FileShare.ReadWrite))
			{
				result = await JsonSerializer.DeserializeAsync<List<Student>>(fs)??new List<Student>();
			}
			await Task.Delay(3000);
			return result;
		}
	}
	public class InputCommand
	{
		public CommandTypeEnum Command {  get; set; }
		public object Arg { get; set; }
		public InputCommand()
		{

		}
		public InputCommand(CommandTypeEnum commandType,object arg = null)
		{
			Command = commandType;
			Arg = arg;
		}
	}
	public static class CommandParser
	{
		public static InputCommand ParseCommandType(string input)
		{
			if (string.IsNullOrWhiteSpace(input))
				throw new ArgumentException("非法输入命令");
			input = input.Trim();
			string[] parts = input.Split(' ');
			switch (parts[0])
			{
				case "list":
					return new InputCommand(CommandTypeEnum.list);
				case "sort":
					return new InputCommand(CommandTypeEnum.sort);
				case "group":
					return new InputCommand(CommandTypeEnum.group);
				case "top":
					if (parts.Length < 2)
						throw new ArgumentException("缺少必要参数");
					if (!int.TryParse(parts[1], out var num) || num < 1)
						throw new ArgumentException("参数类型错误");
					return new InputCommand(CommandTypeEnum.top,num);
				case "load":
					return new InputCommand(CommandTypeEnum.load);
				case "exit":
					return new InputCommand(CommandTypeEnum.exit);
				case "test":
					return new InputCommand(CommandTypeEnum.test);
				default:
					throw new ArgumentException("非法的输入命令");
			}
		}
	}
}
