# 🚀 Guía Oficial de Colaboración - OrbitNet

Esta guía detalla el paso a paso exacto que usaremos cada vez que nos sentemos a programar. 
**⚠️ REGLA DE ORO: NUNCA programamos directamente en la rama `main` ni en `develop`.**

---

## 1. Empezar el día de trabajo (Sincronizar el IDE)

Cada vez que abras Antigravity o VS Code para empezar a trabajar en tu tarea, primero debes bajar lo que los demás han hecho.

1. Abre la terminal dentro de tu IDE.
2. Pásate a la rama de integración principal:
   `git checkout develop`
3. Descarga los últimos cambios de la nube a tu computadora:
   `git pull origin develop`

---

## 2. Empezar tu tarea (Crear tu rama)

No puedes trabajar en `develop`. Debes crear un "espacio aislado" solo para tu tarea. Revisa en GitHub qué Issue te toca y crea tu rama.

1. En la terminal, crea y muévete a tu nueva rama (cambia el nombre por lo que vayas a hacer):
   `git checkout -b feature/nombre-de-tu-tarea`
   *(Ejemplo: `git checkout -b feature/validaciones-regex`)*
2. Para comprobar que sí estás en tu rama y no en develop, escribe:
   `git branch` 
   *(Tu rama debe salir marcada en verde o con un asterisco).*

---

## 3. Programar y Guardar (Hacer Commits)

¡Ahora sí, escribe tu código! 
**⚠️ RECORDATORIO:** El auxiliar exige mínimo 3 commits a la semana por integrante. No hagas todo en un solo commit al final. Guarda tu progreso por partes.

Cuando tengas una parte lista y sin errores (por ejemplo, terminaste una función):

1. Prepara todos los archivos modificados:
   `git add .`
2. Tómale la "foto" (commit) con un mensaje claro de lo que hiciste:
   `git commit -m "Terminada la validación de la IP"`

*(Repite este Paso 3 tantas veces como sea necesario hasta terminar toda tu tarea).*

---

## 4. Subir tu trabajo a la Nube (Push)

Cuando ya hayas terminado por completo tu tarea y el código compile bien, es hora de subir tu rama aislada a GitHub.

1. En la terminal escribe:
   `git push origin feature/nombre-de-tu-tarea`
   *(Usa exactamente el mismo nombre de la rama que creaste en el Paso 2).*

---

## 5. Unir tu trabajo al proyecto (Pull Request en GitHub)

Tu código ya está en la nube, pero sigue aislado en tu rama. Hay que pedir permiso para meterlo a `develop`.

1. Ve a la página de nuestro repositorio en GitHub.
2. Te aparecerá un recuadro amarillo/verde arriba diciendo que acabas de subir una rama. Haz clic en el botón verde **"Compare & pull request"**.
3. Asegúrate de que las flechas apunten así: `base: develop <- compare: feature/tu-tarea`.
4. Ponle un título a tu entrega (ej. "Validaciones Regex completadas").
5. A la derecha, en **Reviewers** (Revisores), selecciona a un compañero del equipo para que te revise.
6. Haz clic en **Create pull request**.

---

## 6. Revisión y Cierre (Merge)

1. El compañero que pusiste de revisor debe entrar a GitHub y leer los cambios.
2. Si todo está correcto y el código no arruina nada, el revisor presiona el botón verde **"Merge pull request"**.
3. ¡Felicidades! Tu código ya es oficialmente parte de la rama `develop`.
4. Regresa a tu IDE, vuelve al Paso 1 y comienza tu siguiente tarea.