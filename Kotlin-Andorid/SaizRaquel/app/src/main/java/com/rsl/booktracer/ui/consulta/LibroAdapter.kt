package com.rsl.booktracer.ui.consulta

import android.graphics.Color
import android.view.LayoutInflater
import android.view.View
import android.view.ViewGroup
import androidx.recyclerview.widget.DiffUtil
import androidx.recyclerview.widget.ListAdapter
import androidx.recyclerview.widget.RecyclerView
import com.rsl.booktracer.R
import com.rsl.booktracer.databinding.ListaLibrosBinding
import com.rsl.booktracer.datos.local.LibroPresatado
import com.rsl.booktracer.datos.local.entities.Libro
import com.rsl.booktracer.datos.local.entities.Persona

class LibroAdapter(private val listener: Eventos) :
    ListAdapter<LibroPresatado, LibroAdapter.LibroViewHolder>(UserDiffCallback()) {
    override fun onCreateViewHolder(
        parent: ViewGroup,
        viewType: Int
    ): LibroViewHolder {
        val view = LayoutInflater.from(parent.context).inflate(R.layout.lista_libros, parent, false)
        return LibroViewHolder(view)
    }

    override fun onBindViewHolder(holder: LibroViewHolder, position: Int) {
        val item = getItem(position)
        holder.bind(item, listener)
    }


    class LibroViewHolder(view: View) : RecyclerView.ViewHolder(view) {
        val binding = ListaLibrosBinding.bind(view)
        fun bind(libroPrestado: LibroPresatado, listener: Eventos) {
            val libro = libroPrestado.libro
            binding.txtIsbn.text = libro.isbn
            binding.txtAutor.text = libro.autor
            binding.txtTitulo.text = libro.titulo

            if (libroPrestado.dniPersona != null) {
                binding.vwPrestamo.setBackgroundColor(Color.parseColor("#C73838"))
                binding.txtPrestado.text = "PRESTADO"
                binding.txtPersonaPrestamo.text = libroPrestado.nombrePersona
                
                
                libroPrestado.fechaPrestamo?.let {
                    val sdf = java.text.SimpleDateFormat("dd/MM/yyyy", java.util.Locale.getDefault())
                    binding.txtFechaPrestamo.text = sdf.format(java.util.Date(it.toLong()))
                }
            } else {
                binding.vwPrestamo.setBackgroundColor(Color.parseColor("#81D15C"))
                binding.txtPrestado.text = "NO PRESTADO"
                binding.txtPersonaPrestamo.text = ""
                binding.txtFechaPrestamo.text = ""
                binding.imgTarjeta.setImageResource(R.drawable.img_lb_abr)
            }

            binding.tarjeta.setOnClickListener {
                listener.onUserClick(libroPrestado)
            }
            binding.tarjeta.setOnLongClickListener {
                listener.pulsacionLarga(libroPrestado)
                return@setOnLongClickListener true
            }
        }
    }

    class UserDiffCallback : DiffUtil.ItemCallback<LibroPresatado>() {
        override fun areItemsTheSame(oldItem: LibroPresatado, newItem: LibroPresatado) =
            oldItem.libro.isbn == newItem.libro.isbn

        override fun areContentsTheSame(oldItem: LibroPresatado, newItem: LibroPresatado) =
            oldItem == newItem
    }
    /*
    CELIA
    private fun prestarLibro(libroConPrestamo: LibroConPrestamo) {
        // Primero cargar las personas
        libroViewModel.cargarPersonas()

        libroViewModel.todasPersonas.observe(this) { personas ->
            if (personas.isEmpty()) {
                Toast.makeText(this, "No hay personas registradas. Añade personas primero.", Toast.LENGTH_LONG).show()
                return@observe
            }

            // Crear array con los nombres de las personas para mostrar
            val nombresPersonas = personas.map { "${it.nombrePersona} (${it.dni})" }.toTypedArray()

            AlertDialog.Builder(this)
                .setTitle("Prestar '${libroConPrestamo.libro.titulo}'")
                .setItems(nombresPersonas) { _, position ->
                    // Obtener el DNI de la persona seleccionada
                    val personaSeleccionada = personas[position]
                    libroViewModel.prestarLibro(libroConPrestamo.libro.isbn, personaSeleccionada.dni)
                }
                .setNegativeButton("Cancelar", null)
                .show()
        }
    }

     */
}
