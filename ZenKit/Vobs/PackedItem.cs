namespace ZenKit.Vobs
{
	/// <summary>
	///     An item of an NPC's packed inventory or of the initial contents of a container.
	/// </summary>
	public struct PackedItem
	{
		public string Instance;
		public int Amount;

		public override string ToString()
		{
			return $"{Instance}:{Amount}";
		}
	}
}
