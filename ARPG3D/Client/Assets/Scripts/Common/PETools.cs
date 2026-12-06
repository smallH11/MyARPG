public class PETools
{
    //随机生成Int值
    public static int randomInt(int min,int max, System.Random random = null)
    {
        if(random == null)
        {
            random = new System.Random();
        }
        return random.Next(min, max + 1);
    }
}
