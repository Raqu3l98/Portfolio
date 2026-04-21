package com.rsl.ejercicio1.vista

import android.graphics.Color
import android.view.LayoutInflater
import android.view.View
import android.view.ViewGroup
import androidx.recyclerview.widget.RecyclerView
import com.rsl.ejercicio1.R
import com.rsl.ejercicio1.datos.Evento
import com.rsl.ejercicio1.datos.Vehiculo
import com.rsl.ejercicio1.databinding.ListaVehiculosBinding

class VehiculoAdapter(
    private val listaVehiculos: List<Vehiculo>,
    private val listener: Evento,
    private val tipo: Int
) : RecyclerView.Adapter<VehiculoAdapter.ViewHolder>() {
    override fun onCreateViewHolder(parent: ViewGroup, viewType: Int): VehiculoAdapter.ViewHolder {
        val view =
            LayoutInflater.from(parent.context).inflate(R.layout.lista_vehiculos, parent, false)
        return ViewHolder(view)
    }

    override fun onBindViewHolder(holder: ViewHolder, position: Int) {
        val vehiculo=listaVehiculos[position]
        if(vehiculo.estado){
            holder.binding.contenedor.setBackgroundColor(Color.parseColor("#81D15C"))
        }else{
            holder.binding.contenedor.setBackgroundColor(Color.parseColor("#C73838"))
        }
        with(holder){
            binding.txtMatricula.text=vehiculo.matricula
            binding.txtModelo.text=vehiculo.modelo
            binding.txtNombre.text=vehiculo.nombre
            if(vehiculo.estado){
                binding.txtEstado.text="REPARADO"
            }else{
                binding.txtEstado.text="EN REPARACIÓN"
            }
            metodo(vehiculo,tipo)
        }
    }

    override fun getItemCount()=listaVehiculos.size
    inner class ViewHolder(view: View) : RecyclerView.ViewHolder(view) {
        val binding = ListaVehiculosBinding.bind(view)
        fun metodo(vehiculo: Vehiculo, tipo: Int) {
            binding.contenedor.setOnClickListener {
                listener.pulsacionCorta(vehiculo)
            }
            if (tipo == 0) {
                binding.contenedor.setOnLongClickListener {
                    if (vehiculo.estado == false) {
                        listener.pulsacionLarga(vehiculo)
                    }
                    return@setOnLongClickListener true;
                }
            }
        }
    }
}
