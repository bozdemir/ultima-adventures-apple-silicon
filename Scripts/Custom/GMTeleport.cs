using System;
using Server;
using Server.Mobiles;
using Server.Commands;
using Server.Targeting;

namespace Server.Custom
{
	// [bring <isim>  -> oyuncuyu yanina isinlar (argumansiz: hedef sec)
	// [goto <isim>   -> oyuncunun yanina isinlanirsin
	public class GMTeleport
	{
		public static void Initialize()
		{
			CommandSystem.Register( "bring", AccessLevel.GameMaster, new CommandEventHandler( Bring_OnCommand ) );
			CommandSystem.Register( "goto",  AccessLevel.GameMaster, new CommandEventHandler( Goto_OnCommand ) );
		}

		[Usage( "bring <isim>" )]
		[Description( "Bir oyuncuyu yanina isinlar. Argumansiz: hedef sec." )]
		private static void Bring_OnCommand( CommandEventArgs e )
		{
			Mobile from = e.Mobile;

			if ( e.Arguments.Length > 0 )
			{
				Mobile t = FindPlayer( e.ArgString.Trim() );
				if ( t != null )
				{
					t.MoveToWorld( from.Location, from.Map );
					from.SendMessage( 0x40, "{0} yanina getirildi.", t.Name );
					t.SendMessage( 0x40, "Bir GM seni isinladi." );
				}
				else from.SendMessage( "Oyuncu bulunamadi: " + e.ArgString );
			}
			else
			{
				from.SendMessage( "Yanina getirilecegi hedefle." );
				from.BeginTarget( -1, false, TargetFlags.None, new TargetCallback( Bring_OnTarget ) );
			}
		}

		private static void Bring_OnTarget( Mobile from, object obj )
		{
			if ( obj is Mobile )
			{
				Mobile t = (Mobile)obj;
				t.MoveToWorld( from.Location, from.Map );
				from.SendMessage( 0x40, "{0} yanina getirildi.", t.Name );
			}
		}

		[Usage( "goto <isim>" )]
		[Description( "Bir oyuncunun yanina isinlanirsin." )]
		private static void Goto_OnCommand( CommandEventArgs e )
		{
			Mobile from = e.Mobile;

			if ( e.Arguments.Length == 0 ) { from.SendMessage( "Kullanim: [goto <isim>" ); return; }

			Mobile t = FindPlayer( e.ArgString.Trim() );
			if ( t != null )
			{
				from.MoveToWorld( t.Location, t.Map );
				from.SendMessage( 0x40, "{0} yanina gittin.", t.Name );
			}
			else from.SendMessage( "Oyuncu bulunamadi: " + e.ArgString );
		}

		private static Mobile FindPlayer( string name )
		{
			name = name.ToLower();

			foreach ( Mobile m in World.Mobiles.Values )
			{
				if ( m is PlayerMobile && m.Player )
				{
					if ( ( m.Name != null && m.Name.ToLower() == name ) ||
						 ( m.Account != null && m.Account.Username.ToLower() == name ) )
						return m;
				}
			}

			return null;
		}
	}
}
