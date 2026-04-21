package com.rsl.saiz.ui.consulta

import android.content.Intent
import android.os.Bundle
import android.view.Menu
import androidx.activity.result.contract.ActivityResultContracts
import androidx.activity.viewModels
import androidx.appcompat.app.AppCompatActivity
import androidx.recyclerview.widget.LinearLayoutManager
import com.rsl.saiz.R
import com.rsl.saiz.databinding.ActivityConsultaRutBinding

import com.rsl.saiz.datos.AppDatabase
import com.rsl.saiz.datos.entities.Ejercicios
import com.rsl.saiz.datos.entities.Rutina
import com.rsl.saiz.ui.consulta.adapters.RutinaAdpater
import com.rsl.saiz.ui.consulta.viewModels.RutinaViewModel


class ConsultaRutinaActivity : AppCompatActivity(), Eventos {
    private lateinit var binding: ActivityConsultaRutBinding
    private lateinit var adapter: RutinaAdpater
    private val rutinaViewModel: RutinaViewModel by viewModels {
        val bbdd = AppDatabase.getDatabase(this)
        ConsultaViewModelFactory(bbdd.FitDAO())
    }

    override fun onCreate(savedInstanceState: Bundle?) {

        super.onCreate(savedInstanceState)
        binding = ActivityConsultaRutBinding.inflate(layoutInflater)
        setContentView(binding.root)
        setSupportActionBar(binding.toolbar)
        supportActionBar?.setDisplayUseLogoEnabled(true)
        supportActionBar?.setLogo(R.drawable.img_gym)
        supportActionBar?.setDisplayUseLogoEnabled(true)
        binding.toolbar.setNavigationOnClickListener {
            finish()
        }
        setObservers()
        adapter = RutinaAdpater(this)
        configurarRecycler()

    }

    override fun onCreateOptionsMenu(menu: Menu?): Boolean {
        menuInflater.inflate(R.menu.toolbar_menu, menu)
        return true
    }

    private fun configurarRecycler() {
        adapter = RutinaAdpater(this)
        binding.recyclerViewRutinas.adapter = adapter
        with(binding.recyclerViewRutinas) {

            layoutManager = LinearLayoutManager(this@ConsultaRutinaActivity)
            setHasFixedSize(true)
        }
    }

    private fun setObservers() {
        rutinaViewModel.allRutinas.observe(this) { listaRutinas ->
            adapter.submitList(listaRutinas)
        }
    }

    override fun onClickRutina(rutina: Rutina) {
        val intent = Intent(this@ConsultaRutinaActivity, ConsultaEjerActivity::class.java)
        intent.putExtra("rutinaId", rutina.rutinaId)
        resultadoActivity.launch(intent)
    }


    var resultadoActivity =
        registerForActivityResult(ActivityResultContracts.StartActivityForResult()) {

        }
}