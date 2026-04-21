package com.rsl.saiz.datos

import androidx.room.ColumnInfo
import androidx.room.Embedded
import com.rsl.saiz.datos.entities.Rutina

data class EjerciciosRutina(
    @Embedded val rutina: Rutina,
    @ColumnInfo(name = "idRutina")
    val idRutina: Long?
)
