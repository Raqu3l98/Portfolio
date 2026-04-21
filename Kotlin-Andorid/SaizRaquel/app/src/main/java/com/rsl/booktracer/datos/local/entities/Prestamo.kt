package com.rsl.booktracer.datos.local.entities

import android.os.Parcelable
import androidx.room.Entity
import androidx.room.ForeignKey
import androidx.room.Index
import androidx.room.PrimaryKey
import kotlinx.parcelize.Parcelize

@Parcelize
@Entity(
    tableName = "tblPrestamo",
    foreignKeys = [
        ForeignKey(
            entity = Libro::class,
            parentColumns = ["isbn"],
            childColumns = ["isbnLibro"],
            onDelete = ForeignKey.CASCADE
        ), ForeignKey(
            entity = Persona::class,
            parentColumns = ["dni"],
            childColumns = ["dniPersona"],
            onDelete = ForeignKey.CASCADE
        )
    ],
    indices = [Index(value = ["isbnLibro"]), Index(value = ["dniPersona"])]
)
data class Prestamo(
    @PrimaryKey(autoGenerate = true) val idPrestamo: Long? = 0,
    val isbnLibro: String,
    val dniPersona: String,
    val fechaPrestamo: String
) :
    Parcelable
