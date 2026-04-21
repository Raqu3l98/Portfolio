package com.rsl.booktracer.ui.consulta


import androidx.lifecycle.LiveData
import androidx.lifecycle.MutableLiveData
import androidx.lifecycle.ViewModel
import androidx.lifecycle.asLiveData
import androidx.lifecycle.viewModelScope
import com.rsl.booktracer.datos.local.entities.Persona
import com.rsl.booktracer.datos.repository.AppRepository
import kotlinx.coroutines.launch

class PersonaViewModel(private val repository: AppRepository) : ViewModel() {
    val allPersonas: LiveData<List<Persona>> = repository.allPersonas.asLiveData()
    val operacionExistosa = MutableLiveData<Long>()
    fun insertPersona(persona: Persona) {
        if (persona.dni.isEmpty() && persona.nombre.isEmpty()){
            operacionExistosa.postValue(-2)
            return
        }
        viewModelScope.launch {
            try{
                val personaExiste=repository.existePersona(persona.dni)
                if(personaExiste){
                    operacionExistosa.postValue(-7L)
                }else{
                    val id=repository.altaPersona(persona)
                    operacionExistosa.postValue(id)
                }
            }catch (e:Exception){
                operacionExistosa.postValue(-1L)
            }
        }
    }
}