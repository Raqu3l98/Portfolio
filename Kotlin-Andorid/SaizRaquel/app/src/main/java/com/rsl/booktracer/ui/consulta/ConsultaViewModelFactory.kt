package com.rsl.booktracer.ui.consulta

import androidx.lifecycle.ViewModel
import androidx.lifecycle.ViewModelProvider
import com.rsl.booktracer.datos.local.LibroDAO
import com.rsl.booktracer.datos.local.PersonaDAO
import com.rsl.booktracer.datos.local.PrestamoDAO
import com.rsl.booktracer.datos.repository.AppRepository

class ConsultaViewModelFactory(
    private val libroDAO: LibroDAO,
    private val personaDAO: PersonaDAO,
    private val prestamoDAO: PrestamoDAO
): ViewModelProvider.Factory{
    override fun <T : ViewModel> create(modelClass: Class<T>): T {
        if(modelClass.isAssignableFrom(LibrosViewModel::class.java)){
            val repository= AppRepository(libroDAO,prestamoDAO,personaDAO)
            @Suppress ("UNCHECKED_CAST")
            return LibrosViewModel(repository) as T
        }
        if(modelClass.isAssignableFrom(PersonaViewModel::class.java)){
            val repository= AppRepository(libroDAO,prestamoDAO,personaDAO)
            @Suppress ("UNCHECKED_CAST")
            return PersonaViewModel(repository) as T
        }
        throw IllegalArgumentException("Unknown ViewModel class")
    }
}
