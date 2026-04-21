package com.rsl.booktracer.ui.consulta

import com.rsl.booktracer.datos.local.LibroPresatado
import com.rsl.booktracer.datos.local.entities.Libro

interface Eventos {
    fun onUserClick(libro: LibroPresatado)
    fun pulsacionLarga(libro: LibroPresatado)
}