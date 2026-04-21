package com.rsl.booktracer.ui.consulta

import androidx.lifecycle.LiveData
import androidx.lifecycle.MutableLiveData
import androidx.lifecycle.ViewModel
import androidx.lifecycle.asLiveData
import androidx.lifecycle.viewModelScope
import com.rsl.booktracer.datos.local.LibroPresatado
import com.rsl.booktracer.datos.local.entities.Libro
import com.rsl.booktracer.datos.local.entities.Persona
import com.rsl.booktracer.datos.local.entities.Prestamo
import com.rsl.booktracer.datos.repository.AppRepository
import kotlinx.coroutines.Dispatchers
import kotlinx.coroutines.launch

class LibrosViewModel(private val repository: AppRepository) : ViewModel() {
    val allLibros: LiveData<List<LibroPresatado>> = repository.allLibrosConEstado.asLiveData()
    val allPersonas: LiveData<List<Persona>> = repository.allPersonas.asLiveData()
    val operacionExistosa = MutableLiveData<Long>()
    fun insertLibro(libro: Libro) {
        if (libro.isbn.isEmpty() && libro.titulo.isEmpty() && libro.autor.isEmpty()) {
            operacionExistosa.postValue(-2)
            return
        }
        if (!libro.isbn.isEmpty() && !libro.titulo.isEmpty() && libro.autor.isEmpty()) {
            libro.autor = "Desconocido"
        }
        viewModelScope.launch {
            try {
                val libroExiste = repository.existeLibro(libro.isbn)
                if (libroExiste) {
                    operacionExistosa.postValue(-7L)
                } else {
                    val id = repository.altaLibro(libro)
                    operacionExistosa.postValue(id)
                }
            } catch (e: Exception) {
                operacionExistosa.postValue(-1L)
            }
        }
    }

    fun devolverLibro(libro: Libro) {
        viewModelScope.launch {
            try {
                val id = repository.eliminarPrestamo(libro.isbn).toLong()
                operacionExistosa.postValue(id)
            } catch (e: Exception) {
                operacionExistosa.postValue(-1L)
            }
        }
    }

    suspend fun buscarLibroPrestado(isbn: String): String? {
        val libroPrestado = repository.getLibrosConPrestamo(isbn)
        return if (libroPrestado != null) {
            libroPrestado.libro.isbn
        } else {
            null
        }
    }
    suspend fun buscarLibroPrestadoPersona(isbn: String, dni: String): LibroPresatado?{
        val librosPrestadosDni= repository.getLibrosConPrestamo2(isbn,dni)
        return if(librosPrestadosDni != null){
            librosPrestadosDni
        }else{
            null
        }
    }


    fun prestarLibro(libro: Libro, persona: Persona) {
        if (libro.isbn.isEmpty() && persona.dni.isEmpty()) {
            operacionExistosa.postValue(-2)
            return
        }
        viewModelScope.launch {
            try {
                val personaExiste = repository.existePersona(persona.dni)
                if (!personaExiste) {
                    repository.altaPersona(persona)
                }
                val id = repository.altaPrestamo(
                    Prestamo(
                        null,
                        libro.isbn,
                        persona.dni,
                        System.currentTimeMillis().toString()
                    )
                )
                operacionExistosa.postValue(id)

            } catch (e: Exception) {
                operacionExistosa.postValue(-1L)
            }
        }


    }

    fun eliminarLibro(libro: Libro) {
        viewModelScope.launch(Dispatchers.IO) {
            try {
                val resultado = repository.getLibrosConPrestamo(libro.isbn)
                if (resultado == null) {
                    repository.eliminarLibro(libro.isbn)
                    operacionExistosa.postValue(-4L)
                }
            } catch (e: Exception) {
                operacionExistosa.postValue(-1L)
            }

        }
    }
}

