using DG.Tweening;
using UnityEngine;

public class ScriptEscena1 : MonoBehaviour
{

    //jugador 1
    [Header("Configuración player 1")]
    [SerializeField] private Transform jumpTargetPlayer1;

    [SerializeField] private GameObject prefabJugador1;

    [SerializeField] private Transform spawnJugador1;

    private Transform playerTransform1; //guarda la referencia del jugador 1 

    // jugador 2 y 3

    [Header("Configuración player 2 y 3")]
    [SerializeField] private Transform jumpTargetPlayer2;

    [SerializeField] private GameObject prefabJugador2;
    [SerializeField] private GameObject prefabJugador3;

    [SerializeField] private Transform spawnJugador2;
    [SerializeField] private Transform spawnJugador3;

    private Transform playerTransform2; //guarda la referencia del jugador 2
    private Transform playerTransform3; //guarda la referencia del jugador 3 

    [Header("Camara")]
    [SerializeField] private Transform cameraTransform;


    void Start()
    {
        // jugador 1
        GameObject jugador1 = Instantiate(prefabJugador1, spawnJugador1.position, spawnJugador1.rotation );
        playerTransform1 = jugador1.transform;
        saltoPlayer1();

        GameObject jugador2 = Instantiate(prefabJugador2, spawnJugador2.position, spawnJugador2.rotation);
        playerTransform2 = jugador2.transform;

        GameObject jugador3 = Instantiate(prefabJugador3, spawnJugador3.position, spawnJugador3.rotation);
        playerTransform3 = jugador3.transform;

        SaltoPlayer2();
    }

    //jugador 1
    public void saltoPlayer1()
    {
        playerTransform1.DOJump(jumpTargetPlayer1.position, 1, 1, 2, false);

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

    // player 2 y 3


    public void prepararSaltoPlayer2()
    {

        
    }

    public void SaltoPlayer2()
    {
        Sequence SequenceSaltoPlayer2 = DOTween.Sequence(); // creamos la sequence en una variable, no es necesario pero lo veo mas visual :)

        SequenceSaltoPlayer2.Append(playerTransform2.DOScale(new Vector3(1.2f, 0.7f, 1.2f),0.2f)); // se prepara al saltar, se aplasta un poco

        SequenceSaltoPlayer2.Append(playerTransform2.DOScale(new Vector3(1f, 1f, 1f), 0.2f)); // recupera su forma

        SequenceSaltoPlayer2.Append(playerTransform2.DOJump(jumpTargetPlayer2.position, 1, 1, 2, false). // salta encima del player 3, que esta el target encima
            Join(playerTransform2.DOScale(new Vector3(0.8f, 1.2f, 0.8f), 0.4f))
            .Join(cameraTransform.DOShakePosition(0.5f, 0.3f, 10, 90, false, true)));



        SequenceSaltoPlayer2.Insert(1.1f, playerTransform2.DOScale(new Vector3(1f, 1f, 1f), 0.2f)); //utilizo insert para poder resetear el escale en el aire, 
                                                                                                    // podria hacer otra sequencia con el reset y hacerle un join,
                                                                                                    // pero pienso que es mas facil asi


        SequenceSaltoPlayer2.OnComplete(() => { GolpeEntreJugadores(); });


        // 3.Creamos otra secuencia para controlar la escala durante el salto.
        //Sequence EscalaSalto = DOTween.Sequence();

        // Se estira verticalmente.
        //EscalaSalto.Append(
        //    playerTransform2.DOScale(new Vector3(0.8f, 1.2f, 0.8f), 0.35f)
        //);

        // Recupera su forma mientras sigue en el aire.
        // EscalaSalto.Append(
        //     playerTransform2.DOScale(Vector3.one, 0.45f)
        // );

        // 4.Salta y ejecuta la otra secuencia simultáneamente.
        // SequenceSaltoPlayer2.Append(
        //     playerTransform2.DOJump(jumpTargetPlayer2.position, 1, 1, 2, false)
        // );
    }

    public void GolpeEntreJugadores()
    {
        DOTween.Sequence().Append(playerTransform2.DOScale(new Vector3(1.4f, 0.5f, 1.4f), 0.1f))
            .Join(playerTransform3.DOMoveY(playerTransform3.position.y - 0.25f, 0.1f)) // utilizamos el DoMove pero con la variación de Y para que solo se mueva hacia abajo
            .Join(playerTransform3.DOScale(new Vector3(1.4f, 0.5f, 1.4f), 0.1f))
            .Join(cameraTransform.DOShakePosition(0.5f, 0.3f, 10, 90, false, true))
            .OnComplete(() => {
                RetrocederJugador2();
                playerTransform2.DOScale(new Vector3(1f, 1f, 1f), 0.2f);
                
            });

    
    }


    public void RetrocederJugador2()
    {
        Sequence SequenceRetrocederJugadores = DOTween.Sequence();

        SequenceRetrocederJugadores.Append(playerTransform2.DOJump(spawnJugador2.position, 1, 2, 1.5f, false).SetEase(Ease.OutCubic));

        //SequenceRetrocederJugadores.Append(playerTransform3.)
    }




    // hacer lo de la camara y cambiar el color de los jugadores 

}
