package com.rsl.booktracer.datos.local

import androidx.room.Dao
import androidx.room.Insert
import androidx.room.OnConflictStrategy
import androidx.room.Query
import com.rsl.booktracer.datos.local.entities.Libro
import kotlinx.coroutines.flow.Flow

@Dao
interface LibroDAO {
    @Insert(onConflict = OnConflictStrategy.IGNORE)
    suspend fun altaLibro(libro: Libro): Long

    @Query("SELECT * FROM tblLibro")
    fun getLibros(): Flow<List<Libro>>

    @Query("SELECT * FROM tblLibro WHERE isbn=:isbnLibro")
    suspend fun getLibro(isbnLibro: String): Libro?

    @Query("SELECT EXISTS(SELECT 1 FROM tblLibro WHERE isbn= :isbnLibro)")
    suspend fun existeLibro(isbnLibro: String): Boolean

    @Query(
        "SELECT tblLibro.*, tblPrestamo.*FROM tblLibro " +
                "INNER JOIN tblPrestamo ON tblPrestamo.isbnLibro=tblLibro.isbn" +
                " WHERE tblPrestamo.isbnLibro= :isbnLibro"
    )
    suspend fun librosConPrestamo(isbnLibro: String): LibroPresatado?

    @Query("SELECT tblLibro.*, tblPrestamo.*, tblPersona.* FROM tblLibro " +
            "INNER JOIN tblPrestamo ON tblPrestamo.isbnLibro=tblLibro.isbn INNER JOIN tblPersona ON tblPersona.dni= tblPrestamo.dniPersona" +
            " WHERE tblPrestamo.isbnLibro= :isbnLibro AND tblPrestamo.dniPersona= :dni")
    suspend fun librosConPrestamo2(isbnLibro: String, dni: String): LibroPresatado?

    @Query("SELECT tblLibro.*, tblPrestamo.dniPersona, tblPersona.nombre AS nombrePersona, tblPrestamo.fechaPrestamo AS fecha FROM tblLibro LEFT JOIN tblPrestamo ON tblLibro.isbn = tblPrestamo.isbnLibro LEFT JOIN tblPersona ON tblPrestamo.dniPersona = tblPersona.dni")
    fun getLibrosConPrestamo(): Flow<List<LibroPresatado>>

    @Query("DELETE FROM tblLibro WHERE isbn= :isbnLibro")
    suspend fun eliminarLibro(isbnLibro: String)

}