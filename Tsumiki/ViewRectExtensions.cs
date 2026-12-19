using VpBridge;

namespace Tsumiki;

internal static class ViewRectExtensions
{
    extension(ViewRect viewRect)
    {
        public int Width => viewRect.Right - viewRect.Left;

        public int Height => viewRect.Bottom - viewRect.Top;
    }
}
