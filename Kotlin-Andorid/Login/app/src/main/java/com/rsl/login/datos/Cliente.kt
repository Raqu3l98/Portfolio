package com.rsl.login.datos

import android.os.Parcelable
import kotlinx.parcelize.Parcelize

@Parcelize
data class Cliente(var nombre: String, var dni:String, var telefono:String, var email:String):
    Parcelable{
    override fun equals(other: Any?): Boolean {
        if (this === other) return true
        if (javaClass != other?.javaClass) return false

        other as Cliente

        return dni == other.dni
    }

    override fun hashCode(): Int {
        return dni.hashCode()
    }
}
