package com.rsl.ej2saizraquel.vista

import android.app.Activity
import android.content.Intent
import android.os.Build
import android.os.Bundle
import androidx.activity.enableEdgeToEdge
import androidx.activity.result.contract.ActivityResultContracts
import androidx.appcompat.app.AppCompatActivity
import androidx.recyclerview.widget.LinearLayoutManager
import com.rsl.ej2saizraquel.R
import com.rsl.ej2saizraquel.databinding.ActivityConsultaProdBinding
import com.rsl.ej2saizraquel.datos.Categoria
import com.rsl.ej2saizraquel.datos.Empresa
import com.rsl.ej2saizraquel.datos.EventoProducto
import com.rsl.ej2saizraquel.datos.Producto

class ConsultaProducto: AppCompatActivity(), EventoProducto {
    private lateinit var binding: ActivityConsultaProdBinding
    private val empresa=Empresa.getInstance()
    private lateinit var categoria: Categoria
    private lateinit var linearLayout: LinearLayoutManager
    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        enableEdgeToEdge()
        binding = ActivityConsultaProdBinding.inflate(layoutInflater)
        setContentView(binding.root)
        setSupportActionBar(binding.toolbar3)
        binding.toolbar3.setNavigationOnClickListener {
            val intent= Intent()
            intent.putExtra("categoria",categoria)
            setResult(Activity.RESULT_OK,intent)
            finish()
        }
        binding.toolbar3.setOnMenuItemClickListener {
            menuItem->
            when(menuItem.itemId){
                R.id.casa->{
                    volverInicio()
                    true
                }
                else->false
            }
        }
        categoria=if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.TIRAMISU) {
            intent.getParcelableExtra("categoria", Categoria::class.java)!!
        }else{
            @Suppress("DEPRECATION")
            intent.getParcelableExtra("categoria")!!
        }
        configurarRecycler()
    }

    fun volverInicio() {
        val intent=Intent(this, ConsultaCategoria::class.java)
        startActivity(intent)
        finish()
    }

    private fun configurarRecycler() {
        linearLayout = LinearLayoutManager(this)
        binding.recycler.layoutManager = linearLayout
        binding.recycler.adapter = ProductoAdapter(categoria.lista_productos,this)
        binding.recycler.setHasFixedSize(true)
    }

    override fun pulsacionCortaProducto(producto: Producto) {
        intent= Intent(this, ActualizacionProduc::class.java)
        intent.putExtra("producto",producto)
        resultadoActivity.launch(intent)
    }
    var resultadoActivity =
        registerForActivityResult(ActivityResultContracts.StartActivityForResult()) {
                result->
            if(result.resultCode==Activity.RESULT_OK){
                val dato:Intent?=result.data
                if(dato!=null){
                    val producto= if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.TIRAMISU) {
                        dato.getParcelableExtra("producto", Producto::class.java)
                    } else {
                        @Suppress("DEPRECATION")
                        dato.getParcelableExtra("categoria")
                    }
                    val pos= categoria.lista_productos.indexOf(producto)
                    binding.recycler.adapter!!.notifyItemChanged(pos)
                }
            }
        }
}