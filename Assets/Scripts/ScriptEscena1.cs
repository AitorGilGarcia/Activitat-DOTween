using DG.Tweening;
using UnityEngine;

public class ScriptEscena1 : MonoBehaviour
{

    //jugador 1
    [Header("Configuración player 1")]
    [SerializeField] private Transform jumpTargetPlayer1;

    [SerializeField] private GameObject prefabJugador1;

    [SerializeField] private Transform spawnJugador1;

    private Transform playerTransform; //guarda la referencia del jugador 1 

    // jugador 2 y 3

    [Header("Configuración player 2 y 3")]
    [SerializeField] private Transform jumpTargetPlayer2;

    [SerializeField] private GameObject prefabJugador2;
    [SerializeField] private GameObject prefabJugador3;

    [SerializeField] private Transform spawnJugador2;
    [SerializeField] private Transform spawnJugador3;



    void Start()
    {
        // jugador 1
        GameObject jugador = Instantiate(prefabJugador1, spawnJugador1.position, spawnJugador1.rotation );
        playerTransform = jugador.transform;
        saltoPlayer1();
    }

    //jugador 1
    public void saltoPlayer1()
    {
        playerTransform.DOJump(jumpTargetPlayer1.position, 1, 1, 2, false);

    }

    public void prepararSaltoPlayer1()
    {
        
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




    public void prepararSaltoPlayer2()
    {

    }

    public void SaltoPlayer2()
    {

    }

    public void GolpeJugador2()
    {

    }

    public void AplastarJugador3()
    {

    }

    public void RetrocederJugador2()
    {

    }

    public void RetrocederPlayer3()
    {

    }

}
