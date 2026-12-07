using System;
using System.Diagnostics;
using System.IO;

namespace RetroPass
{
	class UrlSchemeGenerator
	{
		public static string GetUrl(Game game)
		{
			string url = "";

			switch (game.GamePlatform.EmulatorType)
			{
				case Platform.EEmulatorType.retroarch:
					url = GetUrlRetroarch(game);
					break;
				case Platform.EEmulatorType.rgx:
					url = GetUrlRetrix(game);
					break;
				case Platform.EEmulatorType.citrara:
					url = GetUrlCitrara(game);
					break;
				case Platform.EEmulatorType.xbsx2:
					url = GetUrlXBSX2(game);
					break;
				case Platform.EEmulatorType.dolphin:
					url = GetUrlDolphin(game);
					break;
				case Platform.EEmulatorType.xenia:
					url = GetUrlXenia(game);
					break;
				case Platform.EEmulatorType.ppsspp:
					url = GetUrlPpsspp(game);
					break;
				case Platform.EEmulatorType.xeniacanary:
					url = GetUrlXeniaCanary(game);
					break;
				case Platform.EEmulatorType.duckstation:
					url = GetUrlDuckstation(game);
					break;
				case Platform.EEmulatorType.flycast:
					url = GetUrlFlycast(game);
					break;
				case Platform.EEmulatorType.edge:
					url = GetUrlEdge(game);
					break;
				case Platform.EEmulatorType.gamepass:
					url = GetUrlGamepass(game);
					break;
                case Platform.EEmulatorType.armsx:
					url = GetUrlArmsX(game);
					break;
                case Platform.EEmulatorType.panda:
                    url = GetUrlPanda(game);
					break;
                case Platform.EEmulatorType.supermodel:
                    url = GetUrlSupermodel(game);
                    break;
                case Platform.EEmulatorType.rpcs3:
                    url = GetUrlRpcs3(game);
                    break;
                default:
					break;
			}

			return url;
		}

		private static string GetUrlRetroarch(Game game)
		{
			string args = "cmd=" + "retroarch";
			args += " -L";
			args += " cores\\" + game.CoreName;
			args += " \"" + Uri.EscapeDataString(game.ApplicationPathFull) + "\"";
			args += "&launchOnExit=" + "retropass:";
			return game.GamePlatform.EmulatorType.ToString() + ":?" + args;
		}

		private static string GetUrlRetrix(Game game)
		{
			//retrix uses the same uri scheme syntax as retroarch
			string args = "cmd=" + "retroarch";
			args += " -L";
			args += " cores\\" + game.CoreName;
			args += " \"" + Uri.EscapeDataString(game.ApplicationPathFull) + "\"";
			args += " &launchOnExit=" + "retropass:";
			return game.GamePlatform.EmulatorType.ToString() + ":?" + args;
		}
		private static string GetUrlCitrara(Game game)
		{
			string args = "cmd=" + "citrara.exe";
			args += " \"" + Uri.EscapeDataString(game.ApplicationPathFull) + "\"";
			args += "&launchOnExit=" + "retropass:";
			return game.GamePlatform.EmulatorType.ToString() + ":?" + args;
		}

		private static string GetUrlXBSX2(Game game)
		{
			string args = "cmd=" + "xbsx2.exe";
			args += " \"" + Uri.EscapeDataString(game.ApplicationPathFull) + "\"";
			args += "&launchOnExit=" + "retropass:";
			return game.GamePlatform.EmulatorType.ToString() + ":?" + args;
		}

		private static string GetUrlDolphin(Game game)
		{
			string args = "cmd=" + "dolphin.exe";
			args += " \"" + Uri.EscapeDataString(game.ApplicationPathFull) + "\"";
			args += "&launchOnExit=" + "retropass:";
			return game.GamePlatform.EmulatorType.ToString() + ":?" + args;
		}

		private static string GetUrlXenia(Game game)
		{
			string args = "cmd=" + "xenia.exe";
			args += " \"" + Uri.EscapeDataString(game.ApplicationPathFull) + "\"";
			args += "&launchOnExit=" + "retropass:";
			return game.GamePlatform.EmulatorType.ToString() + ":?" + args;
		}

		private static string GetUrlXeniaCanary(Game game)
		{
			string args = "cmd=" + "xeniacanary.exe";
			args += " \"" + Uri.EscapeDataString(game.ApplicationPathFull) + "\"";
			args += "&launchOnExit=" + "retropass:";
			return game.GamePlatform.EmulatorType.ToString() + ":?" + args;
		}

		private static string GetUrlPpsspp(Game game)
		{
			string args = "cmd=" + "ppsspp.exe";
			args += " \"" + Uri.EscapeDataString(game.ApplicationPathFull) + "\"";
			args += "&launchOnExit=" + "retropass:";
			return game.GamePlatform.EmulatorType.ToString() + ":?" + args;
		}

		private static string GetUrlDuckstation(Game game)
		{
			string args = "cmd=" + "duckstation.exe";
			args += " \"" + Uri.EscapeDataString(game.ApplicationPathFull) + "\"";
			args += "&launchOnExit=" + "retropass:";
			return game.GamePlatform.EmulatorType.ToString() + ":?" + args;
		}

		private static string GetUrlFlycast(Game game)
		{
			string args = "cmd=" + "flycast.exe";
			args += " \"" + Uri.EscapeDataString(game.ApplicationPathFull) + "\"";
			args += "&launchOnExit=" + "retropass:";
			return game.GamePlatform.EmulatorType.ToString() + ":?" + args;
		}

		private static string GetUrlArmsX(Game game)
		{
			string args = "cmd=" + "armsx.exe";
			args += " \"" + Uri.EscapeDataString(game.ApplicationPathFull) + "\"";
			args += "&launchOnExit=" + "retropass:";
			return game.GamePlatform.EmulatorType.ToString() + ":?" + args;
		}

		private static string GetUrlPanda(Game game)
		{
			string args = "cmd=" + "Alber.exe";
			args += " \"" + Uri.EscapeDataString(game.ApplicationPathFull) + "\"";
			args += "&launchOnExit=" + "retropass:";
			return game.GamePlatform.EmulatorType.ToString() + ":?" + args;
		}

        private static string GetUrlSupermodel(Game game)
        {
            string args = "cmd=" + "supermodel.exe";
            args += " \"" + Uri.EscapeDataString(game.ApplicationPathFull) + "\"";
            args += "&launchOnExit=" + "retropass:";
            return game.GamePlatform.EmulatorType.ToString() + ":?" + args;
        }

        // RPCS3 for Xbox (rpcs3-xbox with launch links): the game is an .iso, or a game folder's
        // EBOOT.BIN or PARAM.SFO (a file: StartContent opens it before launching).
        private static string GetUrlRpcs3(Game game)
        {
            string args = "cmd=" + "rpcs3.exe";
            args += " \"" + Uri.EscapeDataString(game.ApplicationPathFull) + "\"";
            args += "&launchOnExit=" + "retropass:";
            return game.GamePlatform.EmulatorType.ToString() + ":?" + args;
        }

        public static string GetUrlGamepass(Game game)
		{
			if (game == null || string.IsNullOrEmpty(game.ApplicationPathFull))
			{
				return null;
			}

			if (!File.Exists(game.ApplicationPathFull) || !game.ApplicationPathFull.EndsWith(".txt", StringComparison.OrdinalIgnoreCase))
			{
				return null;
			}

			try
			{
				string urlContent = File.ReadAllText(game.ApplicationPathFull).Trim();
				return string.IsNullOrEmpty(urlContent) ? null : $"gamepass:{urlContent}";
			}
			catch
			{
				return null;
			}
		}

        public static string GetUrlEdge(Game game)
        {
            if (game == null || string.IsNullOrEmpty(game.ApplicationPathFull))
            {
                return null;
            }

            if (!File.Exists(game.ApplicationPathFull) || !game.ApplicationPathFull.EndsWith(".txt", StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }

            try
            {
                string urlContent = File.ReadAllText(game.ApplicationPathFull).Trim();
                return string.IsNullOrEmpty(urlContent) ? null : $"microsoft-edge:{urlContent}";
            }
            catch
            {
                return null;
            }
        }

        public static string GetUrlPorts(Game game)
        {
            if (game == null || string.IsNullOrEmpty(game.ApplicationPathFull))
            {
                return null;
            }

            if (!File.Exists(game.ApplicationPathFull) || !game.ApplicationPathFull.EndsWith(".txt", StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }

            try
            {
                string urlContent = File.ReadAllText(game.ApplicationPathFull).Trim();
                return string.IsNullOrEmpty(urlContent) ? null : urlContent;
            }
            catch
            {
                return null;
            }
        }
    }
}
