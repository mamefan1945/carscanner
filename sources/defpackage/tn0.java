package defpackage;

import com.google.gson.Gson;
import com.google.gson.JsonDeserializer;
import com.google.gson.JsonSerializer;
import com.google.gson.TypeAdapter;
import com.google.gson.TypeAdapterFactory;
import com.google.gson.annotations.JsonAdapter;
import com.google.gson.reflect.TypeToken;
import java.util.concurrent.ConcurrentHashMap;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class tn0 implements TypeAdapterFactory {
    public static final sn0 c;
    public static final sn0 d;
    public final es a;
    public final ConcurrentHashMap b = new ConcurrentHashMap();

    static {
        int i = 0;
        c = new sn0(i);
        d = new sn0(i);
    }

    public tn0(es esVar) {
        this.a = esVar;
    }

    @Override // com.google.gson.TypeAdapterFactory
    public final TypeAdapter a(Gson gson, TypeToken typeToken) {
        JsonAdapter jsonAdapter = (JsonAdapter) typeToken.getRawType().getAnnotation(JsonAdapter.class);
        if (jsonAdapter == null) {
            return null;
        }
        return b(this.a, gson, typeToken, jsonAdapter, true);
    }

    public final TypeAdapter b(es esVar, Gson gson, TypeToken typeToken, JsonAdapter jsonAdapter, boolean z) {
        TypeAdapter typeAdapterA;
        Object objG = esVar.b(TypeToken.get(jsonAdapter.value()), true).g();
        boolean zNullSafe = jsonAdapter.nullSafe();
        if (objG instanceof TypeAdapter) {
            typeAdapterA = (TypeAdapter) objG;
        } else if (objG instanceof TypeAdapterFactory) {
            TypeAdapterFactory typeAdapterFactory = (TypeAdapterFactory) objG;
            if (z) {
                TypeAdapterFactory typeAdapterFactory2 = (TypeAdapterFactory) this.b.putIfAbsent(typeToken.getRawType(), typeAdapterFactory);
                if (typeAdapterFactory2 != null) {
                    typeAdapterFactory = typeAdapterFactory2;
                }
            }
            typeAdapterA = typeAdapterFactory.a(gson, typeToken);
        } else {
            boolean z2 = objG instanceof JsonSerializer;
            if (!z2 && !(objG instanceof JsonDeserializer)) {
                throw new IllegalArgumentException("Invalid attempt to bind an instance of " + objG.getClass().getName() + " as a @JsonAdapter for " + typeToken.toString() + ". @JsonAdapter value must be a TypeAdapter, TypeAdapterFactory, JsonSerializer or JsonDeserializer.");
            }
            f52 f52Var = new f52(z2 ? (JsonSerializer) objG : null, objG instanceof JsonDeserializer ? (JsonDeserializer) objG : null, gson, typeToken, z ? c : d, zNullSafe);
            zNullSafe = false;
            typeAdapterA = f52Var;
        }
        return (typeAdapterA == null || !zNullSafe) ? typeAdapterA : typeAdapterA.nullSafe();
    }
}
