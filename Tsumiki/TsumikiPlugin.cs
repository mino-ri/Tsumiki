using System;
using System.Runtime.InteropServices;
using VpBridge;

namespace Tsumiki;

public static class TsumikiFactory
{
    [UnmanagedCallersOnly(EntryPoint = "GetPluginFactory")]
    public static nint GetPluginFactory()
    {
        try
        {
            var factory = new AudioPluginFactory(new PFactoryInfo
            {
                Vendor = "Minori",
                Email = "hojo.origami@gmail.com",
                Url = "https://github.com/mino-ri/Tsumiki",
            });
            factory.Register<TsumikiProcessor>();
            factory.Register<TsumikiController>();
            return factory.ExportToNative();
        }
        catch (Exception ex)
        {
            TsumikiLogger.WriteException(ex);
            return 0;
        }
    }
}
