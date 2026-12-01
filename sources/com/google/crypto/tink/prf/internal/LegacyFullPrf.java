package com.google.crypto.tink.prf.internal;

import com.google.crypto.tink.InsecureSecretKeyAccess;
import com.google.crypto.tink.internal.KeyManagerRegistry;
import com.google.crypto.tink.internal.LegacyProtoKey;
import com.google.crypto.tink.internal.ProtoKeySerialization;
import com.google.crypto.tink.prf.Prf;
import com.google.errorprone.annotations.Immutable;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Immutable
public class LegacyFullPrf implements Prf {
    public final Prf a;

    public LegacyFullPrf(Prf prf) {
        this.a = prf;
    }

    public static Prf create(LegacyProtoKey legacyProtoKey) {
        ProtoKeySerialization serialization = legacyProtoKey.getSerialization(InsecureSecretKeyAccess.get());
        return new LegacyFullPrf((Prf) KeyManagerRegistry.globalInstance().getKeyManager(serialization.getTypeUrl(), Prf.class).getPrimitive(serialization.getValue()));
    }

    @Override // com.google.crypto.tink.prf.Prf
    public byte[] compute(byte[] bArr, int i) {
        return this.a.compute(bArr, i);
    }
}
