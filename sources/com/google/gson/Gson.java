package com.google.gson;

import com.google.gson.annotations.JsonAdapter;
import com.google.gson.reflect.TypeToken;
import com.google.gson.stream.JsonReader;
import com.google.gson.stream.JsonToken;
import com.google.gson.stream.JsonWriter;
import com.google.gson.stream.MalformedJsonException;
import defpackage.bt1;
import defpackage.c72;
import defpackage.ek1;
import defpackage.es;
import defpackage.fh0;
import defpackage.g81;
import defpackage.gh0;
import defpackage.go0;
import defpackage.hh0;
import defpackage.io0;
import defpackage.kx1;
import defpackage.l81;
import defpackage.mb;
import defpackage.my1;
import defpackage.oy1;
import defpackage.r62;
import defpackage.so;
import defpackage.sv0;
import defpackage.t62;
import defpackage.tn0;
import defpackage.uq0;
import defpackage.uw;
import defpackage.v20;
import defpackage.vo;
import defpackage.y60;
import java.io.EOFException;
import java.io.IOException;
import java.io.Reader;
import java.io.StringReader;
import java.io.StringWriter;
import java.io.Writer;
import java.lang.reflect.Type;
import java.math.BigDecimal;
import java.math.BigInteger;
import java.util.ArrayList;
import java.util.Collections;
import java.util.HashMap;
import java.util.Iterator;
import java.util.List;
import java.util.Map;
import java.util.Objects;
import java.util.concurrent.ConcurrentHashMap;
import java.util.concurrent.atomic.AtomicLong;
import java.util.concurrent.atomic.AtomicLongArray;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class Gson {
    public final ThreadLocal a;
    public final ConcurrentHashMap b;
    public final es c;
    public final tn0 d;
    public final List e;
    public final y60 f;
    public final FieldNamingStrategy g;
    public final Map h;
    public final boolean i;
    public final boolean j;
    public final boolean k;
    public final boolean l;
    public final FormattingStyle m;
    public final Strictness n;
    public final boolean o;
    public final boolean p;
    public final String q;
    public final int r;
    public final int s;
    public final LongSerializationPolicy t;
    public final List u;
    public final List v;
    public final ToNumberStrategy w;
    public final ToNumberStrategy x;
    public final List y;
    public static final FormattingStyle z = FormattingStyle.COMPACT;
    public static final FieldNamingPolicy A = FieldNamingPolicy.IDENTITY;
    public static final ToNumberPolicy B = ToNumberPolicy.DOUBLE;
    public static final ToNumberPolicy C = ToNumberPolicy.LAZILY_PARSED_NUMBER;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static class a extends bt1 {
        public TypeAdapter a = null;

        @Override // defpackage.bt1
        public final TypeAdapter a() {
            TypeAdapter typeAdapter = this.a;
            if (typeAdapter != null) {
                return typeAdapter;
            }
            my1.k("Adapter for type with cyclic dependency has been used before dependency has been resolved");
            return null;
        }

        @Override // com.google.gson.TypeAdapter
        public final Object read(JsonReader jsonReader) {
            TypeAdapter typeAdapter = this.a;
            if (typeAdapter != null) {
                return typeAdapter.read(jsonReader);
            }
            my1.k("Adapter for type with cyclic dependency has been used before dependency has been resolved");
            return null;
        }

        @Override // com.google.gson.TypeAdapter
        public final void write(JsonWriter jsonWriter, Object obj) {
            TypeAdapter typeAdapter = this.a;
            if (typeAdapter != null) {
                typeAdapter.write(jsonWriter, obj);
            } else {
                my1.k("Adapter for type with cyclic dependency has been used before dependency has been resolved");
            }
        }
    }

    public Gson(y60 y60Var, FieldNamingStrategy fieldNamingStrategy, Map<Type, InstanceCreator<?>> map, boolean z2, boolean z3, boolean z4, boolean z5, FormattingStyle formattingStyle, Strictness strictness, boolean z6, boolean z7, LongSerializationPolicy longSerializationPolicy, String str, int i, int i2, List<TypeAdapterFactory> list, List<TypeAdapterFactory> list2, List<TypeAdapterFactory> list3, ToNumberStrategy toNumberStrategy, ToNumberStrategy toNumberStrategy2, List<ReflectionAccessFilter> list4) {
        so soVar;
        this.a = new ThreadLocal();
        this.b = new ConcurrentHashMap();
        this.f = y60Var;
        this.g = fieldNamingStrategy;
        this.h = map;
        es esVar = new es(map, z7, list4);
        this.c = esVar;
        this.i = z2;
        this.j = z3;
        this.k = z4;
        this.l = z5;
        this.m = formattingStyle;
        this.n = strictness;
        this.o = z6;
        this.p = z7;
        this.t = longSerializationPolicy;
        this.q = str;
        this.r = i;
        this.s = i2;
        this.u = list;
        this.v = list2;
        this.w = toNumberStrategy;
        this.x = toNumberStrategy2;
        this.y = list4;
        ArrayList arrayList = new ArrayList();
        arrayList.add(c72.JSON_ELEMENT_FACTORY);
        if (toNumberStrategy == ToNumberPolicy.DOUBLE) {
            soVar = l81.c;
        } else {
            so soVar2 = l81.c;
            soVar = new so(toNumberStrategy, (byte) 2);
        }
        arrayList.add(soVar);
        arrayList.add(y60Var);
        arrayList.addAll(list3);
        arrayList.add(c72.STRING_FACTORY);
        arrayList.add(c72.INTEGER_FACTORY);
        arrayList.add(c72.BOOLEAN_FACTORY);
        arrayList.add(c72.BYTE_FACTORY);
        arrayList.add(c72.SHORT_FACTORY);
        TypeAdapter gh0Var = longSerializationPolicy == LongSerializationPolicy.DEFAULT ? c72.LONG : new gh0();
        arrayList.add(new t62(Long.TYPE, Long.class, gh0Var));
        byte b = 0;
        arrayList.add(new t62(Double.TYPE, Double.class, z6 ? c72.DOUBLE : new fh0(b)));
        byte b2 = 1;
        arrayList.add(new t62(Float.TYPE, Float.class, z6 ? c72.FLOAT : new fh0(b2)));
        arrayList.add(toNumberStrategy2 == ToNumberPolicy.LAZILY_PARSED_NUMBER ? g81.b : new so(new g81(toNumberStrategy2), b2));
        arrayList.add(c72.ATOMIC_INTEGER_FACTORY);
        arrayList.add(c72.ATOMIC_BOOLEAN_FACTORY);
        arrayList.add(new r62(AtomicLong.class, new hh0(gh0Var, b).nullSafe(), b));
        arrayList.add(new r62(AtomicLongArray.class, new hh0(gh0Var, b2).nullSafe(), b));
        arrayList.add(c72.ATOMIC_INTEGER_ARRAY_FACTORY);
        arrayList.add(c72.CHARACTER_FACTORY);
        arrayList.add(c72.STRING_BUILDER_FACTORY);
        arrayList.add(c72.STRING_BUFFER_FACTORY);
        arrayList.add(new r62(BigDecimal.class, c72.BIG_DECIMAL, b));
        arrayList.add(new r62(BigInteger.class, c72.BIG_INTEGER, b));
        arrayList.add(new r62(uq0.class, c72.LAZILY_PARSED_NUMBER, b));
        arrayList.add(c72.URL_FACTORY);
        arrayList.add(c72.URI_FACTORY);
        arrayList.add(c72.UUID_FACTORY);
        arrayList.add(c72.CURRENCY_FACTORY);
        arrayList.add(c72.LOCALE_FACTORY);
        arrayList.add(c72.INET_ADDRESS_FACTORY);
        arrayList.add(c72.BIT_SET_FACTORY);
        arrayList.add(uw.DEFAULT_STYLE_FACTORY);
        arrayList.add(c72.CALENDAR_FACTORY);
        if (kx1.SUPPORTS_SQL_TYPES) {
            arrayList.add(kx1.TIME_FACTORY);
            arrayList.add(kx1.DATE_FACTORY);
            arrayList.add(kx1.TIMESTAMP_FACTORY);
        }
        arrayList.add(mb.FACTORY);
        arrayList.add(c72.CLASS_FACTORY);
        arrayList.add(new so(esVar, b));
        arrayList.add(new sv0(esVar, z3));
        tn0 tn0Var = new tn0(esVar);
        this.d = tn0Var;
        arrayList.add(tn0Var);
        arrayList.add(c72.ENUM_FACTORY);
        arrayList.add(new ek1(esVar, fieldNamingStrategy, y60Var, tn0Var, list4));
        this.e = Collections.unmodifiableList(arrayList);
    }

    public static void a(double d) {
        if (Double.isNaN(d) || Double.isInfinite(d)) {
            throw new IllegalArgumentException(d + " is not a valid double value as per JSON specification. To override this behavior, use GsonBuilder.serializeSpecialFloatingPointValues() method.");
        }
    }

    public FieldNamingStrategy fieldNamingStrategy() {
        return this.g;
    }

    public <T> T fromJson(JsonReader jsonReader, TypeToken<T> typeToken) {
        boolean z2;
        Strictness strictness = jsonReader.getStrictness();
        Strictness strictness2 = this.n;
        if (strictness2 != null) {
            jsonReader.setStrictness(strictness2);
        } else if (jsonReader.getStrictness() == Strictness.LEGACY_STRICT) {
            jsonReader.setStrictness(Strictness.LENIENT);
        }
        try {
            try {
                try {
                    try {
                        jsonReader.peek();
                        z2 = false;
                        try {
                            TypeAdapter<T> adapter = getAdapter(typeToken);
                            T t = adapter.read(jsonReader);
                            Class clsR = vo.r(typeToken.getRawType());
                            if (t != null && !clsR.isInstance(t)) {
                                throw new ClassCastException("Type adapter '" + adapter + "' returned wrong type; requested " + typeToken.getRawType() + " but got instance of " + t.getClass() + "\nVerify that the adapter was registered for the correct type.");
                            }
                            jsonReader.setStrictness(strictness);
                            return t;
                        } catch (EOFException e) {
                            e = e;
                            if (!z2) {
                                throw new JsonSyntaxException(e);
                            }
                            jsonReader.setStrictness(strictness);
                            return null;
                        }
                    } catch (AssertionError e2) {
                        throw new AssertionError("AssertionError (GSON 2.13.1): " + e2.getMessage(), e2);
                    } catch (IllegalStateException e3) {
                        throw new JsonSyntaxException(e3);
                    }
                } catch (IOException e4) {
                    throw new JsonSyntaxException(e4);
                }
            } catch (EOFException e5) {
                e = e5;
                z2 = true;
            }
        } catch (Throwable th) {
            jsonReader.setStrictness(strictness);
            throw th;
        }
    }

    public <T> TypeAdapter<T> getAdapter(TypeToken<T> typeToken) {
        boolean z2;
        Objects.requireNonNull(typeToken, "type must not be null");
        ConcurrentHashMap concurrentHashMap = this.b;
        TypeAdapter<T> typeAdapter = (TypeAdapter) concurrentHashMap.get(typeToken);
        if (typeAdapter != null) {
            return typeAdapter;
        }
        ThreadLocal threadLocal = this.a;
        Map map = (Map) threadLocal.get();
        if (map == null) {
            map = new HashMap();
            threadLocal.set(map);
            z2 = true;
        } else {
            TypeAdapter<T> typeAdapter2 = (TypeAdapter) map.get(typeToken);
            if (typeAdapter2 != null) {
                return typeAdapter2;
            }
            z2 = false;
        }
        try {
            a aVar = new a();
            map.put(typeToken, aVar);
            Iterator it = this.e.iterator();
            TypeAdapter typeAdapterA = null;
            while (it.hasNext()) {
                typeAdapterA = ((TypeAdapterFactory) it.next()).a(this, typeToken);
                if (typeAdapterA != null) {
                    if (aVar.a != null) {
                        throw new AssertionError("Delegate is already set");
                    }
                    aVar.a = typeAdapterA;
                    map.put(typeToken, typeAdapterA);
                    break;
                }
            }
            if (z2) {
                threadLocal.remove();
            }
            if (typeAdapterA == null) {
                v20.k(typeToken, "GSON (2.13.1) cannot handle ");
                return null;
            }
            if (z2) {
                concurrentHashMap.putAll(map);
            }
            return typeAdapterA;
        } catch (Throwable th) {
            if (z2) {
                threadLocal.remove();
            }
            throw th;
        }
    }

    /* JADX WARN: Code duplicated, block: B:19:0x0059  */
    public <T> TypeAdapter<T> getDelegateAdapter(TypeAdapterFactory typeAdapterFactory, TypeToken<T> typeToken) {
        Objects.requireNonNull(typeAdapterFactory, "skipPast must not be null");
        Objects.requireNonNull(typeToken, "type must not be null");
        tn0 tn0Var = this.d;
        tn0Var.getClass();
        ConcurrentHashMap concurrentHashMap = tn0Var.b;
        if (typeAdapterFactory == tn0.c) {
            typeAdapterFactory = tn0Var;
        } else {
            Class<? super T> rawType = typeToken.getRawType();
            TypeAdapterFactory typeAdapterFactory2 = (TypeAdapterFactory) concurrentHashMap.get(rawType);
            if (typeAdapterFactory2 == null) {
                JsonAdapter jsonAdapter = (JsonAdapter) rawType.getAnnotation(JsonAdapter.class);
                if (jsonAdapter != null) {
                    Class clsValue = jsonAdapter.value();
                    if (TypeAdapterFactory.class.isAssignableFrom(clsValue)) {
                        TypeAdapterFactory typeAdapterFactory3 = (TypeAdapterFactory) tn0Var.a.b(TypeToken.get(clsValue), true).g();
                        TypeAdapterFactory typeAdapterFactory4 = (TypeAdapterFactory) concurrentHashMap.putIfAbsent(rawType, typeAdapterFactory3);
                        if (typeAdapterFactory4 != null) {
                            typeAdapterFactory3 = typeAdapterFactory4;
                        }
                        if (typeAdapterFactory3 == typeAdapterFactory) {
                            typeAdapterFactory = tn0Var;
                        }
                    }
                }
            } else if (typeAdapterFactory2 == typeAdapterFactory) {
                typeAdapterFactory = tn0Var;
            }
        }
        boolean z2 = false;
        for (TypeAdapterFactory typeAdapterFactory5 : this.e) {
            if (z2) {
                TypeAdapter<T> typeAdapterA = typeAdapterFactory5.a(this, typeToken);
                if (typeAdapterA != null) {
                    return typeAdapterA;
                }
            } else if (typeAdapterFactory5 == typeAdapterFactory) {
                z2 = true;
            }
        }
        if (!z2) {
            return getAdapter(typeToken);
        }
        v20.k(typeToken, "GSON cannot serialize or deserialize ");
        return null;
    }

    public boolean htmlSafe() {
        return this.l;
    }

    public GsonBuilder newBuilder() {
        return new GsonBuilder(this);
    }

    public JsonReader newJsonReader(Reader reader) {
        JsonReader jsonReader = new JsonReader(reader);
        Strictness strictness = this.n;
        if (strictness == null) {
            strictness = Strictness.LEGACY_STRICT;
        }
        jsonReader.setStrictness(strictness);
        return jsonReader;
    }

    public JsonWriter newJsonWriter(Writer writer) throws IOException {
        if (this.k) {
            writer.write(")]}'\n");
        }
        JsonWriter jsonWriter = new JsonWriter(writer);
        jsonWriter.setFormattingStyle(this.m);
        jsonWriter.setHtmlSafe(this.l);
        Strictness strictness = this.n;
        if (strictness == null) {
            strictness = Strictness.LEGACY_STRICT;
        }
        jsonWriter.setStrictness(strictness);
        jsonWriter.setSerializeNulls(this.i);
        return jsonWriter;
    }

    public boolean serializeNulls() {
        return this.i;
    }

    public void toJson(Object obj, Type type, JsonWriter jsonWriter) {
        TypeAdapter adapter = getAdapter(TypeToken.get(type));
        Strictness strictness = jsonWriter.getStrictness();
        Strictness strictness2 = this.n;
        if (strictness2 != null) {
            jsonWriter.setStrictness(strictness2);
        } else if (jsonWriter.getStrictness() == Strictness.LEGACY_STRICT) {
            jsonWriter.setStrictness(Strictness.LENIENT);
        }
        boolean zIsHtmlSafe = jsonWriter.isHtmlSafe();
        boolean serializeNulls = jsonWriter.getSerializeNulls();
        jsonWriter.setHtmlSafe(this.l);
        jsonWriter.setSerializeNulls(this.i);
        try {
            try {
                try {
                    adapter.write(jsonWriter, obj);
                    jsonWriter.setStrictness(strictness);
                    jsonWriter.setHtmlSafe(zIsHtmlSafe);
                    jsonWriter.setSerializeNulls(serializeNulls);
                } catch (AssertionError e) {
                    throw new AssertionError("AssertionError (GSON 2.13.1): " + e.getMessage(), e);
                }
            } catch (IOException e2) {
                throw new JsonIOException(e2);
            }
        } catch (Throwable th) {
            jsonWriter.setStrictness(strictness);
            jsonWriter.setHtmlSafe(zIsHtmlSafe);
            jsonWriter.setSerializeNulls(serializeNulls);
            throw th;
        }
    }

    public JsonElement toJsonTree(Object obj) {
        return obj == null ? JsonNull.INSTANCE : toJsonTree(obj, obj.getClass());
    }

    public final String toString() {
        return "{serializeNulls:" + this.i + ",factories:" + this.e + ",instanceCreators:" + this.c + "}";
    }

    public JsonElement toJsonTree(Object obj, Type type) {
        io0 io0Var = new io0();
        toJson(obj, type, io0Var);
        return io0Var.w();
    }

    /* JADX WARN: Illegal instructions before constructor call */
    public Gson() {
        y60 y60Var = y60.DEFAULT;
        Map map = Collections.EMPTY_MAP;
        LongSerializationPolicy longSerializationPolicy = LongSerializationPolicy.DEFAULT;
        List list = Collections.EMPTY_LIST;
        this(y60Var, A, map, false, false, false, true, z, null, false, true, longSerializationPolicy, null, 2, 2, list, list, list, B, C, list);
    }

    public void toJson(Object obj, Type type, Appendable appendable) {
        try {
            toJson(obj, type, newJsonWriter(appendable instanceof Writer ? (Writer) appendable : new oy1(appendable)));
        } catch (IOException e) {
            throw new JsonIOException(e);
        }
    }

    public String toJson(Object obj) {
        if (obj == null) {
            return toJson((JsonElement) JsonNull.INSTANCE);
        }
        return toJson(obj, obj.getClass());
    }

    public String toJson(Object obj, Type type) {
        StringWriter stringWriter = new StringWriter();
        toJson(obj, type, stringWriter);
        return stringWriter.toString();
    }

    public void toJson(Object obj, Appendable appendable) {
        if (obj != null) {
            toJson(obj, obj.getClass(), appendable);
        } else {
            toJson((JsonElement) JsonNull.INSTANCE, appendable);
        }
    }

    public void toJson(JsonElement jsonElement, Appendable appendable) {
        try {
            toJson(jsonElement, newJsonWriter(appendable instanceof Writer ? (Writer) appendable : new oy1(appendable)));
        } catch (IOException e) {
            throw new JsonIOException(e);
        }
    }

    public String toJson(JsonElement jsonElement) {
        StringWriter stringWriter = new StringWriter();
        toJson(jsonElement, (Appendable) stringWriter);
        return stringWriter.toString();
    }

    public <T> TypeAdapter<T> getAdapter(Class<T> cls) {
        return getAdapter(TypeToken.get((Class) cls));
    }

    public void toJson(JsonElement jsonElement, JsonWriter jsonWriter) {
        Strictness strictness = jsonWriter.getStrictness();
        boolean zIsHtmlSafe = jsonWriter.isHtmlSafe();
        boolean serializeNulls = jsonWriter.getSerializeNulls();
        jsonWriter.setHtmlSafe(this.l);
        jsonWriter.setSerializeNulls(this.i);
        Strictness strictness2 = this.n;
        if (strictness2 != null) {
            jsonWriter.setStrictness(strictness2);
        } else if (jsonWriter.getStrictness() == Strictness.LEGACY_STRICT) {
            jsonWriter.setStrictness(Strictness.LENIENT);
        }
        try {
            try {
                try {
                    c72.JSON_ELEMENT.write(jsonWriter, jsonElement);
                    jsonWriter.setStrictness(strictness);
                    jsonWriter.setHtmlSafe(zIsHtmlSafe);
                    jsonWriter.setSerializeNulls(serializeNulls);
                } catch (IOException e) {
                    throw new JsonIOException(e);
                }
            } catch (AssertionError e2) {
                throw new AssertionError("AssertionError (GSON 2.13.1): " + e2.getMessage(), e2);
            }
        } catch (Throwable th) {
            jsonWriter.setStrictness(strictness);
            jsonWriter.setHtmlSafe(zIsHtmlSafe);
            jsonWriter.setSerializeNulls(serializeNulls);
            throw th;
        }
    }

    public <T> T fromJson(String str, Type type) {
        return (T) fromJson(str, TypeToken.get(type));
    }

    public <T> T fromJson(String str, TypeToken<T> typeToken) {
        if (str == null) {
            return null;
        }
        return (T) fromJson(new StringReader(str), typeToken);
    }

    public <T> T fromJson(Reader reader, Class<T> cls) {
        return (T) fromJson(reader, TypeToken.get((Class) cls));
    }

    public <T> T fromJson(Reader reader, Type type) {
        return (T) fromJson(reader, TypeToken.get(type));
    }

    public <T> T fromJson(Reader reader, TypeToken<T> typeToken) {
        JsonReader jsonReaderNewJsonReader = newJsonReader(reader);
        T t = (T) fromJson(jsonReaderNewJsonReader, typeToken);
        if (t != null) {
            try {
                if (jsonReaderNewJsonReader.peek() != JsonToken.END_DOCUMENT) {
                    throw new JsonSyntaxException("JSON document was not fully consumed.");
                }
            } catch (MalformedJsonException e) {
                throw new JsonSyntaxException(e);
            } catch (IOException e2) {
                throw new JsonIOException(e2);
            }
        }
        return t;
    }

    public <T> T fromJson(JsonReader jsonReader, Type type) {
        return (T) fromJson(jsonReader, TypeToken.get(type));
    }

    public <T> T fromJson(String str, Class<T> cls) {
        return (T) fromJson(str, TypeToken.get((Class) cls));
    }

    public <T> T fromJson(JsonElement jsonElement, Class<T> cls) {
        return (T) fromJson(jsonElement, TypeToken.get((Class) cls));
    }

    public <T> T fromJson(JsonElement jsonElement, Type type) {
        return (T) fromJson(jsonElement, TypeToken.get(type));
    }

    public <T> T fromJson(JsonElement jsonElement, TypeToken<T> typeToken) {
        if (jsonElement == null) {
            return null;
        }
        return (T) fromJson(new go0(jsonElement), typeToken);
    }
}
