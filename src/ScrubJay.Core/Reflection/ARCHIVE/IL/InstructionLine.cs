namespace ScrubJay.Reflection.ARCHIVE.IL;

[PublicAPI]
public sealed record class InstructionLine(ILOffset Offset, Instruction Instruction);