using System;
using System.Collections.Generic;
using Server;
using Server.Items;
using Server.Mobiles;
using Server.Commands;

namespace Server.Custom
{
	// [dress -> cantadaki tum giyilebilir esyalari bir anda giydirir.
	public class DressCommand
	{
		public static void Initialize()
		{
			CommandSystem.Register( "dress", AccessLevel.Player, new CommandEventHandler( Dress_OnCommand ) );
		}

		[Usage( "dress" )]
		[Description( "Cantandaki tum giyilebilir esyalari giydirir." )]
		private static void Dress_OnCommand( CommandEventArgs e )
		{
			Mobile m = e.Mobile;

			if ( m == null || m.Backpack == null )
				return;

			int worn = 0;
			List<Item> items = new List<Item>( m.Backpack.Items );

			foreach ( Item item in items )
			{
				if ( IsWearableLayer( item.Layer ) && m.FindItemOnLayer( item.Layer ) == null )
				{
					if ( m.EquipItem( item ) )
						worn++;
				}
			}

			m.SendMessage( 0x40, "Giyildi: {0} parca.", worn );
		}

		private static bool IsWearableLayer( Layer layer )
		{
			switch ( layer )
			{
				case Layer.OneHanded:
				case Layer.TwoHanded:
				case Layer.Shoes:
				case Layer.Pants:
				case Layer.Shirt:
				case Layer.Helm:
				case Layer.Gloves:
				case Layer.Ring:
				case Layer.Talisman:
				case Layer.Neck:
				case Layer.Waist:
				case Layer.InnerTorso:
				case Layer.Bracelet:
				case Layer.MiddleTorso:
				case Layer.Earrings:
				case Layer.Arms:
				case Layer.Cloak:
				case Layer.OuterTorso:
				case Layer.OuterLegs:
				case Layer.InnerLegs:
					return true;
			}

			return false;
		}
	}
}
