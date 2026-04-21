package com.rsl.enero2026.ui.login

import androidx.lifecycle.ViewModel
import androidx.lifecycle.ViewModelProvider
import com.rsl.enero2026.datos.local.AlumnoDAO
import com.rsl.enero2026.datos.local.CursoDAO
import com.rsl.enero2026.datos.local.UsuarioDao
import com.rsl.enero2026.datos.repository.UserRepository

//La sintaxis de esta clase siempre es la misma, cambiarián solo los DAO
class UserViewModelFactory(private val userDao: UsuarioDao, private val alumnoDao: AlumnoDAO, private val cursoDao: CursoDAO) : ViewModelProvider.Factory {
    override fun <T : ViewModel> create(modelClass: Class<T>): T {
        if (modelClass.isAssignableFrom(UserViewModel::class.java)) {
            // 1. Creamos el repositorio usando el DAO
            val repository = UserRepository(userDao, alumnoDao, cursoDao)
            // 2. Pasamos el repositorio al ViewModel
            @Suppress("UNCHECKED_CAST")
            return UserViewModel(repository) as T
        }
        throw IllegalArgumentException("Unknown ViewModel class")
    }
}