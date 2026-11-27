using DG.Tweening;
using UnityEngine;

public class ScriptEscena1 : MonoBehaviour
{
    [SerializeField] private Transform jumpTarget;

    [SerializeField] private GameObject prefabJugador1;

    [SerializeField] private Transform spawnJugador1;

    private Transform playerTransform; //guarda la referencia del jugador 1 

    void Start()
    {
        GameObject jugador = Instantiate(prefabJugador1, spawnJugador1.position, spawnJugador1.rotation );
        playerTransform = jugador.transform;
        saltoPlayer1();
    }



    public void prepararSalto()
    {
        
    }

    public void saltoPlayer1()
    {
        playerTransform.DOJump(jumpTarget.position, 1, 1, 2, false);

    }

    public void cambioColor()
    {

    }

    public void efectoAterrizaje()
    {

    }

    public void reboteFinal()
    {

    }

}
