package com.rsl.booktracer.datos.repository

import com.rsl.booktracer.datos.local.LibroDAO
import com.rsl.booktracer.datos.local.LibroPresatado
import com.rsl.booktracer.datos.local.PersonaDAO
import com.rsl.booktracer.datos.local.PrestamoDAO
import com.rsl.booktracer.datos.local.entities.Libro
import com.rsl.booktracer.datos.local.entities.Persona
import com.rsl.booktracer.datos.local.entities.Prestamo
import kotlinx.coroutines.flow.Flow

data class AppRepository(
    private val libroDAO: LibroDAO,
    private val prestamoDAO: PrestamoDAO,
    private val personaDAO: PersonaDAO
) {
    suspend fun registerLibro(libro: Libro): Long {
        val idLibro = libroDAO.altaLibro(libro)
        return idLibro
    }

    suspend fun registerPersona(persona: Persona): Long {
        val dni = personaDAO.altaPersona(persona)
        return dni
    }

    suspend fun eliminarLibro(isbn: String) = libroDAO.eliminarLibro(isbn)
    suspend fun eliminarPrestamo(isbn: String): Int = prestamoDAO.eliminarPrestamo(isbn)
    val allLibros: Flow<List<Libro>> = libroDAO.getLibros()
    val allLibrosConEstado: Flow<List<LibroPresatado>> = libroDAO.getLibrosConPrestamo()
    suspend fun getLibrosConPrestamo(isbnLibro: String) = libroDAO.librosConPrestamo(isbnLibro)
    suspend fun getLibrosConPrestamo2(isbnLibro: String, dniPersona: String) = libroDAO.librosConPrestamo2(isbnLibro, dniPersona)
    suspend fun getPersonaDni(dni: String) = personaDAO.getPersonaPorDni(dni)
    suspend fun existePersona(dni: String) = personaDAO.existePersona(dni)
    suspend fun existeLibro(isbnLibro: String) = libroDAO.existeLibro(isbnLibro)
    suspend fun getLibro(isbnLibro: String) = libroDAO.getLibro(isbnLibro)
    suspend fun altaPrestamo(prestamo: Prestamo) = prestamoDAO.altaPrestamo(prestamo)
    suspend fun getPrestamo(idPrestamo: Long) = prestamoDAO.getPrestamo(idPrestamo)
    val allPrestamos: Flow<List<Prestamo>> = prestamoDAO.getPrestamos()
    suspend fun altaLibro(libro: Libro) = libroDAO.altaLibro(libro)
    val allPersonas: Flow<List<Persona>> = personaDAO.getPersonas()
    suspend fun altaPersona(persona: Persona) = personaDAO.altaPersona(persona)


}
