using System.Collections;

namespace Sheeter;

/// <summary>
/// Represents a collection of same-sized color palettes.
/// </summary>
public sealed class PaletteSet : IPalette {
	/// <summary>
	/// Gets the number of colors in each palette, including transparency.
	/// </summary>
	public int ColorsPerPalette { get; }

	private readonly List<SheetColor[]> _palettes = [];

	private SheetColor[] _currentPalette;

	/// <summary>
	/// Gets the number of colors in the current palette.
	/// </summary>
	public int CurrentSubPaletteSize { get; private set; }

	/// <summary>
	/// Gets the number of palettes currently in this palette set.
	/// </summary>
	public int Palettes => _palettes.Count;

	/// <summary>
	/// Returns a color from the latest palette.
	/// </summary>
	/// <remarks>
	/// This satisfies the interface; however, it is not intuitive to use
	/// on the type itself; so it is only available through the interface.
	/// </remarks>
	SheetColor IPalette.this[int index] {
		get => _currentPalette?[index] ?? default;
		set => _currentPalette?[index] = value;
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="PaletteSet"/> class.
	/// </summary>
	/// <param name="paletteSize">The number of colors per palette (allowed range: [2, 256]).</param>
	/// <exception cref="ArgumentOutOfRangeException">
	/// If <paramref name="paletteSize"/> is not a value from 2 to 256, inclusive.
	/// </exception>
	public PaletteSet(int paletteSize) {
		if (paletteSize is < 2 or > 256) {
			ErrorHelpers.ThrowOutOfRangeArgument(nameof(paletteSize), "Palette size must be a value greater than 1 and less than or equal to 256.");
		}
		
		ColorsPerPalette = paletteSize;
		_currentPalette = NewSubpalette();
	}

	/// <summary>
	/// Clears all palettes and colors from this instance.
	/// </summary>
	public void Clear() {
		_palettes.Clear();
		NewSubpalette();
	}

	private SheetColor[] NewSubpalette() {
		_currentPalette = new SheetColor[ColorsPerPalette];
		CurrentSubPaletteSize = 0;
		_palettes.Add(_currentPalette);
		return _currentPalette;
	}

	private void AddColor(SheetColor color) {
		_currentPalette[CurrentSubPaletteSize++] = color;
	}

	/// <summary>
	/// Adds a color to this palette set, starting a new palette if necessary.
	/// </summary>
	/// <remarks>
	/// This method will insert the first color of a palette at index 0,
	/// which is effectively reserved for transparency.
	/// </remarks>
	public void Add(SheetColor color) {
		if (CurrentSubPaletteSize >= ColorsPerPalette) {
			NewSubpalette();
		}

		AddColor(color);
	}

	/// <summary>
	/// Adds every color in a range to this palette set, starting new palettes whenever necessary.
	/// </summary>
	public void AddMany(scoped ReadOnlySpan<SheetColor> colors) {
		foreach (SheetColor color in colors) {
			Add(color);
		}
	}

	/// <summary>
	/// Adds a new <see cref="SheetColor"/> to this palette, so long as it is not already present,
	/// and so long as the addition of this color will not overflow into creating a new subpalette.
	/// </summary>
	/// <param name="color">The color to add.</param>
	/// <returns><see langword="true"/> if <paramref name="color"/> was added; otherwise, <see langword="false"/>.</returns>
	public bool AddRestricted(SheetColor color) {
		if (CurrentSubPaletteSize >= ColorsPerPalette) {
			return false;
		}

		if (HasColor(color)) {
			return false;
		}

		AddColor(color);

		return true;
	}

	/// <summary>
	/// Checks whether a given <see cref="SheetColor"/> is present anywhere in any palette.
	/// </summary>
	/// <param name="color">The color to check.</param>
	/// <returns><see langword="true"/> if <paramref name="color"/> is found; otherwise, <see langword="false"/>.</returns>
	public bool HasColor(SheetColor color) {
		return IndexOfModular(color) >= 0;
	}

	/// <summary>
	/// Checks whether a given <see cref="SheetColor"/> is present at a non-transparent index in any palette.
	/// </summary>
	/// <param name="color">The color to check.</param>
	/// <returns><see langword="true"/> if <paramref name="color"/> is found and not transparent; otherwise, <see langword="false"/>.</returns>
	public bool HasColorOpaque(SheetColor color) {
		return IndexOfModular(color) > 0;
	}

	/// <summary>
	/// Searches all palettes for <paramref name="color"/> and returns the first index where it appears.
	/// If not found, this method will return 0.
	/// </summary>
	/// <inheritdoc path="//remarks|//param|//returns"/>
	public byte IndexOf(SheetColor color) {
		int ret = IndexOfModular(color);

		if (ret is -1) {
			return 0;
		}

		return (byte) ret;
	}

	//
	// Searches for a color, returns -1 if not found
	//
	private int IndexOfModular(SheetColor color) {
		//
		// Search through palettes in order
		// with the assumption that earlier palettes deserve priority
		//
		foreach (var pal in _palettes) {
			int curMax;

			if (ReferenceEquals(pal, _currentPalette)) {
				curMax = CurrentSubPaletteSize;
			} else {
				curMax = ColorsPerPalette;
			}

			for (int i = 1; i < curMax; i++) {
				if (pal[i].EqualsIgnoringTransparency(color)) {
					return (byte) i;
				}
			}
		}

		return -1;
	}

	/// <summary>
	/// Gets an enumerator for this instance.
	/// </summary>
	public IEnumerator<SheetColor> GetEnumerator() => new Enumerator(this);

	IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

	/// <summary>
	/// Enumerator for every color in this palette set.
	/// </summary>
	/// <remarks>
	/// This enumerates the entire final palette, even if it's not entirely filled;
	/// this is a design choice, and the unused indices will return a transparent black.
	/// </remarks>
	public sealed class Enumerator : IEnumerator<SheetColor> {
		private readonly PaletteSet _paletteSet;
		private int _colorIndex;
		private readonly int _maxColor;
		private int _paletteIndex = -1;
		private readonly int _maxPalette;

		private SheetColor[] _current = null!;

		internal Enumerator(PaletteSet paletteSet) {
			_paletteSet = paletteSet;
			_maxColor = paletteSet.ColorsPerPalette;
			_maxPalette = paletteSet.Palettes;
			Reset();
		}

		/// <inheritdoc/>
		public SheetColor Current {
			get {
				if (_current is null || (uint) _paletteIndex >= _maxPalette || (uint) _colorIndex >= _maxColor) {
					ErrorHelpers.ThrowInvalidEnumerator();
				}

				return _current[_colorIndex];
			}
		}

		object IEnumerator.Current => Current;

		/// <inheritdoc path="//summary|//returns"/>
		public bool MoveNext() {
			int index = _colorIndex + 1;

			if (index == _maxColor) {
				int pal = _paletteIndex + 1;

				if (pal >= _maxPalette) {
					return false;
				}

				index = 0;
				_paletteIndex = pal;
				_current = _paletteSet._palettes[pal];

			}

			_colorIndex = index;
			return true;
		}

		/// <inheritdoc path="//summary"/>
		public void Reset() {
			_colorIndex = _maxColor - 1;
			_paletteIndex = -1;
		}

		void IDisposable.Dispose() { }
	}
}
