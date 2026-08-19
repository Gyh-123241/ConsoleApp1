using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;

internal class Program
{
    private static void Main(string[] args)
    {
        string name = "";
        int playtime = 0;
        string sex = "";
        double killScore = 0;
        double assistScore = 0;
        double survivalScore = 0;
        string gamer = "";
        int a = 0;
       
            Console.WriteLine("请输入你的名字：");
        name = Console.ReadLine();
        while (true)
        {
            Console.WriteLine("请输入你的游戏时长（小时）：");
            bool istime = int.TryParse(Console.ReadLine(), out playtime);
            // 尝试解析输入，如果失败或为负数，就重新输入
            if (!istime || playtime < 0)
            {
                Console.WriteLine("输入无效，游戏时长必须是非负整数，请重新输入：");
                continue;
            }
            break;
        }
        while (true) 
        {
            Console.WriteLine("请输入你的性别：");
            sex = Console.ReadLine();
            if (sex != "男" && sex != "女")
            {
                Console.WriteLine("性别必须是'男'或'女'！");
                continue;
            }
            break;
        }
        while (true)
        {

            Console.WriteLine("请输入击杀得分：");
            killScore = double.TryParse(Console.ReadLine(), out double tempKillScore) ? tempKillScore : 0;
            if (killScore < 0 || killScore > 100)
            {
                Console.WriteLine("击杀得分必须在0-100之间！");
                continue;
            }
            break;
        }
            while (true)
            {

             Console.WriteLine("请输入助攻得分：");
            assistScore = double.TryParse(Console.ReadLine(), out double tempAssistScore) ? tempAssistScore : 0;
            if (assistScore < 0 || assistScore > 100)
            {
                Console.WriteLine("助攻得分必须在0-100之间！");
                continue;
            }
            break;
            }
            while (true)
            {

                Console.WriteLine("请输入生存得分：");
            survivalScore = double.TryParse(Console.ReadLine(), out double tempSurvivalScore) ? tempSurvivalScore : 0;
                if (survivalScore < 0 || survivalScore > 100)
                {
                    Console.WriteLine("生存得分必须在0-100之间！");
                    continue;
                }
                break;
            }
            Console.WriteLine("请输入你的游戏爱好：");
            gamer = Console.ReadLine();



            Console.WriteLine("我叫{0}," +
                "本周游戏时长{1}小时，" +
                "我是{2}玩家，击杀得分{3}，" +
                "助攻得分{4}，生存得分{5}，我的游戏爱好是：{6}",
                name, playtime, sex, killScore, assistScore, survivalScore, gamer);

        double avgScore = 0;
        string level = "";
        avgScore = (killScore + assistScore + survivalScore) / 3;
        double min = killScore < assistScore ? (killScore < survivalScore ? killScore : survivalScore) : (assistScore < survivalScore ? assistScore : survivalScore);
        if (avgScore >= 95 && avgScore <= 100 && min > 90) 
        {

            level = "A";
        }
        else  if(avgScore >= 85 && avgScore <95 && min > 80)
        {
            level = "B";
        }
        else if (avgScore >= 75 && avgScore < 85 && min > 70)
        {
            level = "C";
        }
       else if (avgScore >= 65 && avgScore < 75 && min > 60)
        {
            level = "C";
        }
        else 
        {
            level = "E";

        }
        switch(level)
        {
            case "A":
                Console.WriteLine("{0}大神非常优秀 ", name);
                break;
            case "B":
                Console.WriteLine("{0}玩家很优秀。。。。！", name);
                break;
           default:
                Console.WriteLine("{0}玩家表现一般。", name);
                break;
        }

        double[] scores = { killScore, assistScore, survivalScore };
       for(int i = 0; i < scores.Length; i++)
       {
            Console.WriteLine("第{0}个得分：{1}", i + 1, scores[i]);
       }
        

    }
    }
