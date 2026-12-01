package com.google.crypto.tink.internal;

import com.google.crypto.tink.Key;
import com.google.crypto.tink.SecretKeyAccess;
import com.google.crypto.tink.util.Bytes;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class a extends KeyParser {
    public final /* synthetic */ KeyParser.KeyParsingFunction c;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public a(KeyParser.KeyParsingFunction keyParsingFunction, Bytes bytes, Class cls) {
        super(bytes, cls);
        this.c = keyParsingFunction;
    }

    @Override // com.google.crypto.tink.internal.KeyParser
    public final Key parseKey(Serialization serialization, SecretKeyAccess secretKeyAccess) {
        return this.c.f(serialization, secretKeyAccess);
    }
}
