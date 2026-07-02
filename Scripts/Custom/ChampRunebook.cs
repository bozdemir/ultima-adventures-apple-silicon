using System;
using System.IO;
using System.Text;
using System.Collections.Generic;
using Server;
using Server.Items;
using Server.Mobiles;
using Server.Engines.CannedEvil;

namespace Server.Custom
{
	// Acilista tum ChampionSpawn'lari bulur, lokasyonlarini dosyaya doker
	// ve burak'in cantasina "Champion Spawns" adli bir runebook birakir (idempotent).
	public class ChampRunebook
	{
		private const string OUT = "/Users/Burak/UltimaAdventures/champ-spawns.txt";
		private const string BOOK_NAME = "Champion Spawns";

		public static void Initialize()
		{
			try
			{
				List<ChampionSpawn> spawns = new List<ChampionSpawn>();
				foreach ( Item it in World.Items.Values )
					if ( it is ChampionSpawn )
						spawns.Add( (ChampionSpawn)it );

				// --- dosyaya dok ---
				StringBuilder sb = new StringBuilder();
				sb.AppendLine( String.Format( "=== {0} CHAMPION SPAWN ===", spawns.Count ) );
				foreach ( ChampionSpawn cs in spawns )
					sb.AppendLine( String.Format( "{0}  Active={1}  Map={2}  ({3},{4},{5})  Level={6}",
						cs.Type, cs.Active, ( cs.Map == null ? "null" : cs.Map.Name ), cs.X, cs.Y, cs.Z, cs.Level ) );
				File.WriteAllText( OUT, sb.ToString() );
				// NOT: Runebook'u burak'in cantasina ekleme isi StarterMageKit.OnLogin'e tasindi
				// (offline mobile yerine login olan gercek karaktere isliyor). Burasi sadece dosya dokumu.
			}
			catch ( Exception e )
			{
				try { File.WriteAllText( OUT, "ERR: " + e ); } catch { }
			}
		}
	}
}
