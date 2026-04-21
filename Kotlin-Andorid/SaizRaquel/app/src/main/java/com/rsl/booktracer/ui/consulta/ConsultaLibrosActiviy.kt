package com.rsl.booktracer.ui.consulta

import android.content.Intent
import android.os.Bundle
import android.view.Menu
import android.view.MenuItem
import android.widget.Toast
import androidx.activity.viewModels
import androidx.appcompat.app.AlertDialog
import androidx.appcompat.app.AppCompatActivity
import androidx.recyclerview.widget.LinearLayoutManager
import com.rsl.booktracer.R
import com.rsl.booktracer.databinding.ActivityMainBinding
import com.rsl.booktracer.datos.local.AppDatabase
import com.rsl.booktracer.datos.local.LibroPresatado
import com.rsl.booktracer.ui.libro.AltaLibroActivity
import com.rsl.booktracer.ui.persona.AltaPersonaActivity
import kotlinx.coroutines.launch

class ConsultaLibrosActiviy : AppCompatActivity(), Eventos {
    private lateinit var binding: ActivityMainBinding
    private lateinit var adapter: LibroAdapter
    private val librosViewModel: LibrosViewModel by viewModels {
        val bbdd = AppDatabase.getDatabase(this)
        ConsultaViewModelFactory(bbdd.libroDAO(), bbdd.personaDAO(), bbdd.prestamoDAO())

    }

    override fun onCreate(savedInstanceState: Bundle?) {

        super.onCreate(savedInstanceState)
        binding = ActivityMainBinding.inflate(layoutInflater)
        setContentView(binding.root)
        setSupportActionBar(binding.toolbarMain)
        supportActionBar?.setDisplayUseLogoEnabled(true)
        supportActionBar?.setLogo(R.drawable.img_biblio)
        supportActionBar?.setDisplayUseLogoEnabled(true)
        setObservers()
        adapter = LibroAdapter(this)
        configurarRecycler()
        binding.btnAnnadirLibro.setOnClickListener {
            val intent = Intent(this, AltaLibroActivity::class.java)
            startActivity(intent)
        }
        binding.btnAnnadirPersona.setOnClickListener {
            val intent = Intent(this, AltaPersonaActivity::class.java)
            startActivity(intent)
        }

    }

    override fun onCreateOptionsMenu(menu: Menu?): Boolean {
        menuInflater.inflate(R.menu.toolbar_menu, menu)
        return true
    }

    override fun onOptionsItemSelected(item: MenuItem): Boolean {
        return when (item.itemId) {
            R.id.toolbar -> {
                finishAffinity()
                System.exit(0)
                true
            }

            else -> super.onOptionsItemSelected(item)
        }
    }

    private fun configurarRecycler() {
        with(binding.recyclerViewUsers) {
            adapter = this@ConsultaLibrosActiviy.adapter
            layoutManager = LinearLayoutManager(this@ConsultaLibrosActiviy)
            setHasFixedSize(true)
        }
    }

    private fun setObservers() {
        librosViewModel.allLibros.observe(this) { listaLibros ->
            adapter.submitList(listaLibros)
        }
    }

    override fun onUserClick(libroPrestado: LibroPresatado) {
        val libro = libroPrestado.libro
        if (libroPrestado.dniPersona == null) {
            AlertDialog.Builder(this)
                .setTitle("¿Desea eliminar ${libro.titulo}?")
                .setPositiveButton("Sí") { _, _ -> librosViewModel.eliminarLibro(libro) }
                .setNegativeButton("No", null).show()
        } else {
            AlertDialog.Builder(this)
                .setTitle("¿Desea devolver ${libro.titulo}?")
                .setPositiveButton("Sí") { _, _ -> librosViewModel.devolverLibro(libro) }
                .setNegativeButton("No", null).show()
        }
    }

    override fun pulsacionLarga(libroPrestado: LibroPresatado) {
        if (libroPrestado.dniPersona == null) {
            librosViewModel.allPersonas.observe(this) { personas ->
                if (personas.isEmpty()) {
                    Toast.makeText(this, "No hay personas registradas en la base de datos." +
                            "Añade alguna persona en el sitema primero.", Toast.LENGTH_LONG).show()
                    return@observe
                }

                val nombresPersonas = personas.map { "${it.nombre} (${it.dni})" }.toTypedArray()

                AlertDialog.Builder(this)
                    .setTitle("¿Prestar '${libroPrestado.libro.titulo}'?")
                    .setItems(nombresPersonas) { _, position ->
                        librosViewModel.prestarLibro(libroPrestado.libro, personas[position])
                    }
                    .setNegativeButton("No", null)
                    .show()
            }

        }
    }
}



