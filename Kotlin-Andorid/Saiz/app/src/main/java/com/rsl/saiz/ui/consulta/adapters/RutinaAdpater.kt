package com.rsl.saiz.ui.consulta.adapters

import android.graphics.Color
import android.view.LayoutInflater
import android.view.View
import android.view.ViewGroup
import androidx.recyclerview.widget.DiffUtil
import androidx.recyclerview.widget.ListAdapter
import androidx.recyclerview.widget.RecyclerView
import com.rsl.saiz.R
import com.rsl.saiz.databinding.TarjetasRutinasBinding
import com.rsl.saiz.datos.EjerciciosRutina
import com.rsl.saiz.datos.entities.Rutina
import com.rsl.saiz.ui.consulta.Eventos

class RutinaAdpater(private val listener: Eventos): ListAdapter<Rutina, RutinaAdpater.RutinaViewHolder>(RutinaDiffCallback()) {
    override fun onCreateViewHolder(
        parent: ViewGroup,
        viewType: Int
    ): RutinaViewHolder {
        val view = LayoutInflater.from(parent.context).inflate(R.layout.tarjetas_rutinas, parent, false)
        return RutinaViewHolder(view)
    }

    override fun onBindViewHolder(holder: RutinaViewHolder, position: Int) {
        val item = getItem(position)
        holder.bind(item, listener)
    }


    class RutinaViewHolder(view: View) : RecyclerView.ViewHolder(view) {
        val binding= TarjetasRutinasBinding.bind(view)

        fun bind(rutina: Rutina, listener: Eventos) {
            binding.txtRutina.text=rutina.nombreRutina
            val dificultad= rutina.dificultad
            if(dificultad==0){
              binding.txtDif.text="Baja"
              binding.tarjetaEjercicio.setBackgroundColor(Color.parseColor("#81D15C"))
            }else if(dificultad==1){
                binding.txtDif.text="Media"
                binding.tarjetaEjercicio.setBackgroundColor(Color.YELLOW)
            }else if(dificultad==2){
                binding.txtDif.text="Alta"
                binding.tarjetaEjercicio.setBackgroundColor(Color.parseColor("#C73838"))
            }else{
                binding.txtDif.text="Dificultad no especifícada"
            }
            binding.tarjetaEjercicio.setOnClickListener {
                listener.onClickRutina(rutina)
            }
        }
    }
    class RutinaDiffCallback: DiffUtil.ItemCallback<Rutina>(){
        override fun areItemsTheSame(oldItem: Rutina, newItem: Rutina) = oldItem.rutinaId == newItem.rutinaId
        override fun areContentsTheSame(oldItem: Rutina, newItem: Rutina) = oldItem == newItem
    }
}