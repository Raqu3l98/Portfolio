package com.rsl.ej2saizraquel.datos

import android.os.Parcelable
import kotlinx.parcelize.Parcelize

@Parcelize
class Empresa : Parcelable {
    companion object {
        @Volatile
        private var instance: Empresa? = null
        fun getInstance(): Empresa {
            return instance ?: synchronized(this) {
                instance ?: Empresa().also {
                    instance = it
                }
            }
        }
    }
    private var listaCategoria = listOf<Categoria>(
        Categoria("SHRT", "Camisetas y tops"),
        Categoria("BLS", "Blusas y camisas"),
        Categoria("BTM", "Pantalones"),
        Categoria("JNS", "Vaqueros"),
        Categoria("SHS", "Zapatos"),
        Categoria("ACC", "Accesorios")
    )
init {
    cargarProductos()
}

    private fun cargarProductos() {
        for(cat in listaCategoria){
            if(cat.cod_categoria.equals("SHRT")){
                cat.anyadirProducto(Producto("S1",cat.cod_categoria,"Camiseta de manga corta",15.0F,"Morado",60))
                cat.anyadirProducto(Producto("S2",cat.cod_categoria,"Camiseta de manga larga",16.2F,"Rojo",80))
                cat.anyadirProducto(Producto("S3",cat.cod_categoria,"Crop top",8.50F,"Marrón",15))
            }else if (cat.cod_categoria.equals("BLS")){
                cat.anyadirProducto(Producto("B1",cat.cod_categoria,"Blusa volantes",22.0F,"Blanco",50))
                cat.anyadirProducto(Producto("B2",cat.cod_categoria,"Camisa de manga larga",17.0F,"Blanco",80))
            }else if(cat.cod_categoria.equals("BTM")){
                cat.anyadirProducto(Producto("BT1",cat.cod_categoria,"Pantalón de vestir",17.0F,"Negro",80))
                cat.anyadirProducto(Producto("BT2",cat.cod_categoria,"Pantalón jogger pierna ancha",22.0F,"Gris",80))
            }else if(cat.cod_categoria.equals("JNS")){
                cat.anyadirProducto(Producto("J1",cat.cod_categoria,"Vaquero tipo mom",18.9F,"Azul",50))
                cat.anyadirProducto(Producto("J2",cat.cod_categoria,"Vaquero tipo cargo",20.9F,"Gris",80))
            }else if(cat.cod_categoria.equals("SHS")){
                cat.anyadirProducto(Producto("SH1",cat.cod_categoria,"Deportivas",60.0F,"Blanco",75))
            }else{
                cat.anyadirProducto(Producto("AC2",cat.cod_categoria,"Gorro de lana Kuromi",8.0F,"Negro",10))
                cat.anyadirProducto(Producto("AC2",cat.cod_categoria,"Set anillos",12.0F,"Negro",5))
            }
        }
    }
    fun getCategorias()=listaCategoria
    fun getCategoria(codCat:String): Categoria?=listaCategoria.firstOrNull(){it.cod_categoria==codCat}


}