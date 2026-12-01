package com.google.crypto.tink.internal;

import com.google.crypto.tink.Key;
import com.google.crypto.tink.SecretKeyAccess;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class b extends KeySerializer {
    public final /* synthetic */ KeySerializer.KeySerializationFunction c;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public b(KeySerializer.KeySerializationFunction keySerializationFunction, Class cls, Class cls2) {
        super(cls, cls2);
        this.c = keySerializationFunction;
    }

    @Override // com.google.crypto.tink.internal.KeySerializer
    public final Serialization serializeKey(Key key, SecretKeyAccess secretKeyAccess) {
        return this.c.b(key, secretKeyAccess);
    }
}
