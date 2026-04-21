package com.rsl.saiz.datos

import android.content.Context
import androidx.room.Database
import androidx.room.Room
import androidx.room.RoomDatabase
import com.rsl.saiz.datos.entities.Ejercicios
import com.rsl.saiz.datos.entities.Rutina

@Database(entities = [Ejercicios::class, Rutina::class], version = 1)
abstract class AppDatabase: RoomDatabase() {
    abstract fun FitDAO(): FitDAO
    companion object{
        @Volatile
        private var INSTANCE: AppDatabase?=null
        fun getDatabase(context: Context): AppDatabase{
            return INSTANCE?: synchronized(this){
                val instance = Room.databaseBuilder(
                    context.applicationContext,
                    AppDatabase::class.java,
                    "fitFlow-db"
                ).build()
                INSTANCE=instance
                instance
            }
        }
    }
}