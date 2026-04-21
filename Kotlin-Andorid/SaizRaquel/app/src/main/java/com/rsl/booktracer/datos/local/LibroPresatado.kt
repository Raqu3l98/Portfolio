package com.rsl.booktracer.datos.local

import androidx.room.ColumnInfo
import androidx.room.Embedded
import com.rsl.booktracer.datos.local.entities.Libro

data class LibroPresatado(
    @Embedded val libro: Libro,
    @ColumnInfo(name = "dniPersona") val dniPersona: String?,
    @ColumnInfo (name = "nombrePersona") val nombrePersona: String?,
    @ColumnInfo (name = "fecha") val fechaPrestamo: String?,
) {

}
