package com.rsl.saiz.ui.consulta.viewModels

import androidx.lifecycle.LiveData
import androidx.lifecycle.MutableLiveData
import androidx.lifecycle.ViewModel
import androidx.lifecycle.asLiveData
import androidx.lifecycle.viewModelScope
import com.rsl.saiz.datos.entities.Ejercicios
import com.rsl.saiz.datos.entities.Rutina
import com.rsl.saiz.datos.repository.FitRepository
import kotlinx.coroutines.launch

class RutinaViewModel(private val repository: FitRepository) : ViewModel() {
    val allRutinas: LiveData<List<Rutina>> = repository.allRutina.asLiveData()
    val ejerRutinaSeleccionada = MutableLiveData<Ejercicios?>()

    }

