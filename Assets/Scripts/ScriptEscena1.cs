using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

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

    [Header("Botones")]

    [SerializeField] private Button botonPlay;
    [SerializeField] private Button botonReset;


    // asignamos en una variable todas las sequencias que vamos a tener mas el tween, que este es el del player 1
    private Tween tweenPlayer1;
    private Sequence SecuenciaSaltoPlayer2;
    private Sequence SecuenciaGolpe;
    private Sequence SecuenciaRetroceso;


    void Start() // en el start instanciamos todos los prefabs y empezamos las sequencias llamando a sus metodos
    {
        // jugador 1
        GameObject jugador1 = Instantiate(prefabJugador1, spawnJugador1.position, spawnJugador1.rotation );
        playerTransform1 = jugador1.transform;
        saltoPlayer1();

        // jugador 2 y 3
        GameObject jugador2 = Instantiate(prefabJugador2, spawnJugador2.position, spawnJugador2.rotation);
        playerTransform2 = jugador2.transform;

        GameObject jugador3 = Instantiate(prefabJugador3, spawnJugador3.position, spawnJugador3.rotation);
        playerTransform3 = jugador3.transform;

        SaltoPlayer2();
    }

    //jugador 1
    public void saltoPlayer1()
    {
        tweenPlayer1 = playerTransform1.DOJump(jumpTargetPlayer1.position, 1, 1, 2, false);

    }




    public void SaltoPlayer2()
    {
        SecuenciaSaltoPlayer2 = DOTween.Sequence(); // creamos la sequence en una variable, no es necesario pero lo veo mas visual :)

        SecuenciaSaltoPlayer2.Append(playerTransform2.DOScale(new Vector3(1.2f, 0.7f, 1.2f),0.12f)); // se prepara al saltar, se aplasta un poco

        SecuenciaSaltoPlayer2.Append(playerTransform2.DOScale(new Vector3(1f, 1f, 1f), 0.12f)); // recupera su forma

        SecuenciaSaltoPlayer2.Append(playerTransform2.DOJump(jumpTargetPlayer2.position, 1.2f, 1, 1.2f, false). // salta encima del player 3, que esta el target encima
            Join(playerTransform2.DOScale(new Vector3(0.8f, 1.2f, 0.8f), 0.25f))
            .Join(cameraTransform.DOShakePosition(0.5f, 0.3f, 10, 90, false, true)));



        SecuenciaSaltoPlayer2.Insert(1.1f, playerTransform2.DOScale(new Vector3(1f, 1f, 1f), 0.2f)); //utilizo insert para poder resetear el escale en el aire, 
                                                                                                     // podria hacer otra sequencia con el reset y hacerle un join,
                                                                                                     // pero pienso que es mas facil asi


        SecuenciaSaltoPlayer2.OnComplete(() => { GolpeEntreJugadores(); });

    }

    public void GolpeEntreJugadores()
    {
         SecuenciaGolpe = DOTween.Sequence();

        // esta parte es la de que los jugadores se aplastan al recibir el golpe.
        SecuenciaGolpe.Append(playerTransform2.DOScale(new Vector3(1.4f, 0.5f, 1.4f), 0.12f))
            .Join(playerTransform3.DOMoveY(playerTransform3.position.y - 0.25f, 0.12f))
            .Join(playerTransform3.DOScale(new Vector3(1.4f, 0.5f, 1.4f), 0.12f))
            .Join(cameraTransform.DOShakePosition(0.35f, 0.2f, 10, 90, false, true));

        // El jugador 2 recupera su escala.
        SecuenciaGolpe.Append(playerTransform2.DOScale(Vector3.one, 0.01f));

        // cuando termine, hace lo de retroceder
        SecuenciaGolpe.OnComplete(() =>
        {
            RetrocederJugador2();
        });


    }


    public void RetrocederJugador2()
    {
        Sequence SecuenciaRetroceso = DOTween.Sequence();

        SecuenciaRetroceso.Append(playerTransform2.DOJump(spawnJugador2.position, 1, 2, 1.5f, false).SetEase(Ease.OutCubic));

        SecuenciaRetroceso.OnComplete(() => // Cuando termine habilitamos el boton de play porque ya ha finalizado todo
        {
            botonPlay.interactable = true;
        });
    }

    public void Play()
    {
        Reset();
        botonPlay.interactable = false;

        saltoPlayer1();
        SaltoPlayer2();
    }

    public void Reset()
    {
        // Detenemos todas las animaciones que se esten ahciendo
        tweenPlayer1.Kill();
        SecuenciaSaltoPlayer2.Kill();
        SecuenciaGolpe.Kill();
        SecuenciaRetroceso.Kill();

        // Recuperamos la posición y escala del jugador 1
        playerTransform1.position = spawnJugador1.position;
        playerTransform1.rotation = spawnJugador1.rotation;
        playerTransform1.localScale = Vector3.one;

        // Recuperamos la posición y escala del jugador 2
        playerTransform2.position = spawnJugador2.position;
        playerTransform2.rotation = spawnJugador2.rotation;
        playerTransform2.localScale = Vector3.one;

        // Recuperamos la posición y escala del jugador 3
        playerTransform3.position = spawnJugador3.position;
        playerTransform3.rotation = spawnJugador3.rotation;
        playerTransform3.localScale = Vector3.one;

        // Volvemos a habilitar el boton Play
        botonPlay.interactable = true;
    }


}
