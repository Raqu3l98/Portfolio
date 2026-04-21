package com.rsl.ej2saizraquel.datos

import android.os.Parcelable
import kotlinx.parcelize.Parcelize


@Parcelize
data class Categoria(
    var cod_categoria: String,
    var denom_categoria: String,
    var lista_productos: MutableList<Producto> = mutableListOf()
) : Parcelable {

    var numero_productos: Int = 0
    override fun equals(other: Any?): Boolean {
        if (this === other) return true
        if (javaClass != other?.javaClass) return false

        other as Categoria

        return cod_categoria == other.cod_categoria
    }

    override fun hashCode(): Int {
        return cod_categoria.hashCode()
    }

    fun anyadirProducto(producto: Producto) {
        lista_productos.add(producto)
    }

    fun contarProductos() = lista_productos.size
    fun getProductos() = lista_productos
    fun buscarProducto(codigo: String): Producto? {
        return lista_productos.firstOrNull() { it.cod_producto == codigo }

    }
}
