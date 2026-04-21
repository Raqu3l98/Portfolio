package com.rsl.ej2saizraquel.vista

import android.view.LayoutInflater
import android.view.View
import android.view.ViewGroup
import androidx.recyclerview.widget.RecyclerView
import com.rsl.ej2saizraquel.R
import com.rsl.ej2saizraquel.databinding.ListaCategoriasBinding
import com.rsl.ej2saizraquel.databinding.ListaProductosBinding
import com.rsl.ej2saizraquel.datos.Categoria
import com.rsl.ej2saizraquel.datos.Producto



class ProductoAdapter (private val listaProductos: List<Producto>, private val listener: ConsultaProducto): RecyclerView.Adapter<ProductoAdapter.ViewHolder>(){
    override fun onCreateViewHolder(parent: ViewGroup, viewType: Int): ProductoAdapter.ViewHolder {
        val view =
            LayoutInflater.from(parent.context).inflate(R.layout.lista_productos, parent, false)
        return ViewHolder(view)
    }

    override fun onBindViewHolder(holder: ProductoAdapter.ViewHolder, position: Int) {
        val producto = listaProductos[position]
        with(holder) {
            binding.txtCodProducto.text=producto.cod_producto
            binding.txtDenomProducto.text=producto.denom_producto
            binding.txtPrecioo.text=producto.precio.toString()
            binding.txtExistencias.text=producto.existencias.toString()
            metodo(producto)
        }
    }

    override fun getItemCount()=listaProductos.size
    inner class ViewHolder(view: View) : RecyclerView.ViewHolder(view) {
        val binding = ListaProductosBinding.bind(view)
        fun metodo(producto: Producto) {
            binding.contenedor.setOnClickListener {
                listener.pulsacionCortaProducto(producto)
            }
        }
    }
}