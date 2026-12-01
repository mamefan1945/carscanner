package defpackage;

import com.google.gson.Gson;
import com.google.gson.ToNumberStrategy;
import com.google.gson.TypeAdapter;
import com.google.gson.TypeAdapterFactory;
import com.google.gson.reflect.TypeToken;
import java.lang.reflect.ParameterizedType;
import java.lang.reflect.Type;
import java.lang.reflect.WildcardType;
import java.util.Calendar;
import java.util.Collection;
import java.util.GregorianCalendar;
import java.util.HashMap;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class so implements TypeAdapterFactory {
    public final /* synthetic */ byte a;
    public final Object b;

    public /* synthetic */ so(Object obj, byte b) {
        this.a = b;
        this.b = obj;
    }

    @Override // com.google.gson.TypeAdapterFactory
    public final TypeAdapter a(Gson gson, TypeToken typeToken) {
        byte b = this.a;
        Type type = Object.class;
        Object obj = this.b;
        switch (b) {
            case 0:
                Type type2 = typeToken.getType();
                Class rawType = typeToken.getRawType();
                if (!Collection.class.isAssignableFrom(rawType)) {
                    return null;
                }
                if (type2 instanceof WildcardType) {
                    type2 = ((WildcardType) type2).getUpperBounds()[0];
                }
                ah2.d(Collection.class.isAssignableFrom(rawType));
                Type typeK = aj2.k(type2, rawType, aj2.g(type2, rawType, Collection.class), new HashMap());
                type = typeK instanceof ParameterizedType ? ((ParameterizedType) typeK).getActualTypeArguments()[0] : Object.class;
                return new ro(new x52(gson, gson.getAdapter(TypeToken.get(type)), type), ((es) obj).b(typeToken, false));
            case 1:
                if (typeToken.getRawType() == Number.class) {
                    return (g81) obj;
                }
                return null;
            case 2:
                if (typeToken.getRawType() == type) {
                    return new l81(gson, (ToNumberStrategy) obj);
                }
                return null;
            default:
                Class rawType2 = typeToken.getRawType();
                if (rawType2 == Calendar.class || rawType2 == GregorianCalendar.class) {
                    return (p62) obj;
                }
                return null;
        }
    }

    public String toString() {
        switch (this.a) {
            case 3:
                return "Factory[type=" + Calendar.class.getName() + "+" + GregorianCalendar.class.getName() + ",adapter=" + ((p62) this.b) + "]";
            default:
                return super.toString();
        }
    }
}
