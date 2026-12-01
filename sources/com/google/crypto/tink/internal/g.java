package com.google.crypto.tink.internal;

import com.google.crypto.tink.Key;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class g extends PrimitiveConstructor {
    public final /* synthetic */ PrimitiveConstructor.PrimitiveConstructionFunction c;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public g(PrimitiveConstructor.PrimitiveConstructionFunction primitiveConstructionFunction, Class cls, Class cls2) {
        super(cls, cls2);
        this.c = primitiveConstructionFunction;
    }

    @Override // com.google.crypto.tink.internal.PrimitiveConstructor
    public final Object constructPrimitive(Key key) {
        return this.c.c(key);
    }
}
