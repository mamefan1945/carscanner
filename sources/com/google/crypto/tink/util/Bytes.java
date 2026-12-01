package com.google.crypto.tink.util;

import com.google.crypto.tink.subtle.Hex;
import com.google.errorprone.annotations.Immutable;
import defpackage.cs;
import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Immutable
public final class Bytes {
    public final byte[] a;

    public Bytes(byte[] bArr, int i, int i2) {
        byte[] bArr2 = new byte[i2];
        this.a = bArr2;
        System.arraycopy(bArr, i, bArr2, 0, i2);
    }

    public static Bytes copyFrom(byte[] bArr, int i, int i2) {
        if (bArr == null) {
            cs.h("data must be non-null");
            return null;
        }
        if (i + i2 > bArr.length) {
            i2 = bArr.length - i;
        }
        return new Bytes(bArr, i, i2);
    }

    public final boolean equals(Object obj) {
        if (obj instanceof Bytes) {
            return Arrays.equals(((Bytes) obj).a, this.a);
        }
        return false;
    }

    public final int hashCode() {
        return Arrays.hashCode(this.a);
    }

    public int size() {
        return this.a.length;
    }

    public byte[] toByteArray() {
        byte[] bArr = this.a;
        byte[] bArr2 = new byte[bArr.length];
        System.arraycopy(bArr, 0, bArr2, 0, bArr.length);
        return bArr2;
    }

    public final String toString() {
        return "Bytes(" + Hex.encode(this.a) + ")";
    }

    public static Bytes copyFrom(byte[] bArr) {
        if (bArr != null) {
            return copyFrom(bArr, 0, bArr.length);
        }
        cs.h("data must be non-null");
        return null;
    }
}
