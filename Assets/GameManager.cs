//using Palmmedia.ReportGenerator.Core.Parser.Analysis;
using UnityEngine;
using UnityEngine.SceneManagement;


public class Prueba : MonoBehaviour
{
    [SerializeField] private Vista_Tiempo_Ronda vistaTiempoRonda;

    private Controlador_Explosiones controladorExplosiones;
    private Ronda_Manager manager;
    private Presentador_Trivia presentadorTrivia;
    private Presentador_Menu presentadorMenu;
    private Presentador_Tienda presentadorTienda;
    private Presentador_Impuestos presentadorImpuestos;
    private Presentador_Fin_Juego presentadorFinJuego;
    private Presentador_Jugando presentadorJugando;
    private Banco_Preguntas_Hibrido banco;

    private Vista_Tablero vistaTablero;

    void Start()
    {
        if (Servicio_Localizacion.Instancia == null)
        {
            GameObject locObj = new GameObject("Servicio_Localizacion");
            locObj.AddComponent<Servicio_Localizacion>();
            DontDestroyOnLoad(locObj);
        }

        Tablero tablero = new Tablero();

        GameObject tableroObj = new GameObject("Tablero_Visual");
        vistaTablero = tableroObj.AddComponent<Vista_Tablero>();
        vistaTablero.Dibujar(tablero);

        Estadisticas estadisticas = new Estadisticas();
        Controlador_Entidades controlador_Entidades = new Controlador_Entidades(estadisticas);
        Generador_Monedas generadorMonedas = new Generador_Monedas(tablero, new System.Random(), estadisticas);

        Celda celda = tablero.Obtener_Celda(4, 4);
        Personaje personaje = new Personaje(celda, tablero, controlador_Entidades);
        celda.Establecer_Entidad(personaje);

        controladorExplosiones = new Controlador_Explosiones(estadisticas, personaje, tablero, controlador_Entidades);
        controladorExplosiones.Pausado = true;

        Fabrica_Enemigos fabrica = new Fabrica_Enemigos(tablero, generadorMonedas, controlador_Entidades, personaje);
        Cargador_Rondas cargador = new Cargador_Rondas(fabrica, tablero);


        banco  = new Banco_Preguntas_Hibrido("https://trivia-proxy.sofiaabejdid853.workers.dev", new Banco_Preguntas_Local());
        Controlador_Trivia trivia = new Controlador_Trivia(banco);
       

        Tienda tienda = new Tienda(estadisticas);                       
        manager = new Ronda_Manager(cargador, estadisticas, trivia, tienda);
        manager.generadorMonedas = generadorMonedas;
        manager.banco = banco;
        Enemigo_Mitosis.Registrador = manager.Registrar_Enemigo_Extra;


        GameObject prefabMenu = Resources.Load<GameObject>("Vista_Esqueleto/Menu_Principal");
        if (prefabMenu != null)
        {
            GameObject menuObj = Instantiate(prefabMenu);
            Canvas canvasMenu = menuObj.GetComponentInChildren<Canvas>(true);
            if (canvasMenu != null) canvasMenu.sortingOrder = 100;
            Vista_Menu vistaMenu = menuObj.GetComponentInChildren<Vista_Menu>(true);
            Vista_Seleccionar_Idioma vistaIdioma = menuObj.GetComponentInChildren<Vista_Seleccionar_Idioma>(true);
            presentadorMenu = new Presentador_Menu(vistaMenu, vistaIdioma, manager);
        }


        GameObject prefabBatalla = Resources.Load<GameObject>("Vista_Esqueleto/Batalla");
        if (prefabBatalla != null)
        {
            GameObject batallaObj = Instantiate(prefabBatalla);
            Vista_Tiempo_Ronda vistaBatalla = batallaObj.GetComponentInChildren<Vista_Tiempo_Ronda>(true);
            if (vistaBatalla != null)
                presentadorJugando = new Presentador_Jugando(manager, estadisticas, vistaBatalla);
            else
                Debug.LogWarning("El prefab Batalla no tiene Vista_Tiempo_Ronda.");
        }
        else Debug.LogError("No se encontró Resources/Vista_Esqueleto/Batalla");


        GameObject prefabTrivia = Resources.Load<GameObject>("Vista_Esqueleto/Panel_Trivia");
        if (prefabTrivia != null)
        {
            GameObject triviaObj = Instantiate(prefabTrivia);
            Vista_Trivia vistaTrivia = triviaObj.GetComponentInChildren<Vista_Trivia>(true);
            presentadorTrivia = new Presentador_Trivia(trivia, manager, vistaTrivia);
        }


        GameObject prefabTienda = Resources.Load<GameObject>("Vista_Esqueleto/Panel_Tienda");
        if (prefabTienda != null)
        {
            GameObject tiendaObj = Instantiate(prefabTienda);
            Vista_Tienda vistaTienda = tiendaObj.GetComponentInChildren<Vista_Tienda>(true);
            presentadorTienda = new Presentador_Tienda(tienda, estadisticas, manager, vistaTienda);
        }
        else Debug.LogError("No se encontró Resources/Vista_Esqueleto/Panel_Tienda");

        GameObject prefabImpuestos = Resources.Load<GameObject>("Vista_Esqueleto/Panel_Impuestos");
        if (prefabImpuestos != null)
        {
            GameObject impuestosObj = Instantiate(prefabImpuestos);
            Vista_Impuestos vistaImpuestos = impuestosObj.GetComponentInChildren<Vista_Impuestos>(true);
            presentadorImpuestos = new Presentador_Impuestos(manager, vistaImpuestos);
        }
        else Debug.LogError("No se encontró Resources/Vista_Esqueleto/Panel_Impuestos");

        GameObject prefabFinJuego = Resources.Load<GameObject>("Vista_Esqueleto/Panel_Fin_Juego");
        if (prefabFinJuego != null)
        {
            GameObject finObj = Instantiate(prefabFinJuego);
            Vista_Fin_Juego vistaFinJuego = finObj.GetComponentInChildren<Vista_Fin_Juego>(true);
            presentadorFinJuego = new Presentador_Fin_Juego(
                manager, vistaFinJuego,
                () => SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex));
        }
        else Debug.LogError("No se encontró Resources/Vista_Esqueleto/Panel_Fin_Juego");
    }
    void Update()
    {
        banco.Actualizar();
        manager.Actualizar(Time.deltaTime);

        bool enBatalla = manager.Fase == Fase.Batalla;
        controladorExplosiones.Pausado = !enBatalla;

        if (enBatalla)
        {
            controladorExplosiones.Actualizar(Time.deltaTime);
        }
        
        presentadorJugando?.Actualizar();
        presentadorTrivia?.Actualizar();
        presentadorTienda?.Actualizar();
        presentadorImpuestos?.Actualizar();
        presentadorFinJuego?.Actualizar();
    }

    private void OnDestroy()
    {
        presentadorMenu?.Dispose();
        presentadorTienda?.Dispose();
        presentadorImpuestos?.Dispose();
        presentadorFinJuego?.Dispose();

        if (vistaTablero != null)
        {
            vistaTablero.LimpiarTablero();
        }
    }
}

