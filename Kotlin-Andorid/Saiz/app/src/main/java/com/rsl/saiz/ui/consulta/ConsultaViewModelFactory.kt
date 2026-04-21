package com.rsl.saiz.ui.consulta

import androidx.lifecycle.ViewModel
import androidx.lifecycle.ViewModelProvider
import com.rsl.saiz.datos.FitDAO
import com.rsl.saiz.datos.repository.FitRepository
import com.rsl.saiz.ui.consulta.viewModels.ConsultaEjerViewModel
import com.rsl.saiz.ui.consulta.viewModels.RutinaViewModel

class ConsultaViewModelFactory(private val fitDAO: FitDAO): ViewModelProvider.Factory {
    val repository= FitRepository(fitDAO)
    override fun <T : ViewModel> create(modelClass: Class<T>): T {
        if(modelClass.isAssignableFrom(RutinaViewModel::class.java)){
            @Suppress ("UNCHECKED_CAST")
            return RutinaViewModel(repository) as T
        }
         if(modelClass.isAssignableFrom(ConsultaEjerViewModel::class.java)){
            @Suppress ("UNCHECKED_CAST")
            return ConsultaEjerViewModel(repository,) as T
        }

        throw IllegalArgumentException("Unknown ViewModel class")
    }
}