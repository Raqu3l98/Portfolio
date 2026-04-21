package com.rsl.enero2026.datos.local.entities

import androidx.room.ColumnInfo
import androidx.room.Entity
import androidx.room.PrimaryKey

@Entity(tableName="tblUsuarios")
//Las entitires deben tener @Entity y el nombre de la tabla, tambien seran dataclass por recomendacion de Kotlin
data class Usuario(
    @PrimaryKey(autoGenerate=true)val id: Int=0, //Genera automaticamente una clave autoincremental
    @ColumnInfo(name ="login") val login:String,
    val password:String
  )