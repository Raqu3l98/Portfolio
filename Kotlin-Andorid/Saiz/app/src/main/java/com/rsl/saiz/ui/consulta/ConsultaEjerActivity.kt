package com.rsl.saiz.ui.consulta

import android.content.Intent
import android.os.Build
import android.os.Bundle
import androidx.activity.viewModels
import androidx.appcompat.app.AppCompatActivity
import androidx.core.widget.doAfterTextChanged
import androidx.lifecycle.LiveData
import androidx.recyclerview.widget.LinearLayoutManager
import com.rsl.saiz.R
import com.rsl.saiz.databinding.ActivityConsultaEjerBinding
import com.rsl.saiz.datos.AppDatabase
import com.rsl.saiz.datos.entities.Ejercicios
import com.rsl.saiz.datos.entities.Rutina
import com.rsl.saiz.ui.alta.AltaEjercicioActivity
import com.rsl.saiz.ui.consulta.adapters.EjerciciosAdapter
import com.rsl.saiz.ui.consulta.adapters.RutinaAdpater
import com.rsl.saiz.ui.consulta.viewModels.ConsultaEjerViewModel

class ConsultaEjerActivity : AppCompatActivity(), Eventos {
    private var rutinaId: Long = 0
    private lateinit var binding: ActivityConsultaEjerBinding
    private lateinit var adapter: EjerciciosAdapter
    private val ejerViewModel: ConsultaEjerViewModel by viewModels {
        val bbdd = AppDatabase.getDatabase(this)
        ConsultaViewModelFactory(bbdd.FitDAO())
    }

    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        binding = ActivityConsultaEjerBinding.inflate(layoutInflater)
        setContentView(binding.root)
        configurarRecycler()
        setSupportActionBar(binding.toolbar)
        supportActionBar?.setDisplayUseLogoEnabled(true)
        supportActionBar?.setLogo(R.drawable.img_gym)
        supportActionBar?.setDisplayUseLogoEnabled(true)
        binding.toolbar.setNavigationOnClickListener {
            finish()
        }
        rutinaId=intent.getLongExtra("rutinaId",0)
        ejerViewModel.getEjerciciosRutina(rutinaId)
        setupObservers()
       // adapter = EjerciciosAdapter(this)


        binding.btnAnnadir.setOnClickListener {
            val intent = Intent(this, AltaEjercicioActivity::class.java)
            intent.putExtra("rutinaId", rutinaId)
            startActivity(intent)
        }

    }

    private fun configurarRecycler() {
        adapter = EjerciciosAdapter(this)
        binding.recyclerViewEjer.adapter = adapter
        with(binding.recyclerViewEjer) {
            layoutManager = LinearLayoutManager(this@ConsultaEjerActivity)
            setHasFixedSize(true)
        }
    }

    private fun setupObservers() {
        ejerViewModel.allEjerciciosRutina.observe(this) { listaEjercicios ->
            adapter.submitList(listaEjercicios)
        }
    }

    override fun onClickRutina(rutina: Rutina) {
    }


}