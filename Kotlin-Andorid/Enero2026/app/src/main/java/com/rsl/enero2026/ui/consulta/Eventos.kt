package com.rsl.enero2026.ui.consulta

import com.rsl.enero2026.datos.local.entities.Alumno


interface Eventos {
    fun onUserClick(alumno: Alumno)
}
