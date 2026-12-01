package com.google.gson;

import com.google.gson.reflect.TypeToken;
import defpackage.ah2;
import defpackage.b2;
import defpackage.c72;
import defpackage.e52;
import defpackage.jj1;
import defpackage.kx1;
import defpackage.r62;
import defpackage.tw;
import defpackage.uw;
import defpackage.v20;
import defpackage.y60;
import java.lang.reflect.Type;
import java.text.SimpleDateFormat;
import java.util.ArrayDeque;
import java.util.ArrayList;
import java.util.Collections;
import java.util.HashMap;
import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class GsonBuilder {
    public y60 a;
    public LongSerializationPolicy b;
    public FieldNamingStrategy c;
    public final HashMap d;
    public final ArrayList e;
    public final ArrayList f;
    public boolean g;
    public String h;
    public int i;
    public int j;
    public boolean k;
    public boolean l;
    public boolean m;
    public FormattingStyle n;
    public boolean o;
    public Strictness p;
    public boolean q;
    public ToNumberStrategy r;
    public ToNumberStrategy s;
    public final ArrayDeque t;

    public GsonBuilder(Gson gson) {
        this.a = y60.DEFAULT;
        this.b = LongSerializationPolicy.DEFAULT;
        this.c = FieldNamingPolicy.IDENTITY;
        HashMap map = new HashMap();
        this.d = map;
        ArrayList arrayList = new ArrayList();
        this.e = arrayList;
        ArrayList arrayList2 = new ArrayList();
        this.f = arrayList2;
        this.g = false;
        FormattingStyle formattingStyle = Gson.z;
        this.h = null;
        this.i = 2;
        this.j = 2;
        this.k = false;
        this.l = false;
        this.m = true;
        this.n = Gson.z;
        this.o = false;
        this.p = null;
        this.q = true;
        this.r = Gson.B;
        this.s = Gson.C;
        ArrayDeque arrayDeque = new ArrayDeque();
        this.t = arrayDeque;
        this.a = gson.f;
        this.c = gson.g;
        map.putAll(gson.h);
        this.g = gson.i;
        this.k = gson.j;
        this.o = gson.k;
        this.m = gson.l;
        this.n = gson.m;
        this.p = gson.n;
        this.l = gson.o;
        this.b = gson.t;
        this.h = gson.q;
        this.i = gson.r;
        this.j = gson.s;
        arrayList.addAll(gson.u);
        arrayList2.addAll(gson.v);
        this.q = gson.p;
        this.r = gson.w;
        this.s = gson.x;
        arrayDeque.addAll(gson.y);
    }

    public static void a(int i) {
        if (i < 0 || i > 3) {
            jj1.h(b2.j(i, "Invalid style: "));
        }
    }

    public GsonBuilder addDeserializationExclusionStrategy(ExclusionStrategy exclusionStrategy) {
        Objects.requireNonNull(exclusionStrategy);
        this.a = this.a.d(exclusionStrategy, false, true);
        return this;
    }

    public GsonBuilder addReflectionAccessFilter(ReflectionAccessFilter reflectionAccessFilter) {
        Objects.requireNonNull(reflectionAccessFilter);
        this.t.addFirst(reflectionAccessFilter);
        return this;
    }

    public GsonBuilder addSerializationExclusionStrategy(ExclusionStrategy exclusionStrategy) {
        Objects.requireNonNull(exclusionStrategy);
        this.a = this.a.d(exclusionStrategy, true, false);
        return this;
    }

    public Gson create() {
        r62 r62Var;
        r62 r62Var2;
        ArrayList arrayList = this.e;
        int size = arrayList.size();
        ArrayList arrayList2 = this.f;
        ArrayList arrayList3 = new ArrayList(arrayList2.size() + size + 3);
        arrayList3.addAll(arrayList);
        Collections.reverse(arrayList3);
        ArrayList arrayList4 = new ArrayList(arrayList2);
        Collections.reverse(arrayList4);
        arrayList3.addAll(arrayList4);
        String str = this.h;
        int i = this.i;
        int i2 = this.j;
        boolean z = kx1.SUPPORTS_SQL_TYPES;
        r62 r62Var3 = null;
        if (str == null || str.trim().isEmpty()) {
            if (i != 2 || i2 != 2) {
                tw twVar = tw.DATE;
                twVar.getClass();
                uw uwVar = new uw(twVar, i, i2);
                Class cls = twVar.a;
                TypeAdapter<Class> typeAdapter = c72.CLASS;
                r62 r62Var4 = new r62(cls, uwVar, (byte) 0);
                if (z) {
                    tw twVar2 = kx1.TIMESTAMP_DATE_TYPE;
                    twVar2.getClass();
                    r62 r62Var5 = new r62(twVar2.a, new uw(twVar2, i, i2), (byte) 0);
                    tw twVar3 = kx1.DATE_DATE_TYPE;
                    twVar3.getClass();
                    r62Var = new r62(twVar3.a, new uw(twVar3, i, i2), (byte) 0);
                    r62Var3 = r62Var5;
                } else {
                    r62Var = null;
                }
                r62Var2 = r62Var4;
            }
            return new Gson(this.a, this.c, new HashMap(this.d), this.g, this.k, this.o, this.m, this.n, this.p, this.l, this.q, this.b, this.h, this.i, this.j, new ArrayList(arrayList), new ArrayList(arrayList2), arrayList3, this.r, this.s, new ArrayList(this.t));
        }
        tw twVar4 = tw.DATE;
        twVar4.getClass();
        uw uwVar2 = new uw(twVar4, str);
        Class cls2 = twVar4.a;
        TypeAdapter<Class> typeAdapter2 = c72.CLASS;
        r62Var2 = new r62(cls2, uwVar2, (byte) 0);
        if (z) {
            tw twVar5 = kx1.TIMESTAMP_DATE_TYPE;
            twVar5.getClass();
            r62Var3 = new r62(twVar5.a, new uw(twVar5, str), (byte) 0);
            tw twVar6 = kx1.DATE_DATE_TYPE;
            twVar6.getClass();
            r62Var = new r62(twVar6.a, new uw(twVar6, str), (byte) 0);
        } else {
            r62Var = null;
        }
        arrayList3.add(r62Var2);
        if (z) {
            arrayList3.add(r62Var3);
            arrayList3.add(r62Var);
        }
        return new Gson(this.a, this.c, new HashMap(this.d), this.g, this.k, this.o, this.m, this.n, this.p, this.l, this.q, this.b, this.h, this.i, this.j, new ArrayList(arrayList), new ArrayList(arrayList2), arrayList3, this.r, this.s, new ArrayList(this.t));
    }

    public GsonBuilder disableHtmlEscaping() {
        this.m = false;
        return this;
    }

    public GsonBuilder disableInnerClassSerialization() {
        y60 y60VarB = this.a.clone();
        y60VarB.c = false;
        this.a = y60VarB;
        return this;
    }

    public GsonBuilder disableJdkUnsafe() {
        this.q = false;
        return this;
    }

    public GsonBuilder enableComplexMapKeySerialization() {
        this.k = true;
        return this;
    }

    public GsonBuilder excludeFieldsWithModifiers(int... iArr) {
        Objects.requireNonNull(iArr);
        y60 y60VarB = this.a.clone();
        y60VarB.b = 0;
        for (int i : iArr) {
            y60VarB.b = i | y60VarB.b;
        }
        this.a = y60VarB;
        return this;
    }

    public GsonBuilder excludeFieldsWithoutExposeAnnotation() {
        y60 y60VarB = this.a.clone();
        y60VarB.d = true;
        this.a = y60VarB;
        return this;
    }

    public GsonBuilder generateNonExecutableJson() {
        this.o = true;
        return this;
    }

    public GsonBuilder registerTypeAdapter(Type type, Object obj) {
        Objects.requireNonNull(type);
        boolean z = obj instanceof JsonSerializer;
        ah2.d(z || (obj instanceof JsonDeserializer) || (obj instanceof InstanceCreator) || (obj instanceof TypeAdapter));
        if (type == Object.class) {
            v20.k(type, "Cannot override built-in adapter for ");
            return null;
        }
        if (obj instanceof InstanceCreator) {
            this.d.put(type, (InstanceCreator) obj);
        }
        ArrayList arrayList = this.e;
        if (z || (obj instanceof JsonDeserializer)) {
            TypeToken<?> typeToken = TypeToken.get(type);
            arrayList.add(new e52(obj, typeToken, typeToken.getType() == typeToken.getRawType(), null));
        }
        if (obj instanceof TypeAdapter) {
            TypeAdapter<Class> typeAdapter = c72.CLASS;
            arrayList.add(new r62(TypeToken.get(type), (TypeAdapter) obj, (byte) 2));
        }
        return this;
    }

    public GsonBuilder registerTypeAdapterFactory(TypeAdapterFactory typeAdapterFactory) {
        Objects.requireNonNull(typeAdapterFactory);
        this.e.add(typeAdapterFactory);
        return this;
    }

    public GsonBuilder registerTypeHierarchyAdapter(Class<?> cls, Object obj) {
        Objects.requireNonNull(cls);
        boolean z = obj instanceof JsonSerializer;
        ah2.d(z || (obj instanceof JsonDeserializer) || (obj instanceof TypeAdapter));
        if ((obj instanceof JsonDeserializer) || z) {
            this.f.add(new e52(obj, null, false, cls));
        }
        if (obj instanceof TypeAdapter) {
            TypeAdapter<Class> typeAdapter = c72.CLASS;
            this.e.add(new r62(cls, (TypeAdapter) obj, (byte) 1));
        }
        return this;
    }

    public GsonBuilder serializeNulls() {
        this.g = true;
        return this;
    }

    public GsonBuilder serializeSpecialFloatingPointValues() {
        this.l = true;
        return this;
    }

    public GsonBuilder setDateFormat(String str) {
        if (str != null) {
            try {
                new SimpleDateFormat(str);
            } catch (IllegalArgumentException e) {
                throw new IllegalArgumentException(b2.q("The date pattern '", str, "' is not valid"), e);
            }
        }
        this.h = str;
        return this;
    }

    public GsonBuilder setExclusionStrategies(ExclusionStrategy... exclusionStrategyArr) {
        Objects.requireNonNull(exclusionStrategyArr);
        for (ExclusionStrategy exclusionStrategy : exclusionStrategyArr) {
            this.a = this.a.d(exclusionStrategy, true, true);
        }
        return this;
    }

    public GsonBuilder setFieldNamingPolicy(FieldNamingPolicy fieldNamingPolicy) {
        return setFieldNamingStrategy(fieldNamingPolicy);
    }

    public GsonBuilder setFieldNamingStrategy(FieldNamingStrategy fieldNamingStrategy) {
        Objects.requireNonNull(fieldNamingStrategy);
        this.c = fieldNamingStrategy;
        return this;
    }

    public GsonBuilder setFormattingStyle(FormattingStyle formattingStyle) {
        Objects.requireNonNull(formattingStyle);
        this.n = formattingStyle;
        return this;
    }

    public GsonBuilder setLongSerializationPolicy(LongSerializationPolicy longSerializationPolicy) {
        Objects.requireNonNull(longSerializationPolicy);
        this.b = longSerializationPolicy;
        return this;
    }

    public GsonBuilder setNumberToNumberStrategy(ToNumberStrategy toNumberStrategy) {
        Objects.requireNonNull(toNumberStrategy);
        this.s = toNumberStrategy;
        return this;
    }

    public GsonBuilder setObjectToNumberStrategy(ToNumberStrategy toNumberStrategy) {
        Objects.requireNonNull(toNumberStrategy);
        this.r = toNumberStrategy;
        return this;
    }

    public GsonBuilder setPrettyPrinting() {
        return setFormattingStyle(FormattingStyle.PRETTY);
    }

    public GsonBuilder setStrictness(Strictness strictness) {
        Objects.requireNonNull(strictness);
        this.p = strictness;
        return this;
    }

    public GsonBuilder setVersion(double d) {
        if (Double.isNaN(d) || d < 0.0d) {
            throw new IllegalArgumentException("Invalid version: " + d);
        }
        y60 y60VarB = this.a.clone();
        y60VarB.a = d;
        this.a = y60VarB;
        return this;
    }

    @Deprecated
    public GsonBuilder setDateFormat(int i) {
        a(i);
        this.i = i;
        this.h = null;
        return this;
    }

    public GsonBuilder setDateFormat(int i, int i2) {
        a(i);
        this.i = i;
        a(i2);
        this.j = i2;
        this.h = null;
        return this;
    }

    public GsonBuilder() {
        this.a = y60.DEFAULT;
        this.b = LongSerializationPolicy.DEFAULT;
        this.c = FieldNamingPolicy.IDENTITY;
        this.d = new HashMap();
        this.e = new ArrayList();
        this.f = new ArrayList();
        this.g = false;
        FormattingStyle formattingStyle = Gson.z;
        this.h = null;
        this.i = 2;
        this.j = 2;
        this.k = false;
        this.l = false;
        this.m = true;
        this.n = Gson.z;
        this.o = false;
        this.p = null;
        this.q = true;
        this.r = Gson.B;
        this.s = Gson.C;
        this.t = new ArrayDeque();
    }
}
