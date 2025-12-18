using UnityEngine;

public class Controller : MonoBehaviour
{
    public Pawn player;

    [Header("spawner")]
    public GameObject level1;
    public GameObject playerPrefab;
    public Controller playerController;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (player == null)
        {
            GameObject tempPawn;
            tempPawn = Instantiate(playerPrefab, Vector3.zero, Quaternion.identity) as GameObject;

            if (tempPawn != null)
            {
                Pawn pawnComponent = tempPawn.GetComponent<Pawn>();

                if (tempPawn != null)
                {
                    playerController.player = pawnComponent;
                    tempPawn.transform.parent = GameManager.core.gameplay.transform;
                }
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
