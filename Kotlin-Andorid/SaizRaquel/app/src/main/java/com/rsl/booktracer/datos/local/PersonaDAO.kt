package com.rsl.booktracer.datos.local

import androidx.room.Dao
import androidx.room.Insert
import androidx.room.Query
import com.rsl.booktracer.datos.local.entities.Persona
import kotlinx.coroutines.flow.Flow

@Dao
interface PersonaDAO {
    @Insert
    suspend fun altaPersona(persona: Persona): Long
    @Query("SELECT * FROM tblPersona WHERE dni= :dni")
    suspend fun getPersonaPorDni(dni: String): Persona?
    @Query("SELECT EXISTS (SELECT 1 FROM tblPersona WHERE dni= :dni)")
    suspend fun existePersona(dni: String): Boolean
    @Query("SELECT * FROM tblPersona")
    fun getPersonas(): Flow<List<Persona>>

}