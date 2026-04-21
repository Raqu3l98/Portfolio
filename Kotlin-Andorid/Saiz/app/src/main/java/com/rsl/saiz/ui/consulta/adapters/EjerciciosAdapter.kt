package com.rsl.saiz.ui.consulta.adapters

import android.graphics.Color
import android.view.LayoutInflater
import android.view.View
import android.view.ViewGroup
import androidx.recyclerview.widget.DiffUtil
import androidx.recyclerview.widget.ListAdapter
import androidx.recyclerview.widget.RecyclerView
import com.rsl.saiz.R
import com.rsl.saiz.databinding.TarjetasEjerciciosBinding
import com.rsl.saiz.databinding.TarjetasRutinasBinding
import com.rsl.saiz.datos.entities.Ejercicios
import com.rsl.saiz.datos.entities.Rutina
import com.rsl.saiz.ui.consulta.Eventos
import com.rsl.saiz.ui.consulta.adapters.RutinaAdpater.RutinaViewHolder


class EjerciciosAdapter(private val listener: Eventos) :
    ListAdapter<Ejercicios, EjerciciosAdapter.EjerciciosViewHolder>(EjerciciosDiffCallback()) {
    override fun onCreateViewHolder(
        parent: ViewGroup,
        viewType: Int
    ): EjerciciosViewHolder {
        val view =
            LayoutInflater.from(parent.context).inflate(R.layout.tarjetas_ejercicios, parent, false)
        return EjerciciosViewHolder(view)
    }

    override fun onBindViewHolder(
        holder: EjerciciosViewHolder,
        position: Int
    ) {
        val user = getItem(position)
        holder.bind(user, listener)
    }


    class EjerciciosViewHolder(view: View) : RecyclerView.ViewHolder(view) {
        val binding = TarjetasEjerciciosBinding.bind(view)
        fun bind(ejercicios: Ejercicios, listener: Eventos) {
            binding.txtEjer.text = ejercicios.nombreEjercicio
            binding.txtRep.text = ejercicios.repiticiones.toString()
        }
    }

    class EjerciciosDiffCallback : DiffUtil.ItemCallback<Ejercicios>() {
        override fun areItemsTheSame(oldItem: Ejercicios, newItem: Ejercicios) =
            oldItem.idEjercicios == newItem.idEjercicios

        override fun areContentsTheSame(oldItem: Ejercicios, newItem: Ejercicios) =
            oldItem == newItem
    }

}