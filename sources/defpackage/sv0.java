package defpackage;

import com.google.gson.Gson;
import com.google.gson.TypeAdapter;
import com.google.gson.TypeAdapterFactory;
import com.google.gson.reflect.TypeToken;
import java.lang.reflect.ParameterizedType;
import java.lang.reflect.Type;
import java.lang.reflect.WildcardType;
import java.util.HashMap;
import java.util.Map;
import java.util.Properties;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class sv0 implements TypeAdapterFactory {
    public final es a;
    public final boolean b;

    public sv0(es esVar, boolean z) {
        this.a = esVar;
        this.b = z;
    }

    @Override // com.google.gson.TypeAdapterFactory
    public final TypeAdapter a(Gson gson, TypeToken typeToken) {
        Type[] actualTypeArguments;
        Type type = typeToken.getType();
        Class rawType = typeToken.getRawType();
        if (!Map.class.isAssignableFrom(rawType)) {
            return null;
        }
        if (Properties.class.isAssignableFrom(rawType)) {
            actualTypeArguments = new Type[]{String.class, String.class};
        } else {
            if (type instanceof WildcardType) {
                type = ((WildcardType) type).getUpperBounds()[0];
            }
            ah2.d(Map.class.isAssignableFrom(rawType));
            Type typeK = aj2.k(type, rawType, aj2.g(type, rawType, Map.class), new HashMap());
            actualTypeArguments = typeK instanceof ParameterizedType ? ((ParameterizedType) typeK).getActualTypeArguments() : new Type[]{Object.class, Object.class};
        }
        Type type2 = actualTypeArguments[0];
        Type type3 = actualTypeArguments[1];
        return new rv0(this, new x52(gson, (type2 == Boolean.TYPE || type2 == Boolean.class) ? c72.BOOLEAN_AS_STRING : gson.getAdapter(TypeToken.get(type2)), type2), new x52(gson, gson.getAdapter(TypeToken.get(type3)), type3), this.a.b(typeToken, false));
    }
}
