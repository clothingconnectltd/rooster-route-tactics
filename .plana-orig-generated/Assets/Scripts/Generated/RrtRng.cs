/// <summary>
/// Every draw in this cabinet comes from here.
///
/// There is no <c>UnityEngine.Random</c> anywhere in the project: it carries global state,
/// so two systems pulling on it start moving each other and "the same seed" stops meaning
/// the same thing. Each concern opens its own <c>System.Random</c> from a mixed seed
/// instead, which makes a run reproducible from the one number logged at its start.
///
/// The mix is an integer avalanche with explicit int32 wrap-around, so a port of this file
/// to any other language reproduces the same stream as long as it wraps the same way.
/// </summary>
public static class RrtRng
{
    /// <summary>Fold a salt into a seed. Neighbouring salts give unrelated seeds, which is
    /// the whole point: the dry-run guard re-draws a board six times in a row and every
    /// attempt has to be a different board.</summary>
    public static int Mix(int seed, int salt)
    {
        unchecked
        {
            int value = seed ^ (salt * 104729);
            value = value * (int)0x27d4eb2d;
            value = value ^ (int)((uint)value >> 15);
            value = value * (int)0x85ebca6b;
            value = value ^ (int)((uint)value >> 13);
            value = value * (int)0xc2b2ae35;
            value = value ^ (int)((uint)value >> 16);
            return value;
        }
    }

    /// <summary>
    /// A stream opened on a mixed seed.
    ///
    /// The sign bit is dropped because <c>System.Random</c> refuses int.MinValue, and the
    /// first two draws are burned: the very first value out of this generator is a nearly
    /// linear function of its seed, so two streams opened on neighbouring seeds would
    /// otherwise start with two neighbouring numbers.
    /// </summary>
    public static System.Random Open(int seed)
    {
        System.Random random = new System.Random(seed & 0x7fffffff);
        random.Next();
        random.Next();
        return random;
    }

    /// <summary>A stream for one concern of one attempt.</summary>
    public static System.Random Open(int seed, int salt)
    {
        return Open(Mix(seed, salt));
    }

    /// <summary>An in-place Fisher-Yates shuffle, so a strip's stop order is a property of
    /// the session rather than a constant written into the source.</summary>
    public static void Shuffle(int[] values, System.Random random)
    {
        if (values == null || random == null)
        {
            return;
        }

        for (int i = values.Length - 1; i > 0; i--)
        {
            int j = random.Next(i + 1);
            int swap = values[i];
            values[i] = values[j];
            values[j] = swap;
        }
    }
}
