package com.mjpg.bdroommvvm.ui.consulta

import com.mjpg.bdroommvvm.datos.local.entities.Alumno


interface Eventos {
    fun onUserClick(alumno: Alumno)
}
