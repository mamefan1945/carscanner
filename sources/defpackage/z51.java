package defpackage;

import androidx.navigation.NavigatorProvider;
import java.util.LinkedHashMap;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class z51 {
    public static String a(Class cls) {
        LinkedHashMap linkedHashMap = NavigatorProvider.b;
        String strValue = (String) linkedHashMap.get(cls);
        if (strValue == null) {
            y51 y51Var = (y51) cls.getAnnotation(y51.class);
            strValue = y51Var != null ? y51Var.value() : null;
            if (strValue == null || strValue.length() <= 0) {
                p5.i("No @Navigator.Name annotation found for ".concat(cls.getSimpleName()));
                return null;
            }
            linkedHashMap.put(cls, strValue);
        }
        strValue.getClass();
        return strValue;
    }
}
