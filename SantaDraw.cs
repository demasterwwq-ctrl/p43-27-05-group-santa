static class SantaDraw
{
    // Условие: README.md, пункт 1.
    public static Dictionary<string, string> MakeDraw(List<string> names)
    {
        Dictionary<string, string> draw = new Dictionary<string, string>();
        for (int i = 0; i < names.Count; i++)
            draw[names[i]] = names[(i + 1) % names.Count];
        return draw;
    }

    // Условие: README.md, пункт 2.
    public static bool IsFair(Dictionary<string, string> draw)
    {
        HashSet<string> receivers = new HashSet<string>();
        foreach (var gift in draw)
        {
            if (gift.Key == gift.Value)
                return false;
            if (!draw.ContainsKey(gift.Value))
                return false;
            if (!receivers.Add(gift.Value))
                return false;
        }
        return true;
    }
}
