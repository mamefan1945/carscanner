package androidx.navigation;

import android.os.Bundle;
import defpackage.f41;
import defpackage.im0;
import defpackage.jj1;
import defpackage.wf;
import defpackage.xf;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class NavType<T> {
    public static final NavType<boolean[]> BoolArrayType;
    public static final NavType<List<Boolean>> BoolListType;
    public static final NavType<Boolean> BoolType;
    public static final f41 Companion = new f41();
    public static final NavType<float[]> FloatArrayType;
    public static final NavType<List<Float>> FloatListType;
    public static final NavType<Float> FloatType;
    public static final NavType<int[]> IntArrayType;
    public static final NavType<List<Integer>> IntListType;
    public static final NavType<Integer> IntType;
    public static final NavType<long[]> LongArrayType;
    public static final NavType<List<Long>> LongListType;
    public static final NavType<Long> LongType;
    public static final NavType<Integer> ReferenceType;
    public static final NavType<String[]> StringArrayType;
    public static final NavType<List<String>> StringListType;
    public static final NavType<String> StringType;
    public final boolean a;

    static {
        boolean z = false;
        IntType = new xf((byte) 2, z);
        byte b = 4;
        ReferenceType = new xf(b, z);
        boolean z2 = true;
        IntArrayType = new wf(b, z2);
        IntListType = new wf((byte) 5, z2);
        LongType = new xf((byte) 3, z);
        LongArrayType = new wf((byte) 6, z2);
        LongListType = new wf((byte) 7, z2);
        FloatType = new xf((byte) 1, z);
        FloatArrayType = new wf((byte) 2, z2);
        FloatListType = new wf((byte) 3, z2);
        byte b2 = 0;
        BoolType = new xf(b2, z);
        BoolArrayType = new wf(b2, z2);
        BoolListType = new wf((byte) 1, z2);
        StringType = new xf((byte) 5, z2);
        StringArrayType = new wf((byte) 8, z2);
        StringListType = new wf((byte) 9, z2);
    }

    public NavType(boolean z) {
        this.a = z;
    }

    public static NavType<?> fromArgType(String str, String str2) {
        Companion.getClass();
        return f41.a(str, str2);
    }

    public static final NavType<Object> inferFromValue(String str) {
        Companion.getClass();
        return f41.b(str);
    }

    public static final NavType<Object> inferFromValueType(Object obj) {
        Companion.getClass();
        return f41.c(obj);
    }

    public abstract void a(Bundle bundle, String str, Object obj);

    public abstract T get(Bundle bundle, String str);

    public String getName() {
        return "nav_type";
    }

    public boolean isNullableAllowed() {
        return this.a;
    }

    public final T parseAndPut(Bundle bundle, String str, String str2, T t) {
        bundle.getClass();
        str.getClass();
        if (!bundle.containsKey(str)) {
            jj1.h("There is no previous value in this savedState.");
            return null;
        }
        if (str2 == null) {
            return t;
        }
        T value = parseValue(str2, t);
        a(bundle, str, value);
        return value;
    }

    public abstract T parseValue(String str);

    public T parseValue(String str, T t) {
        str.getClass();
        return parseValue(str);
    }

    public String serializeAsValue(T t) {
        return String.valueOf(t);
    }

    public final String toString() {
        return getName();
    }

    public boolean valueEquals(T t, T t2) {
        return im0.c(t, t2);
    }

    public final T parseAndPut(Bundle bundle, String str, String str2) {
        bundle.getClass();
        str.getClass();
        str2.getClass();
        T value = parseValue(str2);
        a(bundle, str, value);
        return value;
    }
}
