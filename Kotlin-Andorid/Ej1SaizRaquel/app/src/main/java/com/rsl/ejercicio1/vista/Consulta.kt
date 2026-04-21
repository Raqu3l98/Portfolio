package com.rsl.ejercicio1.vista

import android.app.Activity
import android.content.Context
import android.content.Intent
import android.net.Uri
import android.os.Build
import android.os.Bundle
import android.view.View
import android.widget.Toast
import androidx.activity.enableEdgeToEdge
import androidx.activity.result.contract.ActivityResultContracts
import androidx.appcompat.app.AlertDialog
import androidx.appcompat.app.AppCompatActivity
import androidx.recyclerview.widget.LinearLayoutManager
import com.rsl.ejercicio1.databinding.ActivityConsultaBinding
import com.rsl.ejercicio1.datos.Empresa
import com.rsl.ejercicio1.datos.Evento
import com.rsl.ejercicio1.datos.Vehiculo

class Consulta : AppCompatActivity(), Evento {
    private val empresa = Empresa.getInstance()
    private lateinit var linearLayout: LinearLayoutManager
    private var tipo = 0
    private lateinit var binding: ActivityConsultaBinding
    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        enableEdgeToEdge()
        binding = ActivityConsultaBinding.inflate(layoutInflater)
        setContentView(binding.root)
        setSupportActionBar(binding.toolbar)
        binding.toolbar.setNavigationOnClickListener {
            val intent=Intent(this, MainActivity::class.java)
            startActivity(intent)
            finish()
        }
        tipo = intent.getIntExtra("permisos", 0)
        configurarRecycler()
        if (tipo == 1) {
            binding.btnAnyadir.setVisibility(View.VISIBLE)
            binding.btnAnyadir.setOnClickListener {
                altaVehiculos()
            }
        } else {
            binding.btnAnyadir.setVisibility(View.INVISIBLE)
        }

    }

    private fun altaVehiculos() {
        intent = Intent(this, Alta::class.java)
        resultadoAlta.launch(intent)
    }

    var resultadoAlta =
        registerForActivityResult(ActivityResultContracts.StartActivityForResult()) {
            if (it.resultCode == RESULT_OK) {
                actualizarRecycler()
            }
        }

    private fun configurarRecycler() {
        linearLayout = LinearLayoutManager(this)
        binding.recycler.layoutManager = linearLayout
        binding.recycler.adapter = VehiculoAdapter(empresa.getVehiculos(), this, tipo)
        binding.recycler.setHasFixedSize(true)
    }

    override fun pulsacionCorta(vehiculo: Vehiculo) {
        if (tipo == 1) {
            if (vehiculo.estado) {
                AlertDialog.Builder(this).setTitle("¿Desea eliminar?")
                    .setMessage("¿Está seguro de eliminar el vehículo?")
                    .setPositiveButton("Sí") { _, _ ->
                        empresa.eliminarVehiculo(vehiculo)
                        actualizarRecycler()
                    }
                    .setNegativeButton("No", null).show()
            }
        }

    }

    private fun actualizarRecycler() {
        binding.recycler.adapter = VehiculoAdapter(empresa.getVehiculos(), this, tipo)
    }

    override fun pulsacionLarga(vehiculo: Vehiculo) {
        if (tipo == 0) {
            if (!vehiculo.estado) {
                AlertDialog.Builder(this).setTitle("Reparación completado")
                    .setMessage("¿El vehículo seleccionado está ya reparado?")
                    .setPositiveButton("Sí") { _, _ ->
                        empresa.cerrarTicket(vehiculo)
                        enviarEmail(vehiculo)
                        actualizarRecycler()
                    }
                    .setNegativeButton("No", null).show()
            }
        }
    }

    private fun enviarEmail(vehiculo: Vehiculo) {
        val intent = Intent(Intent.ACTION_SEND).apply {
            type = "message/rfc822"
            putExtra(Intent.EXTRA_EMAIL, arrayOf(vehiculo.email))
            putExtra(Intent.EXTRA_SUBJECT, "Su vehículo ha sido reparado")
        }

        val chooser = Intent.createChooser(intent, "Enviar correo con")

        if (intent.resolveActivity(packageManager) != null) {
            startActivity(chooser)
        } else {
            Toast.makeText(this, "No hay aplicaciones de correo instaladas", Toast.LENGTH_LONG)
                .show()
        }
    }

}

