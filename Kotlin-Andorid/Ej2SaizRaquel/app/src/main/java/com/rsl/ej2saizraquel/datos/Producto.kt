package com.rsl.ej2saizraquel.datos

import android.os.Parcelable
import kotlinx.parcelize.Parcelize

@Parcelize
data class Producto(
    var cod_producto:String, val cod_categoria:String, val denom_producto:String,
    var precio: Float, val color: String, var existencias: Int): Parcelable{
    override fun equals(other: Any?): Boolean {
        if (this === other) return true
        if (javaClass != other?.javaClass) return false

        other as Producto

        return cod_producto == other.cod_producto
    }

    override fun hashCode(): Int {
        return cod_producto.hashCode()
    }

}
