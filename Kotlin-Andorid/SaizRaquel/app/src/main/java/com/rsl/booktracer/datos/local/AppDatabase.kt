package com.rsl.booktracer.datos.local

import android.content.Context
import androidx.room.Database
import androidx.room.Room
import androidx.room.RoomDatabase
import com.rsl.booktracer.datos.local.entities.Libro
import com.rsl.booktracer.datos.local.entities.Persona
import com.rsl.booktracer.datos.local.entities.Prestamo

@Database(entities = [Libro::class, Persona::class, Prestamo::class], version = 2)
abstract class AppDatabase : RoomDatabase() {
    abstract fun libroDAO(): LibroDAO
    abstract fun personaDAO(): PersonaDAO
    abstract fun prestamoDAO(): PrestamoDAO

    companion object {
        @Volatile
        private var INSTANCE: AppDatabase? = null
        fun getDatabase(context: Context): AppDatabase {
            return com.rsl.booktracer.datos.local.AppDatabase.Companion.INSTANCE ?: synchronized(
                this
            ) {
                val instance = Room.databaseBuilder(
                    context.applicationContext,
                    com.rsl.booktracer.datos.local.AppDatabase::class.java,
                    "booktracer-db"
                ).fallbackToDestructiveMigration().build()
                com.rsl.booktracer.datos.local.AppDatabase.Companion.INSTANCE = instance
                instance
            }
        }
    }
}
