# Documentación del Sistema de Gestión de Biblioteca

¡Hola! Bienvenido a la documentación del sistema de biblioteca. Aquí te explicamos de manera sencilla y con ejemplos cotidianos cómo funciona este programa "por dentro".

## 1. ¿Qué es este sistema?
Es un programa de computadora diseñado para ayudar a una biblioteca a organizarse. Permite anotar quiénes son los **socios** (las personas que piden libros), llevar un catálogo de los **libros** disponibles, y registrar los **préstamos** (quién se llevó qué libro y cuándo tiene que devolverlo). Además, si alguien devuelve un libro tarde, el sistema puede registrar una **suspensión**.

## 2. ¿Cómo está construido? (La Arquitectura de 5 Capas)
Para que el sistema sea ordenado y fácil de mantener, los programadores lo dividieron en 5 "capas" o áreas de trabajo. Imagina que el sistema es como un **restaurante**:

*   **1. Vista (View):** Son las pantallas, los botones y los cuadros de texto que tú ves y usas en la computadora.
    *   *En el restaurante:* Es el **mesero** que te entrega el menú y anota tu pedido. No cocina, solo interactúa contigo.
*   **2. Controlador (Controller):** Es el intermediario entre la pantalla y el resto del sistema. Recibe lo que tú escribiste en la pantalla y lo manda a procesar.
    *   *En el restaurante:* Es el **jefe de mozos** que toma la nota del mesero y la lleva a la cocina, asegurándose de enviarla a la estación correcta.
*   **3. Servicio (Service):** Aquí están las "reglas del negocio" y las validaciones. Se asegura de que los datos tengan sentido (por ejemplo, que no intentes guardar un socio sin nombre o con un email falso).
    *   *En el restaurante:* Es el **chef principal**. Antes de cocinar, revisa la receta y verifica que los ingredientes sean los correctos y estén frescos. Si algo está mal, rechaza el pedido.
*   **4. Repositorio (Repository):** Es la única parte del sistema que habla directamente con la Base de Datos. Su único trabajo es guardar o buscar información.
    *   *En el restaurante:* Es el **encargado de la despensa**. El chef le pide "tráeme la carne" o "guarda estas verduras", y él va a la heladera gigante (la base de datos) a hacerlo.
*   **5. Modelo (Model):** Son las estructuras de datos, los "moldes" que representan las cosas del mundo real (un `Socio`, un `Libro`, un `Prestamo`). Estos objetos viajan entre todas las capas.
    *   *En el restaurante:* Son los **ingredientes** y el **plato terminado** que pasan de mano en mano desde la heladera hasta tu mesa.

## 3. La Base de Datos (¿Qué información guardamos?)
El sistema usa una base de datos para recordar todo a largo plazo (si apagas la computadora, nada se borra). Las principales cosas que guardamos (tablas) son:

*   **Socio:** Los datos de las personas (nombre, apellido, email, teléfono) y de qué **Localidad** vienen.
*   **Libro:** El catálogo de obras literarias (título, cantidad de páginas). Cada libro tiene un **Autor** y un **Género**.
*   **Copia de Libro:** A veces la biblioteca tiene 3 copias del mismo libro. Esta tabla nos ayuda a saber si la "copia 1" está prestada, pero la "copia 2" sigue disponible.
*   **Bibliotecario:** El personal que trabaja en la biblioteca.
*   **Préstamo:** El registro de que un *Socio* se llevó una *Copia de Libro*, autorizada por un *Bibliotecario*, con sus fechas de entrega y devolución real.
*   **Suspensión:** Si un socio se portó mal (devolvió tarde), se le castiga sin poder pedir libros hasta cierta fecha.

## 4. Un viaje paso a paso: ¿Qué pasa cuando creas un Socio nuevo?
Para que quede aún más claro, veamos el recorrido de los datos cuando agregas un socio nuevo al sistema:

1.  **En la Vista (La Pantalla):** Escribes "Juan Perez", su email y teléfono, y haces clic en el botón "Guardar". La pantalla junta esos textos y llama al Controlador.
2.  **En el Controlador:** Recibe los datos sueltos de Juan, los empaqueta en una "caja" con forma de Socio (el **Modelo**) y se los pasa al Servicio.
3.  **En el Servicio (El Chef):** Recibe la caja de Juan Perez. Abre la caja y revisa: "¿Tiene nombre? Sí. ¿El email tiene arroba (@)? Sí". Como todo está correcto, le pasa la caja al Repositorio. *(Si el email estuviera mal, el Servicio devolvería un error que viajaría de vuelta hasta la pantalla).*
4.  **En el Repositorio (El Despensero):** Recibe la caja aprobada, traduce la información a un lenguaje que la base de datos entienda (SQL) y le dice a la base de datos: "¡Oye, guarda a Juan Perez!".
5.  **Fin del viaje:** La base de datos lo guarda y envía un mensaje de "Éxito" de vuelta por todas las capas hasta que la pantalla te muestra: *"¡Socio guardado correctamente!"*.