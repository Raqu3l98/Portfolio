package com.rsl.booktracer.datos.local.entities

import android.os.Parcelable
import androidx.room.Entity
import androidx.room.PrimaryKey
import kotlinx.parcelize.Parcelize

@Parcelize
@Entity(tableName = "tblLibro")
data class Libro(
    @PrimaryKey val isbn: String,
    val titulo: String,
    var autor: String
) : Parcelable
