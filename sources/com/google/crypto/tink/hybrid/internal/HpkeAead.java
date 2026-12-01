package com.google.crypto.tink.hybrid.internal;

import com.google.errorprone.annotations.Immutable;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Immutable
public interface HpkeAead {
    byte[] a(byte[] bArr, byte[] bArr2, byte[] bArr3, int i, byte[] bArr4);

    byte[] b(byte[] bArr, byte[] bArr2, byte[] bArr3, int i, byte[] bArr4);

    byte[] d(byte[] bArr, byte[] bArr2, byte[] bArr3, byte[] bArr4);

    int e();

    byte[] g();
}
