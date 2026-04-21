package com.rsl.saiz.datos.repository

import com.rsl.saiz.datos.FitDAO
import com.rsl.saiz.datos.entities.Ejercicios
import com.rsl.saiz.datos.entities.Rutina
import kotlinx.coroutines.flow.Flow

class FitRepository(private val fitDAO: FitDAO) {
    suspend fun altaEjercicio(ejercicio: Ejercicios): Long {
        val id = fitDAO.altaEjercicio(ejercicio)
        return id
    }

    fun getEjerciciosRutina(idRutina: Long)= fitDAO.getEjerciciosRutina(idRutina)
    suspend fun getRutina(id: Long)= fitDAO.getRutina(id)

    val allRutina: Flow<List<Rutina>> = fitDAO.getAllRutinas()
    val allEjercicios : Flow<List<Ejercicios>> = fitDAO.getAllEjercicios()

}