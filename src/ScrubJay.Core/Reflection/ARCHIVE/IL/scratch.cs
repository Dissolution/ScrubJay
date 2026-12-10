using System.Reflection.Emit;

namespace ScrubJay.Reflection.ARCHIVE.IL;

public partial class Instructions
{
    public static BareInstruction Nop() => new BareInstruction(OpCodes.Nop);
    
}