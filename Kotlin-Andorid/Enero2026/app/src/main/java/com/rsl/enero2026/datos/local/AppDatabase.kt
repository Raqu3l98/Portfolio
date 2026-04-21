package com.rsl.enero2026.datos.local
import android.content.Context
import androidx.room.Database
import androidx.room.Room
import androidx.room.RoomDatabase
import com.rsl.enero2026.datos.local.entities.Alumno
import com.rsl.enero2026.datos.local.entities.Curso
import com.rsl.enero2026.datos.local.entities.Usuario
@Database(entities = [Usuario::class, Alumno::class, Curso::class], version = 1 ) //Si cambio la estructura de las tablas la version cambiara
abstract class AppDatabase : RoomDatabase() {
    abstract fun userDao(): UsuarioDao
    abstract fun alumnoDao(): AlumnoDAO
    abstract fun cursoDao(): CursoDAO
    companion object { //Dato de tipo estatico, patron singleton, solo habra una instancia de la base de datos
        @Volatile //Se asegura de que los valores de la base de datos siempre este actualizado y sea visible en todas las partes de la base
        private var INSTANCE: AppDatabase? = null
        fun getDatabase(context: Context): AppDatabase {
            return INSTANCE ?: synchronized(this) {
                val instance = Room.databaseBuilder(
                    context.applicationContext,
                    AppDatabase::class.java,
                    "usuarios-db"
                ).build()
                INSTANCE = instance
                instance
            }
        }
    }
}