Video explicativo: https://drive.google.com/file/d/1n6_8Q1eFuiE6uVW8v5MzCZAslJkLgscD/view?usp=drivesdk

(Resubido a Drive porque Youtube lo tumbó)

# Archivos Leónida: Expediente cifrado

Aplicación de escritorio en C# (Windows Forms) que descifra `transmisiones.txt`, un expediente con imágenes, textos encriptados y una pista de audio. La señal llegó dividida en 3 canales, mezclada con señuelos y alterada por jammers que invierten el orden de los datos. La aplicación la descifra paso a paso y muestra el resultado en un carrusel con música de fondo.

Proyecto de Algoritmos y Estructura de Datos 3. Todas las estructuras de datos (nodo, bicola, pila y cola) están hechas desde cero.

## Qué hace?

La aplicación tiene una portada y una pantalla principal con un botón por fase. Las fases se ejecutan en orden(no se puede saltar ningun paso) y cada una muestra su resultado en pantalla antes de pasar a la siguiente.

| Fase | Qué hace |

| **1. File Reader** | Lee `transmisiones.txt` y muestra su contenido, con las líneas largas recortadas. |
| **2. Channel Enqueuer** | Separa cada registro y lo manda a su canal (1, 2 o 3). Muestra las tres colas. |
| **3. Round Robin Simulator** | Toma un registro de cada canal por turno. Guarda las imágenes, textos y audio, separa los señuelos y corrige el orden cuando aparece un jammer. |
| **4. Destroyer** | Muestra los registros descartados y pide confirmación antes de destruirlos. Al confirmar, genera un reporte. |
| **5. Story Builder** | Desencripta los textos y arma las páginas del expediente, cada una con su imagen. |
| **6. Carousel** | Muestra las páginas en un carrusel circular con el audio sonando de fondo. |

## Cómo usarla

1. Abre la aplicación y pulsa **Iniciar descifrado** en la portada.
2. Pulsa los botones de la **Fase 1** a la **Fase 6**, en orden. Cada botón se activa cuando termina el anterior.
3. En la Fase 4, revisa la lista y confirma la destrucción.
4. En la Fase 6, navega por el expediente.

### Controles del carrusel

- **Siguiente >** o la tecla `→`: página siguiente.
- **< Anterior** o la tecla `←`: página anterior.
- **Barra de volumen**: sube o baja el audio.
- **Silenciar / Activar**: corta o restablece el sonido.

Al cerrar la ventana, el audio se detiene.

## Cómo ejecutarla

**Requisitos:** Windows y el SDK de .NET 10 (o Visual Studio con la carga de trabajo de escritorio de .NET).

1. Clona el repositorio y abre la solución (`.sln`) en Visual Studio.
2. Coloca `transmisiones.txt` junto al ejecutable. Si prefieres, la aplicación abre un selector de archivos cuando no lo encuentra.
3. Pulsa **F5**.

## Autores

- Jose Gomez C.I: 32.396.501
- Andres Salazar C.I: 31.648.875

