package defpackage;

import com.google.gson.Gson;
import com.google.gson.JsonDeserializer;
import com.google.gson.JsonSerializer;
import com.google.gson.TypeAdapter;
import com.google.gson.TypeAdapterFactory;
import com.google.gson.reflect.TypeToken;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class e52 implements TypeAdapterFactory {
    public final TypeToken a;
    public final boolean b;
    public final Class c;
    public final JsonSerializer d;
    public final JsonDeserializer e;

    public e52(Object obj, TypeToken typeToken, boolean z, Class cls) {
        JsonSerializer jsonSerializer = obj instanceof JsonSerializer ? (JsonSerializer) obj : null;
        this.d = jsonSerializer;
        JsonDeserializer jsonDeserializer = obj instanceof JsonDeserializer ? (JsonDeserializer) obj : null;
        this.e = jsonDeserializer;
        ah2.d((jsonSerializer == null && jsonDeserializer == null) ? false : true);
        this.a = typeToken;
        this.b = z;
        this.c = cls;
    }

    @Override // com.google.gson.TypeAdapterFactory
    public final TypeAdapter a(Gson gson, TypeToken typeToken) {
        boolean zIsAssignableFrom;
        TypeToken typeToken2 = this.a;
        if (typeToken2 != null) {
            zIsAssignableFrom = typeToken2.equals(typeToken) || (this.b && typeToken2.getType() == typeToken.getRawType());
        } else {
            zIsAssignableFrom = this.c.isAssignableFrom(typeToken.getRawType());
        }
        if (zIsAssignableFrom) {
            return new f52(this.d, this.e, gson, typeToken, this, true);
        }
        return null;
    }
}
