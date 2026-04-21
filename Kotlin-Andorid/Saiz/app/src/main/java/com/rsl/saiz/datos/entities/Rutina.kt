package com.rsl.saiz.datos.entities

import androidx.room.Entity
import androidx.room.PrimaryKey
import kotlinx.parcelize.Parcelize


@Entity(tableName = "tblRutina")
data class Rutina (
    @PrimaryKey(autoGenerate = true) val rutinaId: Long=0,
    val nombreRutina: String,
    val dificultad: Int
)