package com.rsl.login.datos
import android.os.Parcelable
import kotlinx.parcelize.Parcelize
import kotlin.jvm.javaClass
@Parcelize
data class Caso(var codigo:String,var denominacion:String="",var fecha:String="", var observaciones:String="", var dni:String="", var estado:Boolean=false):
    Parcelable
{

    override fun equals(other: Any?): Boolean {
        if (this === other) return true
        if (javaClass != other?.javaClass) return false

        other as Caso

        return codigo == other.codigo
    }

    override fun hashCode(): Int {
        return codigo.hashCode()
    }

}
