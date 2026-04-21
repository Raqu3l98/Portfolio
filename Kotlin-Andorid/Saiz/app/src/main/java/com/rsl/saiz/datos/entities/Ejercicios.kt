package com.rsl.saiz.datos.entities

import android.os.Parcelable
import androidx.room.Entity
import androidx.room.ForeignKey
import androidx.room.PrimaryKey
import kotlinx.parcelize.Parcelize
import androidx.room.Index

@Parcelize
@Entity(
    tableName = "tblEjercicios",
    foreignKeys = [
        ForeignKey(
            entity = Rutina::class,
            parentColumns = ["rutinaId"],
            childColumns = ["rutinaIdRef"],
            onDelete = ForeignKey.CASCADE
        )
    ],
    indices = [Index(value = ["rutinaIdRef"])]
)
data class Ejercicios(
    @PrimaryKey(autoGenerate = true) val idEjercicios: Long? = 0,
    val nombreEjercicio: String,
    val rutinaIdRef: Long,
    val repiticiones: Int
) : Parcelable