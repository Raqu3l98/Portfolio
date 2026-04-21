package com.rsl.enero2026.datos.local

import androidx.room.ColumnInfo
import androidx.room.Embedded
import com.rsl.enero2026.datos.local.entities.Alumno

//Dataclass que une los datos del alumno con el nombre del curso, como si hicieras un SELECT a.*,c.nombre FROM Alumno a INNER JOIN Curso c ON a.id_curso=c.id_curso
data class AlumnoConCurso(@Embedded val alumno: Alumno, //Toda la info de alumno(SELECT * FROM Alumno)
                          @ColumnInfo(name = "nombreCurso") val nombreDelCurso: String //Nombre del curso(SELECT nomvbre FROM Curso)
)
