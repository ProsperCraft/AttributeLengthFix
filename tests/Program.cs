using HarmonyLib;
using ProsperCraft.AttributeLengthFix;
using Vintagestory.API.Datastructures;

int checks=0;
void Check(bool ok,string why) { checks++; if(!ok) throw new Exception(why); }
byte[] Payload(int length) => Enumerable.Range(0,length).Select(i=>(byte)(i*37)).ToArray();
byte[] Encode(int length)
{
    using var ms=new MemoryStream(); using var writer=new BinaryWriter(ms);
    new ByteArrayAttribute(Payload(length)).ToBytes(writer); writer.Write(123456789);
    return ms.ToArray();
}
void OriginalFails()
{
    using var reader=new BinaryReader(new MemoryStream(Encode(45056)));
    try { new ByteArrayAttribute().FromBytes(reader); throw new Exception("Expected original failure"); }
    catch(ArgumentOutOfRangeException ex) { Check(ex.ParamName=="count" && Convert.ToInt32(ex.ActualValue)==-20480,"exact observed failure reproduced"); }
}
OriginalFails();
var harmony=new Harmony("attributelengthfix.tests");
try
{
    FixSystem.Install(harmony);
    foreach(int length in new[] {0,1,255,32767,32768,45056,65535})
    {
        using var reader=new BinaryReader(new MemoryStream(Encode(length)));
        var value=new ByteArrayAttribute(); value.FromBytes(reader);
        Check(value.value.SequenceEqual(Payload(length)),"all bytes preserved at length "+length);
        Check(reader.ReadInt32()==123456789,"following field aligned at length "+length);
    }
    var root=new TreeAttribute(); var backpack=new TreeAttribute(); var slots=new TreeAttribute(); var slot=new TreeAttribute();
    slot["data"]=new ByteArrayAttribute(Payload(45056)); slot.SetString("after","intact");
    slots["slot-2"]=slot; backpack["slots"]=slots; root["backpack"]=backpack;
    using(var ms=new MemoryStream())
    {
        using var writer=new BinaryWriter(ms); root.ToBytes(writer); ms.Position=0;
        var result=new TreeAttribute(); using var reader=new BinaryReader(ms); result.FromBytes(reader);
        var decoded=result.GetTreeAttribute("backpack").GetTreeAttribute("slots").GetTreeAttribute("slot-2");
        Check(((ByteArrayAttribute)decoded["data"]).value.SequenceEqual(Payload(45056)),"nested tree roundtrip");
        Check(decoded.GetString("after")=="intact" && ms.Position==ms.Length,"nested tree stream alignment");
    }
    foreach(var bytes in new[] {Array.Empty<byte>(),new byte[]{1},new byte[]{4,0,1,2}})
    {
        var attr=new ByteArrayAttribute(new byte[]{42}); using var reader=new BinaryReader(new MemoryStream(bytes));
        try { attr.FromBytes(reader); throw new Exception("Expected truncated input rejection"); }
        catch(EndOfStreamException) { Check(attr.value.SequenceEqual(new byte[]{42}),"truncation does not replace existing value"); }
    }
}
finally { harmony.UnpatchAll(harmony.Id); }
OriginalFails();
Console.WriteLine($"PASS: {checks} assertions; original -20480 reproduced, patched boundary lengths/nested trees/truncation and uninstall tested.");
