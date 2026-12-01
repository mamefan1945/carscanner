package com.google.android.datatransport.runtime;

import com.google.android.datatransport.Encoding;
import defpackage.cs;
import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class EncodedPayload {
    public final Encoding a;
    public final byte[] b;

    public EncodedPayload(Encoding encoding, byte[] bArr) {
        if (encoding == null) {
            cs.h("encoding is null");
            throw null;
        }
        if (bArr == null) {
            cs.h("bytes is null");
            throw null;
        }
        this.a = encoding;
        this.b = bArr;
    }

    public final boolean equals(Object obj) {
        if (this == obj) {
            return true;
        }
        if (!(obj instanceof EncodedPayload)) {
            return false;
        }
        EncodedPayload encodedPayload = (EncodedPayload) obj;
        if (this.a.equals(encodedPayload.a)) {
            return Arrays.equals(this.b, encodedPayload.b);
        }
        return false;
    }

    public byte[] getBytes() {
        return this.b;
    }

    public Encoding getEncoding() {
        return this.a;
    }

    public final int hashCode() {
        return Arrays.hashCode(this.b) ^ ((this.a.hashCode() ^ 1000003) * 1000003);
    }

    public final String toString() {
        return "EncodedPayload{encoding=" + this.a + ", bytes=[...]}";
    }
}
