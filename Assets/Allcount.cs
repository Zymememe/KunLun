using UnityEngine;

public class Allcount : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public class GameManager
    {
        private static GameManager _instance;
        public static GameManager Instance
        {
            get
            {
                if (_instance == null)
                    _instance = new GameManager();
                return _instance;
            }
        }
        public int score = 0;
    }
}
