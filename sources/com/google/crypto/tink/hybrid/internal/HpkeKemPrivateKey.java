package com.google.crypto.tink.hybrid.internal;

import com.google.crypto.tink.util.Bytes;
import com.google.errorprone.annotations.Immutable;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Immutable
public class HpkeKemPrivateKey {
    public final Bytes a;
    public final Bytes b;

    public HpkeKemPrivateKey(Bytes bytes, Bytes bytes2) {
        this.a = bytes;
        this.b = bytes2;
    }
}
