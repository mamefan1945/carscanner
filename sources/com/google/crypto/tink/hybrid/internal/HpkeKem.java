package com.google.crypto.tink.hybrid.internal;

import com.google.errorprone.annotations.Immutable;
import defpackage.g9;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Immutable
public interface HpkeKem {
    g9 a(byte[] bArr, HpkeKemPrivateKey hpkeKemPrivateKey);

    byte[] b(byte[] bArr, HpkeKemPrivateKey hpkeKemPrivateKey, byte[] bArr2);

    g9 c(byte[] bArr);

    byte[] d(byte[] bArr, HpkeKemPrivateKey hpkeKemPrivateKey);

    byte[] e();
}
