package defpackage;

import com.google.gson.Gson;
import com.google.gson.TypeAdapter;
import com.google.gson.TypeAdapterFactory;
import com.google.gson.reflect.TypeToken;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class r62 implements TypeAdapterFactory {
    public final /* synthetic */ byte a;
    public final /* synthetic */ Object b;
    public final /* synthetic */ TypeAdapter c;

    public /* synthetic */ r62(Object obj, TypeAdapter typeAdapter, byte b) {
        this.a = b;
        this.b = obj;
        this.c = typeAdapter;
    }

    @Override // com.google.gson.TypeAdapterFactory
    public final TypeAdapter a(Gson gson, TypeToken typeToken) {
        byte b = this.a;
        TypeAdapter typeAdapter = this.c;
        Object obj = this.b;
        switch (b) {
            case 0:
                if (typeToken.getRawType() == ((Class) obj)) {
                    return typeAdapter;
                }
                return null;
            case 1:
                Class<?> rawType = typeToken.getRawType();
                if (((Class) obj).isAssignableFrom(rawType)) {
                    return new ro(this, rawType);
                }
                return null;
            default:
                if (typeToken.equals((TypeToken) obj)) {
                    return typeAdapter;
                }
                return null;
        }
    }

    public String toString() {
        byte b = this.a;
        TypeAdapter typeAdapter = this.c;
        Object obj = this.b;
        switch (b) {
            case 0:
                return "Factory[type=" + ((Class) obj).getName() + ",adapter=" + typeAdapter + "]";
            case 1:
                return "Factory[typeHierarchy=" + ((Class) obj).getName() + ",adapter=" + typeAdapter + "]";
            default:
                return super.toString();
        }
    }
}
