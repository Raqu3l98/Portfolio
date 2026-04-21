package com.rsl.ejercicio1.datos

import android.content.Context
import android.content.Intent
import android.net.Uri
import android.os.Parcelable
import kotlinx.parcelize.Parcelize
import java.io.Serializable

@Parcelize
class Empresa() : Parcelable {
    //Patrón singleton
    companion object {
        @Volatile
        private var instance: Empresa? = null
        fun getInstance(): Empresa {
            return instance ?: synchronized(this) {
                instance ?: Empresa().also {
                    instance =
                        it //it Nombre por defecto que Kotlin le da a un parámetro cuando hay una lambda con un solo parámetro
                }
            }
        }
    }

    private val listaVehiculos = mutableListOf<Vehiculo>()

    init {
        registrarVehiculos()
    }

    fun getVehiculos() = listaVehiculos
    private fun registrarVehiculos() {
        listaVehiculos.add(
            Vehiculo(
                "123D",
                "Pepe",
                "",
                "pepe@email.es",
                "12345",
                "Seat Panda",
                "",
                "",
                false
            )
        )
        listaVehiculos.add(
            Vehiculo(
                "456L",
                "Maria",
                "",
                "maria@email.es",
                "78965",
                "Corola",
                "",
                "12/01/2026",
                true
            )
        )
        listaVehiculos.add(
            Vehiculo(
                "8564C",
                "Carlos",
                "",
                "carlos@email.es",
                "856423",
                "Ibiza",
                "18/12/2025",
                "",
                true
            )
        )
        listaVehiculos.add(
            Vehiculo(
                "4563217P",
                "Paula",
                "",
                "paula@email.es",
                "7565423",
                "Passat",
                "",
                "",
                false
            )
        )
    }

    fun cerrarTicket(vehiculo: Vehiculo): Boolean {
        var resultado = false
        val pos = listaVehiculos.indexOfFirst { it.matricula == vehiculo.matricula }
        if (pos != -1) {
            val vehiculoReparado = listaVehiculos[pos]
            vehiculoReparado.estado = true
            resultado = true
        }

        return resultado
    }


    fun eliminarVehiculo(vehiculo: Vehiculo): Boolean {
        var resultado = false
        if (vehiculo.estado) {
            val pos = listaVehiculos.indexOfFirst { it.matricula == vehiculo.matricula }
            if (pos != -1) {
                listaVehiculos.remove(listaVehiculos[pos])
                resultado = true
            }
        }
        return resultado
    }

    fun altaVehiculos(vehiculo: Vehiculo) {
        listaVehiculos.add(vehiculo)
    }


}
