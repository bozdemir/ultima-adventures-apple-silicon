using System;
using System.IO;
using System.Text;
using Server;
using Server.Items;
using Server.Mobiles;

namespace Server.Custom
{
	// Acilista burak'in karakterini /Users/Burak/UltimaAdventures/burak-dump.txt'ye doker.
	public class CharDump
	{
		private const string OUT = "/Users/Burak/UltimaAdventures/burak-dump.txt";

		public static void Initialize()
		{
			try
			{
				foreach ( Mobile m in World.Mobiles.Values )
				{
					if ( m is PlayerMobile && m.Account != null && m.Account.Username == "burak" )
					{
						Dump( (PlayerMobile)m );
						return;
					}
				}
				File.WriteAllText( OUT, "burak mobile bulunamadi" );
			}
			catch ( Exception e )
			{
				try { File.WriteAllText( OUT, "ERR: " + e ); } catch { }
			}
		}

		private static void Dump( PlayerMobile m )
		{
			StringBuilder sb = new StringBuilder();
			sb.AppendLine( "=== BURAK ===" );
			sb.AppendLine( String.Format( "AccessLevel={0}  Str={1} Dex={2} Int={3}  Hits={4}/{5} Mana={6}/{7}",
				m.AccessLevel, m.RawStr, m.RawDex, m.RawInt, m.Hits, m.HitsMax, m.Mana, m.ManaMax ) );

			sb.AppendLine( "--- Skills (>0) ---" );
			for ( int i = 0; i < m.Skills.Length; i++ )
			{
				Skill sk = m.Skills[i];
				if ( sk.Base > 0 )
					sb.AppendLine( String.Format( "{0} = {1:0.0}", sk.Name, sk.Base ) );
			}

			sb.AppendLine( "--- Equipped ---" );
			foreach ( Item it in m.Items )
			{
				sb.AppendLine( String.Format( "[{0}] {1}  ({2})", it.Layer, ( it.Name == null ? "-" : it.Name ), it.GetType().Name ) );

				if ( it is BaseWeapon )
				{
					BaseWeapon w = (BaseWeapon)it;
					sb.AppendLine( String.Format( "    Slayer={0}  Slayer2={1}", w.Slayer, w.Slayer2 ) );
					sb.AppendLine( String.Format( "    Dmg={0}-{1}  BaseSpeed={2}  DamageLevel={3}", w.MinDamage, w.MaxDamage, w.Speed, w.DamageLevel ) );
					sb.AppendLine( String.Format( "    GERCEK SwingDelay={0:0.00}s  SSI(WeaponSpeed)={1}%  DI(WeaponDamage)={2}%  HCI={3}%  DCI={4}%",
						w.GetDelay( m ).TotalSeconds, w.Attributes.WeaponSpeed, w.Attributes.WeaponDamage, w.Attributes.AttackChance, w.Attributes.DefendChance ) );
					sb.AppendLine( String.Format( "    AoE(alan): Phys={0} Fire={1} Cold={2} Poison={3} Energy={4}",
						w.WeaponAttributes.HitPhysicalArea, w.WeaponAttributes.HitFireArea, w.WeaponAttributes.HitColdArea, w.WeaponAttributes.HitPoisonArea, w.WeaponAttributes.HitEnergyArea ) );
					sb.AppendLine( String.Format( "    OnHit: Lightning={0} Fireball={1} Harm={2} MagicArrow={3} Dispel={4}",
						w.WeaponAttributes.HitLightning, w.WeaponAttributes.HitFireball, w.WeaponAttributes.HitHarm, w.WeaponAttributes.HitMagicArrow, w.WeaponAttributes.HitDispel ) );
					sb.AppendLine( String.Format( "    Leech: Hits={0} Mana={1} Stam={2}  LowerAtk={3} LowerDef={4}  UseBestSkill={5} MageWeapon={6}",
						w.WeaponAttributes.HitLeechHits, w.WeaponAttributes.HitLeechMana, w.WeaponAttributes.HitLeechStam, w.WeaponAttributes.HitLowerAttack, w.WeaponAttributes.HitLowerDefend, w.WeaponAttributes.UseBestSkill, w.WeaponAttributes.MageWeapon ) );
				}
			}

			sb.AppendLine( "--- Stabled Pets ---" );
			try {
				foreach ( Mobile pet in m.Stabled )
					sb.AppendLine( String.Format( "STABLED: {0} ({1})  Bonded={2}", ( pet.Name == null ? "-" : pet.Name ), pet.GetType().Name, ( pet is BaseCreature ? ((BaseCreature)pet).IsBonded : false ) ) );
			} catch ( Exception ex ) { sb.AppendLine( "stable err: " + ex.Message ); }

			sb.AppendLine( "--- Controlled Pets in World ---" );
			int petc = 0;
			foreach ( Mobile mob in World.Mobiles.Values )
			{
				if ( mob is BaseCreature )
				{
					BaseCreature bc = (BaseCreature)mob;
					if ( bc.Controlled && bc.ControlMaster == m )
					{
						petc++;
						sb.AppendLine( String.Format( "WORLD: {0} ({1}) @ {2} {3}  Bonded={4}", ( bc.Name == null ? "-" : bc.Name ), bc.GetType().Name, bc.Location, bc.Map, bc.IsBonded ) );
					}
				}
			}
			sb.AppendLine( "TOTAL controlled-in-world pets = " + petc );

			File.WriteAllText( OUT, sb.ToString() );
		}
	}
}
