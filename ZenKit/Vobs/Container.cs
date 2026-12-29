using System;
using System.Collections.Generic;

namespace ZenKit.Vobs
{
	public interface IContainer : IInteractiveObject
	{
		bool IsLocked { get; set; }
		string Key { get; set; }
		string PickString { get; set; }
		string Contents { get; set; }
		int ItemCount { get; }
		List<IItem> Items { get; }
		void AddItem(Item item);
		void RemoveItem(int i);
		int GetPackedItemCount();
		PackedItem GetPackedItem(int i);
		List<PackedItem> GetPackedItems();
		void ClearPackedItems();
		void RemovePackedItem(int i);
		void SetPackedItem(int i, PackedItem item);
		void AddPackedItem(PackedItem item);
	}

	public class Container : InteractiveObject, IContainer
	{
		public Container() : base(Native.ZkVirtualObject_new(VirtualObjectType.oCMobContainer))
		{
		}

		public Container(Read buf, GameVersion version) : base(Native.ZkContainer_load(buf.Handle, version))
		{
			if (Handle == UIntPtr.Zero) throw new Exception("Failed to load Container vob");
		}

		public Container(string path, GameVersion version) : base(Native.ZkContainer_loadPath(path, version))
		{
			if (Handle == UIntPtr.Zero) throw new Exception("Failed to load Container vob");
		}

		internal Container(UIntPtr handle) : base(handle)
		{
		}

		public bool IsLocked
		{
			get => Native.ZkContainer_getIsLocked(Handle);
			set => Native.ZkContainer_setIsLocked(Handle, value);
		}

		public string Key
		{
			get => Native.ZkContainer_getKey(Handle).MarshalAsString() ?? string.Empty;
			set => Native.ZkContainer_setKey(Handle, value);
		}

		public string PickString
		{
			get => Native.ZkContainer_getPickString(Handle).MarshalAsString() ?? string.Empty;
			set => Native.ZkContainer_setPickString(Handle, value);
		}

		public string Contents
		{
			get => string.Join(",", GetPackedItems());
			set => Native.ZkContainer_setContents(Handle, value);
		}

		public int ItemCount => (int)Native.ZkContainer_getItemCount(Handle);

		public List<IItem> Items
		{
			get
			{
				var items = new List<IItem>();

				for (var i = 0; i < ItemCount; ++i)
				{
					var val = Native.ZkContainer_getItem(Handle, (ulong)i);
					items.Add(new Item(Native.ZkObject_takeRef(val)));
				}

				return items;
			}
		}

		public void AddItem(Item item)
		{
			Native.ZkContainer_addItem(Handle, item.Handle);
		}

		public void RemoveItem(int i)
		{
			Native.ZkContainer_removeItem(Handle, (ulong)i);
		}

		public int GetPackedItemCount()
		{
			return (int)Native.ZkContainer_getPackedItemCount(Handle);
		}

		public PackedItem GetPackedItem(int i)
		{
			Native.ZkContainer_getPackedItem(Handle, (ulong)i, out var instance, out var amount);
			return new PackedItem
			{
				Instance = instance.MarshalAsString(),
				Amount = amount
			};
		}

		public List<PackedItem> GetPackedItems()
		{
			var items = new List<PackedItem>();
			var count = GetPackedItemCount();

			for (var i = 0; i < count; ++i)
			{
				items.Add(GetPackedItem(i));
			}

			return items;
		}

		public void ClearPackedItems()
		{
			Native.ZkContainer_clearPackedItems(Handle);
		}

		public void RemovePackedItem(int i)
		{
			Native.ZkContainer_removePackedItem(Handle, (ulong)i);
		}

		public void SetPackedItem(int i, PackedItem item)
		{
			Native.ZkContainer_setPackedItem(Handle, (ulong)i, item.Instance, item.Amount);
		}

		public void AddPackedItem(PackedItem item)
		{
			Native.ZkContainer_addPackedItem(Handle, item.Instance, item.Amount);
		}

		protected override void Delete()
		{
			Native.ZkContainer_del(Handle);
		}
	}
}
