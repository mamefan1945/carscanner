package defpackage;

import com.google.gson.ExclusionStrategy;
import com.google.gson.FieldAttributes;
import com.google.gson.FieldNamingStrategy;
import com.google.gson.Gson;
import com.google.gson.JsonIOException;
import com.google.gson.ReflectionAccessFilter;
import com.google.gson.TypeAdapter;
import com.google.gson.TypeAdapterFactory;
import com.google.gson.annotations.Expose;
import com.google.gson.annotations.JsonAdapter;
import com.google.gson.annotations.SerializedName;
import com.google.gson.annotations.Since;
import com.google.gson.annotations.Until;
import com.google.gson.reflect.TypeToken;
import java.lang.reflect.AccessibleObject;
import java.lang.reflect.Field;
import java.lang.reflect.Member;
import java.lang.reflect.Method;
import java.lang.reflect.Modifier;
import java.lang.reflect.Type;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.Collections;
import java.util.HashMap;
import java.util.Iterator;
import java.util.LinkedHashMap;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class ek1 implements TypeAdapterFactory {
    public final es a;
    public final FieldNamingStrategy b;
    public final y60 c;
    public final tn0 d;
    public final List e;

    public ek1(es esVar, FieldNamingStrategy fieldNamingStrategy, y60 y60Var, tn0 tn0Var, List list) {
        this.a = esVar;
        this.b = fieldNamingStrategy;
        this.c = y60Var;
        this.d = tn0Var;
        this.e = list;
    }

    /* JADX WARN: Multi-variable type inference failed */
    public static void b(Object obj, AccessibleObject accessibleObject) {
        if (Modifier.isStatic(((Member) accessibleObject).getModifiers())) {
            obj = null;
        }
        if (!sj1.INSTANCE.a(obj, accessibleObject)) {
            throw new JsonIOException(xj1.d(accessibleObject, true).concat(" is not accessible and ReflectionAccessFilter does not permit making it accessible. Register a TypeAdapter for the declaring type, adjust the access filter or increase the visibility of the element and its declaring type."));
        }
    }

    public static void c(Class cls, String str, Field field, Field field2) {
        throw new IllegalArgumentException("Class " + cls.getName() + " declares multiple JSON fields named '" + str + "'; conflict is caused by fields " + xj1.c(field) + " and " + xj1.c(field2) + "\nSee https://github.com/google/gson/blob/main/Troubleshooting.md#duplicate-fields");
    }

    @Override // com.google.gson.TypeAdapterFactory
    public final TypeAdapter a(Gson gson, TypeToken typeToken) {
        Class rawType = typeToken.getRawType();
        if (!Object.class.isAssignableFrom(rawType)) {
            return null;
        }
        gw gwVar = xj1.a;
        if (!Modifier.isStatic(rawType.getModifiers()) && (rawType.isAnonymousClass() || rawType.isLocalClass())) {
            return new fh0((byte) 2);
        }
        ReflectionAccessFilter.FilterResult filterResultA = tj1.a(rawType, this.e);
        if (filterResultA != ReflectionAccessFilter.FilterResult.BLOCK_ALL) {
            boolean z = filterResultA == ReflectionAccessFilter.FilterResult.BLOCK_INACCESSIBLE;
            return xj1.a.m(rawType) ? new dk1(rawType, d(gson, typeToken, rawType, z, true), z) : new bk1(this.a.b(typeToken, true), d(gson, typeToken, rawType, z, false));
        }
        throw new JsonIOException("ReflectionAccessFilter does not permit using reflection for " + rawType + ". Register a TypeAdapter for this type or adjust the access filter.");
    }

    /* JADX WARN: Code duplicated, block: B:108:0x01ba A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:115:? A[LOOP:2: B:88:0x01a5->B:115:?, LOOP_END, SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:51:0x00e2  */
    /* JADX WARN: Code duplicated, block: B:52:0x00ee  */
    /* JADX WARN: Code duplicated, block: B:55:0x0100  */
    /* JADX WARN: Code duplicated, block: B:56:0x0108  */
    /* JADX WARN: Code duplicated, block: B:62:0x0137  */
    /* JADX WARN: Code duplicated, block: B:68:0x014c  */
    /* JADX WARN: Code duplicated, block: B:71:0x0159  */
    /* JADX WARN: Code duplicated, block: B:72:0x016a  */
    /* JADX WARN: Code duplicated, block: B:74:0x0174  */
    /* JADX WARN: Code duplicated, block: B:75:0x0177  */
    /* JADX WARN: Code duplicated, block: B:77:0x017a  */
    /* JADX WARN: Code duplicated, block: B:79:0x0180 A[DONT_INVERT] */
    /* JADX WARN: Code duplicated, block: B:80:0x0182  */
    /* JADX WARN: Code duplicated, block: B:81:0x0184  */
    /* JADX WARN: Code duplicated, block: B:84:0x0191  */
    /* JADX WARN: Code duplicated, block: B:87:0x01a1  */
    /* JADX WARN: Code duplicated, block: B:90:0x01ab  */
    public final ck1 d(Gson gson, TypeToken typeToken, Class cls, boolean z, boolean z2) {
        boolean z3;
        Method method;
        SerializedName serializedName;
        String strValue;
        List listAsList;
        List<String> listSingletonList;
        TypeToken<?> typeToken2;
        Class<? super Object> rawType;
        boolean z4;
        int modifiers;
        boolean z5;
        JsonAdapter jsonAdapter;
        Gson gson2;
        int i;
        TypeAdapter adapter;
        boolean z6;
        TypeAdapter typeAdapter;
        int i2;
        zj1 zj1Var;
        zj1 zj1Var2;
        zj1 zj1Var3;
        TypeAdapter x52Var;
        if (cls.isInterface()) {
            return ck1.EMPTY;
        }
        LinkedHashMap linkedHashMap = new LinkedHashMap();
        LinkedHashMap linkedHashMap2 = new LinkedHashMap();
        TypeToken typeToken3 = typeToken;
        boolean z7 = z;
        Class rawType2 = cls;
        while (rawType2 != Object.class) {
            Field[] declaredFields = rawType2.getDeclaredFields();
            boolean z8 = true;
            if (rawType2 != cls && declaredFields.length > 0) {
                ReflectionAccessFilter.FilterResult filterResultA = tj1.a(rawType2, this.e);
                if (filterResultA == ReflectionAccessFilter.FilterResult.BLOCK_ALL) {
                    throw new JsonIOException("ReflectionAccessFilter does not permit using reflection for " + rawType2 + " (supertype of " + cls + "). Register a TypeAdapter for this type or adjust the access filter.");
                }
                z7 = filterResultA == ReflectionAccessFilter.FilterResult.BLOCK_INACCESSIBLE;
            }
            boolean z9 = z7;
            int length = declaredFields.length;
            int i3 = 0;
            while (i3 < length) {
                Field field = declaredFields[i3];
                boolean zE = e(field, z8);
                boolean zE2 = e(field, false);
                if (zE || zE2) {
                    if (z2) {
                        if (Modifier.isStatic(field.getModifiers())) {
                            z3 = false;
                        } else {
                            Method methodD = xj1.a.d(rawType2, field);
                            if (!z9) {
                                xj1.f(methodD);
                            }
                            if (methodD.getAnnotation(SerializedName.class) != null && field.getAnnotation(SerializedName.class) == null) {
                                throw new JsonIOException(b2.q("@SerializedName on ", xj1.d(methodD, false), " is not supported"));
                            }
                            z3 = zE2;
                            method = methodD;
                        }
                        if (!z9 && method == null) {
                            xj1.f(field);
                        }
                        Type typeK = aj2.k(typeToken3.getType(), rawType2, field.getGenericType(), new HashMap());
                        serializedName = (SerializedName) field.getAnnotation(SerializedName.class);
                        if (serializedName == null) {
                            FieldNamingStrategy fieldNamingStrategy = this.b;
                            strValue = fieldNamingStrategy.translateName(field);
                            fieldNamingStrategy.b();
                            listAsList = Collections.EMPTY_LIST;
                        } else {
                            strValue = serializedName.value();
                            listAsList = Arrays.asList(serializedName.alternate());
                        }
                        if (listAsList.isEmpty()) {
                            listSingletonList = Collections.singletonList(strValue);
                        } else {
                            ArrayList arrayList = new ArrayList(listAsList.size() + 1);
                            arrayList.add(strValue);
                            arrayList.addAll(listAsList);
                            listSingletonList = arrayList;
                        }
                        String str = (String) listSingletonList.get(0);
                        typeToken2 = TypeToken.get(typeK);
                        rawType = typeToken2.getRawType();
                        if (rawType == null && rawType.isPrimitive()) {
                            z4 = z8;
                        } else {
                            z4 = false;
                        }
                        modifiers = field.getModifiers();
                        if (Modifier.isStatic(modifiers) || !Modifier.isFinal(modifiers)) {
                            z5 = false;
                        } else {
                            z5 = z8;
                        }
                        jsonAdapter = (JsonAdapter) field.getAnnotation(JsonAdapter.class);
                        if (jsonAdapter != null) {
                            i = i3;
                            gson2 = gson;
                            adapter = this.d.b(this.a, gson2, typeToken2, jsonAdapter, false);
                        } else {
                            gson2 = gson;
                            i = i3;
                            adapter = null;
                        }
                        if (adapter != null) {
                            z6 = z8;
                        } else {
                            z6 = false;
                        }
                        if (adapter == null) {
                            adapter = gson2.getAdapter(typeToken2);
                        }
                        if (zE) {
                            if (z6) {
                                x52Var = adapter;
                            } else {
                                x52Var = new x52(gson2, adapter, typeToken2.getType());
                            }
                            typeAdapter = x52Var;
                        } else {
                            typeAdapter = adapter;
                        }
                        i2 = length;
                        zj1Var = new zj1(str, field, z9, method, typeAdapter, adapter, z4, z5);
                        if (z3) {
                            for (String str2 : listSingletonList) {
                                zj1Var3 = (zj1) linkedHashMap.put(str2, zj1Var);
                                if (zj1Var3 == null) {
                                    c(cls, str2, zj1Var3.b, field);
                                    throw null;
                                }
                            }
                        }
                        if (zE && (zj1Var2 = (zj1) linkedHashMap2.put(str, zj1Var)) != null) {
                            c(cls, str, zj1Var2.b, field);
                            throw null;
                        }
                    } else {
                        z3 = zE2;
                    }
                    method = null;
                    if (!z9) {
                        xj1.f(field);
                    }
                    Type typeK2 = aj2.k(typeToken3.getType(), rawType2, field.getGenericType(), new HashMap());
                    serializedName = (SerializedName) field.getAnnotation(SerializedName.class);
                    if (serializedName == null) {
                        FieldNamingStrategy fieldNamingStrategy2 = this.b;
                        strValue = fieldNamingStrategy2.translateName(field);
                        fieldNamingStrategy2.b();
                        listAsList = Collections.EMPTY_LIST;
                    } else {
                        strValue = serializedName.value();
                        listAsList = Arrays.asList(serializedName.alternate());
                    }
                    if (listAsList.isEmpty()) {
                        listSingletonList = Collections.singletonList(strValue);
                    } else {
                        ArrayList arrayList2 = new ArrayList(listAsList.size() + 1);
                        arrayList2.add(strValue);
                        arrayList2.addAll(listAsList);
                        listSingletonList = arrayList2;
                    }
                    String str3 = (String) listSingletonList.get(0);
                    typeToken2 = TypeToken.get(typeK2);
                    rawType = typeToken2.getRawType();
                    if (rawType == null) {
                        z4 = false;
                    } else {
                        z4 = false;
                    }
                    modifiers = field.getModifiers();
                    if (Modifier.isStatic(modifiers)) {
                        z5 = false;
                    } else {
                        z5 = false;
                    }
                    jsonAdapter = (JsonAdapter) field.getAnnotation(JsonAdapter.class);
                    if (jsonAdapter != null) {
                        i = i3;
                        gson2 = gson;
                        adapter = this.d.b(this.a, gson2, typeToken2, jsonAdapter, false);
                    } else {
                        gson2 = gson;
                        i = i3;
                        adapter = null;
                    }
                    if (adapter != null) {
                        z6 = z8;
                    } else {
                        z6 = false;
                    }
                    if (adapter == null) {
                        adapter = gson2.getAdapter(typeToken2);
                    }
                    if (zE) {
                        if (z6) {
                            x52Var = adapter;
                        } else {
                            x52Var = new x52(gson2, adapter, typeToken2.getType());
                        }
                        typeAdapter = x52Var;
                    } else {
                        typeAdapter = adapter;
                    }
                    i2 = length;
                    zj1Var = new zj1(str3, field, z9, method, typeAdapter, adapter, z4, z5);
                    if (z3) {
                        while (r5.hasNext()) {
                            zj1Var3 = (zj1) linkedHashMap.put(str2, zj1Var);
                            if (zj1Var3 == null) {
                                c(cls, str2, zj1Var3.b, field);
                                throw null;
                            }
                        }
                    }
                    if (zE) {
                        continue;
                    }
                } else {
                    i = i3;
                    z8 = z8;
                    i2 = length;
                }
                i3 = i + 1;
                z8 = z8;
                length = i2;
            }
            typeToken3 = TypeToken.get(aj2.k(typeToken3.getType(), rawType2, rawType2.getGenericSuperclass(), new HashMap()));
            rawType2 = typeToken3.getRawType();
            z7 = z9;
        }
        return new ck1(new ArrayList(linkedHashMap2.values()), linkedHashMap);
    }

    /* JADX WARN: Code duplicated, block: B:11:0x0033 A[DONT_INVERT] */
    /* JADX WARN: Code duplicated, block: B:12:0x0035  */
    /* JADX WARN: Code duplicated, block: B:14:0x003f  */
    /* JADX WARN: Code duplicated, block: B:17:0x0046  */
    /* JADX WARN: Code duplicated, block: B:32:0x0071  */
    /* JADX WARN: Code duplicated, block: B:33:0x0074  */
    /* JADX WARN: Code duplicated, block: B:36:0x007c  */
    /* JADX WARN: Code duplicated, block: B:39:0x008b  */
    /* JADX WARN: Code duplicated, block: B:45:0x0099 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:46:0x000c A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:47:? A[LOOP:0: B:37:0x0085->B:47:?, LOOP_END, SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:4:0x000c  */
    public final boolean e(Field field, boolean z) {
        List list;
        boolean z2;
        Iterator it;
        Expose expose;
        y60 y60Var = this.c;
        if ((y60Var.b & field.getModifiers()) != 0) {
            z2 = true;
        } else if (y60Var.a != -1.0d) {
            Since since = (Since) field.getAnnotation(Since.class);
            Until until = (Until) field.getAnnotation(Until.class);
            if (since != null) {
                if (y60Var.a >= since.value()) {
                    if (until != null) {
                        if (y60Var.a < until.value()) {
                            if (field.isSynthetic() && ((!y60Var.d || ((expose = (Expose) field.getAnnotation(Expose.class)) != null && (!z ? expose.deserialize() : expose.serialize()))) && !y60Var.c(field.getType(), z))) {
                                if (z) {
                                    list = y60Var.e;
                                } else {
                                    list = y60Var.f;
                                }
                                if (!list.isEmpty()) {
                                    new FieldAttributes(field);
                                    it = list.iterator();
                                    while (true) {
                                        if (it.hasNext()) {
                                            if (((ExclusionStrategy) it.next()).b()) {
                                            }
                                        }
                                    }
                                }
                                z2 = false;
                            }
                        }
                    } else if (field.isSynthetic()) {
                        if (z) {
                            list = y60Var.e;
                        } else {
                            list = y60Var.f;
                        }
                        if (!list.isEmpty()) {
                            new FieldAttributes(field);
                            it = list.iterator();
                            while (true) {
                                if (it.hasNext()) {
                                    if (((ExclusionStrategy) it.next()).b()) {
                                    }
                                }
                            }
                        }
                        z2 = false;
                    }
                }
            } else if (until != null) {
                if (y60Var.a < until.value()) {
                    if (field.isSynthetic()) {
                        if (z) {
                            list = y60Var.e;
                        } else {
                            list = y60Var.f;
                        }
                        if (!list.isEmpty()) {
                            new FieldAttributes(field);
                            it = list.iterator();
                            while (true) {
                                if (it.hasNext()) {
                                    if (((ExclusionStrategy) it.next()).b()) {
                                    }
                                }
                            }
                        }
                        z2 = false;
                    }
                }
            } else if (field.isSynthetic()) {
                if (z) {
                    list = y60Var.e;
                } else {
                    list = y60Var.f;
                }
                if (!list.isEmpty()) {
                    new FieldAttributes(field);
                    it = list.iterator();
                    while (true) {
                        if (it.hasNext()) {
                            if (((ExclusionStrategy) it.next()).b()) {
                            }
                        }
                    }
                }
                z2 = false;
            }
            z2 = true;
        } else if (field.isSynthetic()) {
            if (z) {
                list = y60Var.e;
            } else {
                list = y60Var.f;
            }
            if (!list.isEmpty()) {
                new FieldAttributes(field);
                it = list.iterator();
                while (true) {
                    if (it.hasNext()) {
                        if (((ExclusionStrategy) it.next()).b()) {
                            z2 = true;
                        }
                    }
                }
            }
            z2 = false;
        } else {
            z2 = true;
        }
        return !z2;
    }
}
