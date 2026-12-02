using System;
public struct FrameInput : IEquatable<FrameInput>
{
    private readonly byte _bits;
    public byte Bits => _bits;

    const byte LeftBit = 1 << 0;
    const byte RightBit = 1 << 1;
    const byte UpBit = 1 << 2;
    const byte Button1Bit = 1 << 3;
    const byte Button2Bit = 1 << 4;
    const byte Button3Bit = 1 << 5;

    public bool Left => (_bits & LeftBit) != 0;
    public bool Right => (_bits & RightBit) != 0;
    public bool Up => (_bits & UpBit) != 0;
    public bool Button1 => (_bits & Button1Bit) != 0;
    public bool Button2 => (_bits & Button2Bit) != 0;
    public bool Button3 => (_bits & Button3Bit) != 0;

    public int MoveX
    {
        get
        {
            if (Right && !Left) return 1;
            if (Left && !Right) return -1;
            return 0;
        }
    }
    public FrameInput(byte bits)
    {
        _bits = bits;
    }

    public static FrameInput Create(bool left, bool right, bool up, bool b1, bool b2, bool b3)
    {
        int bits = 0;

        if (left) bits |= LeftBit;
        if (right) bits |= RightBit;
        if (up) bits |= UpBit;
        if (b1) bits |= Button1Bit;
        if (b2) bits |= Button2Bit;
        if (b3) bits |= Button3Bit;

        return new FrameInput((byte)bits);
    }

    public bool Equals(FrameInput other) { return _bits == other._bits; }
    public override bool Equals(object obj) { return obj is FrameInput other && Equals(other); }
    public override int GetHashCode() { return _bits; }
    public static bool operator ==(FrameInput a, FrameInput b) => a.Equals(b);
    public static bool operator !=(FrameInput a, FrameInput b) => !a.Equals(b);
}

