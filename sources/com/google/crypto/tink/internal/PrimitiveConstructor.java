package com.google.crypto.tink.internal;

import com.google.crypto.tink.Key;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class PrimitiveConstructor<KeyT extends Key, PrimitiveT> {
    public final Class a;
    public final Class b;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface PrimitiveConstructionFunction<KeyT extends Key, PrimitiveT> {
        Object c(Key key);
    }

    public PrimitiveConstructor(Class cls, Class cls2) {
        this.a = cls;
        this.b = cls2;
    }

    public static <KeyT extends Key, PrimitiveT> PrimitiveConstructor<KeyT, PrimitiveT> create(PrimitiveConstructionFunction<KeyT, PrimitiveT> primitiveConstructionFunction, Class<KeyT> cls, Class<PrimitiveT> cls2) {
        return new g(primitiveConstructionFunction, cls, cls2);
    }

    public abstract PrimitiveT constructPrimitive(KeyT keyt);

    public Class<KeyT> getKeyClass() {
        return this.a;
    }

    public Class<PrimitiveT> getPrimitiveClass() {
        return this.b;
    }
}
