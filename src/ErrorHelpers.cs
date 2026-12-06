using System.Diagnostics.CodeAnalysis;

namespace Sheeter;

[StackTraceHidden]
internal static class ErrorHelpers {
	internal const string BadImageX = "X coordinate must be a non-negative number less than the image's width.";
	internal const string BadImageY = "Y coordinate must be a non-negative number less than the image's height.";
	internal const string BadTileRow = "Selected row must be a non-negative number less than 8.";

	internal const string TileOutOfRange = "Selected tile is out of bounds.";
	internal const string PixelOutOfRange = "Selected pixel is out of bounds.";

	internal const string InvalidTileFlip = "Invalid flip type.";
	internal const string OoBViewport = "Viewport escapes bounds of source.";
	internal const string BadViewportCopy = "The destination viewport cannot contain the source.";

	[DoesNotReturn]
	internal static void ThrowBadArgument(string message) {
		throw new ArgumentException(message);
	}

	[DoesNotReturn]
	internal static void ThrowOutOfRangeArgument(string name, string message) {
		throw new ArgumentOutOfRangeException(name, message);
	}

	[DoesNotReturn]
	internal static void ThrowOutOfRangeArgument(string message) {
		throw new ArgumentOutOfRangeException(null, message);
	}

	[DoesNotReturn]
	internal static void ThrowInvalidEnumerator() {
		throw new InvalidOperationException("Invalid enumerator state.");
	}

	[DoesNotReturn]
	internal static void ThrowBecauseDestinationIsShort() {
		throw new ArgumentException("Destination is too short.");
	}

	[DoesNotReturn]
	internal static void ThrowBadImage() {
		throw new InvalidDataException("Unable to decode image to valid bitmap.");
	}

	internal static void ThrowIfDestinationTooShort(int sourceCount, int destinationCount) {
		if (sourceCount > destinationCount) {
			ThrowBecauseDestinationIsShort();
		}
	}

	internal static void ThrowIfBadViewport(int sourceWidth, int sourceHeight, int x, int y, int width, int height) {
		if (width < 1 || height < 1 ||
			(uint) x > sourceWidth || ((long) x + width) > sourceWidth ||
			(uint) y > sourceHeight || ((long) y + height) > sourceHeight) {
			ThrowOutOfRangeArgument(OoBViewport);
		}
	}

	internal static void ThrowIfBadTiledViewport(int sourceWidth, int sourceHeight, int x, int y, long width, long height) {
		width *= IndexedTile.TileDimension;
		height *= IndexedTile.TileDimension;

		if (width < 1 || height < 1 ||
			(uint) x > sourceWidth || (x + width) > sourceWidth ||
			(uint) y > sourceHeight || (y + height) > sourceHeight) {
			ThrowOutOfRangeArgument(OoBViewport);
		}
	}

	internal static void ThrowIfViewportMismatch(int sourceWidth, int sourceHeight, int destinationWidth, int destinationHeight, int x, int y) {
		if ((long) (destinationWidth - x) < sourceWidth || (long) (destinationHeight + y) < sourceHeight) {
			ThrowBadArgument(BadViewportCopy);
		}
	}

	internal static void ThrowIfViewportMismatch(int sourceWidth, int sourceHeight, int destinationWidth, int destinationHeight) {
		if (destinationWidth < sourceWidth || destinationHeight < sourceHeight) {
			ThrowBadArgument(BadViewportCopy);
		}
	}
}
