namespace Sheeter.Snes;

/* Not sure I want this class yet.
/// <summary>
/// Represents a 256-color palette on the SNES.
/// </summary>
public sealed class SnesCGRam {
	const int Length = 256;

	private PaletteData _values;
	private PaletteColors _colors;

	/// <summary>
	/// Creates a new instance of the <see cref="SnesCGRam"/> class.
	/// </summary>
	public SnesCGRam() {

	}

	private SnesCGRam(SnesCGRam copy) {
		copy.Values.CopyTo(_values);
		copy.Colors.CopyTo(_colors);
	}

	/// <summary>
	/// Creates a new <see cref="SnesCGRam"/> object with a copy of this instance's data.
	/// </summary>
	/// <returns>A new palette.</returns>
	public SnesCGRam Clone() {
		return new(this);
	}

	/// <summary>
	/// Returns a span of the SNES color values in this palette.
	/// </summary>
	public ReadOnlySpan<SnesColor> Values => _values;

	/// <summary>
	/// Returns a span of the ARGB color values in this palette.
	/// </summary>
	public ReadOnlySpan<SheetColor> Colors => _colors;

	/// <inheritdoc cref="IPalette.this[int]"/>
	public SheetColor this[int index] {
		get => GetColor(index);
		set => SetColor(index, value);
	}

	/// <summary>
	/// Resets every color in this palette to black (0000).
	/// </summary>
	public void Clear() {
		((Span<SnesColor>) _values).Clear();
		((Span<SheetColor>) _colors).Clear();
	}

	/// <summary>
	/// Gets the color at <paramref name="index"/> as both a <see cref="SnesColor"/> and a <see cref="SheetColor"/>.
	/// </summary>
	/// <inheritdoc cref="SetValue(int, SnesColor)" path="//param"/>
	/// <returns>A tuple containing the value-color pair.</returns>
	public (SnesColor Snes, SheetColor Rgb) GetColorAndValue(int index) {
		ThrowIfBadIndex(index);

		return (UnsafeGetValue(index), UnsafeGetColor(index));
	}

	/// <summary>
	/// Gets the color at <paramref name="index"/> as a <see cref="SheetColor"/>.
	/// </summary>
	/// <inheritdoc cref="SetValue(int, SnesColor)" path="//param"/>
	/// <returns>A tuple containing the value-color pair.</returns>
	public SheetColor GetColor(int index) {
		ThrowIfBadIndex(index);

		return UnsafeGetColor(index);
	}

	/// <summary>
	/// Gets the color at <paramref name="index"/> as a <see cref="SnesColor"/>.
	/// </summary>
	/// <inheritdoc cref="SetValue(int, SnesColor)" path="//param"/>
	/// <returns>A struct containing the color value.</returns>
	public SnesColor GetValue(int index) {
		ThrowIfBadIndex(index);

		return UnsafeGetValue(index);
	}

	/// <summary>
	/// Sets the color at <paramref name="index"/> to <paramref name="color"/>.
	/// </summary>
	/// <param name="index">The index to set [0..255].</param>
	/// <param name="color">The color to add.</param>
	public void SetValue(int index, SnesColor color) {
		ThrowIfBadIndex(index);

		UnsafeGetValue(index) = color;
		UnsafeGetColor(index) = color.ToSheetColor();
	}

	/// <inheritdoc cref="SetValue(int, SnesColor)"/>
	public void SetColor(int index, SheetColor color) {
		ThrowIfBadIndex(index);

		UnsafeGetValue(index) = SnesColor.FromRgb(color);
		UnsafeGetColor(index) = color;
	}

	private static void ThrowIfBadIndex(int index) {
		if ((uint) index >= Length) {
			ErrorHelpers.ThrowOutOfRangeArgument("Palette index must be a non-negative number less than 256.");
		}
	}

	private ref SnesColor UnsafeGetValue(int index) => ref _values[(byte) index];
	private ref SheetColor UnsafeGetColor(int index) => ref _colors[(byte) index];


	[InlineArray(Length)]
	private struct PaletteData {
		public SnesColor _values;
	}

	[InlineArray(Length)]
	private struct PaletteColors {
		public SheetColor _values;
	}
}
*/
