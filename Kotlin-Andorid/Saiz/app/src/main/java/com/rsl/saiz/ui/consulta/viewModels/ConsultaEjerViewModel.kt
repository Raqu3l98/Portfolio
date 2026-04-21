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

class ConsultaEjerViewModel(private val repository: FitRepository) : ViewModel() {
    val rutinaSeleccionada = MutableLiveData<Rutina?>()
    val operacionExistosa = MutableLiveData<Long>()
    val allEjercicios: LiveData<List<Ejercicios>> = repository.allEjercicios.asLiveData()


    private val _allEjerciciosRutina= MutableLiveData<List<Ejercicios>>()
    val allEjerciciosRutina: LiveData<List<Ejercicios>> = _allEjerciciosRutina
    fun getEjerciciosRutina(idRutina:Long){
        viewModelScope.launch {
            repository.getEjerciciosRutina(idRutina).collect { ejercicios->
                _allEjerciciosRutina.postValue(ejercicios)
            }
        }
    }

    fun insertEjercicio(ejercicios: Ejercicios) {
        if (ejercicios.nombreEjercicio.isEmpty() && ejercicios.repiticiones.toString().isEmpty()) {
            operacionExistosa.postValue(-2)
            return
        }
        viewModelScope.launch {
            try {
                val id = repository.altaEjercicio(ejercicios)
                operacionExistosa.postValue(id)
            } catch (e: Exception) {
                operacionExistosa.postValue(-1L)
            }
        }
    }

}