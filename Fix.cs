using HarmonyLib;
using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.Datastructures;

namespace ProsperCraft.AttributeLengthFix;

public sealed class FixSystem : ModSystem
{
    private Harmony? harmony;
    public override bool ShouldLoad(EnumAppSide side) => side==EnumAppSide.Client;
    public override void StartClientSide(ICoreClientAPI api)
    {
        harmony=new Harmony("com.prospercraft.attributelengthfix");
        Install(harmony);
        api.Logger.Notification("[Attribute Length Fix] 1.0.0 active: byte-array attribute lengths read as unsigned 16-bit values.");
    }
    public static void Install(Harmony owner) => owner.Patch(
        AccessTools.Method(typeof(ByteArrayAttribute),nameof(ByteArrayAttribute.FromBytes)),
        prefix:new HarmonyMethod(typeof(FixSystem),nameof(ReadUnsigned)));
    public static bool ReadUnsigned(ByteArrayAttribute __instance,BinaryReader stream)
    {
        int length=stream.ReadUInt16();
        byte[] bytes=stream.ReadBytes(length);
        if(bytes.Length!=length) throw new EndOfStreamException($"Byte-array attribute requires {length} bytes; received {bytes.Length}.");
        __instance.value=bytes;
        return false;
    }
    public override void Dispose() { harmony?.UnpatchAll(harmony.Id); base.Dispose(); }
}
