package com.rsl.login.vista

import android.graphics.Color
import android.view.LayoutInflater
import android.view.View
import android.view.ViewGroup
import androidx.recyclerview.widget.RecyclerView
import com.rsl.login.databinding.ListaAbogadoBinding
import com.rsl.login.datos.Caso
import com.rsl.login.R
import com.rsl.login.datos.Evento

class CasoAdapter(
    private val listaCasos: List<Caso>,
    private val listener: Evento,
    private val tipo: Int
) :
    RecyclerView.Adapter<CasoAdapter.ViewHolder>() {
    override fun onCreateViewHolder( //Infle el diseño de cada elemento
        parent: ViewGroup,
        viewType: Int
    ): ViewHolder {
        val view =
            LayoutInflater.from(parent.context).inflate(R.layout.lista_abogado, parent, false)
        return ViewHolder(view)
    }

    override fun onBindViewHolder(
        holder: ViewHolder,
        position: Int
    ) {
        val caso = listaCasos[position]
        if (caso.estado) {
            holder.binding.contenedor.setBackgroundColor(Color.CYAN)
        } else {
            holder.binding.contenedor.setBackgroundColor(Color.LTGRAY)
        }
        with(holder) {
            binding.txtCodigo.text = caso.codigo
            binding.txtDenominacion.text = caso.denominacion
            binding.txtCliente.text = caso.dni
            metodo(caso, tipo)
        }

    }

    override fun getItemCount() = listaCasos.size


    inner class ViewHolder(view: View) : RecyclerView.ViewHolder(view) {
        val binding = ListaAbogadoBinding.bind(view)
        fun metodo(caso: Caso, tipo: Int) {
            binding.contenedor.setOnClickListener {
                listener.pulsacionCorta(caso)
            }
            if (tipo == 1) {
                binding.contenedor.setOnLongClickListener {
                    if (caso.estado == false) {
                        binding.contenedor.setBackgroundColor(Color.CYAN);
                        listener.pulsacionLarga(caso);
                    }
                    return@setOnLongClickListener true;
                }
            }

        }
    }
}