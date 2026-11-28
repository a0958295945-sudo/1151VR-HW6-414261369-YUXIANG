using UnityEngine;
using TMPro;

public class GameDirector : MonoBehaviour
{
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI pointText;
    public ItemGenerator generator;

    float time = 60.0f;
    int point = 0;

    public void GetApple()
    {
        point += 100;
    }

    public void GetBomb()
    {
        point /= 2;
    }

    void Update()
    {
        time -= Time.deltaTime;

        if (time <= 0)
        {
            time = 0;
            generator.enabled = false; // 遊戲結束停止生成
        }
        else if (time < 10.0f) 
        {
            // 【第四階段：最後 10 秒極限衝刺】速度極快、間隔極短，但降低炸彈比例讓玩家拚高分
            generator.span = 0.4f;
            generator.speed = -6.5f;
            generator.bombRatio = 2; // 20% 炸彈
        }
        else if (time < 25.0f) 
        {
            // 【第三階段：25~10 秒高壓干擾】高炸彈比例，考驗反應與閃躲
            generator.span = 0.6f;
            generator.speed = -5.0f;
            generator.bombRatio = 5; // 50% 炸彈
        }
        else if (time < 45.0f) 
        {
            // 【第二階段：45~25 秒節奏加快】速度與頻率提升，建立遊戲緊張感
            generator.span = 0.8f;
            generator.speed = -4.0f;
            generator.bombRatio = 3; // 30% 炸彈
        }
        else 
        {
            // 【第一階段：60~45 秒新手暖身】掉落較慢、炸彈少，讓玩家熟悉操作
            generator.span = 1.1f;
            generator.speed = -3.0f;
            generator.bombRatio = 1; // 10% 炸彈
        }

        timerText.text = time.ToString("F1") + " s";
        pointText.text = point.ToString() + " pt";
    }
}
