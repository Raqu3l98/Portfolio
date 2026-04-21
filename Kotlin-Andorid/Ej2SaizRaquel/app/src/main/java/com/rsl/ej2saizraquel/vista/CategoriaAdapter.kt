package com.rsl.ej2saizraquel.vista

import android.view.LayoutInflater
import android.view.View
import android.view.ViewGroup
import androidx.recyclerview.widget.RecyclerView
import com.rsl.ej2saizraquel.R
import com.rsl.ej2saizraquel.datos.Categoria
import com.rsl.ej2saizraquel.databinding.ListaCategoriasBinding

class CategoriaAdapter(private val listaCategorias: List<Categoria>, private val listener: ConsultaCategoria): RecyclerView.Adapter<CategoriaAdapter.ViewHolder>() {
    override fun onCreateViewHolder(parent: ViewGroup, viewType: Int): CategoriaAdapter.ViewHolder {
        val view =
            LayoutInflater.from(parent.context).inflate(R.layout.lista_categorias, parent, false)
        return ViewHolder(view)
    }

    override fun onBindViewHolder(holder: CategoriaAdapter.ViewHolder, position: Int) {
        val categoria = listaCategorias[position]
        with(holder) {
            binding.txtCodigoCat.text=categoria.cod_categoria
            binding.txtDenomCat.text=categoria.denom_categoria
            binding.txtNumProductos.text=categoria.lista_productos.size.toString()
            metodo(categoria)
        }
    }

    override fun getItemCount()=listaCategorias.size
    inner class ViewHolder(view: View) : RecyclerView.ViewHolder(view) {
        val binding = ListaCategoriasBinding.bind(view)
        fun metodo(categoria: Categoria) {
            binding.contenedor.setOnClickListener {
                listener.pulsacionCortaCat(categoria)
            }
        }
    }
}