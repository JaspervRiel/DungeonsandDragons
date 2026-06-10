public class CharService : MyWebsite.Interfaces.CharInterface
{
    public int AverageHP(int level, int hitDie)
    {
        //calculate average HP based on level and hit die
        int TotalHP;
        if (level == 1)
        {
            TotalHP = hitDie;
        }
        else
        {
            TotalHP = (hitDie / 2 * (level - 1)) + hitDie;
        }
        return TotalHP;
    }
}