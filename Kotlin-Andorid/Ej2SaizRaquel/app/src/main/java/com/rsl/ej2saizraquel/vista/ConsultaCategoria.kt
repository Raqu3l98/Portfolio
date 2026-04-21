package com.rsl.ej2saizraquel.vista

import android.app.Activity
import android.content.Intent
import android.os.Build
import android.os.Bundle
import androidx.activity.enableEdgeToEdge
import androidx.activity.result.contract.ActivityResultContracts
import androidx.appcompat.app.AppCompatActivity
import androidx.recyclerview.widget.LinearLayoutManager
import com.rsl.ej2saizraquel.databinding.ActivityConsultaCatBinding
import com.rsl.ej2saizraquel.datos.Categoria
import com.rsl.ej2saizraquel.datos.Empresa
import com.rsl.ej2saizraquel.datos.EventoCategoria

class ConsultaCategoria : AppCompatActivity(), EventoCategoria {
    private lateinit var binding: ActivityConsultaCatBinding
    private val empresa=Empresa.getInstance()
    private lateinit var linearLayout: LinearLayoutManager
    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        enableEdgeToEdge()
        binding = ActivityConsultaCatBinding.inflate(layoutInflater)
        setContentView(binding.root)
        setSupportActionBar(binding.toolbar2)
        binding.toolbar2.setNavigationOnClickListener {
            finish()
        }
        configurarRecycler()
    }

    private fun configurarRecycler() {
        linearLayout = LinearLayoutManager(this)
        binding.recycler.layoutManager = linearLayout
        binding.recycler.adapter = CategoriaAdapter(empresa.getCategorias(),this)
        binding.recycler.setHasFixedSize(true)
    }

    override fun pulsacionCortaCat(categoria: Categoria) {
        intent= Intent(this, ConsultaProducto::class.java)
        intent.putExtra("categoria",categoria)
        resultadoActivity.launch(intent)
    }
    var resultadoActivity =
        registerForActivityResult(ActivityResultContracts.StartActivityForResult()) {
                result->
            if(result.resultCode==Activity.RESULT_OK){
                val dato:Intent?=result.data
                if(dato!=null){
                    val categoria= if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.TIRAMISU) {
                        dato.getParcelableExtra("categoria", Categoria::class.java)
                    } else {
                        @Suppress("DEPRECATION")
                        dato.getParcelableExtra("categoria")
                    }
                    val pos=empresa.getCategorias().indexOf(categoria)
                    binding.recycler.adapter!!.notifyItemChanged(pos)
                }
            }
        }
}