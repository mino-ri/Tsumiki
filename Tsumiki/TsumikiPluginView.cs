using System;
using Tsumiki.Core;
using Tsumiki.View;
using Tsumiki.View.Win;
using VpBridge;

namespace Tsumiki;

public class TsumikiPluginView(TsumikiModel model) : IPlugView, IPlugViewContentScaleSupport, IParameterFinder
{
    private const string HwndPlatformType = "HWND";
    private const int MinWidth = 960;
    private const int MinHeight = 640;
    private const int MaxWidth = 1920;
    private const int MaxHeight = 1280;

    private TsumikiPage? _page;
    private ITsumikiCanvas? _canvas;
    private ViewRect _size = new() { Right = MinWidth, Bottom = MinHeight };

    public void OnParameterChanged(uint parameterId)
    {
        _page?.OnParameterChanged(parameterId);
    }

    HResult IPlugView.IsPlatformTypeSupported(string type)
    {
        TsumikiLogger.WriteAccess([type]);
        return HResult.FromBool(type == HwndPlatformType);
    }

    HResult IPlugView.Attached(nint parent, string type)
    {
        TsumikiLogger.WriteAccess([parent, type]);
        try
        {
            _canvas = TsumikiCanvas.Create(parent, ToTsumikiViewSize(_size), _page ??= TsumikiPage.Create(model));
            return _canvas is null ? HResult.False : HResult.Ok;
        }
        catch (Exception ex)
        {
            TsumikiLogger.WriteException(ex);
            return HResult.FromException(ex);
        }
    }

    HResult IPlugView.Removed()
    {
        TsumikiLogger.WriteAccess([]);
        try
        {
            _canvas?.Dispose();
            _canvas = null;
            _page = null;
            return HResult.Ok;
        }
        catch (Exception ex)
        {
            TsumikiLogger.WriteException(ex);
            return HResult.FromException(ex);
        }
    }

    HResult IPlugView.OnWheel(float distance)
    {
        TsumikiLogger.WriteAccess([distance]);
        return HResult.FromBool(_page?.OnWheel(distance) ?? false);
    }

    HResult IPlugView.OnKeyDown(char key, VpBridge.VirtualKeyCode keyCode, VpBridge.KeyModifier modifiers)
    {
        TsumikiLogger.WriteAccess([key, keyCode, modifiers]);
        return HResult.FromBool(_page?.OnKeyDown(key, (View.VirtualKeyCode)keyCode, (View.KeyModifier)modifiers) ?? false);
    }

    HResult IPlugView.OnKeyUp(char key, VpBridge.VirtualKeyCode keyCode, VpBridge.KeyModifier modifiers)
    {
        TsumikiLogger.WriteAccess([key, keyCode, modifiers]);
        return HResult.FromBool(_page?.OnKeyUp(key, (View.VirtualKeyCode)keyCode, (View.KeyModifier)modifiers) ?? false);
    }

    HResult IPlugView.GetSize(out ViewRect size)
    {
        size = _size;
        return HResult.Ok;
    }

    HResult IPlugView.OnSize(in ViewRect newSize)
    {
        TsumikiLogger.WriteAccess([newSize.Left, newSize.Top, newSize.Right, newSize.Bottom]);
        try
        {
            var baseSize = Math.Min(newSize.Width / 3, newSize.Height / 2);
            _size = new ViewRect
            {
                Left = newSize.Left,
                Top = newSize.Top,
                Right = newSize.Left + baseSize * 3,
                Bottom = newSize.Top + baseSize * 2,
            };
            _canvas?.Resize(ToTsumikiViewSize(_size));
            return HResult.Ok;
        }
        catch (Exception ex)
        {
            TsumikiLogger.WriteException(ex);
            return HResult.FromException(ex);
        }
    }

    HResult IPlugView.OnFocus(bool state)
    {
        TsumikiLogger.WriteAccess([state]);
        return HResult.Ok;
    }

    HResult IPlugView.SetFrame(IPlugFrame frame)
    {
        TsumikiLogger.WriteAccess([frame is not null]);
        return HResult.Ok;
    }

    HResult IPlugView.CanResize() => HResult.True;

    HResult IPlugView.CheckSizeConstraint(ref ViewRect rect)
    {
        TsumikiLogger.WriteAccess([rect.Left, rect.Right, rect.Top, rect.Bottom]);
        var requestedWidth = rect.Width;
        var requestedHeight = rect.Height;
        var adjustedWidth = Math.Clamp(requestedWidth, MinWidth, MaxWidth);
        var adjustedHeight = Math.Clamp(requestedHeight, MinHeight, MaxHeight);
        // ウィンドウを小さくしようとしているか
        var isSmaller = _size.Width <= adjustedWidth && _size.Height <= adjustedHeight;
        var baseSize = isSmaller
            ? Math.Min(adjustedWidth / 3, adjustedHeight / 2)
            : Math.Max((int)Math.Ceiling(adjustedWidth / 3.0), (int)Math.Ceiling(adjustedHeight / 2.0));
        var actualWidth = baseSize * 3;
        var actualHeight = baseSize * 2;

        if (actualWidth == requestedWidth && actualHeight == requestedHeight)
        {
            return HResult.True;
        }

        rect = new ViewRect
        {
            Left = rect.Left,
            Top = rect.Top,
            Right = rect.Left + actualWidth,
            Bottom = rect.Top + actualHeight,
        };
        return HResult.False;
    }

    HResult IPlugViewContentScaleSupport.SetContentScaleFactor(float factor)
    {
        TsumikiLogger.WriteAccess([factor]);
        return HResult.Ok;
    }

    HResult IParameterFinder.FindParameter(int xPos, int yPos, out uint resultTag)
    {
        TsumikiLogger.WriteAccess([xPos, yPos]);
        var width = _size.Width;
        var height = _size.Height;
        // ページ上の座標は描画領域全体を 1 とした相対座標で表される
        if (_page is { } page && width > 0 && height > 0 &&
            page.TryFindParameter((float)xPos / width, (float)yPos / height, out resultTag))
        {
            return HResult.True;
        }

        resultTag = 0;
        return HResult.False;
    }

    private static Rect ToTsumikiViewSize(in ViewRect rect) => new(rect.Left, rect.Top, rect.Right, rect.Bottom);
}
