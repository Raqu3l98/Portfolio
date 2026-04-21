package com.rsl.saiz.datos

import androidx.room.Dao
import androidx.room.Insert
import androidx.room.OnConflictStrategy
import androidx.room.Query
import kotlinx.coroutines.flow.Flow
import com.rsl.saiz.datos.entities.Ejercicios
import com.rsl.saiz.datos.entities.Rutina

@Dao
interface FitDAO {


    @Insert(onConflict = OnConflictStrategy.IGNORE)
    suspend fun altaEjercicio(ejercicios: Ejercicios): Long

    @Query("SELECT * FROM tblEjercicios")
    fun getAllEjercicios(): Flow<List<Ejercicios>>

    @Query("SELECT * FROM tblRutina")
    fun getAllRutinas(): Flow<List<Rutina>>

    @Query(
        """
        SELECT tblEjercicios.*
        FROM tblEjercicios         
        WHERE tblEjercicios.rutinaIdRef = :idRutina
    """
    )
    fun getEjerciciosRutina(idRutina: Long): Flow<List<Ejercicios>>

    @Query("SELECT * FROM tblRutina WHERE rutinaId = :id")
    suspend fun getRutina(id: Long): Rutina?

}