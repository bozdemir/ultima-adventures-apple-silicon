using System;
using System.Collections.Generic;
using Server;
using Server.Items;
using Server.Mobiles;
using Server.Commands;
using Server.Engines.CannedEvil;

namespace Server.Misc
{
	// Sadece 'burak' hesabi: GameMaster + blessed mage kit + banka tasma duzeltme.
	public class StarterMageKit
	{
		private const string RING_NAME = "Mage Ring of Infinite Reagents";

		public static void Initialize()
		{
			EventSink.Login += new LoginEventHandler( OnLogin );

			// ACILISTA (oyuncu baglanmadan once) burak'in bankasini temizle - tasmayi onler
			try
			{
				foreach ( Mobile mob in World.Mobiles.Values )
				{
					if ( mob is PlayerMobile && mob.Account != null && mob.Account.Username == "burak" )
					{
						CleanBank( mob );
						break;
					}
				}
			}
			catch { }
		}

		// Bankadaki tum altin/cekleri tek bank check'e toplar (container packet tasmasini cozer)
		private static void CleanBank( Mobile m )
		{
			Container bank = m.BankBox;
			if ( bank == null )
				return;

			List<Item> money = new List<Item>();
			long total = 0;

			foreach ( Item it in bank.Items )
			{
				if ( it is Gold ) { total += ((Gold)it).Amount; money.Add( it ); }
				else if ( it is BankCheck ) { total += ((BankCheck)it).Worth; money.Add( it ); }
			}

			if ( money.Count > 3 )
			{
				for ( int i = 0; i < money.Count; i++ )
					money[i].Delete();

				if ( total > 1000000000 ) total = 1000000000;
				if ( total > 0 )
					bank.DropItem( new BankCheck( (int) total ) );
			}
		}

		private static bool HasType( Mobile m, Type t )
		{
			if ( m.Backpack != null && m.Backpack.FindItemByType( t ) != null )
				return true;
			foreach ( Item it in m.Items )
				if ( t.IsInstanceOfType( it ) )
					return true;
			return false;
		}

		private static bool HasNamed( Mobile m, string name )
		{
			if ( m.Backpack != null )
				foreach ( Item it in m.Backpack.Items )
					if ( it.Name == name )
						return true;
			foreach ( Item it in m.Items )
				if ( it.Name == name )
					return true;
			return false;
		}

		private static void OnLogin( LoginEventArgs args )
		{
			Mobile m = args.Mobile;

			if ( m == null )
				return;

			if ( m.Account == null || m.Account.Username != "burak" )
				return;

			// Backpack kazara silindiyse yenisini yarat (kurtarma) - sonra blessed setler otomatik dolar
			if ( m.Backpack == null )
			{
				Backpack pack = new Backpack();
				pack.Movable = false;
				m.AddItem( pack );
				m.SendMessage( 0x40, "Backpack bulunamadi - yenisi olusturuldu." );
			}

			if ( m.AccessLevel != AccessLevel.GameMaster )
			{
				m.AccessLevel = AccessLevel.GameMaster;
				m.SendMessage( 0x40, "GM yetkisi aktif. Komutlar: [res (kendine tikla), sonra [invul (kendine tikla)." );
			}

			CleanBank( m );

			bool gave = false;

			// --- Dolu spellbook (blessed) ---
			Item bookItem = m.Backpack.FindItemByType( typeof( Spellbook ) );
			if ( bookItem == null )
				foreach ( Item it in m.Items )
					if ( it is Spellbook ) { bookItem = it; break; }

			if ( bookItem is Spellbook )
			{
				Spellbook sb = (Spellbook)bookItem;
				if ( sb.Content != ulong.MaxValue || sb.LootType != LootType.Blessed )
				{
					sb.Content = ulong.MaxValue;
					sb.LootType = LootType.Blessed;
					gave = true;
				}
			}
			else
			{
				Spellbook sb = new Spellbook( ulong.MaxValue );
				sb.LootType = LootType.Blessed;
				m.Backpack.DropItem( sb );
				gave = true;
			}

			// --- Travel runebook (blessed) ---
			if ( !HasType( m, typeof( Runebook ) ) )
			{
				Runebook rb = new Runebook();
				rb.Name = "Travel Runebook";
				rb.LootType = LootType.Blessed;

				int bankZ = Map.Malas.GetAverageZ( 2048, 1345 );

				rb.Entries.Add( new RunebookEntry( new Point3D( 2048, 1345, bankZ ), Map.Malas, "Umbra Bank", null ) );
				rb.Entries.Add( new RunebookEntry( new Point3D( 1997, 1386, -85 ), Map.Malas, "Umbra Moongate", null ) );
				rb.Entries.Add( new RunebookEntry( new Point3D( 1941, 1321, -88 ), Map.Malas, "Umbra Bridge", null ) );
				rb.Entries.Add( new RunebookEntry( new Point3D( 1992, 1326, -90 ), Map.Malas, "Critter Pens", null ) );

				m.Backpack.DropItem( rb );
				gave = true;
			}

			// --- Su surahisi (blessed) ---
			if ( !HasType( m, typeof( Pitcher ) ) )
			{
				Pitcher water = new Pitcher( BeverageType.Water );
				water.Quantity = water.MaxQuantity;
				water.LootType = LootType.Blessed;
				m.Backpack.DropItem( water );
				gave = true;
			}

			// --- %100 LRC yuzuk (blessed) ---
			if ( !HasNamed( m, RING_NAME ) )
			{
				GoldRing ring = new GoldRing();
				ring.Name = RING_NAME;
				ring.Attributes.LowerRegCost = 100;
				ring.LootType = LootType.Blessed;
				m.Backpack.DropItem( ring );
				gave = true;
			}

			// --- Kral Mage Robe (blessed) ---
			if ( !HasNamed( m, "Kral Mage Robe" ) )
			{
				m.Backpack.DropItem( new KralMageRobe() );
				gave = true;
			}

			// --- Champion Spawns runebook (blessed) - tum aktif/pasif champ spawn lokasyonlari ---
			if ( !HasNamed( m, "Champion Spawns" ) )
			{
				List<ChampionSpawn> spawns = new List<ChampionSpawn>();
				foreach ( Item it in World.Items.Values )
					if ( it is ChampionSpawn )
						spawns.Add( (ChampionSpawn)it );

				if ( spawns.Count > 0 )
				{
					Runebook cb = new Runebook();
					cb.Name = "Champion Spawns";
					cb.LootType = LootType.Blessed;

					foreach ( ChampionSpawn cs in spawns )
					{
						if ( cb.Entries.Count >= 16 )
							break;
						if ( cs.Map == null || cs.Map == Map.Internal )
							continue;

						string desc = cs.Type.ToString();
						if ( cs.Active ) desc += " *";
						cb.Entries.Add( new RunebookEntry( new Point3D( cs.X, cs.Y, cs.Z ), cs.Map, desc, null ) );
					}

					m.Backpack.DropItem( cb );
					m.SendMessage( 0x40, "Champion Spawns runebook eklendi ({0} lokasyon).", cb.Entries.Count );
					gave = true;
				}
			}

			if ( gave )
				m.SendMessage( 0x40, "Mage seti hazir: dolu spellbook, travel runebook, su surahisi, %100 LRC yuzuk ve Kral Mage Robe - hepsi blessed." );
		}
	}
}
