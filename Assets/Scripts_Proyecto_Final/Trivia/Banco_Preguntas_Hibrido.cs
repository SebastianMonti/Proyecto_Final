using System;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;



[Serializable] class Pedido_IA { public int dificultad; public string idioma; }
[Serializable] class Respuesta_IA { public string texto; public string[] opciones; public int correcta; }

[Serializable] class Gemini_Request { public Gemini_Content[] contents; public Gemini_GenConfig generationConfig; }
[Serializable] class Gemini_Content { public Gemini_Part[] parts; }
[Serializable] class Gemini_Part { public string text; }
[Serializable] class Gemini_GenConfig { public string responseMimeType; }


[Serializable] class Gemini_Response { public Gemini_Candidate[] candidates; }
[Serializable] class Gemini_Candidate { public Gemini_Content content; }

public class Banco_Preguntas_Hibrido : IProveedor_Preguntas
{
    const float TIMEOUT = 20f;

    readonly string urlProxy;
    readonly IProveedor_Preguntas local;

    readonly System.Random rnd = new System.Random();

    UnityWebRequest req;
    float inicio;
    int dificultadPedida;
    Pregunta lista;
    Action<Pregunta> pendiente;

    public Banco_Preguntas_Hibrido(string urlProxy, IProveedor_Preguntas banco_local)
    {
        this.urlProxy = urlProxy;
        local = banco_local;
    }

    public void Precargar(int ronda)
    {
        Cerrar();
        lista = null;
        pendiente = null;
        dificultadPedida = ronda;

        if (string.IsNullOrWhiteSpace(urlProxy)) 
            return;

        try
        {
            string idioma = Servicio_Localizacion.Instancia != null &&
                            Servicio_Localizacion.Instancia.IdiomaActual == Idioma_Juego.Ingles ? "en" : "es";
            Debug.Log($"[IA] Idioma enviado: {idioma} | Ronda: {ronda}");
            string prompt = idioma == "en"
            ? $"IMPORTANT: Write the question and all 4 options strictly in English. Create 1 multiple-choice trivia question with 4 options, difficulty {ronda} of 50 (1=easiest, 50=hardest). Return ONLY valid JSON with keys: \"texto\" (string in English), \"opciones\" (array of 4 strings in English), \"correcta\" (integer 0 to 3)."
            : $"IMPORTANTE: Escribe la pregunta y las 4 opciones estrictamente en español. Crea 1 pregunta de trivia de opción múltiple con 4 opciones, dificultad {ronda} de 50 (1=más fácil, 50=más difícil). Devuelve SOLO JSON válido con las claves: \"texto\" (string en español), \"opciones\" (array de 4 strings en español), \"correcta\" (entero de 0 a 3).";
            var payload = new Gemini_Request
            {
                contents = new[]
                {
                    new Gemini_Content
                    {
                        parts = new[] { new Gemini_Part { text = prompt } }
                    }
                },
                generationConfig = new Gemini_GenConfig
                {
                    responseMimeType = "application/json",
                    
                }
            };

            string body = JsonUtility.ToJson(payload);

            req = new UnityWebRequest(urlProxy, "POST");
            req.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(body));
            req.downloadHandler = new DownloadHandlerBuffer();
            req.SetRequestHeader("Content-Type", "application/json");
            req.SendWebRequest();
            inicio = Time.realtimeSinceStartup;
            Debug.Log("[IA] Solicitud enviada al proxy.");
        }
        catch (Exception ex)
        {
            Debug.LogWarning($"[IA] Error al iniciar solicitud: {ex.Message}");
            Cerrar();
        }
    }

    public void Obtener(int dificultad, Action<Pregunta> alTerminar)
    {
        if (lista != null)
        {
            Pregunta p = lista;
            lista = null;
            alTerminar?.Invoke(p);
        }
        else if (req != null)
        {
            pendiente = alTerminar;
        }
        else
        {
            local.Obtener(dificultad, alTerminar);
        }
    }

    public void Actualizar()
    {
       
        if (req == null) return;
        //Debug.Log($"[IA] Esperando... isDone={req.isDone}");

        bool terminado = false;

        if (req.isDone)
        {
            if (req.result == UnityWebRequest.Result.Success)
            {
                Debug.Log($"[IA] Respuesta cruda: {req.downloadHandler.text}");
                lista = ConvertirGemini(req.downloadHandler.text);
                if (lista == null)
                    Debug.LogWarning("[IA] ConvertirGemini devolvió null -> usará banco local.");
            }
            else
            {
                Debug.LogWarning($"[IA] Error HTTP ({req.responseCode}): {req.error} | Body: {req.downloadHandler.text}");
            }
            terminado = true;
        }
        else if (Time.realtimeSinceStartup - inicio > TIMEOUT)
        {
            Debug.LogWarning("[IA] Timeout al esperar respuesta de Gemini; usando banco local.");
            terminado = true;
        }

        if (!terminado) return;
        Cerrar();

        if (pendiente != null)
        {
            var cb = pendiente;
            pendiente = null;
            if (lista != null)
            {
                Pregunta p = lista;
                lista = null;
                cb(p);
            }
            else
            {
                local.Obtener(dificultadPedida, cb);
            }
        }
    }

    void Cerrar()
    {
        if (req == null) return;
        if (!req.isDone) req.Abort();
        if (req.uploadHandler != null) req.uploadHandler.Dispose();
        req.Dispose();
        req = null;
    }

    Pregunta ConvertirGemini(string rawJson)
    {
        try
        {
            var envuelto = JsonUtility.FromJson<Gemini_Response>(rawJson);
            if (envuelto?.candidates == null || envuelto.candidates.Length == 0) return null;

            var parts = envuelto.candidates[0]?.content?.parts;
            if (parts == null || parts.Length == 0 || string.IsNullOrWhiteSpace(parts[0].text)) return null;

            string jsonPregunta = LimpiarMarkdownJson(parts[0].text);
            return ConvertirPregunta(jsonPregunta);
        }
        catch (Exception)
        {
            return null;
        }
    }

    string LimpiarMarkdownJson(string texto)
    {
        string limpio = texto.Trim();
        if (limpio.StartsWith("```"))
        {
            int primeraLinea = limpio.IndexOf('\n');
            if (primeraLinea != -1) limpio = limpio.Substring(primeraLinea + 1);
            int ultimoBloque = limpio.LastIndexOf("```");
            if (ultimoBloque != -1) limpio = limpio.Substring(0, ultimoBloque);
        }
        return limpio.Trim();
    }

    Pregunta ConvertirPregunta(string json)
    {
        try
        {
            var r = JsonUtility.FromJson<Respuesta_IA>(json);
            if (r == null || string.IsNullOrWhiteSpace(r.texto)) return null;
            if (r.opciones == null || r.opciones.Length != 4) return null;
            if (r.correcta < 0 || r.correcta > 3) return null;
            foreach (string o in r.opciones)
                if (string.IsNullOrWhiteSpace(o)) return null;

            string correcta = r.opciones[r.correcta];
            for (int i = 3; i > 0; i--)
            {
                int j = rnd.Next(i + 1);
                (r.opciones[i], r.opciones[j]) = (r.opciones[j], r.opciones[i]);
            }

            return new Pregunta
            {
                texto = r.texto,
                opciones = r.opciones,
                correcta = Array.IndexOf(r.opciones, correcta),
                dificultad = dificultadPedida
            };
        }
        catch (Exception)
        {
            return null;
        }
    }
}