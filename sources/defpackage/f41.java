package defpackage;

import android.os.Parcelable;
import androidx.navigation.NavType;
import java.io.Serializable;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class f41 {
    public static NavType a(String str, String str2) {
        NavType navType = NavType.IntType;
        if (!im0.c(navType.getName(), str)) {
            navType = NavType.IntArrayType;
            if (!im0.c(navType.getName(), str)) {
                navType = NavType.IntListType;
                if (!im0.c(navType.getName(), str)) {
                    navType = NavType.LongType;
                    if (!im0.c(navType.getName(), str)) {
                        navType = NavType.LongArrayType;
                        if (!im0.c(navType.getName(), str)) {
                            navType = NavType.LongListType;
                            if (!im0.c(navType.getName(), str)) {
                                navType = NavType.BoolType;
                                if (!im0.c(navType.getName(), str)) {
                                    navType = NavType.BoolArrayType;
                                    if (!im0.c(navType.getName(), str)) {
                                        navType = NavType.BoolListType;
                                        if (!im0.c(navType.getName(), str)) {
                                            navType = NavType.StringType;
                                            if (!im0.c(navType.getName(), str)) {
                                                navType = NavType.StringArrayType;
                                                if (!im0.c(navType.getName(), str)) {
                                                    navType = NavType.StringListType;
                                                    if (!im0.c(navType.getName(), str)) {
                                                        navType = NavType.FloatType;
                                                        if (!im0.c(navType.getName(), str)) {
                                                            navType = NavType.FloatArrayType;
                                                            if (!im0.c(navType.getName(), str)) {
                                                                navType = NavType.FloatListType;
                                                                if (!im0.c(navType.getName(), str)) {
                                                                    navType = null;
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
        if (navType != null) {
            return navType;
        }
        NavType<Integer> navType2 = NavType.ReferenceType;
        if (im0.c(navType2.getName(), str)) {
            return navType2;
        }
        if (str == null || str.length() == 0) {
            return NavType.StringType;
        }
        try {
            String strConcat = (!str.startsWith(".") || str2 == null) ? str : str2.concat(str);
            boolean zEndsWith = str.endsWith("[]");
            if (zEndsWith) {
                strConcat = strConcat.substring(0, strConcat.length() - 2);
            }
            NavType navTypeD = d(Class.forName(strConcat), zEndsWith);
            if (navTypeD != null) {
                return navTypeD;
            }
            throw new IllegalArgumentException(strConcat.concat(" is not Serializable or Parcelable.").toString());
        } catch (ClassNotFoundException e) {
            my1.m(e);
            return null;
        }
    }

    public static NavType b(String str) {
        str.getClass();
        try {
            try {
                try {
                    try {
                        NavType<Integer> navType = NavType.IntType;
                        navType.parseValue(str);
                        return navType;
                    } catch (IllegalArgumentException unused) {
                        NavType<Long> navType2 = NavType.LongType;
                        navType2.parseValue(str);
                        return navType2;
                    }
                } catch (IllegalArgumentException unused2) {
                    NavType<String> navType3 = NavType.StringType;
                    navType3.getClass();
                    return navType3;
                }
            } catch (IllegalArgumentException unused3) {
                NavType<Float> navType4 = NavType.FloatType;
                navType4.parseValue(str);
                return navType4;
            }
        } catch (IllegalArgumentException unused4) {
            NavType<Boolean> navType5 = NavType.BoolType;
            navType5.parseValue(str);
            return navType5;
        }
    }

    public static NavType c(Object obj) {
        NavType navType;
        if (obj instanceof Integer) {
            navType = NavType.IntType;
            navType.getClass();
        } else if (obj instanceof int[]) {
            navType = NavType.IntArrayType;
            navType.getClass();
        } else if (obj instanceof Long) {
            navType = NavType.LongType;
            navType.getClass();
        } else if (obj instanceof long[]) {
            navType = NavType.LongArrayType;
            navType.getClass();
        } else if (obj instanceof Float) {
            navType = NavType.FloatType;
            navType.getClass();
        } else if (obj instanceof float[]) {
            navType = NavType.FloatArrayType;
            navType.getClass();
        } else if (obj instanceof Boolean) {
            navType = NavType.BoolType;
            navType.getClass();
        } else if (obj instanceof boolean[]) {
            navType = NavType.BoolArrayType;
            navType.getClass();
        } else if ((obj instanceof String) || obj == null) {
            navType = NavType.StringType;
            navType.getClass();
        } else {
            navType = null;
        }
        if (navType != null) {
            return navType;
        }
        if ((obj instanceof Object[]) && (((Object[]) obj) instanceof String[])) {
            NavType<String[]> navType2 = NavType.StringArrayType;
            navType2.getClass();
            return navType2;
        }
        obj.getClass();
        if (obj.getClass().isArray()) {
            Class<?> componentType = obj.getClass().getComponentType();
            componentType.getClass();
            if (Parcelable.class.isAssignableFrom(componentType)) {
                Class<?> componentType2 = obj.getClass().getComponentType();
                componentType2.getClass();
                return new h41(componentType2);
            }
        }
        if (obj.getClass().isArray()) {
            Class<?> componentType3 = obj.getClass().getComponentType();
            componentType3.getClass();
            if (Serializable.class.isAssignableFrom(componentType3)) {
                Class<?> componentType4 = obj.getClass().getComponentType();
                componentType4.getClass();
                return new j41(componentType4);
            }
        }
        if (obj instanceof Parcelable) {
            return new i41(obj.getClass());
        }
        if (obj instanceof Enum) {
            return new g41(obj.getClass());
        }
        if (obj instanceof Serializable) {
            return new k41(obj.getClass());
        }
        my1.j(obj.getClass().getName(), "Object of type ", " is not supported for navigation arguments.");
        return null;
    }

    public static NavType d(Class cls, boolean z) {
        if (Parcelable.class.isAssignableFrom(cls)) {
            return z ? new h41(cls) : new i41(cls);
        }
        if (Enum.class.isAssignableFrom(cls) && !z) {
            return new g41(cls);
        }
        if (Serializable.class.isAssignableFrom(cls)) {
            return z ? new j41(cls) : new k41(cls);
        }
        return null;
    }
}
