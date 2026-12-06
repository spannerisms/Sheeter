using System.Diagnostics.CodeAnalysis;

namespace Sheeter;

internal static class GraphicsTileComparer {
	public static readonly IEqualityComparer<GraphicsTile> Exact = new GraphicsTilesEqualComparer();
	public static readonly IEqualityComparer<GraphicsTile> Flipped = new GraphicsTilesMatchComparer();

	private class GraphicsTilesEqualComparer : IEqualityComparer<GraphicsTile> {
		public bool Equals(GraphicsTile? x, GraphicsTile? y) {
			if (x is null) {
				return y is null;

			} else if (y is null) {
				return false;

			} else {
				return x.Equals(in y._indexedTile);
			}
		}

		public int GetHashCode([DisallowNull] GraphicsTile tile) {
			return tile.GetHashCode();
		}
	}

	private class GraphicsTilesMatchComparer : IEqualityComparer<GraphicsTile> {
		public bool Equals(GraphicsTile? x, GraphicsTile? y) {
			if (x is null) {
				return y is null;

			} else if (y is null) {
				return false;

			} else {
				return x.Matches(in y._indexedTile) is not MatchResult.None;
			}
		}

		public int GetHashCode([DisallowNull] GraphicsTile tile) {
			return tile._indexedTile.GetInvariantHashCode();
		}
	}
}
