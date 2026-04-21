package com.rsl.ejercicio1.datos

import android.os.Parcelable
import kotlinx.parcelize.Parcelize

@Parcelize
data class Vehiculo(var dni:String, var nombre:String, var apellidos:String, var email:String, var matricula:String, var modelo:String, var fecha_entrega: String, var observaciones: String, var estado: Boolean):
    Parcelable{
    override fun equals(other: Any?): Boolean {
        if (this === other) return true
        if (javaClass != other?.javaClass) return false

        other as Vehiculo

        return matricula == other.matricula
    }

    override fun hashCode(): Int {
        return matricula.hashCode()
    }
}
