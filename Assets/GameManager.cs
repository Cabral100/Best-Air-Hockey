using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static int PlayerScore1 = 0; // Pontuação do player 1
    public static int PlayerScore2 = 0; // Pontuação do player 2

    public GUISkin layout;              // Fonte do placar
    GameObject theBall;                 // Referência ao objeto bola
    GameObject P1;                 // Referência ao objeto bola
    GameObject P2;                 // Referência ao objeto bola

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        theBall = GameObject.FindGameObjectWithTag("Ball"); // Busca a referência da bola
        P1 = GameObject.FindGameObjectWithTag("Player"); // Busca a referência da bola
        P2 = GameObject.FindGameObjectWithTag("Player2"); // Busca a referência da bola
    }
    void OnGUI () {
    GUI.skin = layout;
    GUI.Label(new Rect(Screen.width / 2 - 150 - 12, 20, 100, 100), "" + PlayerScore1);
    GUI.Label(new Rect(Screen.width / 2 + 150 + 12, 20, 100, 100), "" + PlayerScore2);

    if (GUI.Button(new Rect(Screen.width / 2 - 60, 35, 120, 53), "RESTART"))
    {
        PlayerScore1 = 0;
        PlayerScore2 = 0;
        theBall.SendMessage("RestartGame", null, SendMessageOptions.RequireReceiver);
        P1.SendMessage("RestartGame", null, SendMessageOptions.RequireReceiver);
        P2.SendMessage("RestartGame", null, SendMessageOptions.RequireReceiver);
    }
    if (PlayerScore1 == 10)
    {
        GUI.Label(new Rect(Screen.width / 2 - 150, 200, 2000, 1000), "PLAYER ONE WINS");
        theBall.SendMessage("ResetBall", null, SendMessageOptions.RequireReceiver);
        P1.SendMessage("ResetPlayer", null, SendMessageOptions.RequireReceiver);
        P2.SendMessage("ResetPlayer", null, SendMessageOptions.RequireReceiver);
    } else if (PlayerScore2 == 10)
    {
        GUI.Label(new Rect(Screen.width / 2 - 150, 200, 2000, 1000), "PLAYER TWO WINS");
        theBall.SendMessage("ResetBall", null, SendMessageOptions.RequireReceiver);
        P1.SendMessage("ResetPlayer", null, SendMessageOptions.RequireReceiver);
        P2.SendMessage("ResetPlayer", null, SendMessageOptions.RequireReceiver);
    }
}

    public static void Score (string wallID) {
    if (wallID == "TopWall")
    {
        PlayerScore1++;
    } else if(wallID == "BottomWall")
    {
        PlayerScore2++;
    }
}

    // Update is called once per frame
    void Update()
    {
        
    }
}
