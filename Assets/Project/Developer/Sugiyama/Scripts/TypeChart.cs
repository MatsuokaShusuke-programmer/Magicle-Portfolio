public static class TypeChart
{
    /// <summary>
    /// attackType ‚ª enemyType ‚É‘Î‚µ‚Ä—L—˜‚©‚Ç‚¤‚©‚ğ•Ô‚·
    /// Fire ¨ Wind, Wind ¨ Water, Water ¨ Fire
    /// </summary>
    public static bool IsEffective(CardType attackType, CardType enemyType)
    {
        return (attackType == CardType.Fire && enemyType == CardType.Wind) ||
               (attackType == CardType.Wind && enemyType == CardType.Water) ||
               (attackType == CardType.Water && enemyType == CardType.Fire);
    }
}