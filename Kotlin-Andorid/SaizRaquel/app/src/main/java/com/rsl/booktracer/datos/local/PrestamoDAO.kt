package com.rsl.booktracer.datos.local

import androidx.room.Dao
import androidx.room.Insert
import androidx.room.Query
import com.rsl.booktracer.datos.local.entities.Prestamo
import kotlinx.coroutines.flow.Flow

@Dao
interface PrestamoDAO {
    @Insert
    suspend fun altaPrestamo(prestamo: Prestamo): Long
    @Query("SELECT * FROM tblPrestamo")
    fun getPrestamos(): Flow<List<Prestamo>>
    @Query("SELECT * FROM tblPrestamo WHERE idPrestamo= :idPrestamo")
    suspend fun getPrestamo(idPrestamo: Long): Prestamo?
    @Query("DELETE FROM tblPrestamo WHERE isbnLibro = :isbn")
    suspend fun eliminarPrestamo(isbn: String): Int

}