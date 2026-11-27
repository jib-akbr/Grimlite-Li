using Grimoire.Networking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Grimoire.Botting.Commands.Misc
{
	public class CmdBackgroundPacket : IBotCommand
	{
		public Action ActionW { get; set; }
		public string Label { get; set; }
		public string Packet { get; set; }
		public int Delay { get; set; } = 500;

		public async Task Execute(IBotEngine instance)
		{
			//what?
		}

		public enum Action
		{
			ADD,
			STOP
		}

		public override string ToString()
		{
			string text = "";
			switch (ActionW)
			{
				case Action.ADD:
					text = $"Spammer [ADD]: {Label}";
					break;
				case Action.STOP:
					text = $"Spammer [STOP]: {Label}";
					break;
			}
			return text;
		}
	}
	
	public class CmdBackgroundPacket2 : IBotCommand
	{
		public Action ActionW { get; set; }
		public string Label { get; set; }
		public string Packet { get; set; }
		public int Delay { get; set; } = 500;
	
		private static readonly Dictionary<string, CancellationTokenSource> _spammers =
			new Dictionary<string, CancellationTokenSource>();
	
		public enum Action
		{
			ADD,
			STOP
		}
	
		public async Task Execute(IBotEngine instance)
		{
			string _packet = instance.ResolveVars(Packet);
	
			switch (ActionW)
			{
				case Action.ADD:
					Start(Label,_packet);
					break;
	
				case Action.STOP:
					StopAll();
					break;
			}
	
			await Task.CompletedTask;
		}
	
		private void Start(string label, string packet)
		{
			if (_spammers.ContainsKey(label))
				return;
	
			var cts = new CancellationTokenSource();
			_spammers.Add(label, cts);
	
			_ = Task.Run(async () =>
			{
				try
				{
					while (!cts.Token.IsCancellationRequested)
					{
						await Proxy.Instance.SendToServer(packet);
	
						await Task.Delay(Delay, cts.Token);
					}
				}
				catch (OperationCanceledException)
				{
					// Spammer dihentikan
				}
				finally
				{
					if (_spammers.TryGetValue(label, out var current) && current == cts)
					{
						_spammers.Remove(label);
					}
	
					cts.Dispose();
				}
			});
		}
	
		//private static void Stop(string label)
		//{
		//	if (_spammers.TryGetValue(label, out var cts))
		//		cts.Cancel();
		//}

		public static void StopAll()
		{
			foreach (var cts in _spammers.Values.ToList())
				cts.Cancel();
	
			_spammers.Clear();
		}
	
		public override string ToString()
		{
			string desc;
			switch (ActionW)
			{
				case Action.ADD:
					desc = "[Add]"; 
					break;
				case Action.STOP:
				default:
					desc = "[Stop All]"; 
					break;
			}
			return $"Spammer {desc}: {Label}";
			//Action.ADD ? "[ADD]" : "[STOP]";
			//{
			//	Action.ADD => $"Spammer [ADD]: {Label}",
			//	Action.STOP => $"Spammer [STOP]: {Label}",
			//	_ => "Spammer"
			//};
		}
	}
}
