namespace Sheeter.Snes;

/// <summary>
/// Represents a tile in a tilemap.
/// </summary>
/// <remarks>
/// This type always uses a little endian layout, irrespective of platform.
/// </remarks>
public readonly record struct TilemapTile {
	private const ushort TileNameMask = 0x03FF;
	private const ushort PriorityMask = 0x2000;
	private const int PaletteShift = 10;
	private const byte PaletteMask = 0x7;

	private const ushort RemoveFlipMask = unchecked((ushort) ~(int) TileFlip.VHFlip);
	private const ushort RemovePaletteMask = unchecked((ushort) ~(PaletteMask << PaletteShift));

	private readonly ushort _value;

	/// <summary>
	/// Creates a new <see cref="TilemapTile"/> with the given value.
	/// </summary>
	/// <param name="value">The value representing the tile.</param>
	public TilemapTile(ushort value) {
		_value = MemoryHelpers.FixBigEndian(value);
	}

	/// <inheritdoc cref="TilemapTile(ushort)"/>
	public TilemapTile(short value) {
		_value = MemoryHelpers.FixBigEndian((ushort) value);
	}

	/// <summary>
	/// Creates a new <see cref="TilemapTile"/> with the given properties.
	/// </summary>
	/// <param name="name">The 10-bit tile name.</param>
	/// <param name="palette">The palette of the tile.</param>
	/// <param name="priority">Whether the tile is high priority.</param>
	/// <param name="flip">The reflection flags of the tile.</param>
	public TilemapTile(int name, byte palette, bool priority, TileFlip flip) {
		_value = MemoryHelpers.FixBigEndian((ushort) (
			(name & TileNameMask) |
			((palette & PaletteMask) << PaletteShift) |
			(int) (flip & TileFlip.VHFlip) |
			(priority ? PriorityMask : 0)));
	}

	/// <inheritdoc cref="TilemapTile(int, byte, bool, TileFlip)"/>
	public TilemapTile(int name, byte palette) {
		_value = MemoryHelpers.FixBigEndian((ushort) (
			(name & TileNameMask) |
			((palette & PaletteMask) << PaletteShift)));
	}

	/// <inheritdoc cref="TilemapTile(int, byte, bool, TileFlip)"/>
	public TilemapTile(int name, byte palette, bool priority) {
		_value = MemoryHelpers.FixBigEndian((ushort) (
			(name & TileNameMask) |
			((palette & PaletteMask) << PaletteShift) |
			(priority ? PriorityMask : 0)));
	}

	/// <inheritdoc cref="TilemapTile(int, byte, bool, TileFlip)"/>
	public TilemapTile(int name, byte palette, TileFlip flip) {
		_value = MemoryHelpers.FixBigEndian((ushort) (
			(name & TileNameMask) |
			((palette & PaletteMask) << PaletteShift) |
			(int) (flip & TileFlip.VHFlip)));
	}

	/// <summary>
	/// Gets the 16-bit value of this tile.
	/// </summary>
	public ushort Value => MemoryHelpers.FixBigEndian(_value);

	/// <summary>
	/// Gets the 10-bit tile name of this tile.
	/// </summary>
	public int Name {
		get => MemoryHelpers.FixBigEndian(_value) & TileNameMask;

		init {
			if (BitConverter.IsLittleEndian) {
				_value &= unchecked((ushort) ~TileNameMask);
				_value |= (ushort) (value & TileNameMask);

			} else {
				ushort tmp = MemoryHelpers.FixBigEndian(_value);

				tmp &= unchecked((ushort) ~TileNameMask);
				tmp |= (ushort) (value & TileNameMask);

				_value = MemoryHelpers.FixBigEndian(tmp);
			}
		}
	}

	/// <summary>
	/// Gets the flip of this tile.
	/// </summary>
	public TileFlip Flip {
		get => (TileFlip) (MemoryHelpers.FixBigEndian(_value) & (ushort) TileFlip.VHFlip);

		init {
			value &= TileFlip.VHFlip;

			if (BitConverter.IsLittleEndian) {
				_value &= RemoveFlipMask;
				_value |= (ushort) value;

			} else {
				ushort tmp = MemoryHelpers.FixBigEndian(_value);

				tmp &= RemoveFlipMask;
				tmp |= (ushort) value;

				_value = MemoryHelpers.FixBigEndian(tmp);
			}
		}
	}

	/// <summary>
	/// Gets the priority of this tile.
	/// </summary>
	public bool Priority {
		get => (_value & MemoryHelpers.FixBigEndian(PriorityMask)) is not 0;

		init {
			if (value) {
				_value |= MemoryHelpers.FixBigEndian(PriorityMask);
			} else {
				_value &= MemoryHelpers.FixBigEndian(unchecked((ushort) ~PriorityMask));
			}
		}
	}

	/// <summary>
	/// Gets the palette of this tile.
	/// </summary>
	public byte Palette {
		get => (byte) ((MemoryHelpers.FixBigEndian(_value) >> PaletteShift) & PaletteMask);

		init {
			if (BitConverter.IsLittleEndian) {
				_value &= RemovePaletteMask;
				_value |= (ushort) ((value & PaletteMask) << PaletteShift);

			} else {
				ushort tmp = MemoryHelpers.FixBigEndian(_value);

				tmp &= RemovePaletteMask;
				tmp |= (ushort) ((value & PaletteMask) << PaletteShift);

				_value = MemoryHelpers.FixBigEndian(tmp);
			}
		}
	}

	/// <summary>
	/// Reinterprets a block of memory as a block of <see cref="TilemapTile"/> objects.
	/// </summary>
	/// <param name="source">The data to span over.</param>
	/// <returns>A new span.</returns>
	[OverloadResolutionPriority(1)]
	public static Span<TilemapTile> CreateSpanFromBytes(Span<byte> source) {
		return MemoryHelpers.CreateSpanFromBytes<TilemapTile>(source);
	}

	/// <inheritdoc cref="CreateSpanFromBytes(Span{byte})" path="//summary|//param"/>
	/// <returns>A new read-only span.</returns>
	public static ReadOnlySpan<TilemapTile> CreateSpanFromBytes(ReadOnlySpan<byte> source) {
		return MemoryHelpers.CreateSpanFromBytes<TilemapTile>(source);
	}


#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member
	public static explicit operator TilemapTile(int a) => new((short) a);
	public static explicit operator TilemapTile(short a) => new(a);

	public static implicit operator int(TilemapTile a) => MemoryHelpers.FixBigEndian(a._value);
	public static explicit operator short(TilemapTile a) => (short) MemoryHelpers.FixBigEndian(a._value);

	public static explicit operator TilemapTile(ushort a) => new(a);
	public static implicit operator ushort(TilemapTile a) => MemoryHelpers.FixBigEndian(a._value);

#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
}
