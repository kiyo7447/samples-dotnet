using NLog;
using NLog.Targets;

namespace ConsoleApp_NLog
{
	class Program
	{
		/// <summary>引数にcodeを付けると、設定ファイルを使わずにコードで設定する。</summary>
		static void Main(string[] args)
		{
			if (args.Length > 0 && args[0] == "code")
			{
				ConfigureByCode();
			}
			else
			{
				ConfigureByFile();
			}

			var log = LogManager.GetCurrentClassLogger();
			log.Info("Hello World!");
			log.Debug("Starting up");
			log.Debug("Shutting down");

			// 終了する前に、たまっているログを書き出す。
			LogManager.Shutdown();
		}

		/// <summary>nlog.configファイルを使用してログの設定を行う。</summary>
		static void ConfigureByFile() =>
			LogManager.Setup().LoadConfigurationFromFile("nlog.config", optional: false);

		/// <summary>コードを使ってログの設定を行う。</summary>
		static void ConfigureByCode() =>
			LogManager.Setup().LoadConfiguration(builder =>
			{
				builder.ForLogger().FilterMinLevel(LogLevel.Debug).WriteTo(new ConsoleTarget("logconsole"));
				builder.ForLogger().FilterMinLevel(LogLevel.Debug).WriteTo(new FileTarget("logfile") { FileName = "logfile.txt" });
			});
	}
}
