# Boletin-de-Calificaciones

Este es un programa sencillo hecho en Windows Forms con C#. Sirve para llevar las calificaciones de un estudiante y saber al final cómo le fue en sus asignaturas.

Al abrir el programa, se escribe el nombre del estudiante y se elige su tanda, que puede ser matutina o vespertina. Después se elige una asignatura, se escriben las notas de los cuatro períodos y se marca si el estudiante cumplió con la asistencia mínima. Cuando se pulsa el botón de registrar, la asignatura aparece en la lista con su promedio y su situación.

El promedio de cada asignatura se saca sumando las cuatro notas y dividiendo entre cuatro. Si el promedio es de 70 en adelante, la asignatura está aprobada. Si queda entre 60 y 69, queda en recuperación, y si es menor de 60, está reprobada. Hay que tener en cuenta que si el estudiante no cumple la asistencia mínima, la asignatura queda reprobada por asistencia, aunque las notas sean buenas.

Cuando ya se registraron todas las asignaturas, el botón de mostrar resumen enseña el promedio general del estudiante, cuántas asignaturas aprobó, cuántas tiene en recuperación y cuántas reprobó, junto con su situación general. El programa también tiene un botón para limpiar todo y empezar de nuevo, y otro para salir.

Todo el código está en el archivo Form1.cs y no se usa base de datos ni nada externo, solo los controles básicos de Windows Forms.
# imagen
![image alt](https://github.com/dinamic8228-hash/Boletin-de-Calificaciones/blob/5cc67348d75340b2f743d243884ddc1cebd38fcc/imagen_2026-11-27_004815067.png)
