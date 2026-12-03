# Manual de Usuario y Pruebas - Yolcatl

Guía práctica para probar el funnel completo de **Yolcatl** y verificar el registro de métricas en **menos de 5 minutos**, junto con el estado de cumplimiento de los requerimientos del proyecto.

---

## 1. Links y recursos de acceso rápido

| Recurso | URL / Archivo en el repositorio | Notas |
| :--- | :--- | :--- |
| **Landing Page (Producción)** | https://yolcatl.netlify.app | Sitio principal publicado en Netlify |
| **Canal 1: Flyer / QR (URL de destino)** | https://yolcatl.netlify.app/?src=flyer_qr | Registra `source: "flyer_qr"` |
| **Material físico: Flyer y QR** | `Flyer.png` y `qrcode.pdf` | Muestra visual del flyer y PDF con el código QR en la raíz del proyecto |
| **Canal 2: Red Social (UTM)** | https://yolcatl.netlify.app/?utm_source=instagram&utm_medium=social&utm_campaign=lanzamiento | Registra `source: "instagram"` + metadatos UTM |
| **Juego (Sección Demo / APK)** | https://yolcatl.netlify.app/#demo | Descarga directa de `yolcatl.apk` |
| **Encuesta de retroalimentación** | https://forms.gle/96nNB4RZuhSHcMaD8 | Integrada en la sección `#feedback` de la landing |
| **Aliado 1: Cazadores de Kaijus** | https://khekev.github.io/cazadoresdekaijuspag/ | Cross-promotion en `#aliados` |
| **Aliado 2: After The Storm** | https://afterthestormats.netlify.app/ | Cross-promotion en `#aliados` |
| **Herbario (Xochitlalli)** | https://xochitlalli.netlify.app | Enlace complementario en `#alquimia` |
| **Endpoint de Métricas (JSON)** | https://yolcatl.netlify.app/api/metrics | Consulta en vivo de eventos y resumen |
| **Exportar Métricas (CSV)** | https://yolcatl.netlify.app/api/metrics/export?format=csv | Descarga directa en formato CSV para Excel/Sheets |
| **Estado de Registro Anticipado** | https://yolcatl.netlify.app/api/stats | Conteo de suscriptores de *Los Murmullos del Bosque* |

---

## 2. Paso a paso para probar el funnel (menos de 5 minutos)

> **Nota:** La landing guarda el origen (`src`) y los eventos `tofu_attraction` y `mofu_landing` una vez por sesión en `sessionStorage`. Para probar **ambos canales** por separado, abre cada enlace en una **ventana de incógnito nueva**.

### Paso 1: Entrar desde cada canal de distribución
1. Abre una ventana de incógnito y entra al **Canal 1 (Flyer / QR)** usando el código QR de `qrcode.pdf` o el enlace:
   `https://yolcatl.netlify.app/?src=flyer_qr`
   - Se registra automáticamente el evento **`tofu_attraction`** con `source: "flyer_qr"`.
2. En otra ventana de incógnito, entra al **Canal 2 (Red Social con UTM)**:
   `https://yolcatl.netlify.app/?utm_source=instagram&utm_medium=social&utm_campaign=lanzamiento`
   - Se registra **`tofu_attraction`** con `source: "instagram"`.

### Paso 2: Navegar la Landing Page y verificar links a compañeros
1. Haz scroll hacia abajo hasta la sección **El despertar de la Visión** (`#hacienda`).
   - Al entrar en pantalla, se registra automáticamente **`mofu_landing`**.
2. Explora las secciones de historia, ciclo de juego, alquimia (`https://xochitlalli.netlify.app`) y bestiario (puedes alternar el botón flotante **DÍA / NOCHE**).
3. Baja a **Proyectos aliados** (`#aliados`) y haz clic en **"Ver proyecto"** en cualquiera de los dos proyectos compañeros (*Cazadores de Kaijus* o *After The Storm*).
   - Se registra el evento **`bofu_cross_promo`** (con `target: "aliado_1"` o `"aliado_2"`).

### Paso 3: Ir al juego y probar registro anticipado
1. Ve a la sección **Prueba la demo** (`#demo`) o haz clic en **"Probar la demo"** en la barra de navegación.
2. Haz clic en el botón **"Probar la demo"** dentro de la tarjeta *Demo jugable* para descargar `yolcatl.apk`.
   - Se registra el evento **`bofu_interaction`** (`target: "cta_demo_descarga"`).
3. *(Opcional en Android)* Al abrir el juego con conexión a internet, el componente de Unity (`unity/YolcatlMetrics.cs`) envía automáticamente el evento **`game_launch`** con `source: "unity_apk"`.
4. En la tarjeta **Los Murmullos del Bosque** (registro anticipado), puedes ingresar un correo y hacer clic en **"Quiero registrarme"** para comprobar el incremento del contador en `/api/stats` y el evento `newsletter`.

### Paso 4: Responder y enviar la encuesta final
1. Ve a la sección **Cuéntanos qué te pareció** (`#feedback`) en la landing page.
2. Haz clic en **"Ir al cuestionario"**.
   - Este clic registra el evento **`feedback_submission`** (`target: "feedback_forms"`) y abre el formulario de Google Forms (`https://forms.gle/96nNB4RZuhSHcMaD8`).
3. Responde las preguntas (toma menos de 3 minutos) y envía el formulario.

---

## 3. Verificación de métricas

Para comprobar que todos los eventos anteriores quedaron guardados en **Netlify Blobs**:

1. **Ver resumen general en el navegador:**
   Abre `https://yolcatl.netlify.app/api/metrics`.
   La respuesta JSON incluye:
   - `data.summary.totalEvents`: total de eventos registrados.
   - `data.summary.byStep`: conteo agrupado por paso (`tofu_attraction`, `mofu_landing`, `bofu_interaction`, `bofu_cross_promo`, `feedback_submission`, `game_launch`).
   - `data.summary.bySource`: conteo agrupado por canal (`flyer_qr`, `instagram`, `directo`, `unity_apk`, etc.).
   - `data.recentEvents`: lista de los eventos más recientes con `id`, `step`, `source`, `sessionId`, `metadata` y `timestamp`.

2. **Filtrar por canal o por paso:**
   - Eventos del canal flyer: `https://yolcatl.netlify.app/api/metrics?source=flyer_qr`
   - Eventos de encuesta: `https://yolcatl.netlify.app/api/metrics?step=feedback_submission`
   - Combinado y con límite: `https://yolcatl.netlify.app/api/metrics?step=tofu_attraction&source=instagram&limit=10`

3. **Descargar reporte en CSV:**
   Abre `https://yolcatl.netlify.app/api/metrics/export?format=csv` para descargar `metricas_funnel.csv`.

---

## 4. Revisión de cumplimiento y notas de implementación

Resumen del estado de cada criterio del proyecto y las decisiones técnicas aplicadas:

| Criterio | Estado | Detalle |
| :--- | :--- | :--- |
| **Canales de distribución (mín. 2)** | Cumplido | Se cuenta con muestra de flyer (`Flyer.png`), QR en PDF (`qrcode.pdf`) y captura automática de parámetros `?src=` y UTM (`utm_source`, `utm_medium`, `utm_campaign`) para medir tráfico desde canales físicos y redes sociales. |
| **Landing Page: información y red de compañeros** | Cumplido | Incluye propuesta de valor, visuales, equipo, ficha técnica y enlaces funcionales de cross-promotion en `#aliados` (*Cazadores de Kaijus* y *After The Storm*). |
| **Landing Page: acceso al juego** | Cumplido | El botón de descarga en `#demo` enlaza directamente al archivo `yolcatl.apk` alojado en `public/yolcatl.apk`. |
| **Telemetría y métricas del funnel** | Cumplido | Todos los eventos del funnel (`tofu_attraction`, `mofu_landing`, `bofu_interaction`, `bofu_cross_promo`, `feedback_submission` y `game_launch`) se registran y consultan correctamente en `/api/metrics` y `/api/metrics/export?format=csv`. |
| **Conteo de registros anticipados** | Cumplido | El registro y conteo en `/api/subscribe` y `/api/stats` opera sobre Netlify Blobs. Se añadió un límite de tiempo al envío SMTP de Gmail para que, si el servicio de correo presenta demoras o bloqueos externos, la suscripción y el contador se actualicen sin interrupciones. |
| **Encuesta al finalizar el juego** | Implementado con ajuste de flujo | La encuesta de retroalimentación no se muestra dentro del juego al terminar la partida; se integró directamente en la landing page (sección `#feedback` con enlace a Google Forms) para facilitar el acceso desde cualquier dispositivo y centralizar las respuestas sin requerir una nueva compilación del APK. |
| **Opcional: Presskit / Slidedeck** | Pendiente (Opcional) | Se dejaron preparados los enlaces de descarga en `#contacto` y en el footer (`KitPrensa.zip`), pero por tiempos de entrega no se alcanzó a generar y empaquetar el material promocional dentro de `public/`. |
